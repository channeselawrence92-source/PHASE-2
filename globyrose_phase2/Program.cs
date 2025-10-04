/*
 * Author: Channese C. Lawrence
 * Date: Oct 04, 2025
 * Assignment: SDC320 Project – Phase #2 Class Implementation
 * File: Program.cs
 * Description: Entry point—loads JSON state, seeds demo data if empty, runs menu.
 */
using SalonManager.Menus;
using SalonManager.Models;
using SalonManager.Services;

Console.WriteLine("=== Welcome to Glo by Rose Salon Manager (Phase 2) ===");

IStorageService storage = new JsonStorageService("appstate.json");
var state = await storage.LoadAsync();

if (state.Renters.Count == 0)
{
    Console.WriteLine("No renters found, adding demo data...");
    var renter = new Renter
    {
        Name = "Jane Doe",
        ContactInfo = "jane@example.com",
        BoothNumber = 1,
        Rate = 500m,
        BillingFrequency = "Monthly",
        StartDate = DateTime.Now.AddMonths(-2)
    };
    renter.AddPayment(new Payment
    {
        Amount = 500m,
        PaidDate = DateTime.Now.AddMonths(-1),
        Method = "Cash",
        Notes = "First month payment"
    });
    state.Renters.Add(renter);

    state.Expenses.Add(new Expense
    {
        Category = "Utilities",
        Amount = 200m,
        DueDate = DateTime.Now.AddDays(10),
        Vendor = "City Electric"
    });

    state.ComplianceItems.Add(new ComplianceItem
    {
        Type = "Business License",
        Notes = "Annual renewal",
        IssueDate = DateTime.Now.AddMonths(-11),
        ExpirationDate = DateTime.Now.AddMonths(1),
        IsValid = true
    });

    await storage.SaveAsync(state);
}

var menu = new Menu(storage, state);
await menu.RunLoopAsync();
