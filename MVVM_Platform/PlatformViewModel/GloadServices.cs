using MvvmDialoging;
using Logging;
using ConfigurationServices;
using Platform.Extensions;
using NLog;
using System.Reflection;
namespace PlatformViewModel
{
    public static class GloadServices
    {
        public static  NLog.Logger Logger => LogManager.GetCurrentClassLogger();

        public static IServiceProvider GloadViewModelServices { get; private set; }
        public static  void ConfigureAllServices(Dispatcher dispatcher)
        {

            //获取其他类库的注册
            IServiceCollection Service = new ServiceCollection();
            //注册主线程调度
            Service.AddSingleton(typeof(Dispatcher), obj => dispatcher);
            //dateConText注册方式   在创建的时候就赋予进去
            //Service.AddSingleton(sp => new MainView() { DataContext = sp.GetService<MainViewModel>() });
            Service.AddPlatformViewModelServices();//其他类库就在这里注册
            //Service.AddSingleton<Logger>();
            Service.AddPlatformViewModelExtensions()
                    .Build()
                    .WithLoginModel("LoginModel");
            Service.AddTransient<AddSubscriptionDialogViewModel>();
            Service.AddScoped<MQTTSendAndConfigviewModel>();
            Service.AddSingleton<LoggerViewModel>();
            Service.ConfigureDialogServiceSingleton();
            Service.ConfigurationServiceSingleton();
            Service.LoggeServiceSingleton();
            Service. ConfigureLanguageServicesSingletion();
            Logger.Info("ConfigureAllServices");

            // Service.AddSingleton<IServiceProvider, ServiceProvider>();
            //注册所有的依赖对象
            GloadViewModelServices = Service.BuildServiceProvider();
            //return GloadViewModelServices;
        }
        public static EDialogResult ShowDialog(ViewModelBaseDialog viewModel)
        {
            return GloadViewModelServices.GetDialogService().ShowDialog(viewModel, GloadViewModelServices.GetService<MainViewModel>());
        }


        public static string SwitchStr(params string[] data)
        {
            string message = string.Empty;
            switch (GloadViewModelServices.GetLanguageService()?.GetCurrentLanguage())
            {
                case Elanguage.Chinese:
                    message = data?.Length > 1 ? data[0] : data[1];
                    break;
                case Elanguage.English:
                    message = data?.Length > 1 ? data[0] : data[1];
                    break;
              
                default:
                    break;
            }
            return message;
        }
    }
}
