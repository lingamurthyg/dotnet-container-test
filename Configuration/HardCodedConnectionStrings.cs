// RULE: cz-dotnet-0027 | Hard-coded Connection Strings
using System; using System.Data.SqlClient;
namespace SyntheticLegacyCZDotNetApp.Configuration
{
    public class HardCodedConnectionStrings
    {
        private const string PrimaryDb  = "Server=prod-db.corp.internal;Database=Orders;User Id=app_user;Password=P@ss2024!;"; // VIOLATION cz-dotnet-0027: hardcoded connection string constant with credentials — sensitive data baked into container image
        private const string ReadonlyDb = "Server=readonly.corp.internal;Database=Orders;User Id=ro_user;Password=R34d0nly!;"; // VIOLATION cz-dotnet-0027: hardcoded read-replica connection string — password embedded in source, visible in container image layers
        private readonly string _reportDb = "Server=reporting.corp.internal;Database=Reports;User Id=rpt;Password=R3p0rt!;"; // VIOLATION cz-dotnet-0027: connection string in instance field initialiser — credentials in container image, cannot be rotated without rebuild
        public SqlConnection GetPrimary()   { return new SqlConnection(PrimaryDb); } // VIOLATION cz-dotnet-0027: SqlConnection with hardcoded string — DB credentials baked into container, violates secret management
        public SqlConnection GetReadonly()  { return new SqlConnection(ReadonlyDb); } // VIOLATION cz-dotnet-0027: SqlConnection with hardcoded readonly credentials — should use Kubernetes Secret or environment variable injection
        public SqlConnection GetReporting() { return new SqlConnection("Server=rep.corp.internal;Database=Rep;Password=sec!"); } // VIOLATION cz-dotnet-0027: inline connection string literal in method — inline credentials visible in decompiled container image
    }
}
