/*
 * Author: Channese C. Lawrence
 * Date: Oct 04, 2025
 * Assignment: SDC320 Project – Phase #2 Class Implementation
 * File: Services/IStorageService.cs
 * Description: Abstraction for persistence (Phase 2 keeps JSON).
 */
using SalonManager.Models;

namespace SalonManager.Services;

public interface IStorageService
{
    Task<AppState> LoadAsync();
    Task SaveAsync(AppState state);
}

public class AppState
{
    public List<Renter> Renters { get; set; } = new();
    public List<Expense> Expenses { get; set; } = new();
    public List<ComplianceItem> ComplianceItems { get; set; } = new();
}
