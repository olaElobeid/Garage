# Garage Management System

A user-friendly C# console application for managing vehicles in a fixed-capacity garage.

## Features

- Park cars, motorcycles, and buses
- Prevent duplicate registration numbers
- Track occupied and available parking spaces
- List parked vehicles with totals by vehicle type
- Find a vehicle by registration number
- Search by color and number of wheels
- Remove vehicles from the garage
- Validate required text and positive-number input
- Match registration numbers and colors without case sensitivity

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git, if you want to clone the repository

## Getting started

Clone the repository:

```bash
git clone https://github.com/olaElobeid/Garage.git
cd Garage
```

Build the solution:

```bash
dotnet build
```

Run the application:

```bash
dotnet run --project Garage
```

The application first asks for the number of parking spaces. Use the numbered menu to park, remove, list, find, or search for vehicles.

## Menu

| Option | Action |
|---|---|
| 1 | Park a vehicle |
| 2 | Remove a vehicle |
| 3 | View all parked vehicles |
| 4 | Find a vehicle by registration number |
| 5 | Search by color and number of wheels |
| 6 | Exit |

Invalid values display a helpful message and can be entered again.

## Tests

Run the complete automated test suite:

```bash
dotnet test
```

The tests cover parking, capacity limits, duplicate registrations, removal, lookup, advanced search, case-insensitive registration numbers, empty garages, and invalid capacity.

## Project structure

```text
Garage.sln
├── Garage/
│   ├── Garage.csproj
│   └── Program.cs
└── Garage.Tests/
    ├── Garage.Tests.csproj
    └── GarageTests.cs
```

The application demonstrates inheritance through a shared `Vehicle` base class, generic collections through `Garage<T>`, enumeration with `IEnumerable<T>`, and LINQ-based searching.

## Supported vehicles

- Car
- Motorcycle
- Bus

## Technology

- C# 13
- .NET 9
- xUnit
