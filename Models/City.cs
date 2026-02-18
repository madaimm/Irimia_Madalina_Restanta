namespace Irimia_Madalina_Restanta.Models
{
    public class City
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Location> Location { get; set; } = new List<Location>();
    }
}
