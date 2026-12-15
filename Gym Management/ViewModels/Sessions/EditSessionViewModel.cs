using System.ComponentModel.DataAnnotations;

namespace Gym_Management.ViewModels.Sessions
{
    public class EditSessionViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Description { get; set; }

        [Range(1, 25)]
        public int Capacity { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Range(1, int.MaxValue)]
        public int TrainerId { get; set; }
    }
}
