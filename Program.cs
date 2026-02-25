
using Asignacion_3.Interfaces;
using Asignacion_3.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System.Drawing.Text;
using Asignacion_3.Contexto;

namespace Asignacion_3
{
    public class Program
    {
       private const string MyCors = "MyCors";


        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSqlServer<db_Api_Asignacion_3_Context>(builder.Configuration.GetConnectionString("AppConnection"));
            builder.Services.AddScoped<IUsuarios, UsuariosServices>();
            builder.Services.AddScoped<IPaises, PaisesService>();

            builder.Services.AddCors(option =>
            {
                option.AddPolicy(MyCors, builder =>
                {
                    {
                        builder.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod();
                    }
                }
                    );
            });
          

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseCors(MyCors);
            app.MapControllers();
            app.Run();
        }
    }
}
