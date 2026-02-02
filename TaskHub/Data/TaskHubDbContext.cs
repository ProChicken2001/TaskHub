using Microsoft.EntityFrameworkCore;
using TaskHub.Models;

namespace TaskHub.Data
{
    public class TaskHubDbContext : DbContext
    {
        public TaskHubDbContext(DbContextOptions<TaskHubDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users => Set<User>();
        
        public DbSet<Project> Projects => Set<Project>();

        public DbSet<TaskItem> Tasks => Set<TaskItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<User>().Property(u => u.Email).HasMaxLength(200).IsRequired();

            modelBuilder.Entity<User>().Property(u => u.Nombre).HasMaxLength(100).IsRequired();
            
            modelBuilder.Entity<Project>().Property(p => p.Nombre).HasMaxLength(120).IsRequired();

            modelBuilder.Entity<Project>().HasOne(p => p.Usuario).WithMany(u => u.Projects).HasForeignKey(p => p.UsuarioId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskItem>().Property(t => t.Titulo).HasMaxLength(140).IsRequired();

            modelBuilder.Entity<TaskItem>().HasOne(t => t.Proyecto).WithMany(p => p.Tasks).HasForeignKey(t => t.ProyectoId).OnDelete(DeleteBehavior.Cascade);

        }

    }
}
