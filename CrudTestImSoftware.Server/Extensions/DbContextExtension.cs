using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Text;
using CrudTestImSoftware.Infrastucture.Persistance;

namespace CrudTestImSoftware.Api.Extensions
{
    public static class DBContextExtension
    {
       
        public static WebApplicationBuilder RegisterDbContext(this WebApplicationBuilder builder)
        {
            var encodedCs = builder.Configuration.GetValue<string>("ConnectionString");
            var decodedCs = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCs ?? ""));
            builder.Services.AddDbContextFactory<ApplicationContext>(opt =>
            {
                opt.UseSqlServer(decodedCs);
                opt.ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored));
            }
                , ServiceLifetime.Scoped);
            builder.Services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<ApplicationContext>>().CreateDbContext());
            return builder;
        }
        public static void ExecuteMigrations(this WebApplication app)
        {
            using var serviceScope = app.Services.CreateScope();
            serviceScope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationContext>>().CreateDbContext().Database.Migrate();
        }
    }
}
