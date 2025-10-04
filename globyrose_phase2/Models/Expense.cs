/*
 * Author: Channese C. Lawrence
 * Date: Oct 04, 2025
 * Assignment: SDC320 Project – Phase #2 Class Implementation
 * File: Models/Expense.cs
 * Description: Represents an overhead expense (utilities, rent, insurance, etc.).
 */
namespace SalonManager.Models;

public class Expense
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsPaid { get; private set; }
    public string Vendor { get; set; } = string.Empty;

    public void MarkAsPaid() => IsPaid = true;

    public override string ToString()
    {
        return $"Expense {Id} | {Category} | {Amount:C} | Due {DueDate:d} | Paid: {IsPaid} | Vendor: {Vendor}";
    }
}
