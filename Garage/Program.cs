using System;
using System.Collections;
using System.Collections.Generic;

// Vehicle.cs
public abstract class Vehicle
{
    public string RegNumber { get; }
    public string Color { get; set; }
    public int NumberOfWheels { get; set; }

    protected Vehicle(string regNumber, string color, int numberOfWheels)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(regNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(color);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(numberOfWheels);

        RegNumber = regNumber.Trim().ToUpperInvariant();
        Color = color.Trim();
        NumberOfWheels = numberOfWheels;
    }

    public abstract string GetInfo();
}

// Subclasses
public class Car : Vehicle
{
    public string FuelType { get; set; }
    public Car(string regNumber, string color, int wheels, string fuelType)
        : base(regNumber, color, wheels)
    {
        FuelType = fuelType;
    }

    public override string GetInfo() => $"Car - {RegNumber}, {Color}, {NumberOfWheels} wheels, Fuel: {FuelType}";
}

public class Motorcycle : Vehicle
{
    public string FuelType { get; set; }
    public Motorcycle(string regNumber, string color, int wheels, string fuelType)
        : base(regNumber, color, wheels)
    {
        FuelType = fuelType;
    }

    public override string GetInfo() => $"Motorcycle - {RegNumber}, {Color}, {NumberOfWheels} wheels,  Fuel: {FuelType}";
}

public class Bus : Vehicle
{
    public string FuelType { get; set; }
    public Bus(string regNumber, string color, int wheels, string fuelType)
        : base(regNumber, color, wheels)
    {
        FuelType = fuelType;
    }

    public override string GetInfo() => $"Bus - {RegNumber}, {Color}, {NumberOfWheels} wheels,  Fuel:{FuelType}";
}

// Garage.cs
public class Garage<T> : IEnumerable<T> where T : Vehicle
{
    private readonly T?[] vehicles;
    private readonly int capacity;
    private int count;

    public int Count => count;
    public int Capacity => capacity;

    public Garage(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        this.capacity = capacity;
        vehicles = new T?[capacity];
    }

    public bool Park(T vehicle)
    {
        if (count >= capacity || FindByRegNumber(vehicle.RegNumber) != null)
            return false;

        vehicles[count++] = vehicle;
        return true;
    }

    public bool Remove(string regNumber)
    {
        if (string.IsNullOrWhiteSpace(regNumber))
            return false;

        regNumber = regNumber.Trim().ToUpperInvariant();
        for (int i = 0; i < count; i++)
        {
            if (vehicles[i]!.RegNumber == regNumber)
            {
                for (int j = i; j < count - 1; j++)
                    vehicles[j] = vehicles[j + 1];

                vehicles[--count] = null;
                return true;
            }
        }
        return false;
    }

    public T? FindByRegNumber(string regNumber)
    {
        if (string.IsNullOrWhiteSpace(regNumber))
            return null;

        regNumber = regNumber.Trim().ToUpperInvariant();
        foreach (var v in this)
            if (v.RegNumber == regNumber)
                return v;
        return null;
    }

    public IEnumerable<T> SearchBy(Func<T, bool> predicate)
    {
        foreach (var v in vehicles)
            if (v != null && predicate(v))
                yield return v;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < count; i++)
            yield return vehicles[i]!;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

namespace GarageApp
{
    class Program
    {
        static Garage<Vehicle> garage = null!;

