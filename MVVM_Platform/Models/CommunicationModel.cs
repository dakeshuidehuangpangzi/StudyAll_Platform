using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using Newtonsoft.Json.Linq;
using Platform.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Models
{
    public partial class CommunicationModel:ModelBaseRecipient
    {
        /// <summary>
        /// 节点ID
        /// </summary>
        [ObservableProperty]
        string nameID = "";
        /// <summary>
        /// 菜单头部
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TargetView))]
        string menuHeader = "";
        [ObservableProperty]
        ObservableCollection<CommunicationModel> childNodeList = new();
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ChildName))]
        string nodeType = "Parent";

        public string targetView;

        /// <summary>
        /// 目标窗体
        /// </summary>
        public string TargetView
        {
            get
            {
                switch (NameID)
                {
                    case "MQTT":
                        return "MQTTTestPage";
                    case "Modbus":
                        return "ModbusPage";
                    case "Mitsubishi":
                        return "MitsubishiPage";
                    case "Can":
                        return "CanPage";
                    default:
                        return " ";
                }
            }
        }
        private bool _isExpanded;
        // 是否展开节点
        [JsonIgnore]
        public bool IsExpanded
        {
            get { return _isExpanded; }
            set { SetProperty(ref _isExpanded, value); }
        }
        private string assemblyString = "MVVM_Platform";
        // 是否展开节点
        public string AssemblyString
        {
            get { return assemblyString; }
            set { SetProperty(ref assemblyString, value); }
        }
        
        public string ChildName => NodeType == "Parent" ? NameID : MenuHeader;

        [RelayCommand]
        void OpenView(object model)
        {
            WeakReferenceMessenger.Default.Send<CommunicationModel>(this);
            //Messenger.Send<CommunicationModel>(this);

        }


       public  string TestNAME()
        {
            Console.WriteLine("ZHESHICES");
            return "ZHESHICES";
        }
    }
}
