using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace Domain.Models
{

    public class AppDbContext : DbContext
    {
        public DbSet<Form> Forms { get; set; }
        public DbSet<FormChoice> FormChoices { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Form>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<FormChoice>()
            .HasKey(x => new { x.FormId, x.Seq });
        }
    }
}
