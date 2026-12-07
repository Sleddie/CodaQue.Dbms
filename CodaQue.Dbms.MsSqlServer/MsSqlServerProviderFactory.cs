//using CodaQue.Connect;
using EcoSQL.Connect; // intermediate
using EcoSQL.Dbms; // intermediate
using Microsoft.Data.SqlClient;
using System;
using System.Data.Common;

namespace CodaQue.Dbms.MsSqlServer
{
    /// <summary>Provides SQL Server database provider and connection string adapter functionality.</summary>
    public class MsSqlServerProviderAdapter : DbmsProviderAdapter
    {
        /// <inheritdoc/>
        public override DbProviderFactory GetDbProviderFactory() =>
            SqlClientFactory.Instance;

        /// <inheritdoc/>
#if NET5_0_OR_GREATER
        public override SqlConnectionStringBuilder GetDbConnectionStringBuilder() =>
#else
        public override DbConnectionStringBuilder GetDbConnectionStringBuilder() =>
#endif
            new SqlConnectionStringBuilder();

        /// <inheritdoc/>
        public override bool ValidateConnectionStringParameters(ConnectionStringParameters parameters)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public override string GetConnectionString(ConnectionStringParameters parameters)
        {
            if (!ValidateConnectionStringParameters(parameters))
                return "";

#if NET5_0_OR_GREATER
            var connectionStringBuilder = GetDbConnectionStringBuilder();
#else

            if (!(GetDbConnectionStringBuilder() is SqlConnectionStringBuilder connectionStringBuilder))
                return "";
#endif

            connectionStringBuilder.DataSource = parameters.DataSource;
            connectionStringBuilder.UserID = parameters.Username;
            connectionStringBuilder.Password = parameters.Password;

            if (parameters.Timeout is int connectionTimeout)
                connectionStringBuilder.ConnectTimeout = connectionTimeout;

            return connectionStringBuilder.ConnectionString;
        }
    }
}
