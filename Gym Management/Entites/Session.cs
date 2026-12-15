namespace Gym_Management.Entites
{
    public class Session:BaseEntity<int>
    {
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        public string Status => StartDate > DateTime.Now ? "Upcoming"
            : EndDate > DateTime.Now ? "Active"
            : "Completed";
    }
}
