# CPE 317 - Visual Programming Labs & Homeworks

This repository contains 4 simple, standalone C# / .NET projects for the Karabük University **Visual Programming (CPE 317)** course.

## Projects

| # | Course Section | Project Folder | Type | Requirements Implemented | Run Command |
|---|----------------|----------------|------|--------------------------|-------------|
| 1 | Week 04 Lab | `01_Week04_StudentRegister` | Console App (`net10.0`) | Abstract `Person`, `Student : Person`, validated `Mark` (0–100), `base(...)` constructor, `override Describe()`, `MarkHandler` delegate & `OnMarkAdded` event, `///` XML docs, `CourseCode` struct (stretch) | `dotnet run --project 01_Week04_StudentRegister/StudentRegister.csproj` |
| 2 | Week 05 Homework | `02_Week05_SimpleCalculator` | WinForms (`net10.0-windows`) | `TextBox`/`Button`/`Label` UI, `+`, `-`, `×`, `÷` click handlers, `double.TryParse` & division-by-zero validation, reusable `TryGetNumbers` and `Calculate` methods | `dotnet run --project 02_Week05_SimpleCalculator/SimpleCalculator.csproj` |
| 3 | Part 9 Lab 3 (Intermediate) | `03_Lab3_GraphicsDrawing` | WinForms (`net10.0-windows`) | House, tree, sun, road drawn with GDI+ shapes, car animated along the road with `Timer` | `dotnet run --project 03_Lab3_GraphicsDrawing/GraphicsDrawing.csproj` |
| 4 | Part 9 Lab 4 (Advanced) | `04_Lab4_BouncingBallAnimation` | WinForms (`net10.0-windows`) | `Timer`-driven bouncing ball, boundary reflection & resize clamping, `TrackBar` speed control (1–15), `Start` / `Stop` buttons | `dotnet run --project 04_Lab4_BouncingBallAnimation/BouncingBallAnimation.csproj` |

## Build All

```bash
dotnet build VisualProgrammingLabs.sln
```

> **Note:** Projects 2, 3, and 4 are Windows Forms apps and require Windows (`net10.0-windows`).
