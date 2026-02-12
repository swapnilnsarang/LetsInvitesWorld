namespace LetsInvitesWorld.Models
{
    public class Plan
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int MonthlyLimit { get; set; }
        public decimal PerInvitePrice { get; set; }
        public string Features { get; set; }
    }
}
