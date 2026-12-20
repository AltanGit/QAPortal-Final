using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QAPortal.Data;

// Ayrı bir LocalDB oluşturur. Kullanıcının bağlantı dizesi ve veritabanı kullanılmaz.
var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../QAPortal"));
var options = new WebApplicationOptions
{
    ContentRootPath = root,
    ApplicationName = typeof(AppDbContext).Assembly.GetName().Name,
    EnvironmentName = Environments.Development
};
var builder = WebApplication.CreateBuilder(options);
var database = "QAPortalSmoke_" + Guid.NewGuid().ToString("N");
var connection = new SqlConnectionStringBuilder
{
    DataSource = @"(localdb)\MSSQLLocalDB",
    InitialCatalog = database,
    IntegratedSecurity = true,
    TrustServerCertificate = true
};
builder.Configuration["ConnectionStrings:DefaultConnection"] = connection.ConnectionString;
builder.Configuration["Bootstrap:AdminPassword"] = null;
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
try
{
    await using var app = await PortalApp.CreateAsync(builder);
    await Smoke.Run(app);
}
finally
{
    await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection.ConnectionString).Options);
    if (db.Database.GetDbConnection().Database == database && database.StartsWith("QAPortalSmoke_"))
        await db.Database.EnsureDeletedAsync();
}
