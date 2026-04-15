

using System.ComponentModel;

namespace Platform.Extensions
{
    public enum EDialogResult
    {
        None = -1,
        OK,
        Cancel,
        Retry,
        Ignore,
        Exit,
    }
    public enum EOperationDialog
    {
        Close,
        DragMove,
        Hide,
        Show,
        WindowState_Minimized,
        WindowState_Maximized,
        WindowState_Normal,
    }

    public enum EShowDialogBtnState
    {
        OK,
        OkCancel,
        IgnoreRetryExit
    }

    public enum EloggerLevel
    {
        All = -1,
        Trace,
        Debug,
        Info,
        Warn,
        Error,
        Fatal,
        UI,
    }
    public enum Elanguage
    {
        [Description("中文")]
        Chinese=1,
        [Description("英文")]
        English=2
    }
    public enum EloggerMoudel
    {
        Default,
        WorkProcess,
        ManualControl,
        Model,
        View,
        ViewModel,
        PropertyChange,
        MotionPlatform,
    }


}
