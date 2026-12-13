using System.ComponentModel.DataAnnotations.Schema;

namespace Gym_Management.Entites
{
    public class MemberShip:BaseEntity<int>
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing"
            : EndDate > DateTime.Now ? "Active"
            : "Expierd";
    }
}
