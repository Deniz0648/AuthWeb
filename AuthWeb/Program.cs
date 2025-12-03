using AuthWeb.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;

namespace AuthWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {


            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                // Tüm origin'lere izin vermek için:
                options.AddPolicy("AllowAllOrigins",
                builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyHeader()
                           .AllowAnyMethod();
                });
            });

            var configuration = builder.Configuration;
            builder.Services.AddTransient<AuthService>();
            //builder.Services.AddTransient<ITokenService, TokenService>();
            builder.Services.AddTransient<AuthHeaderHandler>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpClient<ITokenService, TokenService>()
                 .ConfigurePrimaryHttpMessageHandler(() =>
                 {
                     return new HttpClientHandler
                     {
                         ServerCertificateCustomValidationCallback =
                             HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                     };
                 });
            // Register HttpClient for AutHttpService
            builder.Services.AddHttpClient<AuthHttpService>(client =>
            {
                var authApiUrl = configuration["AppSettings:AuthApiUrl"];
                if (string.IsNullOrEmpty(authApiUrl))
                {
                    throw new InvalidOperationException("authApiUrl configuration value is missing or empty.");
                }
                client.BaseAddress = new Uri(authApiUrl);
            }).ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
                return handler;
            });

            // Register HttpClient for HttpService
            builder.Services.AddHttpClient<HttpService>(client =>
            {
                var apiUrl = configuration["AppSettings:ApiUrl"];
                if (string.IsNullOrEmpty(apiUrl))
                {
                    throw new InvalidOperationException("apiUrl configuration value is missing or empty.");
                }
                client.BaseAddress = new Uri(apiUrl); // Use the correct API URL
            }).AddHttpMessageHandler<AuthHeaderHandler>().ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
                return handler;
            });

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.AccessDeniedPath = "/Auth/AccessDenied";
                    options.Cookie.HttpOnly = true;
                    //options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                    options.Cookie.SameSite = SameSiteMode.None; // Strict bazý redirect'lerde cookie göndermiyor
                    options.ExpireTimeSpan = TimeSpan.FromDays(30);
                });

            builder.Services.AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(@"C:\temp-keys\"))
                .SetApplicationName("AuthWeb");
            //.ProtectKeysWithCertificate("Sertifika-Thumbprint");

            // Build the app
            var app = builder.Build();
            app.UseCors("AllowAllOrigins");
            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            // Serve static files (e.g., CSS, JS, images)
            app.UseStaticFiles();

            // Map controllers and routes
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Run the app
            app.Run();
        }
    }
}
