using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using LinqToDB;
using LinqToDB.Data;
using LinqToDB.DataProvider;
using MyLab.Db;
using Xunit.Abstractions;

namespace MyLab.DbTest
{
    internal class TestDbManager : IDbManager, IAsyncDisposable
    {
        readonly string _connectionString;
        readonly IDataProvider _dataProvider;
        readonly List<DataConnection> _connections = new List<DataConnection>();

        public ITestOutputHelper Output { get; set; }

        public TestDbManager(IDataProvider dataProvider, string connectionString)
        {
            DataConnection.TurnTraceSwitchOn(TraceLevel.Verbose);

            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _dataProvider = dataProvider ?? throw new ArgumentNullException(nameof(dataProvider));
        }

        public DataConnection Use(string connectionStringName = null, Func<DataOptions, DataOptions> configure = null)
        {
            var dOpts = new DataOptions()
                .UseConnectionString(_dataProvider, _connectionString)
                .UseTracing(LogTraceInfo);

            dOpts = configure?.Invoke(dOpts) ?? dOpts;

            var dc = new DataConnection(dOpts);

            _connections.Add(dc);

            return dc;
        }

        public DataContext DoOnce(string connectionStringName = null, Func<DataOptions, DataOptions> configure = null)
        {
            var dOpts = new DataOptions()
                .UseConnectionString(_dataProvider, _connectionString)
                .UseTracing(LogTraceInfo);

            dOpts = configure?.Invoke(dOpts) ?? dOpts;

            return new DataContext(dOpts);
        }

        public DataConnection UseCs(string connectionString, Func<DataOptions, DataOptions> configure = null)
        {
            if (_connectionString != connectionString)
                throw new InvalidOperationException("Wrong connection string");

            return Use(configure: configure);
        }

        public DataContext DoOnceCs(string connectionString, Func<DataOptions, DataOptions> configure = null)
        {
            if (_connectionString != connectionString)
                throw new InvalidOperationException("Wrong connection string");

            return DoOnce(configure: configure);
        }

        void LogTraceInfo(TraceInfo info)
        {
            if (info.TraceInfoStep == TraceInfoStep.BeforeExecute)
            {
                Debug.WriteLine(info.SqlText);
                
                try
                {
                    Output?.WriteLine(info.SqlText);
                }
                catch (InvalidOperationException e) when (e.Message == "There is no currently active test.") 
                {
                    //do nothing
                }
            }
        }

        public async ValueTask DisposeAsync()
        {
            foreach (var dc in _connections)
            {
                await dc.DisposeAsync();
            }
        }
    }
}