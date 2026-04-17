
using MISA.WEB26.BL.Base;
using MISA.WEB26.BL.Interfaces;
using MISA.WEB26.BL.Services;
using MISA.WEB26.Common.Model;
using MISA.WEB26.DL.Base;
using MISA.WEB26.DL.Interfaces;

namespace MISA.WEB26.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped(typeof(IBaseDL<>), typeof(BaseDL<>));
            builder.Services.AddScoped(typeof(IBaseBL<>), typeof(BaseBL<>));
            builder.Services.AddScoped<IBaseBL<Employee>, EmployeeBL>();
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
