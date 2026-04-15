using Platform.Extensions;
using Platform.Extensions.Enum;
using Platform.Extensions.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logging
{
    public class Logger : ModelBaseRecipient,ILogger
    {
        #region 字段和属性
        private readonly string? _loggerPath = AppDomain.CurrentDomain.BaseDirectory + @$"{nameof(Logger)}\";
        static Queue logMsgQueue = Queue.Synchronized(new Queue());//Synchronized创建一个安全的线程包装器
        static AutoResetEvent _workEvent = new AutoResetEvent(false);
        readonly static object _lock=new();

        Task? _workThread;
        static CancellationTokenSource _cts = new();
        bool _isExitThread=false;
        #endregion

        public Logger( string? path =null)
        {
            if (path.IsNullOrEmpty()) _loggerPath = path;
            if (path.EndsWith("\\")) _loggerPath += "\\";
            _loggerPath.CheckDirectoryExist();
            _isExitThread = false;
            _cts = new();
            _workThread = new(() => WorkThread(_cts));
            _workThread.Start();
        }

        private void WorkThread(CancellationTokenSource token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (_isExitThread) return;
                    _workEvent.WaitOne();
                    try
                    {
                        while (logMsgQueue.Count>0)
                        {
                            if (logMsgQueue.Dequeue() is LogMsg ms)
                            {
                                DateTime time = DateTime.Now;
                                var basepath = _loggerPath + @$"{time.ToString("yyyy_MM_dd")}\{ms.Module}\";
                                var fileName = $@"{ms.Module}_Log_{time.ToString("yyyy_MM_dd_HH")}.log";
                                var message = $"{ms.WriteTime.ToString("HH:mm:ss fff")}   {ms.Lever}   {ms.Title}   {ms.Message}";
                                WriteText2File(basepath, fileName, message);
                                Messenger.Send<LogMsg, string>(ms, "LOGGER");
                            }
                        }
                    }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                    Thread.Sleep(2);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            }

        #region 接口

        public void Dispose()
        {
            _workEvent.Set();
            _cts.Cancel();
            _isExitThread = true;
        }

        public string GetFuncName()
        {
            try
            {
                return $"[{new StackTrace().GetFrame(1)?.GetMethod()?.Name}]";
            }
            catch { return "Unknown Function Name"; }
        }

        public string GetLoggerBasePath()
        {
            return _loggerPath;
        }

        public string GetUpFuncName()
        {
            try
            {
                return $"[{new StackTrace().GetFrame(2)?.GetMethod()?.Name}]";
            }
            catch { return "Unknown UpFunction Name"; }
        }

        public void LogAll(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            AddSingleLog(EloggerLevel.All, message, title, moudel);
        }

        public void LogAny(EloggerLevel level, string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            switch (level)
            {
                case EloggerLevel.All:
                    LogAll( message, title, moudel);
                    break;
                case EloggerLevel.Trace:
                    LogTrace(message, title, moudel);
                    break;
                case EloggerLevel.Debug:
                    LogDebug(message, title, moudel);
                    break;
                case EloggerLevel.Info:
                    LogInfo(message, title, moudel);
                    break;
                case EloggerLevel.Warn:
                    LogWarn(message, title, moudel);
                    break;
                case EloggerLevel.Error:
                    LogError(message, title, moudel);
                    break;
                case EloggerLevel.Fatal:
                    LogFatal(message, title, moudel);
                    break;
                case EloggerLevel.UI:
                    LogUI(message, title, moudel);

                    break;
                default:
                    break;
            }
        }

        public void LogAny(EloggerLevel level, Exception ex, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            string message = ex.Message + Environment.NewLine + ex.StackTrace;

            if (ex is AggregateException aggregateEx)
            {
                foreach (var innerException in aggregateEx.InnerExceptions)
                {
                    message += ("异常类型：{0}", innerException.GetType());
                    message += ("异常源：{0}", innerException.Source);
                    message += ("异常消息：{0}", innerException.Message);
                    message += ("堆栈跟踪：{0}", innerException.StackTrace);
                }
            }
            switch (level)
            {
                case EloggerLevel.All:
                    LogAll(message, title, moudel);
                    break;
                case EloggerLevel.Trace:
                    LogTrace(message, title, moudel);
                    break;
                case EloggerLevel.Debug:
                    LogDebug(message, title, moudel);
                    break;
                case EloggerLevel.Info:
                    LogInfo(message, title, moudel);
                    break;
                case EloggerLevel.Warn:
                    LogWarn(message, title, moudel);
                    break;
                case EloggerLevel.Error:
                    LogError(message, title, moudel);
                    break;
                case EloggerLevel.Fatal:
                    LogFatal(message, title, moudel);
                    break;
                case EloggerLevel.UI:
                    LogUI(message, title, moudel);

                    break;
                default:
                    break;
            }

        }

        public void LogDebug(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            AddSingleLog(EloggerLevel.Debug, message, title, moudel);
        }

        public void LogError(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            AddSingleLog(EloggerLevel.Error, message, title, moudel);
        }

        public void LogFatal(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            AddSingleLog(EloggerLevel.Fatal, message, title, moudel);
        }

        public void LogInfo(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            AddSingleLog(EloggerLevel.Info, message, title, moudel);
        }

        public void LogTrace(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            AddSingleLog(EloggerLevel.Trace, message, title, moudel);
        }

        public void LogUI(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            AddSingleLog(EloggerLevel.UI, message, title, moudel);
        }

        public void LogWarn(string message, string title = "", EloggerMoudel moudel = EloggerMoudel.Default)
        {
            if (title.IsNullOrEmpty()) title = GetUpFuncName();
            AddSingleLog(EloggerLevel.Warn, message, title, moudel);
        }
        #endregion

        private void AddSingleLog(EloggerLevel level,string message,string title,EloggerMoudel moudel)
        {
            lock (_lock)
            {
                logMsgQueue.Enqueue(new LogMsg(level, title, message, moudel));
                _workEvent.Set();
            }
        }
        private void WriteText2File(string basePath,string fileName,string msg)
        {
            if (!basePath.EndsWith("\\")) basePath += "\\";
            basePath.CheckDirectoryExist();
            string fullpath = basePath + fileName;
            using (StreamWriter sw=new(fullpath,true))
            {
                sw.WriteLine(msg);
                sw.Flush();
                sw.Close();
            }
        }


    }
}
