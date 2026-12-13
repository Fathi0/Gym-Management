using System.ComponentModel.DataAnnotations;

namespace Gym_Management.ViewModels.Plans
{
    public class EditPlanViewModel
    {
        [Display(Name ="Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "Description Is Required")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description Lentgh Between 5 And 200")]
        public string Description { get; set; }
        [Required (ErrorMessage ="Price Is Required")]
        [Range(0.01,10000,ErrorMessage ="Price Must Be Greater Than 0")]
        [Display(Name ="Price (EGP)")]
        public decimal  Price { get; set; }
        [Required(ErrorMessage = "DurationDays Is Required")]
        [Range(1,365,ErrorMessage = "Duration Days Must Be Betwwen 1 And 365")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }
    }
}
