namespace GymManagementSystem.Entities
{
    public class Session : BaseEntity
    {

        public int Capacity { get; set; }
        public String Description { get; set; } = default!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public Trainer trainer { get; set; }
        public int TrainerId { get; set; }

    }
}
