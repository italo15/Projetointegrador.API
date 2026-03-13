using Microsoft.EntityFrameworkCore;
using Projetointegrador.API.Models;

namespace Projetointegrador.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {



        }

        public DbSet<Models.ClienteModel> Cliente { get; set; }

        public DbSet<Models.Endereco> Enderecos { get; set; }

    }
}