        static void Main()
        {
            ShowHeader("GARAGE MANAGEMENT SYSTEM");
            int capacity = ReadPositiveInt("How many parking spaces should the garage have? ");
            garage = new Garage<Vehicle>(capacity);

            while (true)
            {
                ShowMenu();

                switch (Console.ReadLine()?.Trim())
                {
                    case "1": AddVehicle(); break;
                    case "2": RemoveVehicle(); break;
                    case "3": ListVehicles(); break;
                    case "4": FindVehicle(); break;
                    case "5": AdvancedSearch(); break;
                    case "6":
                        Console.WriteLine("\nThank you for using Garage Manager. Goodbye!");
                        return;
                    default:
                        ShowMessage("Please choose a number from 1 to 6.", ConsoleColor.Yellow);
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            ShowHeader("MAIN MENU");
            Console.WriteLine($"  Parking spaces: {garage.Count} occupied, {garage.Capacity - garage.Count} available\n");
            Console.WriteLine("  1  Park a vehicle");
            Console.WriteLine("  2  Remove a vehicle");
            Console.WriteLine("  3  View parked vehicles");
            Console.WriteLine("  4  Find by registration number");
            Console.WriteLine("  5  Search by color and wheels");
            Console.WriteLine("  6  Exit");
            Console.Write("\nChoose an option [1-6]: ");
        }

        static void AddVehicle()
        {
            ShowHeader("PARK A VEHICLE");

            if (garage.Count == garage.Capacity)
            {
                ShowMessage("The garage is full. Remove a vehicle before parking another.", ConsoleColor.Yellow);
                return;
            }

            Console.WriteLine("  1  Car");
            Console.WriteLine("  2  Motorcycle");
            Console.WriteLine("  3  Bus");
            Console.Write("\nChoose vehicle type [1-3]: ");
            string? type = Console.ReadLine()?.Trim();

            if (type is not ("1" or "2" or "3"))
            {
                ShowMessage("Please choose a valid vehicle type.", ConsoleColor.Yellow);
                return;
            }

            string reg = ReadRequiredText("Registration number: ").ToUpperInvariant();
            string color = ReadRequiredText("Color: ");
            int wheels = ReadPositiveInt("Number of wheels: ");

            Vehicle? vehicle = type switch
            {
                "1" => new Car(reg, color, wheels, "Gasoline"),
                "2" => new Motorcycle(reg, color, wheels, "Gasoline"),
                "3" => new Bus(reg, color, wheels, "Gasoline"),
                _ => null
            };

            if (garage.Park(vehicle!))
                ShowMessage($"{vehicle!.GetType().Name} {vehicle.RegNumber} was parked successfully.", ConsoleColor.Green);
            else
                ShowMessage($"A vehicle with registration {reg} is already parked.", ConsoleColor.Yellow);
        }

        static void RemoveVehicle()
        {
            ShowHeader("REMOVE A VEHICLE");
            string reg = ReadRequiredText("Registration number: ");

            if (garage.Remove(reg))
                ShowMessage($"{reg.ToUpperInvariant()} was removed from the garage.", ConsoleColor.Green);
            else
                ShowMessage($"No vehicle with registration {reg.ToUpperInvariant()} was found.", ConsoleColor.Yellow);
        }

        static void ListVehicles()
        {
            ShowHeader("PARKED VEHICLES");

            if (garage.Count == 0)
            {
                ShowMessage("The garage is currently empty.", ConsoleColor.Yellow);
                return;
            }

            var typeGroups = new Dictionary<string, int>();
            int number = 1;
            foreach (var v in garage)
            {
                Console.WriteLine($"  {number++}. {v.GetInfo()}");
                string type = v.GetType().Name;
                typeGroups[type] = typeGroups.GetValueOrDefault(type) + 1;
            }

            Console.WriteLine("\nSummary:");
            foreach (var kvp in typeGroups)
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }

        static void FindVehicle()
        {
            ShowHeader("FIND A VEHICLE");
            string reg = ReadRequiredText("Registration number: ");
            var vehicle = garage.FindByRegNumber(reg);

            if (vehicle != null)
                ShowMessage($"Found: {vehicle.GetInfo()}", ConsoleColor.Green);
            else
                ShowMessage($"No vehicle with registration {reg.ToUpperInvariant()} was found.", ConsoleColor.Yellow);
        }

        static void AdvancedSearch()
        {
            ShowHeader("SEARCH VEHICLES");
            string color = ReadRequiredText("Color: ");
            int wheels = ReadPositiveInt("Number of wheels: ");

            var matches = garage.SearchBy(v =>
                string.Equals(v.Color, color, StringComparison.OrdinalIgnoreCase) &&
                v.NumberOfWheels == wheels).ToList();

            if (matches.Count == 0)
            {
                ShowMessage($"No {color} vehicles with {wheels} wheels were found.", ConsoleColor.Yellow);
                return;
            }

            Console.WriteLine($"\nFound {matches.Count} matching vehicle(s):");
            for (int i = 0; i < matches.Count; i++)
                Console.WriteLine($"  {i + 1}. {matches[i].GetInfo()}");
        }

        static string ReadRequiredText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? value = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(value))
                    return value;

                ShowMessage("This field cannot be empty. Please try again.", ConsoleColor.Yellow);
            }
        }

        static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                    return value;

                ShowMessage("Enter a positive whole number.", ConsoleColor.Yellow);
            }
        }

        static void ShowHeader(string title)
        {
            Console.WriteLine($"\n{new string('=', 44)}");
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('=', 44));
        }

        static void ShowMessage(string message, ConsoleColor color)
        {
            ConsoleColor originalColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine($"\n{message}");
            Console.ForegroundColor = originalColor;
        }
    }
}
