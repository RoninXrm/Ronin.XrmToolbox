using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Ronin.XrmToolbox.UserLocaleManager.Models;

namespace Ronin.XrmToolbox.UserLocaleManager.Services
{
    /// <summary>
    /// Handles loading system users and reading/updating their locale settings via
    /// the Dataverse <c>systemuser</c> and <c>usersettings</c> entities.
    /// </summary>
    public class UserService
    {
        private readonly LocaleService _localeService;

        public UserService(LocaleService localeService)
        {
            _localeService = localeService ?? throw new ArgumentNullException(nameof(localeService));
        }

        /// <summary>
        /// Retrieves enabled system users and resolves each user's current locale
        /// from <c>usersettings</c>.
        /// </summary>
        public List<UserLocaleModel> GetUsers(IOrganizationService service)
        {
            // 1. Load enabled system users
            var userQuery = new QueryExpression("systemuser")
            {
                ColumnSet = new ColumnSet("systemuserid", "fullname", "internalemailaddress"),
                Criteria =
                {
                    Conditions =
                    {
                        new ConditionExpression("isdisabled", ConditionOperator.Equal, false),
                        new ConditionExpression("isintegrationuser", ConditionOperator.Equal, false),
                        new ConditionExpression("accessmode", ConditionOperator.NotEqual, 3) // exclude non-interactive/support
                    }
                },
                Orders = { new OrderExpression("fullname", OrderType.Ascending) }
            };

            var users = service.RetrieveMultiple(userQuery).Entities;

            if (users.Count == 0)
                return new List<UserLocaleModel>();

            // 2. Load usersettings for all retrieved users in a single query
            var userIds = users.Select(u => u.Id).ToArray();
            var settingsQuery = new QueryExpression("usersettings")
            {
                ColumnSet = new ColumnSet("systemuserid", "localeid")
            };
            settingsQuery.Criteria.AddCondition("systemuserid", ConditionOperator.In, userIds.Cast<object>().ToArray());

            var settings = service.RetrieveMultiple(settingsQuery).Entities
                .ToDictionary(s => s.GetAttributeValue<Guid>("systemuserid"), s => s.GetAttributeValue<int>("localeid"));

            // 3. Combine into models
            var models = new List<UserLocaleModel>(users.Count);
            foreach (var user in users)
            {
                var userId = user.Id;
                settings.TryGetValue(userId, out int localeId);

                var model = new UserLocaleModel
                {
                    UserId = userId,
                    FullName = user.GetAttributeValue<string>("fullname") ?? string.Empty,
                    EmailAddress = user.GetAttributeValue<string>("internalemailaddress") ?? string.Empty,
                    CurrentLocaleId = localeId,
                    CurrentLocaleName = _localeService.GetDisplayName(localeId),
                    NewLocaleId = localeId
                };
                models.Add(model);
            }

            return models;
        }

        /// <summary>
        /// Executes a SavedQuery FetchXML against Dataverse and returns matching users with locale data.
        /// </summary>
        public List<UserLocaleModel> GetUsersByFetchXml(IOrganizationService service, string fetchXml)
        {
            var result = service.RetrieveMultiple(new FetchExpression(fetchXml));
            var users = result.Entities;

            if (users.Count == 0)
                return new List<UserLocaleModel>();

            var userIds = users.Select(u => u.Id).ToArray();
            var settingsQuery = new QueryExpression("usersettings")
            {
                ColumnSet = new ColumnSet("systemuserid", "localeid")
            };
            settingsQuery.Criteria.AddCondition("systemuserid", ConditionOperator.In, userIds.Cast<object>().ToArray());

            var settings = service.RetrieveMultiple(settingsQuery).Entities
                .ToDictionary(s => s.GetAttributeValue<Guid>("systemuserid"), s => s.GetAttributeValue<int>("localeid"));

            var detailsQuery = new QueryExpression("systemuser")
            {
                ColumnSet = new ColumnSet("systemuserid", "fullname", "internalemailaddress")
            };
            detailsQuery.Criteria.AddCondition("systemuserid", ConditionOperator.In, userIds.Cast<object>().ToArray());

            var userDetails = service.RetrieveMultiple(detailsQuery).Entities
                .ToDictionary(u => u.Id, u => u);

            var models = new List<UserLocaleModel>(users.Count);
            foreach (var user in users)
            {
                var userId = user.Id;
                settings.TryGetValue(userId, out int localeId);
                userDetails.TryGetValue(userId, out Entity detail);

                var model = new UserLocaleModel
                {
                    UserId = userId,
                    FullName = detail?.GetAttributeValue<string>("fullname")
                        ?? user.GetAttributeValue<string>("fullname")
                        ?? string.Empty,
                    EmailAddress = detail?.GetAttributeValue<string>("internalemailaddress")
                        ?? user.GetAttributeValue<string>("internalemailaddress")
                        ?? string.Empty,
                    CurrentLocaleId = localeId,
                    CurrentLocaleName = _localeService.GetDisplayName(localeId),
                    NewLocaleId = localeId
                };
                models.Add(model);
            }

            return models;
        }

        /// <summary>
        /// Updates the locale for a single user by writing to their <c>usersettings</c> record.
        /// </summary>
        /// <returns>The old locale display name (for logging).</returns>
        public string UpdateUserLocale(IOrganizationService service, Guid userId, int newLocaleId)
        {
            // usersettings uses the systemuserid as its primary key
            var oldName = _localeService.GetDisplayName(GetCurrentLocaleId(service, userId));

            var settings = new Entity("usersettings")
            {
                Id = userId
            };
            settings["localeid"] = newLocaleId;

            service.Update(settings);

            return oldName;
        }

        /// <summary>Reads the current locale id directly from Dataverse for a given user.</summary>
        public int GetCurrentLocaleId(IOrganizationService service, Guid userId)
        {
            var result = service.Retrieve("usersettings", userId, new ColumnSet("localeid"));
            return result.GetAttributeValue<int>("localeid");
        }
    }
}

