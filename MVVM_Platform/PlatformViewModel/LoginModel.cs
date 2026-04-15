
namespace PlatformViewModel

{
    public partial class LoginModel:ObservableObject
    {
        [ObservableProperty]    
        UserModel user=new ();

        ILoginBLL _loginBLL;

        [ObservableProperty]
        string errorMessage;

        [ObservableProperty]
        public bool isLogin = true;

        [ObservableProperty]
        public Dispatcher mainDisPacher;

        public LoginModel(ILoginBLL loginBLL, Dispatcher dispatcher)
        {
            TestDemo test =new ();
            _loginBLL=loginBLL;
            mainDisPacher = dispatcher;//实例线程调度
            //AbsUnit socket =new SocketUnit("127.0.0.1,502");
            //socket = new SerialUnit("10,19200,8,0,1");
            //socket.Connect();

        }

        [RelayCommand]
        public void Login( object obj)
        {
            ErrorMessage = "";
            if (string.IsNullOrEmpty(User.UserName))
            {
                ErrorMessage = "用户名不能为空";
                return;
            }
            if (string.IsNullOrEmpty(User.Password))
            {
                ErrorMessage = "密码不能为空"; 
                return;
            }
            isLogin=false;


            mainDisPacher.Invoke(() =>
            {
                (obj as Window).DialogResult = true;
            });

            //Task.Run(async() => {
            //    try
            //    {
            //        var user = await _loginBLL.Login(User.UserName, User.Password);
            //        if (user!=null)
            //        {
            //            mainDisPacher.Invoke(() =>
            //            {
            //                (obj as Window).DialogResult = true;
            //            });
            //        }
            //        else
            //        {
            //            throw new Exception("登录失败，未知错误");
            //        }

            //    }
            //    catch (Exception ex)
            //    {
            //        ErrorMessage = ex.Message;
            //    }
            //    finally
            //    {
            //        isLogin = true;
            //    }

            //});
        }
    }
}
