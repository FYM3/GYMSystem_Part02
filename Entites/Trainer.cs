using GYMSystem_Part02.Entites.Enums;

namespace GYMSystem_Part02.Entites
{
    public class Trainer : GymUser
    {
        public Specailities Specailty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
