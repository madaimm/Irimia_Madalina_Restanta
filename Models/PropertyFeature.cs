namespace Irimia_Madalina_Restanta.Models
{
    public class PropertyFeature
    {
        public int Id { get; set; }
        public string FeatureName { get; set; } // Exemplu: "Lift", "Parcare"
        public int PropertyId { get; set; }
        public Property Property { get; set; }
    }
}
