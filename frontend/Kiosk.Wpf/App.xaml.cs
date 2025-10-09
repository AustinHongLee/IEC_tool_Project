using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;

namespace Kiosk.Wpf
{
    public partial class App : Application
    {
        public App()
        {
            // 全域未捕捉例外 - UI 執行緒
            this.DispatcherUnhandledException += (s, e) =>
            {
                try
                {
                    MessageBox.Show($"未處理例外 (UI): {e.Exception}", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    e.Handled = true; // 避免靜默終止
                }
            };

            // 非 UI 執行緒
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                MessageBox.Show($"未處理例外 (Non-UI): {ex}", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
            };

            // Task 未觀察例外
            TaskScheduler.UnobservedTaskException += (s, e) =>
            {
                try
                {
                    MessageBox.Show($"未觀察之 Task 例外: {e.Exception}", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    e.SetObserved();
                }
            };
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                var nav = new NavigationWindow
                {
                    ShowsNavigationUI = false,
                    Width = 1200,
                    Height = 800,
                    Title = "Kiosk System"
                };

                // 確保應用程式生命週期與主視窗綁定
                this.MainWindow = nav;
                this.ShutdownMode = ShutdownMode.OnMainWindowClose;

                nav.Navigate(new Pages.LoginPage());
                nav.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"啟動失敗: {ex}", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown(-1);
            }
        }
    }
}
