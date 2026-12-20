# CodaQue.Dbms.PostgreSql

Provides unified PostgreSQL provider functionality implementing the `DbmsProviderAdapter` abstract class and using the [Npgsql](https://github.com/npgsql/npgsql) data provider.  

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
| [Npgsql](https://www.nuget.org/packages/Npgsql#versions-body-tab)\* | 8.0.9; 9.0.5; 10.0.4; 11.0.0 |

\* The Npgsql version [depends on the target framework](#npgsql-version-by-target-framework).  

#### Npgsql version by target framework

| Framework \\ Npgsql version | 11.0.0 | 10.0.4 | 9.0.5 | 8.0.9 | 4.0.17 |
|---|---|---|---|---|---|
| **.NET 10.0** | + |  |  |  |  |
| **.NET 8.0** |  | + |  |  |  |
| **.NET 6.0** |  |  | + |  |  |
| **.NET 5.0** |  |  |  | + |  |
| **.NET Core 3.0** |  |  |  | + |  |
| **.NET Core 2.0\*\*** |  |  |  | + |  |
| ~~**.NET Core 1.0\*\***~~ |  |  |  |  |  |
| **.NET Framework 4.6.1\*\*** |  |  |  | + |  |
| **.NET Framework 4.5\*\*** |  |  |  |  | + |
| **.NET Standard 2.1** |  |  |  | + |  |
| **.NET Standard 2.0\*\*** |  |  |  | + |  |
| ~~**.NET Standard 1.0\*\***~~ |  |  |  |  |  |

\*\* is not supported.  

---

### License

Licensed under the MIT License. See [LICENSE.md](LICENSE.md) for details.  