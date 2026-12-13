namespace Gym_Management.ViewModels.Trainers
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string Gender { get; set; }
        public string DateOfBirth { get; set; }
        public string? SpecialicityName { get; set; }
        public string HireDate { get; set; }
        public string Sessions { get; set; }
    }
}
