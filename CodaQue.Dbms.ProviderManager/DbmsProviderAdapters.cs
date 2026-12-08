using EcoSQL.Dbms; // intermediate
using CodaQue.Dbms.MsSqlServer;
using CodaQue.Dbms.PostgreSql;
using System.Data.Common;

namespace CodaQue.Dbms
{
    /// <summary>Provides DB provider adapters for supported database management systems.</summary>
    public static class DbmsProviderAdapters
    {
        /// <summary>Gets the DBMS provider adapter for the specified database management system.</summary>
        /// <param name="dbms">A specified <see cref="DbmsName"/> option representing the target database management system.</param>
        /// <returns>The <see cref="DbmsProviderAdapter"/> instance, or null if the database management system is not supported.</returns>
        public static DbmsProviderAdapter? GetDbmsProviderAdapter(DbmsName dbms) =>
            dbms switch
            {
                DbmsName.PostgreSql => new PostgreSqlProviderAdapter(),
                DbmsName.MsSqlServer => new MsSqlServerProviderAdapter(),
                _ => null
            };

        /// <summary>Gets the DB provider factory for the specified database management system.</summary>
        /// <param name="dbms">A specified <see cref="DbmsName"/> option representing the target database management system.</param>
        /// <returns>The <see cref="DbProviderFactory"/> instance, or null if the database management system is not supported.</returns>
        public static DbProviderFactory? GetDbProviderFactory(DbmsName dbms) =>
            GetDbmsProviderAdapter(dbms)?.GetDbProviderFactory();
    }
}