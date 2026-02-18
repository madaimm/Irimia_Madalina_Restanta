namespace Irimia_Madalina_Restanta.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public int FloorNo { get; set; }

        // Use decimal for financial and precise area values
        public float FloorArea { get; set; }
        public float PriceInTaka { get; set; }

        public int LocationId { get; set; }
        public int StatusId { get; set; }

        public virtual Location? Location { get; set; }
        public virtual OccupancyStatus? Status { get; set; }
    }
}