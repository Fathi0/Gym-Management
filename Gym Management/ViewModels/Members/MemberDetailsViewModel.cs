namespace Gym_Management.ViewModels.Members
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }
        public string PlanName { get; set; }
        public string? MemberShipStatus { get; set; }
        public DateTime? MemberShipStartDate { get; set; }
        public DateTime? MemberShipEndDate { get; set; }   

    }
}
