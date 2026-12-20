# CodaQue.Dbms.MsSqlServer

Provides unified Microsoft SQL Server provider functionality implementing the `DbmsProviderAdapter` abstract class and using the [Microsoft.Data.SqlClient](https://github.com/dotnet/SqlClient) data provider.  

---

### Target frameworks:

- .NET 10.0;
- .NET 8.0;
- .NET 6.0;
- .NET 5.0;
- .NET Core 3.0;
- .NET Standard 2.1.

### Dependencies

| Package | Version |
|---|---:|
| [CodaQue.Connect](https://www.nuget.org/packages/CodaQue.Connect) | 1.0.2 |
| [Microsoft.Data.SqlClient](https://www.nuget.org/packages/Microsoft.Data.SqlClient#versions-body-tab)\* | 5.2.3; 6.1.8; 7.1.2; 8.0.0 |
| [Microsoft.Bcl.Cryptography](https://www.nuget.org/packages/Microsoft.Bcl.Cryptography)\*\* | 10.0.16 |

\* The SqlClient version depends on the target framework.  
\*\* The SqlClient 8.0.0 has a vulnerable version of the Microsoft.Bcl.Cryptography (10.0.15) as its dependency.  

#### Microsoft.Data.SqlClient version by target framework

| Framework \\ SqlClient version | 8.0.0 | 7.1.2 | 6.1.8 | 5.2.3 | System.Data.SqlClient |
|---|---|---|---|---|---|
| **.NET 10.0** | + |  |  |  |  |
| **.NET 8.0** |  | + |  |  |  |
| **.NET 6.0** |  |  |  | + |  |
| **.NET 5.0** |  |  | + |  |  |
| **.NET Core 3.0** |  |  | + |  |  |
| **.NET Core 2.0\*\*** |  |  | + |  |  |
| **.NET Core 1.0\*\*** |  |  |  |  | 4.8.6 |
| **.NET Framework 4.6.2\*\*** | + |  |  |  |  |
| **.NET Framework 4.5\*\*** |  |  |  |  | embedded |
| **.NET Standard 2.1** |  |  | + |  |  |
| **.NET Standard 2.0\*\*** |  |  | + |  |  |
| **.NET Standard 1.2\*\*** |  |  |  |  | 4.8.6 |
| ~~**.NET Standard 1.0\*\***~~ |  |  |  |  |  |

\*\* is not supported.  

---

### License

Licensed under the MIT License. See [LICENSE.md](LICENSE.md) for details.   