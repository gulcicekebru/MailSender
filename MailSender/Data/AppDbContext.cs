using MailSender.Model;
using MailSender.Data;
using Microsoft.EntityFrameworkCore;
using MailSender.Components.Pages;




namespace MailSender.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<CustomerGroup> CustomerGroups {  get; set; }
        public DbSet<MailTemplate> MailTemplates { get; set; }

        public DbSet<MailAttachment> MailAttachments {  get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerGroup>().HasKey(x => new { x.CustomerId, x.GroupId });
            modelBuilder.Entity<MailTemplate>()
                                .HasMany(x => x.MailAttachments)
                                .WithOne()
                                .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
