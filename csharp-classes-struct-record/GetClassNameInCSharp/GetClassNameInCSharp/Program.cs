using GetClassNameInCSharp;

// Creating an instance of Car class
Car myCar = new();

// Retrieving class name from instance methods of Car
Console.WriteLine("Retrieving class name using different methods in Car instance:");
Console.WriteLine("Using GetType: " + myCar.DisplayClassNameWithGetType());
Console.WriteLine("Using typeof: " + myCar.DisplayClassNameWithTypeOf());
Console.WriteLine("Using nameof: " + myCar.DisplayClassNameWithNameOf());
Console.WriteLine("Using Reflection: " + myCar.DisplayClassNameWithReflection());

Console.WriteLine();

// Retrieving class name from outside methods of Car class
Console.WriteLine("Retrieving class name from outside the Car instance:");
Console.WriteLine("Using GetType: " + myCar.GetType().Name);
Console.WriteLine("Using typeof: " + typeof(Car).Name);
Console.WriteLine("Using nameof: " + nameof(Car));

Console.WriteLine();

// Retrieving class name from static methods of CarInfo
Console.WriteLine("Retrieving class name using different methods in static CarInfo class:");
Console.WriteLine("Using typeof: " + CarInfo.DisplayClassNameWithTypeOf());
Console.WriteLine("Using nameof: " + CarInfo.DisplayClassNameWithNameOf());
Console.WriteLine("Using Reflection: " + CarInfo.DisplayClassNameWithReflection());

Console.WriteLine();

// Retrieving class name from outside static class CarInfo
Console.WriteLine("Retrieving class name from outside static CarInfo class:");
Console.WriteLine("Using typeof: " + typeof(CarInfo).Name);
Console.WriteLine("Using nameof: " + nameof(CarInfo));

Console.WriteLine();

// Calling the same Car methods on a derived ElectricCar instance
Console.WriteLine("Retrieving class name from an ElectricCar instance:");
Car myElectricCar = new ElectricCar();
Console.WriteLine("Using GetType: " + myElectricCar.DisplayClassNameWithGetType());
Console.WriteLine("Using typeof: " + myElectricCar.DisplayClassNameWithTypeOf());
Console.WriteLine("Using nameof: " + myElectricCar.DisplayClassNameWithNameOf());
Console.WriteLine("Using Reflection: " + myElectricCar.DisplayClassNameWithReflection());

Console.WriteLine();

// Retrieving the names of generic and nested classes
Console.WriteLine("Retrieving class names of generic and nested classes:");
Console.WriteLine("typeof(Garage<Car>).Name: " + typeof(Garage<Car>).Name);
Console.WriteLine("nameof(Garage<Car>): " + nameof(Garage<Car>));
Console.WriteLine("typeof(Car.Engine).Name: " + typeof(Car.Engine).Name);
Console.WriteLine("typeof(Car.Engine).FullName: " + typeof(Car.Engine).FullName);
Console.WriteLine("myCar.ToString(): " + myCar.ToString());