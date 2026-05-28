using System;
using System.Collections.Generic;

namespace LegacyEcommerce.Web.Infrastructure
{
    /// <summary>
    /// Simple service locator for dependency injection in .NET Framework 4.8 Web Forms.
    /// Web Forms pages are created by the framework and do not support constructor injection natively,
    /// so a service locator pattern is used as the DI mechanism.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, Func<object>> Registrations = new Dictionary<Type, Func<object>>();

        /// <summary>
        /// Registers a factory function for the specified service type.
        /// </summary>
        public static void Register<TService>(Func<TService> factory) where TService : class
        {
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            Registrations[typeof(TService)] = () => factory();
        }

        /// <summary>
        /// Resolves an instance of the specified service type.
        /// </summary>
        public static TService Resolve<TService>() where TService : class
        {
            if (!Registrations.TryGetValue(typeof(TService), out var factory))
            {
                throw new InvalidOperationException(
                    "No registration found for type " + typeof(TService).FullName +
                    ". Ensure the service is registered in Global.asax Application_Start.");
            }

            return (TService)factory();
        }

        /// <summary>
        /// Clears all registrations. Used for testing purposes.
        /// </summary>
        public static void Clear()
        {
            Registrations.Clear();
        }
    }
}
