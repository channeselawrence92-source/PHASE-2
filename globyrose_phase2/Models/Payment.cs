/*
 * Author: Channese C. Lawrence
 * Date: Oct 04, 2025
 * Assignment: SDC320 Project – Phase #2 Class Implementation
 * File: Models/Payment.cs
 * Description: Represents a payment made by a renter.
 */
namespace SalonManager.Models;

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RenterId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidDate { get; set; } = DateTime.Now;
    public string Method { get; set; } = string.Empty;  // Cash, Card, Zelle, Other
    public string Notes { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"Payment {Id} | Renter: {RenterId} | Amount: {Amount:C} | Date: {PaidDate:d} | Method: {Method} | Notes: {Notes}";
    }
}
