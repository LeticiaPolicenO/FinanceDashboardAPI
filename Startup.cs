using FinanceDashboard.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FinanceDashboard.Repositories.Interfaces;
using FinanceDashboard.Repositories.Implementations;
using FinanceDashboard.Services;

namespace FinanceDashboard
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // ?? Configura serviços (DI)
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            // ?? Banco em memória (somente para testes locais)
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("FinanceDashboardDB"));

            // Swagger (opcional, mas altamente recomendado)
            services.AddSwaggerGen();

            services.AddScoped<ILancamentoRepository, LancamentoRepository>();

            services.AddScoped<DashboardService>();
        }

        // ?? Configura pipeline HTTP
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                // Swagger apenas em desenvolvimento
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FinanceDashboard API v1");
                });
            }

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
