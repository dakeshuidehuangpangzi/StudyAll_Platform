using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices
{
    public class MqttReciveSendModel : ObservableObject, IRecipient<string>
    {
        string name = "";
        public string Name { get => name; set { SetProperty(ref name, value); } }
        string clientID= Guid.NewGuid().ToString();
        /// <summary>名称</summary>
        public string ClientID { get => clientID; set { SetProperty(ref clientID, value); } }
        string userName = "admin";
        /// <summary>用户名</summary>
        public string UserName { get => userName; set { SetProperty(ref userName, value); } }
        string userPassWord = "123456";
        /// <summary>密码</summary>
        public string UserPassWord { get => userPassWord; set { SetProperty(ref userPassWord, value); } }
        uint keepAlive = 60;
        /// <summary>生存确认</summary>
        public uint KeepAlive { get => keepAlive; set { SetProperty(ref keepAlive, value); } }
        bool cleanStart = false;
        /// <summary>清除状态</summary>
        public bool CleanStart { get => cleanStart; set { SetProperty(ref cleanStart, value); } }
        bool isConnected = false;
        public bool IsConnected { get => isConnected; set { SetProperty(ref isConnected, value); } }
        int port  = 1883;
        public int Port { get => port; set { SetProperty(ref port, value); } }
        string host  = "127.0.0.1";
        public string Host { get => host; set { SetProperty(ref host, value); } }
        uint mqttVersions  = 0;
        public uint MqttVersions { get => mqttVersions; set { SetProperty(ref mqttVersions, value); } }
        bool isSSL  = false;
        public bool IsSSL { get => isSSL; set { SetProperty(ref isSSL, value); } }
        ServerAddress serverAddress  = ServerAddress.mqtt;
        public ServerAddress ServerAddress { get => serverAddress; set { SetProperty(ref serverAddress, value); } }
        int connectTimeOut  = 10;
        public int ConnectTimeOut { get => connectTimeOut; set { SetProperty(ref connectTimeOut, value); } }

        /// <summary>订阅主题集合</summary>
        public ObservableCollection<MqttSubscriptionModel> listTopic { get; set; } = new();

        #region IRecipient
        public void Receive(string message)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
    public enum ServerAddress
    {
        mqtt,
        mqtts,
        ws,
        wss
    }
}
