namespace BuildingBlocksProject.Domain
{
    public class RealEstateAgent : BaseDomainModel
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? AccountStatus { get; set; }
        public string? LicenseNumber { get; set; }
        public string? UserId { get; set; }
    }
}
