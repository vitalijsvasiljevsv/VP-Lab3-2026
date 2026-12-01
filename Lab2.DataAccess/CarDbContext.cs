using Microsoft.EntityFrameworkCore;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab2.DataAccess
{
    public class CarDbContext : DbContext
    {
        public DbSet<Car> Cars { get; set; }
        public DbSet<Owner> Owners { get; set; }

        public CarDbContext()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\wot12\\source\\repos\\vitalijsvasiljevsv\\VP-Lab2-2026\\Lab2.DataAccess\\CarDb.mdf;Integrated Security=True");
    }
}