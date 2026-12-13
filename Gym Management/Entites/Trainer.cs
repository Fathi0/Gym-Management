using Gym_Management.Entites.Enums;

namespace Gym_Management.Entites
{
    public class Trainer : GymUser
    {
        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; }
    }
}
