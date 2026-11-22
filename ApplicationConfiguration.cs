using APIFirstTask.Models;
using APIFirstTask.Repository;
using APIFirstTask.Utilities;
using APIFirstTask.Utilities.DbSeeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace API_First_Task
{
    public static class ApplicationConfiguration
    {
        public static void RegisterConfig(this IServiceCollection services)
        {

            services.AddScoped<IRepository<Category>, Repository<Category>>();
            services.AddScoped<IRepository<Author>, Repository<Author>>();
            services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            services.AddScoped<IRepository<Book>, Repository<Book>>();
            services.AddScoped<IRepository<Publisher>, Repository<Publisher>>();
            services.AddScoped<IRepository<ApplicationUserOtp>, Repository<ApplicationUserOtp>>();
            services.AddScoped<IBookSubImageRepository, BookSubImageRepository>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddScoped<IDbInitializer, DbInitializer>();
        }
    }
}
