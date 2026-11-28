namespace GymManagementSystem.Entities
{
    public class Trainer : GymUser
    {
        public DateOnly HireDate { get; set; }
        public Speciality Specialities { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;

    }
}
