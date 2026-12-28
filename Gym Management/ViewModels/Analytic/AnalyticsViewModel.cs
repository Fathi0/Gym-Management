namespace Gym_Management.ViewModels.Analytic
{
    public class AnalyticsViewModel
    {
        public int TotalMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int ActiveMembers { get; set; }
        public int ActivePlans { get; set; }
        public int UpcomingSessions { get; set; }
        public int OnGoningSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int TotlaSessions => UpcomingSessions + OnGoningSessions + CompletedSessions;
        public int ActiveMembersPerentage => TotalMembers == 0 ? 0 : (int)Math.Round(ActiveMembers * 100.0 / TotalMembers);
    }
}
