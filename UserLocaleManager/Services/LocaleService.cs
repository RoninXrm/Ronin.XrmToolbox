using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using Ronin.XrmToolbox.UserLocaleManager.Models;

namespace Ronin.XrmToolbox.UserLocaleManager.Services
{
    /// <summary>
    /// Builds a cached list of locale options from .NET culture definitions.
    /// </summary>
    public class LocaleService
    {
        private List<LocaleOption> _cache;

        /// <summary>
        /// Returns cached locale options, creating them on the first call.
        /// </summary>
        public List<LocaleOption> GetLocales()
        {
            if (_cache != null)
                return _cache;

            _cache = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                .GroupBy(c => c.LCID)
                .Select(g => g.First())
                .Where(c => c.LCID > 0 && c.LCID != 0x1000) // Exclude LOCALE_CUSTOM_UNSPECIFIED.
                .Select(c => new LocaleOption
                {
                    LocaleId = c.LCID,
                    DisplayName = $"{c.EnglishName} - {c.LCID}",
                    CultureName = c.Name
                })
                .OrderBy(c => c.DisplayName)
                .ThenBy(c => c.LocaleId)
                .ToList();

            return _cache;
        }

        /// <summary>
        /// Looks up the display name for a given locale id from cache.
        /// Returns the id as a string if not found.
        /// </summary>
        public string GetDisplayName(int localeId)
        {
            if (_cache == null)
                return localeId.ToString();

            var option = _cache.FirstOrDefault(t => t.LocaleId == localeId);
            return option?.DisplayName ?? localeId.ToString();
        }

        /// <summary>Clears the cached locale data, forcing a fresh load on next request.</summary>
        public void InvalidateCache() => _cache = null;
    }
}

