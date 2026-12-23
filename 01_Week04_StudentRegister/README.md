# Week 04 Lab — Student Register

Simple C# console application implementing the CPE 317 Week 04 lab requirements:

- Abstract `Person` class with `name` and protected `id` fields and abstract `Describe()` method
- `Student : Person` with validated `Mark` property (0–100) and constructor calling `base(...)`
- Overridden `Describe()` method printing student details
- `MarkHandler` delegate and `OnMarkAdded` event firing once per valid mark
- `Main()` creating 2 students, subscribing to events, assigning marks, demonstrating rejection of invalid input, and calling `Describe()`
- XML `///` documentation comments on every public member
- Stretch: `CourseCode` struct (`Code`, `Credits`) used inside `Student`

## Run

```bash
dotnet run --project 01_Week04_StudentRegister/StudentRegister.csproj
```
