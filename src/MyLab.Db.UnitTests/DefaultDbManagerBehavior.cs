using System.Threading.Tasks;
using LinqToDB;
using LinqToDB.Async;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log.Fluent;
using Xunit;

namespace MyLab.Db.UnitTests
{
    public partial class DefaultDbManagerBehavior : IClassFixture<TestDbFixture>
    {
        [Fact]
        public async Task ShouldUseConnection()
        {
            // Arrange
            IDbManager dbManager = CreateDbManager();

            // Act
            await using var dc = dbManager.Use();
            var res = await dc
                    .GetTable<TestDbEntity>()
                    .FirstOrDefaultAsync(e => e.Id == 0);

            // Assert
            Assert.Equal("foo", res.Value);
        }

        [Fact]
        public async Task ShouldDoOnceRequest()
        {
            // Arrange
            IDbManager dbManager = CreateDbManager();

            // Act
            var res = await dbManager.DoOnce()
                .GetTable<TestDbEntity>()
                .FirstOrDefaultAsync(e => e.Id == 0);

            // Assert
            Assert.Equal("foo", res.Value);
        }

        [Fact]
        public async Task ShouldWriteQueryLog()
        {
            // Arrange
            var logs = new CollectingLoggerProvider();
            var services = new ServiceCollection()
                .AddLogging(logging => logging
                    .AddMyLabConsole()
                    .AddXUnit(_output)
                    .AddProvider(logs)
                    .SetMinimumLevel(LogLevel.Debug))
                .AddFluentLoggger();
            var provider = services.BuildServiceProvider();
            var logger = provider.GetRequiredService<IFluentLogger<DefaultDbManager>>();
            var dbManager = CreateDbManager(logger);

            // Act
            var res = await dbManager.DoOnce()
                .GetTable<TestDbEntity>()
                .FirstOrDefaultAsync(e => e.Id == 0);

            // Assert
            Assert.Equal("foo", res.Value);
            Assert.Contains(logs.Messages, message => message.Contains("DB query") && message.Contains("SqlText"));
        }
    }
}
