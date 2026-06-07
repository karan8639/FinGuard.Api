namespace FinGuard.Api.Models;

public class UserProfile 
{
    // Primary Key - .NET automatically recognizes "Id"
    public Guid Id { get; set; } 
    
    public string FullName { get; set; } = string.Empty;
    
    // Using decimal for financial accuracy (never use float/double for money!)
    public decimal MonthlyIncome { get; set; } 
    
    public string SolanaWalletAddress { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}