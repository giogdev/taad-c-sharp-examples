
# Whats new in C# 14

This repository contains code examples that illustrate the new features introduced C# 14.

## Extension members

The `c-sharp-14/ExtensionsMember.cs` file demonstrates the new "extension members" feature in C# 14, which allows adding members (methods, properties, operators) to existing types. In the example, the `IEnumerable<T>` type is extended with the following custom functionalities.

### Instance extensions

These extensions are invoked on a specific instance of an `IEnumerable<T>`. Some examples:

```csharp
IEnumerable<int> myEnumerable = new List<int> { 1, 2, 3, 4, 5 };

if( myEnumerable.ThereAreNoElements ) { ... }  // --> false

myEnumerable.MyCustomWhere(x=> x == 1).Count(); // --> 1

myEnumerable.PrintAllElements(); //--> "[1,2,3,4,5]"
```


### Static extensions

These members are associated with the `IEnumerable<T>` type itself, not a single instance. Some examples:

```csharp
IEnumerable<int> firstEnumerable = new List<int> { 1, 2, 3 };
IEnumerable<int> secondEnumerable = new List<int> { 4, 5, 6, 1 };


IEnumerable<int>.CombineCustom(firstEnumerable, secondEnumerable); // --> [ 1,2,3,4,5,6,1 ]

firstEnumerable + secondEnumerable; // --> [ 1,2,3,4,5,6,1 ]

firstEnumerable - secondEnumerable; // --> [ 2,3 ]
```

## Field keyword

The `c-sharp-14/Field.cs` file demonstrates the use of the new `field` keyword in C# 14. This feature allows access to the auto-generated backing field for auto-properties, enabling custom logic (like validation or logging) directly within the `get` and `set` accessors without manually declaring a private field.

### Field Usage

This allows for more concise and readable code when you need to add logic to an auto-property using property "**field**" (you an avoid to write private property)

An example of validation in the setter:

```csharp
private string _beforeCS14 = "";
public string BeforeCS14
{
    get => _beforeCS14;
    set => _beforeCS14 = (value ?? "Value il empty!");
}

    
public string WithCS14
{
    get;
    set => field = value ?? "Value il empty!";
}
```

## Null assignments

The `c-sharp-14/NullAssignments.cs` file show how to assign elements to nullable object without raising exceptions 

```csharp
// Before C# 14
if (myNewLightSaber is not null)
{
    myNewLightSaber.mainCristal = new KyberCristal(123213, "Green");
}

# With C# 14
myNewLightSaber?.mainCristal = new KyberCristal(123213, "Green");
```


## Span conversions

The `c-sharp-14/SpanConversions.cs` file showcases the improvements in conversions to `Span<T>` and `ReadOnlySpan<T>`, making it easier and more efficient to work with memory sections from various data sources.

### Implicit Span Conversion

> 📖 In you don't know whats are Span<T> and ReadOnlySpan<T>, read my post on my blog: [https://www.thinkasadev.com/en/discovering-spant](https://www.thinkasadev.com/en/discovering-spant)

C# 14 improves implicit conversions, allowing arrays and other data types to be passed to methods that accept `Span<T>` or `ReadOnlySpan<T>` without explicit conversions.

An example of implicit conversion:

```csharp
void ProcessData(ReadOnlySpan<byte> data) { Console.WriteLine($"Processing {data.Length} bytes."); }
byte[] byteArray = { 1, 2, 3, 4, 5 };

// Implicit conversion from array to ReadOnlySpan ProcessData(byteArray);
// Explicit creation from an array slice var arraySlice = new Span<byte>(byteArray, 1, 3); // -> contains [2, 3, 4] ProcessData(arraySlice);
```


## NameOf

The `c-sharp-14/NameOf.cs` file illustrates an enhancement to the `nameof` operator. 
This allows `nameof` to capture the name of a method parameter for use in an attribute on that same parameter. 
This is particularly useful for validation, logging, or reflection scenarios where the parameter's name is needed at compile time.

Examples:
```csharp
nameof(List<int>) // --> List
nameof(Dictionary<string, int>) // --> Dictionary

//Working with C# 14
nameof(List<>) // --> List
nameof(Dictionary<,>) // --> Dictionary
```

## Lambda optional parameters

The `c-sharp-14/LambdaParameters.cs` file demonstrates a new capability in C# 14: the ability to define default values for 
parameters in lambda expressions. This aligns lambdas more closely with regular methods, 
allowing for more flexible and concise inline functions.

Examples:
```csharp
delegate bool TryParse<T>(string text, out T result);

//Before C# 14, when you define a lambda expression, you must always specify the type of each parameter or let the compiler infer it.
TryParse<int> parseOld = (string text, out int result) => Int32.TryParse(text, out result);

//With C#14 , you can omit the type of the parameters in lambda expressions, and the compiler will infer them automatically.
TryParse<int> parseNew = (       text, out result) => Int32.TryParse(text, out result);

int parsedValue = 0;
parseNew("2", out parsedValue); // It works!
parseNew( 2 , out parsedValue); // Doesn't compile!
```


