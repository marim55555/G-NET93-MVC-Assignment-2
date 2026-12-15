using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Service.Contracts;
using GymManagementSystem.Service;
using GymManagementSystem.Profiles;
using GymManagementSystem.DataSeeding;
using GymManagementSystem.Extensions;
using GymManagementSystem.Entities;
namespace GymManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IPlanRepository , PlanRepository>();
            builder.Services.AddDbContext<GymDBcontext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefalutConnection"));
            });

            builder.Services.AddScoped<IMembership, MembershipRepository>();
            builder.Services.AddScoped<IPlanService, PlanService>();

            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();

            //builder.Services.AddScoped<ITrainerService, TrainerService>();
            //builder.Services.AddScoped<ITrainerRepository, TrainerRepository>() ; no  need to trainer repo 
            // builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfile()));
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();

            var app = builder.Build();

            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
