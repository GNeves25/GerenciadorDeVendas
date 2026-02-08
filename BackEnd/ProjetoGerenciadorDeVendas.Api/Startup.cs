using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using GerenciadorDeVendas.Infrastructure.Data;
using GerenciadorDeVendas.Domain.Interfaces;
using GerenciadorDeVendas.Infrastructure.Repositories;
using GerenciadorDeVendas.Application.Interfaces;
using GerenciadorDeVendas.Application.Services;

namespace ProjetoGerenciadorDeVendas.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment environment)
        {
            Configuration = configuration;
            Environment = environment;
        }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment Environment { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            services.AddCors(options =>
            {
                options.AddPolicy("EnableCORS", builder =>
                {
                    builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().Build();
                });
            });

            if (!Environment.IsEnvironment("Testing"))
            {
                services.AddDbContext<GerenciadorDeVendasContext>(options =>
                options.UseNpgsql(Configuration.GetConnectionString("GerenciadorDeVendasConnect")));
            }

            services.AddScoped<PopulaBanco>();

            services.AddScoped<IProdutoRepository, ProdutoRepository>();
            services.AddScoped<IProdutoService, ProdutoService>();

            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<ICategoriaService, CategoriaService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, PopulaBanco populaBanco)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                populaBanco.Popular();
            }

            app.UseRouting();

            app.UseCors("EnableCORS");

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
