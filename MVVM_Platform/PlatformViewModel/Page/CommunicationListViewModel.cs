using ConfigurationServices;
using HalconDotNet;
using Models;
using Platform.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PlatformViewModel
{
    public partial class CommunicationListViewModel:ViewModelBaseRecipient,IRecipient<CommunicationModel>
    {
        [ObservableProperty]
        ObservableCollection<CommunicationModel> communicationList = new();
        [ObservableProperty]
        object viewContent;
        [ObservableProperty]
        ConfigurationService configuration;
        public CommunicationListViewModel(IConfigurationService configuration)
        {
            //List<string> header = new() { "RTU", "TCP/IP" };
            //List<string> Name = new() { "Mitsubishi", "Modbus", "MQTT" , "Can" };

            //AddMessage(header, Name);
            //CommunicationList.Add(AddMessage(new CommunicationModel() { NameID = "Mitsubishi", ChildNodeList = NodeList }));
            //CommunicationList.Add(AddMessage(new CommunicationModel() { NameID = "Modbus", ChildNodeList = NodeList }));
            //CommunicationList.Add(AddMessage(new CommunicationModel() { NameID = "MQTT", ChildNodeList = NodeList }));
            //CommunicationList.Add(AddMessage(new CommunicationModel() { NameID = "Can", ChildNodeList = NodeList }));
            this.CommunicationList = ((ConfigurationService) configuration).CommunicationList;
            //Configuration.CommunicationList = this.CommunicationList;
           // Configuration.Save(PathConfig.SystemConfig);
        }

        private void AddMessage(List<string> header, List<string> Name)
        {
            foreach (var nameid in Name)
            {
                CommunicationList.Add(new CommunicationModel() { NameID = nameid});
            }
            foreach (var item in CommunicationList)
            {
                foreach (var head in header)
                {
                    CommunicationModel mm = new() { NameID = item.NameID, MenuHeader =head,NodeType= "Child" };
                    item.ChildNodeList.Add(mm);
                }
            }
        }


        //private CommunicationModel AddMessage(CommunicationModel NodeList)
        //{
        //    foreach (var item in NodeList.ChildNodeList)
        //    {
        //        item.LastChild = NodeList.Name;
        //        item.TargetView = NodeList.Name + "." + item.Header;
        //        item.Header= 
        //        if (item.ChildNodeList.Count!=0)
        //        {
        //            AddMessage(item);
        //        }
        //    }
        //    return NodeList;
        //}

        public void Receive(CommunicationModel model)
        {
            if (ViewContent != null && ViewContent.GetType().Name == model.TargetView) return;
            //需要创建一个DLL里面的绝对路径，不然会找不到具体的位置，容易报错
            //反射
            Type type = Assembly.Load(model.AssemblyString)
                .GetType("MVVM_Platform." + model.TargetView)!;
            ViewContent = Activator.CreateInstance(type)!;
        }
    }
}
