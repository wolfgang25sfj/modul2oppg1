using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using GenericsAssignment;  // Your namespace

// Person class (copied from your Program.cs for isolation)
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Name} ({Age} years)";
    }
}

public class ContainerTests
{
    // A. Core Functionality: Save/RetrieveAll/Count

    [Fact]
    public void Save_IncreasesCount_And_ItemsAreRetrievable()
    {
        // Arrange
        var container = new Container<string>();

        // Act
        container.Save("Hello");
        container.Save("World");

        // Assert
        Assert.Equal(2, container.Count);
        var retrieved = container.RetrieveAll();
        Assert.Equal(2, retrieved.Length);
        Assert.Contains("Hello", retrieved);
        Assert.Contains("World", retrieved);
    }

    [Fact]
    public void RetrieveAll_ReturnsCopy_NotMutableExternally()
    {
        // Arrange
        var container = new Container<string>();
        container.Save("Original");

        // Act
        var copy = container.RetrieveAll();
        if (copy.Length > 0) copy[0] = "Modified";  // Mutate array copy

        // Assert
        Assert.Equal(1, container.Count);  // Internal unchanged
        var fresh = container.RetrieveAll();
        Assert.Equal("Original", fresh[0]);
    }

    // B. Contracts: IStorable for multiple types

    [Fact]
    public void Save_Then_RetrieveAll_ReturnsSavedItem_ForString()
    {
        // Arrange
        IStorable<string> storable = new Container<string>();

        // Act
        storable.Save("Test");

        // Assert
        Assert.Equal(1, storable.Count);
        var result = storable.RetrieveAll();
        Assert.Single(result);
        Assert.Equal("Test", result[0]);
    }

    [Fact]
    public void Save_Then_RetrieveAll_ReturnsSavedItem_ForPerson()
    {
        // Arrange
        var person = new Person("Alice", 30);
        IStorable<Person> storable = new Container<Person>();

        // Act
        storable.Save(person);

        // Assert
        Assert.Equal(1, storable.Count);
        var result = storable.RetrieveAll();
        Assert.Single(result);
        Assert.Equal("Alice", result[0].Name);
        Assert.Equal(30, result[0].Age);
    }

    // Note: T : class constraint prevents value types like int/int? (e.g., Container<int> won't compile—tested by attempting in IDE).

    // C. Edge Cases: Empty, duplicates, nulls

    [Fact]
    public void RetrieveAll_OnEmptyContainer_ReturnsEmptyArray()
    {
        // Arrange
        var container = new Container<object>();

        // Act
        var result = container.RetrieveAll();

        // Assert
        Assert.Equal(0, container.Count);
        Assert.Empty(result);
    }

    [Theory]
    [InlineData("Duplicate", "Duplicate")]
    [InlineData(null, null)]
    public void Save_DuplicatesOrNull_IncreasesCount_Correctly(string? item1, string? item2)  // Nullable params for nulls
    {
        // Arrange
        var container = new Container<string?>();  // Explicit nullable for null testing

        // Act
        container.Save(item1);
        container.Save(item2);

        // Assert
        Assert.Equal(2, container.Count);
        var retrieved = container.RetrieveAll();
        Assert.Equal(item1, retrieved[0]);
        Assert.Equal(item2, retrieved[1]);
    }
}