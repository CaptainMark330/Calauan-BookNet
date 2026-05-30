using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CalauanBookNet.Models;

namespace CalauanBookNet.Data
{
    // IdentityDbContext includes all Identity tables (Users, Roles, etc.)
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet properties - each becomes a table in the database
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // This is important for Identity tables

            // Configure Category entity
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.Name).IsUnique(); // Category names must be unique
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            });

            // Configure Book entity
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasIndex(b => b.ISBN).IsUnique(); // ISBN must be unique
                entity.Property(b => b.Title).IsRequired().HasMaxLength(200);

                // Configure relationship with Category
                entity.HasOne(b => b.Category)
                      .WithMany(c => c.Books)
                      .HasForeignKey(b => b.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict); // Don't delete books when category is deleted
            });

            // Configure BorrowRecord entity
            modelBuilder.Entity<BorrowRecord>(entity =>
            {
                // Configure relationship with Book
                entity.HasOne(b => b.Book)
                      .WithMany(bk => bk.BorrowRecords)
                      .HasForeignKey(b => b.BookId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Configure relationship with User
                entity.HasOne(b => b.User)
                      .WithMany(u => u.BorrowRecords)
                      .HasForeignKey(b => b.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<Message>(entity =>
{
    entity.HasOne(m => m.Sender)
          .WithMany()   
          .HasForeignKey(m => m.SenderId)
          .OnDelete(DeleteBehavior.Restrict);

    entity.HasOne(m => m.Receiver)
          .WithMany()
          .HasForeignKey(m => m.ReceiverId)
          .OnDelete(DeleteBehavior.Restrict);
});
        }
    }
}