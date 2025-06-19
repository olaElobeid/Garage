using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualBasic.FileIO;
using Xunit;

// Vehicle.cs
public abstract class Vehicle
{
    public string RegNumber { get; }
    public string Color { get; set; }
    public int NumberOfWheels { get; set; }

    protected Vehicle(string regNumber, string color, int numberOfWheels)
    {
        RegNumber = regNumber.ToUpper();
        Color = color;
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
    private T[] vehicles;
    private int capacity;
    private int count = 0;

    public Garage(int capacity)
    {
        this.capacity = capacity;
        vehicles = new T[capacity];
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
        regNumber = regNumber.ToUpper();
        for (int i = 0; i < count; i++)
        {
            if (vehicles[i].RegNumber == regNumber)
            {
                for (int j = i; j < count - 1; j++)
                    vehicles[j] = vehicles[j + 1];

                vehicles[--count] = null;
                return true;
            }
        }
        return false;
    }

    public T FindByRegNumber(string regNumber)
    {
        regNumber = regNumber.ToUpper();
        foreach (var v in this)
            if (v != null && v.RegNumber == regNumber)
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
            yield return vehicles[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

namespace GarageApp
{
    class Program
    {
        static Garage<Vehicle> garage;

        static void Main()
        {
            Console.Write("Enter garage capacity: ");
            if (!int.TryParse(Console.ReadLine(), out int capacity))
            {
                Console.WriteLine("Invalid input. Exiting.");
                return;
            }

            garage = new Garage<Vehicle>(capacity);
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Garage Menu ---");
                Console.WriteLine("1. Park a vehicle");
                Console.WriteLine("2. Remove a vehicle");
                Console.WriteLine("3. List all vehicles");
                Console.WriteLine("4. Find vehicle by reg number");
                Console.WriteLine("5. Advanced search");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1": AddVehicle(); break;
                    case "2": RemoveVehicle(); break;
                    case "3": ListVehicles(); break;
                    case "4": FindVehicle(); break;
                    case "5": AdvancedSearch(); break;
                    case "6": running = false; break;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        static void AddVehicle()
        {
            Console.Write("Enter vehicle type (car, motorcycle, bus): ");
            string type = Console.ReadLine()?.ToLower();

            Console.Write("Enter registration number: ");
            string reg = Console.ReadLine();

            Console.Write("Enter color: ");
            string color = Console.ReadLine();

            Console.Write("Enter number of wheels: ");
            if (!int.TryParse(Console.ReadLine(), out int wheels))
            {
                Console.WriteLine("Invalid number of wheels.");
                return;
            }

            Vehicle vehicle = type switch
            {
                "car" => new Car(reg, color, wheels, "Gasoline"),
                "motorcycle" => new Motorcycle(reg, color, wheels, "Benzin"),
                "bus" => new Bus(reg, color, wheels, "Gasoline"),
                _ => null
            };

            if (vehicle == null)
            {
                Console.WriteLine("Unsupported vehicle type.");
                return;
            }

            if (garage.Park(vehicle))
                Console.WriteLine("Vehicle parked successfully.");
            else
                Console.WriteLine("Could not park vehicle (garage full or reg number already exists).\n");
        }

        static void RemoveVehicle()
        {
            Console.Write("Enter registration number to remove: ");
            string reg = Console.ReadLine();

            if (garage.Remove(reg))
                Console.WriteLine("Vehicle removed.");
            else
                Console.WriteLine("Vehicle not found.");
        }

        static void ListVehicles()
        {
            Console.WriteLine("\n--- Vehicles in Garage ---");
            foreach (var v in garage)
                Console.WriteLine(v.GetInfo());

            Console.WriteLine("\n--- Vehicle Type Count ---");
            var typeGroups = new Dictionary<string, int>();
            foreach (var v in garage)
            {
                string type = v.GetType().Name;
                if (!typeGroups.ContainsKey(type))
                    typeGroups[type] = 0;
                typeGroups[type]++;
            }
            foreach (var kvp in typeGroups)
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }

        static void FindVehicle()
        {
            Console.Write("Enter registration number to find: ");
            string reg = Console.ReadLine();
            var vehicle = garage.FindByRegNumber(reg);

            if (vehicle != null)
                Console.WriteLine(vehicle.GetInfo());
            else
                Console.WriteLine("Vehicle not found.");
        }

        static void AdvancedSearch()
        {
            Console.Write("Enter color to search for: ");
            string color = Console.ReadLine().ToLower();

            Console.Write("Enter number of wheels to search for: ");
            bool parsed = int.TryParse(Console.ReadLine(), out int wheels);

            if (!parsed)
            {
                Console.WriteLine("Invalid number of wheels.");
                return;
            }

            Console.WriteLine("\n--- Matching Vehicles ---");
            foreach (var vehicle in garage.SearchBy(v => v.Color.ToLower() == color && v.NumberOfWheels == wheels))
            {
                Console.WriteLine(vehicle.GetInfo());
            }
        }
    }
}

// GarageTests.cs (Unit test project)
public class GarageTests
{
    [Fact]
    public void Park_AddVehicle_IncreasesCount()
    {
        var garage = new Garage<Car>(2);
        var car = new Car("ABC123", "Red", 4, "Gasoline");

        var result = garage.Park(car);

        Assert.True(result);
        Assert.Contains(car, garage);
    }

    [Fact]
    public void Park_DuplicateRegNumber_ReturnsFalse()
    {
        var garage = new Garage<Motorcycle>(2);
        garage.Park(new Motorcycle("MC123", "Blue", 2, "Gasoline"));
        var result = garage.Park(new Motorcycle("mc123", "Red", 2, "Gasoline"));

        Assert.False(result);
    }

    [Fact]
    public void Remove_ExistingVehicle_ReturnsTrue()
    {
        var garage = new Garage<Bus>(2);
        var bus = new Bus("BUS001", "Yellow", 6, "Gasoline");
        garage.Park(bus);

        var result = garage.Remove("bus001");

        Assert.True(result);
        Assert.DoesNotContain(bus, garage);
    }

    [Fact]
    public void FindByRegNumber_CorrectlyFindsVehicle()
    {
        var garage = new Garage<Car>(1);
        var car = new Car("CAR1", "Black", 4, "Diesel");
        garage.Park(car);

        var found = garage.FindByRegNumber("car1");

        Assert.NotNull(found);
        Assert.Equal("CAR1", found.RegNumber);
    }

    [Fact]
    public void SearchBy_ColorAndWheels_ReturnsCorrectVehicles()
    {
        var garage = new Garage<Vehicle>(5);
        garage.Park(new Car("ABC123", "Red", 4, "Gasoline"));
        garage.Park(new Motorcycle("XYZ789", "Red", 2, "Gasoline"));
        garage.Park(new Car("DEF456", "Red", 4, "Diesel"));

        var results = garage.SearchBy(v => v.Color.ToLower() == "red" && v.NumberOfWheels == 4);

        Assert.Collection(results,
            item => Assert.Equal("ABC123", item.RegNumber),
            item => Assert.Equal("DEF456", item.RegNumber));
    }

    [Fact]
    public void Park_ExceedsCapacity_ReturnsFalse()
    {
        var garage = new Garage<Car>(1);
        var car1 = new Car("CAR001", "Blue", 4, "Gasoline");
        var car2 = new Car("CAR002", "Green", 4, "Diesel");

        Assert.True(garage.Park(car1));
        Assert.False(garage.Park(car2));
    }

    [Fact]
    public void Remove_NonExistentVehicle_ReturnsFalse()
    {
        var garage = new Garage<Motorcycle>(2);
        var result = garage.Remove("NON123");

        Assert.False(result);
    }

    [Theory]
    [InlineData("abc123")]
    [InlineData("ABC123")]
    [InlineData("AbC123")]
    public void FindByRegNumber_IgnoresCase(string input)
    {
        var garage = new Garage<Car>(1);
        var car = new Car("ABC123", "Red", 4, "Diesel");
        garage.Park(car);

        var found = garage.FindByRegNumber(input);

        Assert.NotNull(found);
        Assert.Equal("ABC123", found.RegNumber);
    }

    [Fact]
    public void Search_InEmptyGarage_ReturnsNoResults()
    {
        var garage = new Garage<Vehicle>(3);
        var results = garage.SearchBy(v => v.Color == "Red");
        Assert.Empty(results);
    }
}
