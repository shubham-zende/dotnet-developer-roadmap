namespace EmployeeManagement.Models.Entities
{
    /// <summary>
    /// Maps a postal code to a city. One code can map to several cities/localities,
    /// so (Code, CityId) is unique rather than Code alone.
    /// </summary>
    public class Pincode
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;

        public int CityId { get; set; }
        public City City { get; set; } = null!;
    }
}
