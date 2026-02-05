using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data.Entities;

namespace PlatformDemo.Data
{
    /// <summary>
    /// Entity Framework Core DbContext for the Platform Demo application.
    /// Manages the database connection and entity configurations for
    /// ServicePlan and Timesheet entities using SQL Server LocalDB.
    /// </summary>
    /// <remarks>
    /// Design Decision: The DbContext is designed to be used with dependency
    /// injection, receiving DbContextOptions through the constructor. This
    /// allows for flexible configuration and easier testing.
    /// 
    /// Database: SQL Server LocalDB (localdb)\mssqllocaldb
    /// Connection string is configured in the Web application's appsettings.json
    /// </remarks>
    public class PlatformDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the PlatformDbContext.
        /// </summary>
        /// <param name="options">The options to be used by the DbContext,
        /// including the connection string and database provider configuration.</param>
        public PlatformDbContext(DbContextOptions<PlatformDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the DbSet for ServicePlan entities.
        /// Provides access to query and save ServicePlan instances.
        /// </summary>
        public DbSet<ServicePlan> ServicePlans { get; set; } = null!;

        /// <summary>
        /// Gets or sets the DbSet for Timesheet entities.
        /// Provides access to query and save Timesheet instances.
        /// </summary>
        public DbSet<Timesheet> Timesheets { get; set; } = null!;

        /// <summary>
        /// Configures the entity mappings and relationships using Fluent API.
        /// </summary>
        /// <param name="modelBuilder">The builder used to construct the model.</param>
        /// <remarks>
        /// Design Decisions:
        /// 1. Cascade delete is enabled for Timesheets when a ServicePlan is deleted
        ///    to maintain data integrity and prevent orphaned records.
        /// 2. An index is added on ServicePlanId in Timesheets table for better
        ///    query performance when filtering timesheets by service plan.
        /// 3. Table names explicitly set for clarity in database schema.
        /// </remarks>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================
            // ServicePlan Configuration
            // ============================================
            modelBuilder.Entity<ServicePlan>(entity =>
            {
                // Set table name
                entity.ToTable("ServicePlans");

                // Configure primary key
                entity.HasKey(e => e.ServicePlanId);

                // Configure DateOfPurchase
                entity.Property(e => e.DateOfPurchase)
                    .IsRequired()
                    .HasColumnType("datetime2");

                // Configure one-to-many relationship with Timesheets
                entity.HasMany(e => e.Timesheets)
                    .WithOne(t => t.ServicePlan)
                    .HasForeignKey(t => t.ServicePlanId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ============================================
            // Timesheet Configuration
            // ============================================
            modelBuilder.Entity<Timesheet>(entity =>
            {
                // Set table name
                entity.ToTable("Timesheets");

                // Configure primary key
                entity.HasKey(e => e.TimesheetId);

                // Configure foreign key with index for performance
                entity.Property(e => e.ServicePlanId)
                    .IsRequired();

                entity.HasIndex(e => e.ServicePlanId)
                    .HasDatabaseName("IX_Timesheets_ServicePlanId");

                // Configure DateTime properties
                entity.Property(e => e.DateTimeStart)
                    .IsRequired()
                    .HasColumnType("datetime2");

                entity.Property(e => e.DateTimeEnd)
                    .IsRequired()
                    .HasColumnType("datetime2");

                // Configure Description
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);
            });
        }
    }
}