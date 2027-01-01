namespace BuildingBlocksProject.Domain
{
    public class SellingRequest : BaseDomainModel
    {
        public string? PropertyLocation { get; set; }
        public string? PropertyType { get; set; }
        public string? ImageLink { get; set; }
        public decimal ListingPrice { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public int? AgentId { get; set; }
        public string? UserId { get; set; }
    }
}
