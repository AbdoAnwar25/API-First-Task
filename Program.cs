
using APIFirstTask.Data;
using APIFirstTask.Models;
using APIFirstTask.Repository;
using APIFirstTask.Utilities;
using APIFirstTask.Utilities.DbSeeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Stripe;

namespace API_First_Task
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddControllersWithViews();

            var connectionString =
                builder.Configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Connection string"
                    + "'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString)
                );


            // register
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;
                //options.Lockout.MaxFailedAccessAttempts =10;
                //options.Password 
                //options.SignIn
            }).AddEntityFrameworkStores<ApplicationDbContext>()
               .AddDefaultTokenProviders();



            builder.Services.ConfigureApplicationCookie(options =>
            {
                // Redirect paths
                options.LoginPath = "/Identity/Account/Login";               // Where to redirect unauthenticated users
                options.AccessDeniedPath = "/Identity/Account/AccessDenied"; // Where to redirect forbidden users
            });

            //ApplicationConfiguration.RegisterConfig(builder.Services);

            builder.Services.RegisterConfig();



            ///        


            StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
                await dbInitializer.InitializeAsync();
            }


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
