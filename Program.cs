
using NamedInstancesViaFactoryDelegate.Serivices.Contracts;
using NamedInstancesViaFactoryDelegate.Serivices.Implemenation;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace NamedInstancesViaFactoryDelegate
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
           
            builder.Services.AddSingleton<Func<string, IMyService>>((key) =>
            {
                return key switch
                {
                    "A" => new ServiceA(),
                    "B" => new ServiceB(),
                    _ => throw new KeyNotFoundException()
                };
            } );


            // This is to demonstrate manaual instace controller.
             builder.Services.AddTransient<IMyService,ServiceA>();
             builder.Services.AddTransient<IMyService, ServiceB>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
