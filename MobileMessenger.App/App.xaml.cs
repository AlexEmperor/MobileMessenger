using MobileMessenger.App.Models;

namespace MobileMessenger.App
{
    public partial class App : Application
    {
        public static AuthToken Token { get; set; }

        public static User CurrentUser { get; set; }

        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}
