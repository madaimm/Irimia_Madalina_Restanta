namespace Irimia_Madalina_Restanta.Models
{
    public class Location
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int CityId { get; set; }

        public virtual City? City { get; set; }
        
        public virtual ICollection<Property>? Properties { get; set; } = new List<Property>();
    }
}
