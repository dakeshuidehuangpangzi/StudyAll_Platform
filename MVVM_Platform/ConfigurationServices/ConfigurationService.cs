using CommunityToolkit.Mvvm.ComponentModel;
using Models;
using Newtonsoft.Json;
using Platform.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices
{
    public class ConfigurationService :ObservableObject, IConfigurationService
    {

        BaseConfig baseConfig = new();
        List<MQTTClientModel> clients = new();
        ObservableCollection<MqttReciveSendModel> mqttReciveSendModels = new();
        ObservableCollection<CommunicationModel> communicationList = new();
        public BaseConfig BaseConfig { get=>baseConfig; set { SetProperty(ref baseConfig, value); } }
        public List<MQTTClientModel> Clients { get => clients; set { SetProperty(ref clients, value); } }
        public ObservableCollection<MqttReciveSendModel> MqttReciveSendModels { get => mqttReciveSendModels; set { SetProperty(ref mqttReciveSendModels, value); } }
        public ObservableCollection<CommunicationModel> CommunicationList { get => communicationList; set { SetProperty(ref communicationList, value); } }

        #region 接口

        public void LoadConfigs()
        {
            if (!File.Exists(PathConfig.SystemConfig))//设置路径
            {
                Save(PathConfig.SystemConfig);
            }
            else
            {
                var config = JsonConvert.DeserializeObject<ConfigurationService>(FileControls.ReadFile(PathConfig.SystemConfig));
                BaseConfig = config.BaseConfig;
                Clients = config.Clients;
                CommunicationList = config.CommunicationList;

            }
        }
        public void Save(string path)
        {
            if (!File.Exists(path))
            {
                File.Create(path).Close();
            }
            string data = JsonConvert.SerializeObject(this);
            File.WriteAllText(path, data);
        }

        public void LoadPathConfig()
        {
            throw new NotImplementedException();
        }

        public void LoadSystemConfig()
        {
            throw new NotImplementedException();
        }

        public void SaveConfigs()
        {
            throw new NotImplementedException();
        }

        public void SavePathConfig()
        {
            throw new NotImplementedException();
        }

        public void SaveSystemConfig()
        {
            throw new NotImplementedException();
        }
        #endregion

    }
}
