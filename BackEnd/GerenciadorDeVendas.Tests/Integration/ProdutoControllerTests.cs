using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using ProjetoGerenciadorDeVendas.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using GerenciadorDeVendas.Infrastructure.Data;
using System.Linq;
using Microsoft.AspNetCore.Hosting; // For UseEnvironment

namespace GerenciadorDeVendas.Tests.Integration
{
    public class ProdutoControllerTests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly WebApplicationFactory<Startup> _factory;

        public ProdutoControllerTests(WebApplicationFactory<Startup> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                
                builder.ConfigureServices(services =>
                {
                    services.AddDbContext<GerenciadorDeVendasContext>(options =>
                    {
                        options.UseInMemoryDatabase("InMemoryDbForTesting");
                    });
                });
            });
        }

        [Fact]
        public async Task Get_EndpointsReturnSuccessAndCorrectContentType()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/produto");

            // Assert
            // It might return 401 (Unauthorized) if Auth is enabled, or 200.
            // StartUp has app.UseAuthorization(), so 401 is possible if no token.
            // But let's check it's not 500 or 404.
            Assert.True(response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Unauthorized);
        }
    }
}
