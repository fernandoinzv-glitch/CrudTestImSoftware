

using CrudTestImSoftware.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace CrudTestImSoftware.Infrastucture.Persistance
{
   public class ApplicationContext:DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) :base(options){  }
        public ApplicationContext()
        {
        }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                var encodedCs = configuration.GetValue<string>("ConnectionString");
                var decodedCs = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCs));
                optionsBuilder.UseSqlServer(decodedCs);
            }
        }
    }
}
