using Platform.Extensions;
using Platform.Extensions.Enum;
using Platform.Extensions.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlatformViewModel
{
    public partial class  LoggerModuleViewModel:ViewModeBase
    {
        [ObservableProperty]
        string? moduleName = "Default";
        [ObservableProperty]
        EloggerMoudel moduleNameEnum = EloggerMoudel.Default;
        [ObservableProperty]
        ObservableCollection<LogMsg> message = new();

        private int _maxCount = 500;
        private static readonly object _locker = new();
        [RelayCommand]
        void ClearLogger()
        {
            lock (_locker) Message.Clear();
        }
        [RelayCommand]
        void OpenFolderPath()
        {

        }

        public void AddToBegining(LogMsg logMsg)
        {
            lock (_locker)
            {
                Message.Insert(0,logMsg);
                if (Message.Count>_maxCount)
                {
                    var lastCount = Message.Count - 1;
                    Message.RemoveAt(lastCount);
                }
            }
        }
    }
}
