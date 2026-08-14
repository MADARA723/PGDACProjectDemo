namespace StartupFunding.Domain.Entities;


//this is proposal entity it has following fields
public class Proposal
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public string Status { get; set; } = "Pending"; 
    public int StartupId { get; set; }
    public Startup Startup { get; set; } = null!;
}
