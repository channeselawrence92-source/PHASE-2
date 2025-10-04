/*
 * Author: Channese C. Lawrence
 * Date: Oct 04, 2025
 * Assignment: SDC320 Project – Phase #2 Class Implementation
 * File: Models/ComplianceItem.cs
 * Description: Represents a compliance requirement (license/inspection).
 */
namespace SalonManager.Models;

public class ComplianceItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Type { get; set; } = string.Empty;   // Business License, Health Inspection, Fire Inspection, DPOR License
    public string Notes { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public bool IsValid { get; set; } = true;

    public bool IsExpiringSoon(int days = 30)
        => ExpirationDate <= DateTime.Now.AddDays(days);

    public override string ToString()
    {
        return $"Compliance {Id} | {Type} | Expires {ExpirationDate:d} | Valid: {IsValid} | Notes: {Notes}";
    }
}
