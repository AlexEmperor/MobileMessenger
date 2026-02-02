using CommunityToolkit.Mvvm.Input;
using MobileMessenger.App.Models;
using MobileMessenger.App.Services;
using MobileMessenger.App.Views;

namespace MobileMessenger.App.ViewModels
{
    internal class SignUpPageViewModel : LoginPasswordViewModel
    {
        private string _passwordAccept = string.Empty;

        public string PasswordAccept
        {
            get => _passwordAccept;
            set
            {
                _passwordAccept = value;
                OnPropertyChanged(nameof(PasswordAccept));
            }
        }

        public RelayCommand CreateCommand { get; }

        private UserRequestService _userRequestService;

        public SignUpPageViewModel()
        {
            CreateCommand = new RelayCommand(Create);
            _userRequestService = new UserRequestService();
        }

        private async void Create()
        {
            string info = string.Empty;
            if (string.IsNullOrEmpty(Login))
            {
                info = "Login is empty";
            }
            if (string.IsNullOrEmpty(Password))
            {
                info += "Password is empty.\n";
            }
            if (Password != PasswordAccept)
            {
                info += "Incorrect password.\n";
            }
            if (!string.IsNullOrEmpty(info))
            {
                App.Current.MainPage.DisplayAlert("Error", info, "Ok");
                return;
            }

            var newUser = await _userRequestService.Create(new User
            {
                Id = 0,
                Email = Login,
                Password = Password,
                Name = string.Empty,
            });

            if (newUser is null)
            {
                return;
            }

            App.CurrentUser = newUser;
            App.Current.MainPage = new LoginPage();
        }
    }
}
