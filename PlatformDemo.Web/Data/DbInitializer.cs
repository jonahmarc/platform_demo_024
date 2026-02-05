using PlatformDemo.Data;
using PlatformDemo.Data.Entities;

namespace PlatformDemo.Web.Data
{
    /// <summary>
    /// Provides database initialization and seed data for the Platform Demo application.
    /// Creates sample ServicePlans and Timesheets for demonstration purposes.
    /// </summary>
    /// <remarks>
    /// Design Decision: Using a static initializer class rather than EF Core's
    /// built-in seeding (HasData) to allow for more dynamic and randomized
    /// sample data generation. This approach also makes it easier to modify
    /// seeding logic without requiring new migrations.
    /// 
    /// Seeding creates:
    /// - 12 Service Plans (within the 10-15 range specified)
    /// - 0-5 Timesheets per Service Plan (as specified)
    /// </remarks>
    public static class DbInitializer
    {
        /// <summary>
        /// Initializes the database with sample data if it's empty.
        /// </summary>
        /// <param name="context">The database context to seed.</param>
        public static void Initialize(PlatformDbContext context)
        {
            // Check if database already has data
            if (context.ServicePlans.Any())
            {
                return; // Database has already been seeded
            }

            // Use fixed seed for reproducible results during demo
            // Design Decision: Fixed seed ensures consistent data across runs
            // for easier testing and demonstration purposes
            var random = new Random(42);

            // Sample work descriptions for timesheets
            // These represent typical IT/software service activities
            var workDescriptions = new[]
            {
                "Initial system setup and environment configuration",
                "Client requirements gathering and documentation",
                "Development of core application features",
                "Code review and quality assurance testing",
                "Bug investigation and resolution",
                "Database optimization and performance tuning",
                "Security vulnerability assessment and patching",
                "User interface design improvements",
                "API integration with third-party services",
                "Technical documentation and user guide creation",
                "Production deployment and monitoring setup",
                "Client training session and knowledge transfer",
                "System maintenance and routine updates",
                "Data migration and validation",
                "Performance profiling and bottleneck analysis"
            };

            // ============================================
            // Create Service Plans (12 plans)
            // ============================================
            var servicePlans = new List<ServicePlan>();

            for (int i = 1; i <= 12; i++)
            {
                // Generate purchase dates spread over the last year
                // Design Decision: Dates are spread out to show variety
                // and to demonstrate sorting/filtering capabilities
                var daysAgo = random.Next(30, 365);
                var purchaseDate = DateTime.Today.AddDays(-daysAgo);

                servicePlans.Add(new ServicePlan
                {
                    DateOfPurchase = purchaseDate
                });
            }

            // Save service plans to get their IDs
            context.ServicePlans.AddRange(servicePlans);
            context.SaveChanges();

            // ============================================
            // Create Timesheets (0-5 per Service Plan)
            // ============================================
            var timesheets = new List<Timesheet>();

            foreach (var plan in servicePlans)
            {
                // Random number of timesheets (0-5) per plan
                // Design Decision: Some plans intentionally have 0 timesheets
                // to verify the display requirement that "each service plan
                // must show on a single line, even if it does not have related timesheets"
                int timesheetCount = random.Next(0, 6);

                for (int j = 0; j < timesheetCount; j++)
                {
                    // Generate work dates after the purchase date
                    var daysAfterPurchase = random.Next(1, 60);
                    var workDate = plan.DateOfPurchase.AddDays(daysAfterPurchase);

                    // Generate realistic work hours (8 AM to 6 PM range)
                    var startHour = random.Next(8, 15); // 8 AM to 3 PM start
                    var duration = random.Next(1, 5);   // 1 to 4 hours duration

                    var startTime = workDate.Date.AddHours(startHour).AddMinutes(random.Next(0, 4) * 15);
                    var endTime = startTime.AddHours(duration).AddMinutes(random.Next(0, 4) * 15);

                    timesheets.Add(new Timesheet
                    {
                        ServicePlanId = plan.ServicePlanId,
                        DateTimeStart = startTime,
                        DateTimeEnd = endTime,
                        Description = workDescriptions[random.Next(workDescriptions.Length)]
                    });
                }
            }

            // Save all timesheets
            context.Timesheets.AddRange(timesheets);
            context.SaveChanges();
        }
    }
}