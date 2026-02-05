using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data;
using PlatformDemo.Web.Models;

namespace PlatformDemo.Web.Controllers
{
    /// <summary>
    /// Controller responsible for handling service plan-related requests.
    /// Provides actions for listing all service plans and viewing details.
    /// </summary>
    /// <remarks>
    /// Design Decision: This controller uses async/await patterns throughout
    /// for better scalability and performance when handling database operations.
    /// </remarks>
    public class ServicePlansController : Controller
    {
        private readonly PlatformDbContext _context;
        private readonly ILogger<ServicePlansController> _logger;

        /// <summary>
        /// Initializes a new instance of the ServicePlansController.
        /// </summary>
        /// <param name="context">The database context for data access.</param>
        /// <param name="logger">Logger for recording controller activities.</param>
        public ServicePlansController(
            PlatformDbContext context,
            ILogger<ServicePlansController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Displays a list of all service plans with their purchase dates
        /// and number of associated timesheets.
        /// </summary>
        /// <returns>View with list of service plans.</returns>
        /// <remarks>
        /// Design Decision: Using Include() to eager load Timesheets ensures
        /// a single database query instead of N+1 queries. The projection to
        /// ViewModel is done in the query to minimize data transfer.
        /// 
        /// Requirement: "Each service plan must show on a single line, even if
        /// it does not have related timesheets." This is achieved by using a
        /// LEFT JOIN equivalent through the Include() method, which includes
        /// service plans regardless of whether they have timesheets.
        /// </remarks>
        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Fetching all service plans with timesheet counts");

            try
            {
                // Query service plans with eager loading of timesheets
                // Using Include ensures plans with 0 timesheets are included
                var servicePlans = await _context.ServicePlans
                    .Include(sp => sp.Timesheets)
                    .Select(sp => new ServicePlanViewModel
                    {
                        ServicePlanId = sp.ServicePlanId,
                        DateOfPurchase = sp.DateOfPurchase,
                        TimesheetCount = sp.Timesheets.Count,
                        // Calculate total hours worked for enhanced display
                        TotalHoursWorked = (decimal)sp.Timesheets
                            .Sum(t => EF.Functions.DateDiffMinute(t.DateTimeStart, t.DateTimeEnd)) / 60m
                    })
                    .OrderByDescending(sp => sp.DateOfPurchase)
                    .ToListAsync();

                // Create the index view model with summary statistics
                var viewModel = new ServicePlansIndexViewModel
                {
                    ServicePlans = servicePlans
                };

                _logger.LogInformation(
                    "Successfully retrieved {Count} service plans",
                    servicePlans.Count);

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving service plans");
                throw;
            }
        }

        /// <summary>
        /// Displays detailed information for a specific service plan,
        /// including all associated timesheets.
        /// </summary>
        /// <param name="id">The service plan ID.</param>
        /// <returns>View with service plan details.</returns>
        /// <remarks>
        /// Design Decision: This is a custom addition to demonstrate
        /// navigation between list and detail views, and to show
        /// timesheet information in more detail.
        /// </remarks>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                _logger.LogWarning("Details requested with null ID");
                return NotFound();
            }

            var servicePlan = await _context.ServicePlans
                .Include(sp => sp.Timesheets)
                .FirstOrDefaultAsync(sp => sp.ServicePlanId == id);

            if (servicePlan == null)
            {
                _logger.LogWarning("Service plan with ID {Id} not found", id);
                return NotFound();
            }

            var viewModel = new ServicePlanDetailsViewModel
            {
                ServicePlanId = servicePlan.ServicePlanId,
                DateOfPurchase = servicePlan.DateOfPurchase,
                Timesheets = servicePlan.Timesheets
                    .OrderByDescending(t => t.DateTimeStart)
                    .Select(t => new TimesheetViewModel
                    {
                        TimesheetId = t.TimesheetId,
                        DateTimeStart = t.DateTimeStart,
                        DateTimeEnd = t.DateTimeEnd,
                        Description = t.Description
                    })
                    .ToList()
            };

            return View(viewModel);
        }
    }
}