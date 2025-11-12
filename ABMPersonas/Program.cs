using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Modelos;
using Modelos.repositories;

namespace ABMPersonas
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            var services = new ServiceCollection();

            // Se que no esta bien poner el connection strings pero por rapidez lo hice asi
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=.\\SQLEXPRESS;DataBase=DBPersonas; Trusted_Connection=True;TrustServerCertificate=True"));

            services.AddTransient<PersonasRepository>();
            services.AddTransient<SectoresRepository>();
            services.AddTransient<PuestosRepository>();
            services.AddTransient<FormMain>();
            services.AddTransient<FormAgregar>();
            services.AddTransient<FormEditar>();
            var servicesProvider = services.BuildServiceProvider();


            ApplicationConfiguration.Initialize();

            FormMain formMain = servicesProvider.GetRequiredService<FormMain>();
            Application.Run(formMain);
        }
    }
}