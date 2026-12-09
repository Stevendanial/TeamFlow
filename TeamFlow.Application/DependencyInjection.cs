using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TeamFlow.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
        {
            // Fix for CS1503: Pass an IEnumerable<Assembly> instead of a single Assembly.
            // Fix for IDE0059: Remove unnecessary assignment to 'serviceCollection'.
            services.AddValidatorsFromAssemblies(new[] { Assembly.GetExecutingAssembly() });

            return services;
        }
    }
}
