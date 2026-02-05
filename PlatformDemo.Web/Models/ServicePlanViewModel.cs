using System.ComponentModel.DataAnnotations;

namespace PlatformDemo.Web.Models
{
    /// <summary>
    /// View model for displaying service plan information in the UI.
    /// Contains computed properties for display purposes that are not
    /// stored directly in the database.
    /// </summary>
    /// <remarks>
    /// Design Decision: Using a ViewModel instead of passing entities directly
    /// to views follows the MVVM pattern and provides better separation of concerns.
    /// It also allows for computed properties and formatted display values without
    /// polluting the entity classes.
    /// </remarks>
    public class ServicePlanViewModel
    {
        /// <summary>
        /// Unique identifier for the service plan.
        /// </summary>
        public int ServicePlanId { get; set; }

        /// <summary>
        /// Formatted display ID (e.g., "SP-0001").
        /// </summary>
        public string DisplayId => $"SP-{ServicePlanId:D4}";

        /// <summary>
        /// The date when the service plan was purchased.
        /// </summary>
        [Display(Name = "Date of Purchase")]
        [DataType(DataType.Date)]
        public DateTime DateOfPurchase { get; set; }

        /// <summary>
        /// Number of timesheets associated with this service plan.
        /// </summary>
        [Display(Name = "Timesheets")]
        public int TimesheetCount { get; set; }

        /// <summary>
        /// Total hours worked across all timesheets.
        /// Custom addition to demonstrate additional capabilities.
        /// </summary>
        [Display(Name = "Total Hours")]
        public decimal TotalHoursWorked { get; set; }

        /// <summary>
        /// Formatted total hours string.
        /// </summary>
        public string TotalHoursFormatted => $"{TotalHoursWorked:F1} hrs";

        /// <summary>
        /// Status based on whether timesheets exist.
        /// Custom addition for enhanced visual feedback.
        /// </summary>
        public string Status => TimesheetCount > 0 ? "Active" : "Pending";

        /// <summary>
        /// CSS class for status badge styling.
        /// </summary>
        public string StatusBadgeClass => TimesheetCount > 0 ? "bg-success" : "bg-warning text-dark";
    }

    /// <summary>
    /// View model for the service plans index page.
    /// Contains the list of service plans and summary statistics.
    /// </summary>
    public class ServicePlansIndexViewModel
    {
        /// <summary>
        /// List of service plan view models to display.
        /// </summary>
        public List<ServicePlanViewModel> ServicePlans { get; set; } = new();

        /// <summary>
        /// Total number of service plans.
        /// </summary>
        public int TotalPlans => ServicePlans.Count;

        /// <summary>
        /// Total number of timesheets across all plans.
        /// </summary>
        public int TotalTimesheets => ServicePlans.Sum(p => p.TimesheetCount);

        /// <summary>
        /// Total hours worked across all plans.
        /// </summary>
        public decimal TotalHours => ServicePlans.Sum(p => p.TotalHoursWorked);

        /// <summary>
        /// Number of active plans (plans with at least one timesheet).
        /// </summary>
        public int ActivePlans => ServicePlans.Count(p => p.TimesheetCount > 0);

        /// <summary>
        /// Number of pending plans (plans with no timesheets).
        /// </summary>
        public int PendingPlans => ServicePlans.Count(p => p.TimesheetCount == 0);
    }
}