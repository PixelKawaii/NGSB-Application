using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Configuration;
using System.Web.Hosting;

namespace NGSB
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            string keyPath = HostingEnvironment.MapPath(
                ConfigurationManager.AppSettings["FirebaseKeyPath"]
            );
            string projectId = ConfigurationManager.AppSettings["FirebaseProjectId"];

            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", keyPath);
            Environment.SetEnvironmentVariable("FirebaseProjectID", projectId);
        }
    }
}
