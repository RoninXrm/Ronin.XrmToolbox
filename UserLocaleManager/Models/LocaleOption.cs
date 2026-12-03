namespace Ronin.XrmToolbox.UserLocaleManager.Models
{
    /// <summary>
    /// Represents a locale option used for <c>usersettings.localeid</c>.
    /// </summary>
    public class LocaleOption
    {
        /// <summary>The numeric locale identifier (LCID) stored on <c>usersettings.localeid</c>.</summary>
        public int LocaleId { get; set; }

        /// <summary>The human-readable locale name shown in the UI.</summary>
        public string DisplayName { get; set; }

        /// <summary>The culture name (for example <c>en-US</c>).</summary>
        public string CultureName { get; set; }

        public override string ToString() => DisplayName;
    }
}

