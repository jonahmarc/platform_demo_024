using System.ComponentModel.DataAnnotations;

namespace PlatformDemo.Web.Models
{
    /// <summary>
    /// View model for displaying timesheet details.
    /// Used in the service plan details page.
    /// </summary>
    public class TimesheetViewModel
    {
        public int TimesheetId { get; set; }

        [Display(Name = "Start Time")]
        public DateTime DateTimeStart { get; set; }

        [Display(Name = "End Time")]
        public DateTime DateTimeEnd { get; set; }

        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Duration in hours.
        /// </summary>
        public double DurationHours => (DateTimeEnd - DateTimeStart).TotalHours;

        /// <summary>
        /// Formatted duration string.
        /// </summary>
        public string DurationFormatted
        {
            get
            {
                var duration = DateTimeEnd - DateTimeStart;
                return $"{(int)duration.TotalHours}h {duration.Minutes}m";
            }
        }
    }

    /// <summary>
    /// View model for service plan details page.
    /// Includes the service plan info and its timesheets.
    /// </summary>
    public class ServicePlanDetailsViewModel
    {
        public int ServicePlanId { get; set; }
        public string DisplayId => $"SP-{ServicePlanId:D4}";

        [Display(Name = "Date of Purchase")]
        public DateTime DateOfPurchase { get; set; }

        public List<TimesheetViewModel> Timesheets { get; set; } = new();

        public int TimesheetCount => Timesheets.Count;
        public double TotalHours => Timesheets.Sum(t => t.DurationHours);
        public string TotalHoursFormatted => $"{TotalHours:F1} hrs";
    }
}