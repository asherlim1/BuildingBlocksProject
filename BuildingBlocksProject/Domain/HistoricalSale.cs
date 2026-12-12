namespace BuildingBlocksProject.Domain
{
    public class HistoricalSale : BaseDomainModel
    {
        public decimal SoldPrice { get; set; }
        public DateTime SoldDate { get; set; }
        public int AgentId { get; set; }
        public int PropertyId { get; set; }
    }
}
