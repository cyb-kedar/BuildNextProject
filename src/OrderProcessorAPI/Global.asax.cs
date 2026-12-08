using System.Web.Http;

namespace OrderProcessorAPI
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            var config = new HttpConfiguration();
            WebApiConfig.Register(config);
        }
    }
}
