
namespace Platform.Extensions
{
    public static class Platform_Extensions
    {

        /// <summary>
        /// 判断字符串是否为空
        /// </summary>
        /// <param name="destStr"></param>
        /// <returns></returns>
        public static bool IsNullOrEmpty(this string? destStr) => string.IsNullOrEmpty(destStr);


        public static void CheckDirectoryExist(this string? destDirectoryPath)
        {
            if (string.IsNullOrEmpty(destDirectoryPath)) return;
            if (!Directory.Exists(destDirectoryPath)) Directory.CreateDirectory(destDirectoryPath);
        }
        public static string GetToken(this EMessagerToken token)
        {
            return $"{token}_Token".ToUpper();
        }

    }

    public enum EMessagerToken 
    {
        Log,
        ErrCode,
        ProductionManagerPropertyChangerMessage,
        Loger
    }
    public class ProductionManagerPropertrChangerMessage<T>
    {
        public ProductionManagerPropertrChangerMessage(object sender, string? propertyName, T oladValue, T newValue)
        {
            ArgumentNullException.ThrowIfNull(sender);
            Sender = sender;
            PropertyName = propertyName;
            OladValue = oladValue;
            NewValue = newValue;
        }
        public object Sender { get; }

        public string? PropertyName { get; }
        public T NewValue { get;  }
        public T OladValue { get;}
    }
}
