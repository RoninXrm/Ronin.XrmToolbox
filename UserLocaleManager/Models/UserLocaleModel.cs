using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ronin.XrmToolbox.UserLocaleManager.Models
{
    /// <summary>
    /// Represents a Dataverse system user with locale information, used for grid data binding.
    /// </summary>
    public class UserLocaleModel : INotifyPropertyChanged
    {
        private string _currentLocaleName;
        private int _currentLocaleId;
        private int _newLocaleId;
        private bool _isSelected;

        public Guid UserId { get; set; }

        public string FullName { get; set; }

        public string EmailAddress { get; set; }

        /// <summary>Whether this user is selected via the checkbox column.</summary>
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }

        /// <summary>The numeric Dataverse locale id currently saved for this user.</summary>
        public int CurrentLocaleId
        {
            get => _currentLocaleId;
            set
            {
                _currentLocaleId = value;
                OnPropertyChanged();
            }
        }

        /// <summary>The display name of the current locale.</summary>
        public string CurrentLocaleName
        {
            get => _currentLocaleName;
            set
            {
                _currentLocaleName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// The locale id selected in the "New Locale" combo box column.
        /// Initialised to <see cref="CurrentLocaleId"/> so the combo starts on the user's current value.
        /// </summary>
        public int NewLocaleId
        {
            get => _newLocaleId;
            set
            {
                _newLocaleId = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

