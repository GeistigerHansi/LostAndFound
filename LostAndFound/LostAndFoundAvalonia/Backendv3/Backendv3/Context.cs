using LostAndFound.WPF.Model;
using Microsoft.EntityFrameworkCore;

namespace Server.EF_Core
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Item> Items { get; set; } = null!;
        public DbSet<Claim> Claims { get; set; } = null!;
        public DbSet<Tag> Tags { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Item → Claims (1:n), Cascade Delete
            modelBuilder.Entity<Claim>()
                .HasOne<Item>()
                .WithMany()
                .HasForeignKey(c => c.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Item ↔ Tag (n:m) über Zwischentabelle "ItemTag"
            modelBuilder.Entity<Item>()
                .HasMany(i => i.Tags)
                .WithMany(t => t.Items)
                .UsingEntity("ItemTag",
                    l => l.HasOne(typeof(Tag)).WithMany().HasForeignKey("TagId").HasPrincipalKey(nameof(Tag.Id)),
                    r => r.HasOne(typeof(Item)).WithMany().HasForeignKey("ItemId").HasPrincipalKey(nameof(Item.Id)));

            base.OnModelCreating(modelBuilder);
        }
    }
}
