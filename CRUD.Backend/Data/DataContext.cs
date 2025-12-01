using Microsoft.EntityFrameworkCore;
using CRUD.Shared;
namespace CRUD.Backend.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }
    public DbSet<Producto> Productos { get; set; }
}
