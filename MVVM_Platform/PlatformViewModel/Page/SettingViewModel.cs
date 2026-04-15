using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConfigurationServices;
using IBLL;
using Models;
using NLog;
using Platform.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlatformViewModel
{
    public partial class SettingViewModel : ObservableObject
    {
        readonly Logger log=LogManager.GetCurrentClassLogger();
        [ObservableProperty]
        BaseConfig config=new();

        ConfigurationService configs;

        //ILoginBLL _loginBLL;

        public SettingViewModel(IConfigurationService configuration)
        {
            configs = (ConfigurationService)configuration;
            this.config = configs.BaseConfig;
        }


        [RelayCommand]
        public void SaveConfig()
        {
            configs.SaveConfigs();
            log.Info("参数保存成功");
        }
    }
}
