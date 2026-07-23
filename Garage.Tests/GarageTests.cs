using Xunit;

public class GarageTests
{
    [Fact]
    public void Park_AddVehicle_AddsItToGarage()
    {
        var garage = new Garage<Car>(2);
        var car = new Car("ABC123", "Red", 4, "Gasoline");

        Assert.True(garage.Park(car));
        Assert.Contains(car, garage);
    }

    [Fact]
    public void Park_DuplicateRegNumber_ReturnsFalse()
    {
        var garage = new Garage<Motorcycle>(2);
        garage.Park(new Motorcycle("MC123", "Blue", 2, "Gasoline"));

        Assert.False(garage.Park(new Motorcycle("mc123", "Red", 2, "Gasoline")));
    }

    [Fact]
    public void Remove_ExistingVehicle_ReturnsTrue()
    {
        var garage = new Garage<Bus>(2);
        var bus = new Bus("BUS001", "Yellow", 6, "Gasoline");
        garage.Park(bus);

        Assert.True(garage.Remove("bus001"));
        Assert.DoesNotContain(bus, garage);
    }

    [Fact]
    public void FindByRegNumber_CorrectlyFindsVehicle()
    {
        var garage = new Garage<Car>(1);
        garage.Park(new Car("CAR1", "Black", 4, "Diesel"));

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

        var results = garage.SearchBy(v =>
            string.Equals(v.Color, "red", StringComparison.OrdinalIgnoreCase) &&
            v.NumberOfWheels == 4);

        Assert.Collection(results,
            item => Assert.Equal("ABC123", item.RegNumber),
            item => Assert.Equal("DEF456", item.RegNumber));
    }

    [Fact]
    public void Park_ExceedsCapacity_ReturnsFalse()
    {
        var garage = new Garage<Car>(1);

        Assert.True(garage.Park(new Car("CAR001", "Blue", 4, "Gasoline")));
        Assert.False(garage.Park(new Car("CAR002", "Green", 4, "Diesel")));
    }

    [Fact]
    public void Remove_NonExistentVehicle_ReturnsFalse()
    {
        var garage = new Garage<Motorcycle>(2);

        Assert.False(garage.Remove("NON123"));
    }

    [Theory]
    [InlineData("abc123")]
    [InlineData("ABC123")]
    [InlineData("AbC123")]
    public void FindByRegNumber_IgnoresCase(string input)
    {
        var garage = new Garage<Car>(1);
        garage.Park(new Car("ABC123", "Red", 4, "Diesel"));

        var found = garage.FindByRegNumber(input);

        Assert.NotNull(found);
        Assert.Equal("ABC123", found.RegNumber);
    }

    [Fact]
    public void Search_InEmptyGarage_ReturnsNoResults()
    {
        var garage = new Garage<Vehicle>(3);

        Assert.Empty(garage.SearchBy(v => v.Color == "Red"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveCapacity_Throws(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Garage<Car>(capacity));
    }

    [Fact]
    public void FindAndRemove_BlankRegistration_AreSafe()
    {
        var garage = new Garage<Car>(1);

        Assert.Null(garage.FindByRegNumber(" "));
        Assert.False(garage.Remove(""));
    }
}
