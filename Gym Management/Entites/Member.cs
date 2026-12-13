using Gym_Management.Entites.Enums;

namespace Gym_Management.Entites
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public ICollection<MemberShip> Plans { get; set; }

    }
}
