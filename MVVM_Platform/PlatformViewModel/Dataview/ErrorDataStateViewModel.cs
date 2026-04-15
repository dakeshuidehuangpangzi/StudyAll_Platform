using DAL;
using IDAL;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PlatformViewModel
{
    public partial class ErrorDataStateViewModel:ViewModelBaseRecipients,IRecipient<ErrMessageData>
    {
        // SQLiteDBHelper db;
        IErrDataDAL da;

        public BlockingCollection<Tuple<ErrMessageData ,bool>> errmessage =new ();

        public ErrorDataStateViewModel(IErrDataDAL dal)
        {
            TitleContent = "异常数据记录表";
            ErrTypeItem = ErrDataInfo.ErrMessage.ToList().First();
            da = dal;

            da.GetTotalDataCountInTable();

           //Type test= typeof(CommunicationModel);
           // Console.WriteLine(test.FullName);
           //PropertyInfo[] pro=  test.GetProperties();
           // foreach (var item in pro)
           // {
           //     Console.WriteLine("属性:"+ item.Name +$" 类型:{item.PropertyType}");
           // }
           // MethodInfo[] methods = test.GetMethods(BindingFlags.Public | BindingFlags.Instance|BindingFlags.NonPublic);
           // foreach (var method in methods)
           // {
           //     Console.WriteLine($"方法: {method.Name}");
           // }
           // object personInstance = Activator.CreateInstance(test);
           // personInstance.GetType().GetMethod("TestNAME");
           // var ES= test.GetMethod("TestNAME");
           // ES.Invoke(personInstance, null);//参数1必须是实例出来的变量
        }
        #region 属性

        public List<int> Hours => Enumerable.Range(0, 24).ToList();
        public List<int> Minutes => Enumerable.Range(0, 60).ToList();
        public List<string> ErrType => ErrDataInfo.ErrMessage.ToList();
        [ObservableProperty]
        string errTypeItem;
       int startHour = 8;
        public int StartHour 
        {
            get => startHour;
            set
            {
                SetProperty(ref startHour, value);
                UpdateDateTime();
            }
         }
        int startMinute = 0;
        public int StartMinute 
         {
            get => startMinute;
            set
            {
                SetProperty(ref startMinute, value);
                UpdateDateTime();
            }
        }
        DateTime selectedDate= DateTime.Now.AddDays(1);
        DateTime selectedDateTime= DateTime.Now;
        private int selectedHour=8;
        private int selectedMinute=0;
        public DateTime SelectedDate
        {
            get => selectedDate;
            set
            {
                SetProperty(ref selectedDate, value);
            }
        }
        public DateTime SelectedDateTime
        {
            get => selectedDateTime;
            set
            {
                SetProperty(ref selectedDateTime, value);
            }
        }
        public int SelectedHour
        {
            get => selectedHour;
            set
            {
                SetProperty(ref selectedHour, value);
                UpdateSelectedDateTime();
            }
        }
        public int SelectedMinute
        {
            get => selectedMinute; 
            set 
            { 
                SetProperty(ref selectedMinute, value);
                UpdateSelectedDateTime();
            }
        }     
        private void UpdateDateTime()
        {
            if (SelectedDate != DateTime.MinValue)
            {
                SelectedDate = new DateTime(
                    SelectedDate.Year, SelectedDate.Month, SelectedDate.Day,
                    StartHour, StartMinute, 0);
            }
        }
        private void UpdateSelectedDateTime()
        {
            if (SelectedDateTime != DateTime.MinValue)
            {
                SelectedDateTime = new DateTime(
                    SelectedDateTime.Year, SelectedDateTime.Month, SelectedDateTime.Day,
                    SelectedHour, SelectedMinute, 0);
            }
        }
        #endregion

        [RelayCommand]
        void DataCountInTable()
        {

        }
        //接受错误信息
        public void Receive(ErrMessageData message)
        {
            if (!message.IsCheck)
            {
                //errmessage.Add(message,false);
            }
            else
            {
                errmessage.Take(0);
            }
        }
    }
}
