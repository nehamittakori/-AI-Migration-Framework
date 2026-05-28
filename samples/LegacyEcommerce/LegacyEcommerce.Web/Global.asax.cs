using System;
using System.Diagnostics;
using System.Web;
using LegacyEcommerce.Business;
using LegacyEcommerce.Data;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            RegisterServices();
            Debug.WriteLine("LegacyEcommerce.Web application started. Services registered.");
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            if (Session["Cart"] == null)
            {
                Session["Cart"] = null;
            }
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var exception = Server.GetLastError();
            Debug.WriteLine("Unhandled application error: " + exception);

            // Log the full exception details for diagnostics
            if (exception != null)
            {
                Debug.WriteLine("Exception type: " + exception.GetType().FullName);
                Debug.WriteLine("Exception message: " + exception.Message);
                Debug.WriteLine("Stack trace: " + exception.StackTrace);

                if (exception.InnerException != null)
                {
                    Debug.WriteLine("Inner exception: " + exception.InnerException.Message);
                }
            }
        }

        private static void RegisterServices()
        {
            // Register repositories
            ServiceLocator.Register<IProductRepository>(() => new ProductRepository());
            ServiceLocator.Register<IOrderRepository>(() => new OrderRepository());
            ServiceLocator.Register<IUserRepository>(() => new UserRepository());

            // Register services with constructor-injected repositories
            ServiceLocator.Register<IProductService>(() => new ProductService(ServiceLocator.Resolve<IProductRepository>()));
            ServiceLocator.Register<IOrderService>(() => new OrderService(ServiceLocator.Resolve<IOrderRepository>()));
            ServiceLocator.Register<ICartService>(() => new CartService());
            ServiceLocator.Register<IUserService>(() => new UserService(ServiceLocator.Resolve<IUserRepository>()));
        }
    }
}
