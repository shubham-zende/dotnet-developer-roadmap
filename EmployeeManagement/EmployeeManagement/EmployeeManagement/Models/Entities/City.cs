namespace EmployeeManagement.Models.Entities
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int StateId { get; set; }
        public State State { get; set; } = null!;

        public ICollection<Pincode> Pincodes { get; set; } = new List<Pincode>();
    }
}
