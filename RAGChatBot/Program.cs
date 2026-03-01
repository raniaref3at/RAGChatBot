using Microsoft.EntityFrameworkCore;
using RAGChatBot.Services;

namespace RAGChatBot
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var conn = builder.Configuration.GetConnectionString("ElearningDb");
            if (!string.IsNullOrEmpty(conn) && (conn.TrimStart().StartsWith("Data Source=") || conn.Contains(".db")))
            {
                // Assume SQLite for local developer settings
                builder.Services.AddDbContext<Models.ElearningDBContext>(options =>
                    options.UseSqlite(conn));
            }
            else
            {
                builder.Services.AddDbContext<Models.ElearningDBContext>(options =>
                    options.UseSqlServer(conn));
            }

            builder.Services.AddTransient<RAGService>(s => new RAGService(
                builder.Configuration.GetValue<string>("RAGAPIEndPoint"),
                builder.Configuration.GetValue<string>("ChatAPIEndPoint")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
