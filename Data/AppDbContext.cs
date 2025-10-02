using Microsoft.EntityFrameworkCore;
using WireframeApi.Configurations;
using WireframeApi.Models;

namespace WireframeApi.Data
{
    /// <summary>
    /// Represents the application's database context.
    /// Manages entity sets and applies model configurations during startup.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppDbContext"/> class using the specified options.
        /// </summary>
        /// <param name="options">The options to configure the context.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        ///// <summary>
        ///// Gets or sets the <see cref="DbSet{TEntity}"/> for products.
        ///// </summary>
        //public DbSet<Product> Products { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DbSet{TEntity}"/> for users.
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// Configures the entity models using Fluent API.
        /// Applies external configuration methods for modular design.
        /// </summary>
        /// <param name="modelBuilder">The builder used to construct the model for the context.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ConfigureUser();    // Reserved for future User-specific rules
        }
    }
}