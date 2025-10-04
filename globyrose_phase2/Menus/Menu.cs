/*
 * Author: Channese C. Lawrence
 * Date: Oct 04, 2025
 * Assignment: SDC320 Project – Phase #2 Class Implementation
 * File: Menus/Menu.cs
 * Description: Console menu with input validation and actions.
 */
using SalonManager.Common;
using SalonManager.Models;
using SalonManager.Services;

namespace SalonManager.Menus;

public class Menu
{
    private readonly IStorageService _storage;
    private AppState _state;

    public Menu(IStorageService storage, AppState initialState)
    {
        _storage = storage;
        _state = initialState;
    }

    private void ShowHeader()
    {
        Console.WriteLine("=== Glo by Rose Salon Manager (Phase 2) ===");
    }

    public void DisplayOptions()
    {
        ShowHeader();
        Console.WriteLine("1. List Renters");
        Console.WriteLine("2. Add Renter");
        Console.WriteLine("3. Record Payment");
        Console.WriteLine("4. List Expenses");
        Console.WriteLine("5. Monthly Summary");
        Console.WriteLine("6. Compliance Alerts");
        Console.WriteLine("0. Save & Exit");
    }

    public async Task HandleAsync(string choice)
    {
        switch (choice)
        {
            case "1":
                _state.Renters.ForEach(r => Console.WriteLine(r));
                break;
            case "2":
                var name = Validation.ReadRequired("Name:");
                var contact = Validation.ReadRequired("Contact Info:");
                var booth = Validation.ReadInt("Booth #:", 1);
                var rate = Validation.ReadDecimal("Rate:", 0);
                var billing = Validation.ReadRequired("Billing Frequency (Weekly/Monthly):");
                var start = Validation.ReadDate("Start Date");
                _state.Renters.Add(new Renter { Name = name, ContactInfo = contact, BoothNumber = booth, Rate = rate, BillingFrequency = billing, StartDate = start });
                Console.WriteLine("Renter added.");
                break;
            case "3":
                if (_state.Renters.Count == 0) { Console.WriteLine("No renters available."); break; }
                for (int i = 0; i < _state.Renters.Count; i++) Console.WriteLine($"{i+1}. {_state.Renters[i].Name}");
                var idx = Validation.ReadInt("Select renter by number:", 1, _state.Renters.Count) - 1;
                var amt = Validation.ReadDecimal("Amount:", 0);
                var date = Validation.ReadDate("Payment Date");
                var method = Validation.ReadRequired("Method:");
                var notes = Validation.ReadRequired("Notes (short):", 240);
                var p = new Payment { Amount = amt, PaidDate = date, Method = method, Notes = notes };
                _state.Renters[idx].AddPayment(p);
                Console.WriteLine("Payment recorded.");
                break;
            case "4":
                _state.Expenses.ForEach(e => Console.WriteLine(e));
                break;
            case "5":
                var month = Validation.ReadInt("Month (1-12):", 1, 12);
                var year = Validation.ReadInt("Year:", 2000, 3000);
                var report = new ReportService(_state.Renters, _state.Expenses, _state.ComplianceItems);
                var (income, expenses) = report.GetMonthlySummary(month, year);
                Console.WriteLine($"Income: {income:C}, Expenses: {expenses:C}, Net: {income - expenses:C}");
                break;
            case "6":
                var alerts = new ReportService(_state.Renters, _state.Expenses, _state.ComplianceItems).GetComplianceAlerts();
                alerts.ForEach(a => Console.WriteLine(a));
                break;
            case "0":
                await _storage.SaveAsync(_state);
                Console.WriteLine("Saved. Goodbye!");
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }

    public async Task RunLoopAsync()
    {
        string? choice;
        do
        {
            DisplayOptions();
            choice = Console.ReadLine();
            await HandleAsync(choice ?? "");
        } while (choice != "0");
    }
}
