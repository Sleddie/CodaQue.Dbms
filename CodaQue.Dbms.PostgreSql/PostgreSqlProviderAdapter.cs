//using CodaQue.Connect;
using EcoSQL.Connect; // intermediate
using EcoSQL.Dbms; // intermediate
using Npgsql;
using System;
using System.Data.Common;

namespace CodaQue.Dbms.PostgreSql
{
    /// <summary>Provides PostgreSQL database provider and connection string adapter functionality.</summary>
    public class PostgreSqlProviderAdapter : DbmsProviderAdapter
    {
        /// <inheritdoc/>
        public override DbProviderFactory GetDbProviderFactory() =>
            NpgsqlFactory.Instance;

        /// <inheritdoc/>
#if NET5_0_OR_GREATER
        public override NpgsqlConnectionStringBuilder GetDbConnectionStringBuilder() =>
#else
        public override DbConnectionStringBuilder GetDbConnectionStringBuilder() =>
#endif
            new NpgsqlConnectionStringBuilder();

        /// <inheritdoc/>
        public override bool ValidateConnectionStringParameters(ConnectionStringParameters parameters)
        {
            string validationMessage = "";
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(parameters.DataSource))
            {
                validationMessage += $"Hostname or ip-address of the server should be specified " +
                    $"in the {parameters.DataSource} property.{Environment.NewLine}";
                isValid = false;
            }

            if (parameters.Port is null || parameters.Port < 0)
            {
                int defaultPort = 5432;
                parameters.Port = defaultPort;
                validationMessage += $"Port is not specified. The default port {defaultPort} will be used.{Environment.NewLine}";
            }

            if (string.IsNullOrWhiteSpace(parameters.Database))
            {
                validationMessage += $"Database name is not specified.{Environment.NewLine}";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(parameters.Username))
            {
                string defaultUsername = "postgres";
                parameters.Username = defaultUsername;
                validationMessage += $"User name is not specified. The default username {defaultUsername} will be used.{Environment.NewLine}";
            }

            return isValid;
        }

        /// <inheritdoc/>
        public override string GetConnectionString(ConnectionStringParameters parameters)
        {
            if (!ValidateConnectionStringParameters(parameters))
                return "";

#if NET5_0_OR_GREATER
            var connectionStringBuilder = GetDbConnectionStringBuilder();
#else

            if (!(GetDbConnectionStringBuilder() is NpgsqlConnectionStringBuilder connectionStringBuilder))
                return "";
#endif

            connectionStringBuilder.Host = parameters.DataSource;

            if (parameters.Port is int port)
                connectionStringBuilder.Port = port;

            connectionStringBuilder.Database = parameters.Database;
            connectionStringBuilder.Username = parameters.Username;
            connectionStringBuilder.Password = parameters.Password;

            if (parameters.Timeout is int connectionTimeout)
                connectionStringBuilder.Timeout = connectionTimeout;

            return connectionStringBuilder.ConnectionString;
        }
    }
}
