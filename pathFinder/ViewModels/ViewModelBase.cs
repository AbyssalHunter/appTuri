using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace pathFinder.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected async Task ShowAlertAsync(string title, string message, string cancel = "OK")
        {
            if (Application.Current?.Windows?.Count > 0 && Application.Current.Windows[0].Page is not null)
            {
                await Application.Current.Windows[0].Page.DisplayAlert(title, message, cancel);
            }
        }

        protected async Task<bool> ShowConfirmAsync(string title, string message, string accept = "Sí", string cancel = "No")
        {
            if (Application.Current?.Windows?.Count > 0 && Application.Current.Windows[0].Page is not null)
            {
                return await Application.Current.Windows[0].Page.DisplayAlert(title, message, accept, cancel);
            }
            return false;
        }
    }
}