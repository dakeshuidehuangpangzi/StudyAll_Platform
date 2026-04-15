using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlatformViewModel
{
    public partial class ShowItemtestViewModel:ViewModelBaseRecipient
    {
        public ShowItemtestViewModel(testModel model):base(false)
        {
            
        }

        [ObservableProperty]
        string name;
        [ObservableProperty]
        string moduleName = string.Empty;
    }
}
