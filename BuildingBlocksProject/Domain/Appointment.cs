namespace BuildingBlocksProject.Domain
{
    public class Appointment : BaseDomainModel
    {
        public DateTime ViewingDate { get; set; }
        public DateTime ViewingTime { get; set; }
        public string? ViewingType { get; set; }
        public string? Status { get; set; }
        public string? UserId { get; set; }
        public int AgentId { get; set; }
        public int PropertyId { get; set; }
    }
}
