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
            else
            {
                int? portFromDatasource = null;
                int commaIndex = parameters.DataSource.LastIndexOf(',');

                if (commaIndex > 0)
                {
                    int datasourceLength = parameters.DataSource.Length;
                    string portString = parameters.DataSource.Substring(commaIndex, datasourceLength - commaIndex);

                    if (int.TryParse(portString, out int portValue)
                        && portValue >= 1 && portValue <= 65535)
                    {
                        portFromDatasource = portValue;
                    }
                    else
                    {
                        validationMessage += $"Incorrect port value in {nameof(parameters.DataSource)}.{Environment.NewLine}";
                        isValid = false;
                    }
                }
                else
                {
                    if (parameters.Port is null)
                    {
                        int defaultPort = 1433;
                        parameters.Port = defaultPort;
                        validationMessage += $"Port is not specified. The default port {defaultPort} will be used.{Environment.NewLine}";
                    }

                    if (parameters.Port >= 1 && parameters.Port <= 65535)
                    {
                        parameters.DataSource += $",{parameters.Port}";
                    }
                    else
                    {
                        validationMessage += $"Port is not correct, should be a value between 1 and 65535.{Environment.NewLine}";
                        isValid = false;
                    }
                }

                if (!(portFromDatasource is null) && portFromDatasource != parameters.Port)
                {
                    if (!(parameters.Port is null))
                    {
                        validationMessage += $"The port from {nameof(parameters.DataSource)}={portFromDatasource} and {nameof(parameters.Port)}={parameters.Port} are different. The port will be {portFromDatasource}.{Environment.NewLine}";
                    }

                    parameters.Port = portFromDatasource;
                }
            }

            if (string.IsNullOrWhiteSpace(parameters.Database))
            {
                validationMessage += $"Database name is not specified.{Environment.NewLine}";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(parameters.Username))
            {
                validationMessage += $"User name is not specified. Windows Authentication will be used.{Environment.NewLine}";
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
            
            if (string.IsNullOrEmpty(parameters.Username))
            {
                connectionStringBuilder.IntegratedSecurity = true;
            }
            else
            {
                connectionStringBuilder.UserID = parameters.Username;
                connectionStringBuilder.Password = parameters.Password;
            }

            if (parameters.Timeout is int connectionTimeout)
                connectionStringBuilder.ConnectTimeout = connectionTimeout;

            return connectionStringBuilder.ConnectionString;
        }
    }
}
