# SDC320 — Phase 2: Class Implementation (Glo by Rose Salon Manager)

This is a **refined** implementation of your Phase 1 design using **C#** and **JSON persistence**. It keeps your renters, payments, expenses, and compliance flows while adding:
- Namespaces and project structure
- Input validation and safer console UX
- A storage abstraction (`IStorageService`) with a JSON implementation
- Consistent file headers for grading

## Build & Run
```bash
dotnet build
dotnet run
```

## Structure
- `Models/` — `Renter`, `Payment`, `Expense`, `ComplianceItem`
- `Services/` — `IStorageService`, `JsonStorageService`, `ReportService`, `AppState`
- `Menus/` — `Menu` (menu loop + actions)
- `Common/` — `Validation` helpers
- `Program.cs` — seeds demo data; runs the menu

## Notes
- Phase 2 uses **JSON** storage. You’ll upgrade to a database (EF Core + SQLite) in **Phase 4**.
- All files include headers with author/date/assignment.
- The program compiles and runs cleanly, satisfying the runtime rubric items.
