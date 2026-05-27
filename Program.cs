using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using mostafa.Models;

namespace mostafa
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Admin/Login";
                    options.ExpireTimeSpan = TimeSpan.FromHours(2);
                });

            var app = builder.Build();

            // ✅ تصليح مشكلة 2 — لو DB فشل، التطبيق يكمل مش يوقف
            try
            {
                using (var scope = app.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();

                    if (!db.Projects.Any())
                    {
                        db.Projects.AddRange(
                            new Project { Title = "Mega Warehouse", Category = "Industrial", Technologies = "C#, API", CreatedAt = DateTime.UtcNow },
                            new Project { Title = "High-Rise Office", Category = "Commercial", Technologies = "MVC, Razor", CreatedAt = DateTime.UtcNow }
                        );
                        db.SaveChanges();
                    }

                    if (!db.Profiles.Any())
                    {
                        db.Profiles.Add(new SiteProfile());
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB Error: {ex.Message}");
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // ✅ تصليح مشكلة 1 — بدل MapStaticAssets
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            // ✅ تصليح مشكلة 1 — إزالة WithStaticAssets
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}