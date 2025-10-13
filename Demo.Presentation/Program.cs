using Demo.BusinessLogic.Mappings;
using Demo.BusinessLogic.Services.AttachmentService;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.EmailSender;
using Demo.BusinessLogic.Services.EncryptionService;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Data.Repositories.Classes;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.DataAccess.Models.IdentityModule;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region DI Container
            // Add services to the container.
            //builder.Services.AddControllersWithViews(options =>
            //{
            //    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            //});
            builder.Services.AddControllersWithViews(); // MVC
            // Lifetimes [Objects] ==> AddScoped, AddTransient, AddSingleton
            //builder.Services.AddScoped<ApplicationDbContext>(); // Scoped: one instance per request
            // AddDbContext ==> Allow DI for DbContext as it allows passing options (including connection string)
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                //options.UseSqlServer("ConnectionString");
                //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnectionString"]);
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnectionString"]);
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString"));
                options.UseLazyLoadingProxies();
            });
            // when you create an object from DepartmentRepositories, it will automatically
            // inject an instance of ApplicationDbContext as it's required for DepartmentRepositories constructor
            // when you create an object from ApplicationDbContext, it will automatically
            // inject options configured in AddDbContext method
            // add ConnectionString in appsettings.json and read it here using Configuration API
            builder.Services.ConfigureApplicationCookie(config =>
             {
                 config.AccessDeniedPath = $"/Error/{401}";
             });
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            // when CLR is asked to create an object from IDepartmentRepository
            // it will create an object from DepartmentRepository and inject it

            builder.Services.AddScoped<IDepartmentService, DepartmentService>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddSingleton<IUrlProtectorService, UrlProtectorService>();

            //builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
            builder.Services.AddAutoMapper(Mapping => Mapping.AddProfile(new MappingProfile()));
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IEmailSender, EmailSender>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts(); // Middleware that makes sure all requests are secure in the deployment environment (HTTPS)
            }
            else
            {
                // Re-executes the request with the error code parameter for custom error handling
                app.UseStatusCodePagesWithReExecute("/Error/{0}");
                //app.UseStatusCodePagesWithRedirects("/Error/{0}");
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Register}/{id?}");

            app.Run();
        }
    }
}



/*
 Department Module
 -- Model
==> Name, Code, Description
==> Id, CreatedBy, CreatedOn, ModifiedBy, ModifiedOn, IsDeleted (soft delete) [All models] [Parent class]
 */

