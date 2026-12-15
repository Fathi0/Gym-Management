namespace Gym_Management.ViewModels.Sessions
{
    public class SessionDetailsViewModel
    {
        public int Id { get; set; }

        public string Description { get; set; }

        public int TrainerId { get; set; }

        public string TrainerName { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Capacity { get; set; }

        public string Status { get; set; }
        public string TimeRangeDisplay =>
    $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";

        public TimeSpan Duration => EndDate - StartDate;

        public string DurationText =>
            Duration.TotalHours >= 1
                ? $"{(int)Duration.TotalHours}h {Duration.Minutes:00}m"
                : $"{Duration.Minutes} min";
    }
}
