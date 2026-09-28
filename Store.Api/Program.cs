using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Store.Infrastructure;
using Store.Infrastructure.DbContexts;
using Store.Infrastructure.Seeding;
using Store.Infrastructure.Seeding.Data;
namespace Store.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddPresentation();
            builder.Services.AddInfrastructure(builder.Configuration);
            var app = builder.Build();
            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                await using var scope = app.Services.CreateAsyncScope();
                var dbSeed = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
                var context = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
                await context.Database.MigrateAsync();
                await dbSeed.SeedAllAsync();
            }


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseStaticFiles();
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }


    }
}
