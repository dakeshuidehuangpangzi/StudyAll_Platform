
namespace Platform.Extensions
{
    public class PathConfig
    {
        public static string FolderSysConfig = AppDomain.CurrentDomain.BaseDirectory + @"Configs\";

        public static string SystemConfig = FolderSysConfig + "SystemConfig.json";
        public static string LoggerBasePath = AppDomain.CurrentDomain.BaseDirectory + @"LoggerFolder\";

    }
}
