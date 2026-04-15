

namespace PlatformViewModel
{
    public class LanguageService : ModelBase, ILanguageService
    {
        private Elanguage _language = Elanguage.Chinese;

        private readonly string[] _resouceFiles = new string[] { "default", "zh-CN", "en-US" };

        private static Dictionary<string, ResourceDictionary> dictionaryList = new();

        private readonly ILogger _logger;

        /// <summary>
        /// 加载指定语言
        /// </summary>
        /// <param name="culture"></param>
        private void LoadResource(string culture)
        {
            ResourceDictionary dic = new ResourceDictionary()
            {
                Source = new Uri($"pack://application:,,,/MVVM_Platform;component/Resources/Resource1.{culture}.resx")
            };
            Application.Current.Resources.MergedDictionaries.Add(dic);
            dictionaryList.Add(culture, dic);
        }

        public Elanguage GetCurrentLanguage()
        {
            return _language;
        }

        public string GetResoureValue(string key)
        {
            try
            {
                if (dictionaryList[_resouceFiles[(int)_language]].Contains(key))
                {
                    return (string)dictionaryList[_resouceFiles[(int)_language]][key];
                }
            }
            catch { }
            return string.Empty;
        }

        public string GetResoureValue(Elanguage language, string key)
        {
            try
            {
                if (dictionaryList[_resouceFiles[(int)language]].Contains(key))
                {
                    return (string)dictionaryList[_resouceFiles[(int)language]][key];
                }
            }
            catch { }
            return string.Empty;
        }

        public void SwitchLanguage(Elanguage language)
        {
            if ((int)language > _resouceFiles.Length - 1) return;
            Thread.CurrentThread.CurrentCulture =
                new System.Globalization.CultureInfo(_resouceFiles[(int)language]);
            Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;

            ResourceDictionary resourceDictionary = dictionaryList[_resouceFiles[0]];
            if (dictionaryList.ContainsKey(Thread.CurrentThread.CurrentCulture.ToString()))
                resourceDictionary = dictionaryList[Thread.CurrentThread.CurrentCulture.ToString()];

            if (resourceDictionary != null)
            {
                Application.Current.Resources.MergedDictionaries.Remove(resourceDictionary);
                Application.Current.Resources.MergedDictionaries.Add(resourceDictionary);
            }
            _language = language;
            //_= new   语言切换属性通知
        }

        public void UpdateResourceData()
        {
            try
            {
                dictionaryList.Clear();
                foreach (var resource in _resouceFiles)
                {
                    LoadResource(resource);
                }
                SwitchLanguage(_language);
            }
            catch (Exception e)
            {
                _logger?.LogError(e.ToString());
            }
        }
    }

    public static class LanguageServiceExtendsions
    {

        public static IServiceCollection ConfigureLanguageServicesSingletion(this IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services);   
            return services.AddSingleton<ILanguageService, LanguageService>();
        }

        public static LanguageService GetLanguageService(this IServiceProvider services)
        {
            return (LanguageService)services.GetRequiredService<ILanguageService>();
        }
       
    }

}
