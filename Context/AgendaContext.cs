using aulaframework185.models;
using Microsoft.EntityFrameworkCore;

namespace aulaframework185.Context
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options)
        : base(options) { }
        public DbSet<Contato> Contatos { get; set; }
    }
}