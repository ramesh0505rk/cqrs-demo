using Employee.Application.Mapper;
using Employee.Application.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //Register all MediatR from Application layer
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            //Register AutoMapper profiles from Application layer
            services.AddAutoMapper(typeof(MapperProfile).Assembly);

            //Register FluentValidation validators from Application layer
            services.AddValidatorsFromAssemblyContaining<GetEmployeeListRequestValidator>();

            services.AddFluentValidationAutoValidation(options =>
            {
                options.DisableDataAnnotationsValidation = true; // Disable Data Annotations validation
            });

            return services;
        }
    }
}