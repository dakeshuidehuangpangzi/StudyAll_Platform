using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Platform.Extensions
{
    public partial class UserModel:ObservableObject
    {
        [ObservableProperty]
        string userName  = "admin";
        [ObservableProperty]
        string password  = "admin";
        [ObservableProperty]

        UserEnum realName = UserEnum.Operator;
        [ObservableProperty]
        int userType = 0;
        [ObservableProperty]

        string phoneNumber ="";
        [ObservableProperty]

        string photo = "";
        [ObservableProperty]

        string department ="";
        [ObservableProperty]

        long id=0;


        public void Clone(UserModel user)
        {
            if (user == null) return;
            this.UserName = user.UserName;
            this.UserType = user.UserType;
        }
    }
}
