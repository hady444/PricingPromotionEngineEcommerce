using DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class DataContextFactory
    {
        public DataContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DataContext>();

            // Replace with your actual connection string
            optionsBuilder.UseMySql(
                "server=localhost;database=mydb;user=root;password=1234",
                new MySqlServerVersion(new Version(8, 0, 46))
            );

            return new DataContext(optionsBuilder.Options);
        }
    }
}
