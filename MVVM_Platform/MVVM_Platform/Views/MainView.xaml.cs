using PlatformViewModel;
using System.Windows.Media.Effects;
namespace MVVM_Platform
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainView : Window
    {
        public MainView()
        {
            if (new LoginView().ShowDialog()!=true)
                Application.Current.Shutdown();
            InitializeComponent();
            this.DataContext = App.Current.Services.GetRequiredService<MainViewModel>();

            //ActionManager.Register<object>("AddSubscription",
            // new Func<object, bool>(ShowTrendDeviceVars));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        //private bool ShowTrendDeviceVars(object obj)
        //{
        //    return ShowDialog(new AddSubscriptionDialog() { Owner = this, DataContext = obj });
        //}

        private bool ShowDialog(Window dialog)
        {
            this.Effect = new BlurEffect() { Radius = 5 };
            bool state = dialog.ShowDialog() == true;
            this.Effect = null;
            return state;
        }
        private void Hidden_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}
