using System;
using System.Web;
using ParkWise.BLL;

namespace ParkWise.Web
{
    public class Global : HttpApplication
    {
        // Centralised exception handling: log every unhandled error; customErrors shows Error.aspx.
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            if (ex == null) return;
            if (ex is HttpUnhandledException && ex.InnerException != null) ex = ex.InnerException;
            ErrorLogger.Log(ex, Server.MapPath("~/App_Data/Logs"));
        }
    }
}
