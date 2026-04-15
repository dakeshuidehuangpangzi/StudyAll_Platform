using Platform.Extensions.Enum;
using Platform.Extensions.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logging;
using System.Windows.Controls;
using Platform.Extensions;
using System.Collections.ObjectModel;
using System.Windows.Threading;

namespace PlatformViewModel
{
    public partial class LoggerViewModel : ModelBaseRecipient, IRecipient<LogMsg>
    {
        Dispatcher Dispatcher;

        ILogger logger;
        public LoggerViewModel(ILogger logger, Dispatcher dispatcher)
        {
            Dispatcher = dispatcher;

            IsActive = true;
            this.logger = logger;
            foreach (var value in Enum.GetValues(typeof(EloggerMoudel)))
            {
                string? name = Enum.GetName(typeof(EloggerMoudel), value);
                LstLoggerModuleViewModel.Add(new() { ModuleName = name, ModuleNameEnum = (EloggerMoudel)value, Title = name });
            }
            CurrentViewModel = LstLoggerModuleViewModel.First(x => x.ModuleNameEnum == EloggerMoudel.Default);
        }

        [ObservableProperty]
        ObservableCollection<LoggerModuleViewModel> lstLoggerModuleViewModel = new();

        [ObservableProperty]
        LoggerModuleViewModel currentViewModel;

        [RelayCommand]
        void AddMessage()
        {
            Random random = new Random();
            EloggerLevel randomEnum = (EloggerLevel)random.Next(0, Enum.GetNames(typeof(EloggerLevel)).Length);
            EloggerMoudel randomEnum1 = (EloggerMoudel)random.Next(0, Enum.GetNames(typeof(EloggerMoudel)).Length);

            logger.LogAny(randomEnum, "测试代码", "随机生成", randomEnum1);
        }
        #region irecipient

        protected override void OnActivated()
        {
            Messenger.Register<LogMsg, string>(this, "LOGGER");
        }
        public void Receive(LogMsg message)
        {
            try
            {
                Dispatcher.Invoke(new(()=>{
                    LstLoggerModuleViewModel.FirstOrDefault(x => x.ModuleNameEnum == message.Module).AddToBegining(message);
                }));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        #endregion
    }
}
