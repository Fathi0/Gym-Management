using System.ComponentModel.DataAnnotations;

namespace Gym_Management.ViewModels.Sessions
{
    public class CreateSessionViewModel
    {
        [Required]
        [StringLength(200)]
        public string Description { get; set; }

        [Range(1, 25)]
        public int Capacity { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        [Required]
        public int TrainerId { get; set; }
    }
}
