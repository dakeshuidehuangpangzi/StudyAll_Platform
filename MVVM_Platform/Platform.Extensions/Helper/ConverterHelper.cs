
namespace Platform.Extensions
{
    [ValueConversion(typeof(EloggerLevel),typeof(int))]
    public class StringToPolarValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int ret = 0;
            if (value is EloggerLevel level)
            {
                switch (level)
                {
                    case EloggerLevel.All:
                        break;
                    case EloggerLevel.Trace:
                        break;
                    case EloggerLevel.Debug:
                        break;
                    case EloggerLevel.Info:
                        break;
                    case EloggerLevel.Warn:
                        ret = (int)level;
                        break;
                    case EloggerLevel.Error:
                        ret = (int)level;
                        break;
                    case EloggerLevel.Fatal:
                        break;
                    case EloggerLevel.UI:
                        break;
                    default:
                        break;
                }
            }
            return ret;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            EloggerLevel loggerLevel = EloggerLevel.All;
            if (value is int level)
            {
                if (System.Enum.IsDefined(typeof(EloggerLevel),level))
                {
                    loggerLevel = (EloggerLevel)level;
                }
            }
            return loggerLevel;
        }
    }
}
