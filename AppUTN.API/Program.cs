using Microsoft.EntityFrameworkCore;

namespace AppUTN.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // el builder es como un contenedor, contiene la deficion de  todos los paquetees de software
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("PostgreSQL") ?? throw new InvalidOperationException("Connection string 'AppUTNAPIContext' not found.");

            builder.Services.AddDbContext<AppUTNAPIContext>(
                //options => options.UseSqlServer(connectionString)
                options => options.UseNpgsql(connectionString) // Usar Posgres
                //options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
            ); 

            // Add services to the container.

            builder.Services
                .AddControllers()
                // para manejar y solucionar el rpoblema de generacion de texto jason con cilos infinitos
                .AddNewtonsoftJson(
                    options => options.SerializerSettings.ReferenceLoopHandling = 
                    Newtonsoft.Json.ReferenceLoopHandling.Ignore
                );
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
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
