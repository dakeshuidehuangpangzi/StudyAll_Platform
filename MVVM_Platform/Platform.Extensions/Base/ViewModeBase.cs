using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using Platform.Extensions;
using System.Runtime.CompilerServices;


namespace Platform.Extensions
{

    /// <summary>
    /// 基类
    /// </summary>
    public abstract class ViewModeBase : ObservableObject, IviewModel
    {
        string title = string.Empty;
        public string Title { get => title; set => SetProperty(ref title, value); }

        private string? _titleContent = string.Empty;
        public string TitleContent { get => _titleContent; set => SetProperty(ref _titleContent, value); }
        EDialogResult dialogResult = EDialogResult.None;
        public EDialogResult DialogResult { get => dialogResult; set => SetProperty(ref dialogResult, value); }
    }
    /// <summary>
    /// 带校验
    /// </summary>
    public abstract class ViewModelBaseValidator:ObservableValidator,IviewModel
    {
        EDialogResult dialogResult = EDialogResult.None;
        public EDialogResult DialogResult { get => dialogResult; set => SetProperty(ref dialogResult, value); }

        string title = string.Empty;
        public string Title { get => title; set => SetProperty(ref title, value); }

        string? titleContent = string.Empty;
        //前台绑定标识
        public string ? TitleContent { get => titleContent; set => SetProperty(ref titleContent, value); }
        UserModel _currentUser = new();
        public UserModel? CurrentUser { get => _currentUser; set => SetProperty(ref _currentUser, value); }

        protected ViewModelBaseValidator(bool isBaseActive = true) : this(isBaseActive, WeakReferenceMessenger.Default) { }

        protected ViewModelBaseValidator(bool isBaseActive,IMessenger messenger)
        {
            ArgumentNullException.ThrowIfNull(messenger);
            Messenger = messenger;
            Messenger.Register<UserModel, string>(this, EMessagerToken.Log.GetToken(), Receive);
            Messenger.Register<ProductionManagerPropertrChangerMessage<bool>,string>(this, EMessagerToken.ProductionManagerPropertyChangerMessage.GetToken(), Receive);
            if (isBaseActive)
                IsActive = true;
        }
        protected IMessenger Messenger { get; }

        bool isActive;
        public bool IsActive 
        {
            get => isActive;
            set
            {
                if (SetProperty(ref this.isActive, value))
                {
                    OnActivated();
                }
                else
                    OnDeactivated();
            }
        }

        protected virtual void Broadcast<T>(T oldValue,T newValue,string? propertyName)
        {
            PropertyChangedMessage<T> message = new(this, propertyName, oldValue, newValue);
            _ = Messenger.Send(message);
        }

        protected bool SetProperty <T>(ref T field,T newValue,bool validate,bool broadcast, [CallerMemberName]string? propertyName=null)
        {
            if (string.IsNullOrEmpty(propertyName))
                throw new ArgumentNullException("propertyName is null");
            if (newValue == null)
                throw new ArgumentNullException("newValue is null");
            T oldValue = field;
            bool propertyChanged = SetProperty(ref field, newValue, propertyName);
            if (propertyChanged && validate)
            {
                ValidateProperty(newValue, propertyName);
            }
            if (propertyChanged && broadcast)
            {
                Broadcast(oldValue, newValue, propertyName);
            }
            return propertyChanged;
        }

        protected virtual void OnActivated()
        {
            Messenger.RegisterAll(this);
        }
        protected virtual void OnDeactivated()
        {
            Messenger.UnregisterAll(this);
        }
        public virtual void Receive(object obj,UserModel user)
        {
            CurrentUser.Clone(user);
        }
        /// <summary>
        /// 接收通知
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="message"></param>
       public  void Receive(object obj,ProductionManagerPropertrChangerMessage<bool>message)
        {
            //if (message.Sender is AlarmViewModel)
            //{
            //    if (message.PropertyName==nameof(IsActive))
            //    {
            //        IsActive = message.NewValue;
            //    }
            //}
        }

        //public abstract void Receive(object obj, ProductionManagerPropertrChangerMessage<bool> message);
    }

    /// <summary>
    /// 带通知
    /// </summary>
    public abstract class ViewModelBaseRecipients:ObservableRecipient,IviewModel
    {
        EDialogResult dialogResult = EDialogResult.None;
        public EDialogResult DialogResult { get => dialogResult; set => SetProperty(ref dialogResult, value); }

        string title = string.Empty;
        public string Title { get => title; set => SetProperty(ref title, value); }

