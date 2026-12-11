using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using MyLab.Log.Fluent;
using Xunit.Abstractions;

namespace MyLab.Db.UnitTests
{
    public partial class DefaultDbManagerBehavior
    {
        readonly string _connectionString;
        readonly ITestOutputHelper _output;

        public DefaultDbManagerBehavior(TestDbFixture dbFixture, ITestOutputHelper output)
        {
            dbFixture.Output = output;
            _connectionString = dbFixture.ConnectionString;
            _output = output;
        }

        IDbManager CreateDbManager(IFluentLogger<DefaultDbManager> logger = null)
        {
            var csProvider = new TestSingleCsProvider(_connectionString);
            var dbProviderSource = new SingleDbProviderSource(new DefaultSQLiteProvider());
            return new DefaultDbManager(csProvider, dbProviderSource, logger);
        }

        sealed class CollectingLoggerProvider : ILoggerProvider
        {
            public List<string> Messages { get; } = new List<string>();

            public ILogger CreateLogger(string categoryName) => new CollectingLogger(Messages);

            public void Dispose()
            {
            }

            sealed class CollectingLogger : ILogger
            {
                readonly List<string> _messages;

                public CollectingLogger(List<string> messages)
                {
                    _messages = messages;
                }

                public IDisposable BeginScope<TState>(TState state) => NullScope.Instance;

                public bool IsEnabled(LogLevel logLevel) => true;

                public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
                {
                    _messages.Add(formatter(state, exception));
                }

                sealed class NullScope : IDisposable
                {
                    public static readonly NullScope Instance = new NullScope();

                    public void Dispose()
                    {
                    }
                }
            }
        }
    }
}
