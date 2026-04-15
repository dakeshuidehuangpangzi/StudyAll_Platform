

namespace Platform.Extensions.Interfaces
{
    public interface ILogger
    {
        void LogAny(EloggerLevel level, string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);
        void LogAny(EloggerLevel level, Exception ex, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);

        void LogAll(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);

        void LogTrace(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);
        void LogDebug(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);
        void LogInfo(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);
        void LogWarn(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);
        void LogError(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);
        void LogFatal(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);
        void LogUI(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default);


        void Dispose();
        string GetFuncName();
        string GetUpFuncName();

        string GetLoggerBasePath();

    }

    public class LogMsg
    {
        public LogMsg(EloggerLevel level ,string title,string message,EloggerMoudel module)
        {
            Lever = level;
            Title = title;
            Message = message;
            Module = module;
            WriteTime = DateTime.Now;
            WriteTimeStr = WriteTime.ToString("HH:mm:ss fff");
        }

        public EloggerLevel Lever { get; set; } = EloggerLevel.All;

        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public EloggerMoudel Module { get; set; } = EloggerMoudel.Default;
        public DateTime WriteTime { get; set; } = DateTime.Now;
        public string WriteTimeStr { get; set; } = string.Empty;
    }
}
