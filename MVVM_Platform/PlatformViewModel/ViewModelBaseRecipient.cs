using Logging;
using Platform.Extensions.Enum;
using Platform.Extensions.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlatformViewModel
{
    public abstract class ViewModelBaseRecipient : ObservableRecipient, IviewModel
    {
        #region 接口继承
        string title = string.Empty;
        string? IviewModel.Title { get => title; set => SetProperty(ref title, value); }
        EDialogResult dialogResult;
        EDialogResult IviewModel.DialogResult { get => dialogResult; set => SetProperty(ref dialogResult, value); }

        #endregion

        private readonly ILogger _logger;
        protected ViewModelBaseRecipient(bool isBaseActive=true)
        {
            Messenger.Register<PropertyChangedMessage<bool>, string>(this, "PropertyChangedMessage", Receive);
            if(isBaseActive) IsActive = true;
        }
        protected ViewModelBaseRecipient(ILogger logger,bool isBaseActive = true)
        {
            _logger = logger;
            Messenger.Register<PropertyChangedMessage<bool>, string>(this, "PropertyChangedMessage", Receive);
            if (isBaseActive) IsActive = true;
        }

        public void Receive(object obj,PropertyChangedMessage<bool>message)
        {

        }
    }
}
