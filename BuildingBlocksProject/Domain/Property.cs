namespace BuildingBlocksProject.Domain
{
    public class Property : BaseDomainModel
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public decimal Price { get; set; }
        public string? PropertyType { get; set; }
        public int Rooms { get; set; }
        public int Bathrooms { get; set; }
        public int SizeSqft { get; set; }
        public string? ImageLink { get; set; }
        public string? ApprovalStatus { get; set; }
        public bool ListingAvailable { get; set; }
        public int AgentId { get; set; }
    }
}
