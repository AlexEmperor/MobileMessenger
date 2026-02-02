using CommunityToolkit.Mvvm.Input;
using MobileMessenger.App.Services;
using MobileMessenger.App.Views;

namespace MobileMessenger.App.ViewModels
{
    internal class LoginPageViewModel : LoginPasswordViewModel
    {
        public RelayCommand SignInCommand { get; }
        public RelayCommand SignUpCommand { get; }



        private UserRequestService _userRequestService;



        public LoginPageViewModel()
        {
            SignInCommand = new RelayCommand(SignIn);
            SignUpCommand = new RelayCommand(SignUp);

            _userRequestService = new UserRequestService();
            Login = App.CurrentUser?.Email;
            Password = App.CurrentUser?.Password;
        }

        private async void SignIn()
        {
            if (!CanSignIn)
            {
                return;
            }

            var token = await _userRequestService.GetToken(Login, Password);

            if (token is null)
            {
                return;
            }
            App.Token = token;
            App.Current.MainPage = new MainPage();
        }

        private void SignUp()
        {
            App.Current.MainPage = new SignUp();
        }
    }
}
