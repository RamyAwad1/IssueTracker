using System.ComponentModel.DataAnnotations;

namespace IssueTracker.Models
{
    public class Issue
    {
        public int Id { get; set; } // Database ID

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public IssuePriority Priority { get; set; }

        public IssueStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }


    //to later on create dropdowns for priority and status in the UI
    public enum IssuePriority
    {
        Low,
        Medium,
        High
    }

    public enum IssueStatus
    {
        Open,
        InProgress,
        Resolved
    }
}