        string? titleContent = string.Empty;
        //前台绑定标识
        public string? TitleContent { get => titleContent; set => SetProperty(ref titleContent, value); }
        UserModel _currentUser = new();
        public UserModel? CurrentUser { get => _currentUser; set => SetProperty(ref _currentUser, value); }
        protected IMessenger Messenger { get; }

        bool isActive;
        public bool IsActive
        {
            get => isActive;
            set
            {
                if (SetProperty(ref this.isActive, value))
                {
                    OnActivated();
                }
                else
                    OnDeactivated();
            }
        }
        public virtual void Receive(object obj, UserModel user)
        {
            CurrentUser.Clone(user);
        }
        /// <summary>
        /// 接收通知
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="message"></param>
        public void Receive(object obj, ProductionManagerPropertrChangerMessage<bool> message)
        {
            //if (message.Sender is AlarmViewModel)
            //{
            //    if (message.PropertyName==nameof(IsActive))
            //    {
            //        IsActive = message.NewValue;
            //    }
            //}
        }

        //public abstract void Receive(object obj, ProductionManagerPropertrChangerMessage<bool> message);
    }

    /// <summary>
    /// 用于线程弹窗
    /// </summary>
    public abstract class ViewModelBaseDialogAsync : ObservableRecipient, IviewModel
    {
        protected readonly ILogger? _logger;
        protected ViewModelBaseDialogAsync(ILogger logger)
        {
            this._logger = logger;
        }
        protected ViewModelBaseDialogAsync()
        {

        }
        private Stopwatch _stopWatch = new();
        EShowDialogBtnState buttonState;
        public EShowDialogBtnState ButtonState { get => buttonState; set => SetProperty(ref buttonState, value); }

        EloggerLevel level;
        public EloggerLevel Level { get => level; set => SetProperty(ref level, value); }

        EDialogResult dialogResult = EDialogResult.None;
        public EDialogResult DialogResult { get => dialogResult; set => SetProperty(ref dialogResult, value); }
        EloggerMoudel moudel = EloggerMoudel.View;
        public EloggerMoudel Moudel { get => moudel; set => SetProperty(ref moudel, value); }
        string message = string.Empty;
        public string Message { get => message; set => SetProperty(ref message, value); }
        string title = string.Empty;
        public string Title { get => title; set => SetProperty(ref title, value); }
        public void AddBeginLog()
        {
            _stopWatch.Restart();
            _logger.LogAny(Level, "Begin ===" + message.Replace("\r\n", ":"), Title ?? string.Empty, Moudel);
        }
        public void AddEndLog()
        {
            if (_stopWatch.IsRunning) _stopWatch.Stop();
            _logger.LogAny(Level, "End ===" + message.Replace("\r\n", ":"), Title ?? string.Empty, Moudel);
        }

        public void AddErrorLog(string message) => _logger.LogAny(EloggerLevel.Error, message, Title ?? string.Empty, Moudel);
        public void AddErrorLog(Exception ex) => _logger.LogAny(EloggerLevel.Error, ex, Title ?? string.Empty, Moudel);

    }

    /// <summary>
    /// 用于弹窗
    /// </summary>
    public abstract class ViewModelBaseDialog : ObservableRecipient, IviewModel
    {
        protected readonly ILogger? _logger;
        protected ViewModelBaseDialog(ILogger logger)
        {
            this._logger = logger;
        }
        protected ViewModelBaseDialog()
        {

        }
        private Stopwatch _stopWatch = new();
        EShowDialogBtnState buttonState;
        public EShowDialogBtnState ButtonState { get => buttonState; set => SetProperty(ref buttonState, value); }

        EloggerLevel level;
        public EloggerLevel Level { get => level; set => SetProperty(ref level, value); }

        EDialogResult dialogResult = EDialogResult.None;
        public EDialogResult DialogResult { get => dialogResult; set => SetProperty(ref dialogResult, value); }
        EloggerMoudel moudel = EloggerMoudel.View;
        public EloggerMoudel Moudel { get => moudel; set => SetProperty(ref moudel, value); }
        string message = string.Empty;
        public string Message { get => message; set => SetProperty(ref message, value); }
        string title = string.Empty;
        public string Title { get => title; set => SetProperty(ref title, value); }
        public void AddBeginLog()
        {
            _stopWatch.Restart();
            //_logger.LogAny(Level, "Begin ===" + message.Replace("\r\n", ":"), Title ?? string.Empty, Moudel);
        }
        public void AddEndLog()
        {
            if (_stopWatch.IsRunning) _stopWatch.Stop();
            //_logger.LogAny(Level, "End ===" + message.Replace("\r\n", ":"), Title ?? string.Empty, Moudel);
        }
    }
}
