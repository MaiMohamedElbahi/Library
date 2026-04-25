using Library.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Borrow> Borrows { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Borrow>().
              HasOne(b => b.Book).WithMany(o => o.Borrow)
              .HasForeignKey(b => b.MemberId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Borrow>().
                HasOne(b => b.Member).WithMany(o => o.Borrow)
                .HasForeignKey(b => b.MemberId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
