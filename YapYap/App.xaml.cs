using Microsoft.UI.Xaml;
using YapYap.Models;
using YapYap.Service;

namespace YapYap
{
    public partial class App : Application
    {
        public static User CurrentUser { get; set; }
        public static string AuthToken { get; set; }

        public static ApiService ApiService { get; private set; }

        public App()
        {
            this.InitializeComponent();

            ApiService = new ApiService();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            m_window = new MainWindow();
            m_window.Activate();
        }

        private Window m_window;
    }
}