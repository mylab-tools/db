using System.Linq;
using LinqToDB;
using LinqToDB.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using Xunit.Abstractions;

namespace MyLab.Db.UnitTests
{
    public class DbToolsIntegrationBehavior
    {
        readonly ITestOutputHelper _output;

        public DbToolsIntegrationBehavior(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void ShouldProvideConnectionTools()
        {
            // Arrange
            const string value = "foo";

            var config = new ConfigurationBuilder()
                .AddJsonFile("config\\sqlite.json")
                .Build();
            var serviceProvider = new ServiceCollection()
                .AddLogging(c => c
                    .AddMyLabConsole()
                    .AddXUnit(_output))
                .AddDbTools(new DefaultSQLiteProvider())
                .ConfigureDbTools(config)
                .BuildServiceProvider();

            var serviceConsumer = ActivatorUtilities.CreateInstance<TestService>(serviceProvider);

            // Act
            var actual = serviceConsumer.GetValue(value);

            // Assert
            Assert.Equal(value, actual);
        }

        class TestService
        {
            readonly IConnectionStringProvider _connectionStringProvider;
            readonly IDbProviderSource _providerSource;

            public TestService(IConnectionStringProvider connectionStringProvider, IDbProviderSource providerSource)
            {
                _connectionStringProvider = connectionStringProvider;
                _providerSource = providerSource;
            }

            public string GetValue(string value)
            {
                var dbProvider = _providerSource.Provide(null);
                var cs = _connectionStringProvider.GetConnectionString();

                using var connection = new DataConnection(new DataOptions().UseConnectionString(dbProvider, cs));

                return connection.Query<string>($"select '{value}';").First();
            }
        }
    }
}
