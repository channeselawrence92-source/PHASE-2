/*
 * Author: Channese C. Lawrence
 * Date: Oct 04, 2025
 * Assignment: SDC320 Project – Phase #2 Class Implementation
 * File: Models/Renter.cs
 * Description: Represents a salon renter (booth/suite).
 */
namespace SalonManager.Models;

public class Renter
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public int BoothNumber { get; set; }
    public decimal Rate { get; set; }
    public string BillingFrequency { get; set; } = "Monthly";  // Weekly or Monthly
    public DateTime StartDate { get; set; } = DateTime.Now;
    public List<Payment> PaymentHistory { get; set; } = new();

    public void AddPayment(Payment p)
    {
        p.RenterId = Id;
        PaymentHistory.Add(p);
    }

    public decimal GetBalanceDue(DateTime asOf)
    {
        decimal totalPaid = PaymentHistory.Where(p => p.PaidDate <= asOf).Sum(p => p.Amount);

        if (BillingFrequency.Equals("Weekly", StringComparison.OrdinalIgnoreCase))
        {
            int weeksElapsed = (int)((asOf - StartDate).TotalDays / 7);
            return (Rate * weeksElapsed) - totalPaid;
        }
        else // Monthly
        {
            int monthsElapsed = ((asOf.Year - StartDate.Year) * 12) + asOf.Month - StartDate.Month;
            return (Rate * monthsElapsed) - totalPaid;
        }
    }

    public override string ToString()
    {
        return $"Renter {Id} | {Name} | Booth {BoothNumber} | Rate {Rate:C} {BillingFrequency} | Balance: {GetBalanceDue(DateTime.Now):C}";
    }
}
