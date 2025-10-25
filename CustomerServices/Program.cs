
using CustomerServices.AutoMapper;
using CustomerServices.Data;
using CustomerServices.Interfaces;
using CustomerServices.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CustomerServices
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<ICustomerServices,Services.CustomerServices>();
            builder.Services.AddDbContext<CustomerDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<CustomerProfile>();
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Customer Service API V1");
                });

                app.UseReDoc(c =>
                {
                    c.SpecUrl("/swagger/v1/swagger.json");
                    c.DocumentTitle= "Customer service API Documentation";
                    c.RoutePrefix = "redoc";
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
