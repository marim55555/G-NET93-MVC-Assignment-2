namespace GymManagementSystem.ViewModels.PlanViewModels
{
    public class PlanViewModel
    {

        public int Id { get; set; }
        public String Name { get; set; }
        public String Description { get; set; }
        public Decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
    }
}
