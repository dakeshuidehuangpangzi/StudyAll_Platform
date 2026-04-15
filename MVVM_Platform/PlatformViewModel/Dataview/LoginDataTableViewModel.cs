using DAL;
using Platform.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlatformViewModel
{
    public partial class LoginDataTableViewModel:ViewModelBaseRecipients
    {
        public LoginDataTableViewModel(SQLiteDBHelper sql)
        {
            TitleContent = "登录用户表";
            dBHelper = sql;
            Userenum = new ObservableCollection<UserEnum>
            {
                UserEnum.Admin,
                UserEnum.Designer,
                UserEnum.Operator,
                UserEnum.Viewer
            };
            GetAllUser();
        }
        SQLiteDBHelper dBHelper = null;
        [ObservableProperty]
        ObservableCollection<UserModel> users = new();
        [ObservableProperty]
        ObservableCollection<UserEnum> userenum = new();


        #region 用户登录操作
        [RelayCommand]
        void AddInfo(UserModel user)
        {

            Users.Add(new UserModel() { UserName = "new User", Password = "123", UserType = 0 });
            ////dBHelper.Update()
            //if (user == null) return;
            //string sqlstring = $"INSERT INTO Users(UserName, UserType,PassWord,PhoneNumber,Department,Photo)" +
            //    $"VALUES('{user.UserName}',{user.UserType},'{user.Password}',{user.PhoneNumber}','{user.Department}','{user.Photo}')";
            //try
            //{
            //    dBHelper.Update(sqlstring);
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
        }

        [RelayCommand]
        void GetAllUser()
        {
            var data = dBHelper.GetAllUser();
            Users.Clear();
            foreach (DataRow datarowReuslt in data.Rows)
            {
                UserModel user = new();
                user.Id = datarowReuslt.Field<long>("Id");
                user.UserName = datarowReuslt.Field<string>("UserName");
                user.Photo = datarowReuslt.Field<string>("Photo");
                user.PhoneNumber = datarowReuslt.Field<string>("PhoneNumber");
                user.Password = datarowReuslt.Field<string>("Password");
                user.Department = datarowReuslt.Field<string>("Department");
                user.RealName = (UserEnum)datarowReuslt.Field<int>("UserType");
                user.UserType = datarowReuslt.Field<int>("UserType");
                Users.Add(user);
            }
        }

        [RelayCommand]
        void Delete(UserModel user)
        {
            string sqlstring = $"DELETE from Users where id={user.Id}";
            int count = dBHelper.Update(sqlstring);
            GetAllUser();

        }
        [RelayCommand]
        void Edit(UserModel user)
        {
            string sqlstring = $"UPDATE Users set  UserName ='{user.UserName}',Photo ='{user.Photo}',PhoneNumber ='{user.PhoneNumber}',Password ='{user.Password}',Department ='{user.Department}',UserType ={(int)user.RealName} " +
                $"where id={user.Id}";
            try
            {
                int count = dBHelper.Update(sqlstring);
                if (count == 0)
                {
                    sqlstring = $"INSERT INTO Users(UserName, UserType,PassWord,PhoneNumber,Department,Photo)" +
                       $"VALUES('{user.UserName}',{(int)user.RealName},'{user.Password}','{user.PhoneNumber}','{user.Department}','{user.Photo}')";
                    dBHelper.Update(sqlstring);
                }
            }
            catch (Exception)
            {

                throw;
            }
            GetAllUser();
        }
        #endregion
    }
}
