//using CodaQue.Connect;
using EcoSQL.Connect; // intermediate
using EcoSQL.Dbms; // intermediate
using System;
using System.Data.Common;
#if NETCOREAPP2_0_OR_GREATER || NET462_OR_GREATER || NETSTANDARD2_0_OR_GREATER
using Microsoft.Data.SqlClient;
#else
using System.Data.SqlClient;
#endif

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
                parameters.Port = 1433;
                validationMessage += $"Port is not specified. The default port 1433 will be used.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(parameters.Database))
            {
                parameters.Database = "master";
                validationMessage += $"Database name is not specified. The default database \'master\' name will be used.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(parameters.Username))
            {
                parameters.Username = "sa";
                validationMessage += $"User name is not specified. The default username \'sa\' will be used.";
                isValid = false;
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
            if (!(GetDbConnectionStringBuilder() is SqlConnectionStringBuilder connectionStringBuilder))
                return "";
#endif

            connectionStringBuilder.DataSource = parameters.DataSource;
            connectionStringBuilder.InitialCatalog = parameters.Database;
            connectionStringBuilder.UserID = parameters.Username;
            connectionStringBuilder.Password = parameters.Password;

            if (parameters.Timeout is int connectionTimeout)
                connectionStringBuilder.ConnectTimeout = connectionTimeout;

            return connectionStringBuilder.ConnectionString;
        }
    }
}
