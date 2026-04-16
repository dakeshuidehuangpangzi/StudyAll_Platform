using PlatformViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MVVM_Platform
{
    /// <summary>
    /// CommunicationListPage.xaml 的交互逻辑
    /// </summary>
    public partial class CommunicationListPage : UserControl
    {
        public CommunicationListPage()
        {
            InitializeComponent();
            DataContext = App.Current.Services.GetRequiredService<CommunicationListViewModel>();
        }
    }
}
