using HM_webapi_7.Midleware;
using HM_webapi_7.Model; 
using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.EntityFrameworkCore;
using HM_webapi_7.ServicesInterfaces.ProductImages;
namespace HM_webapi_7
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddAutoMapper(cfg => { }, typeof(ProductProfile));

            builder.Services.AddDbContext<ProductsDbContext>(options =>
    options.UseNpgsql(
        "Host=localhost;Port=5432;Database=Shop;Username=postgres;Password=1111"
    ));
            builder.Services.AddScoped<IDbServis, DbServis>();
            builder.Services.AddScoped<IProductImages, ProductImagesServis>();

            var app = builder.Build();
            
            app.UseMiddleware<CheckRequestOnExeptionsMidleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
