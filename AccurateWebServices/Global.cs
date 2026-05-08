using System;
using PSoft_API.LoginModule;

namespace PSoft_API
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            GetUserDetail getUserDetail =
                new GetUserDetail();

            getUserDetail.LoadUserManagamentSetting();
        }
    }
}