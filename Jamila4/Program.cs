class Program
{
    static void Main()
    {
        Garage garage = new Garage();

        Console.WriteLine("Add car:");
        Console.Write("Brand: ");
        string cBrand = Console.ReadLine();

        Console.Write("Model: ");
        string cModel = Console.ReadLine();

        Console.Write("Year: ");
        int cYear = int.Parse(Console.ReadLine());

        Console.Write("Fuel type: ");
        string cFuel = Console.ReadLine();

        Console.Write("Door count: ");
        int cDoors = int.Parse(Console.ReadLine());

        Car car = new Car(cBrand, cModel, cYear, cFuel, cDoors);
        garage.AddVehicle(car);


       
        Console.WriteLine("\nAdd motorcycle:");
        Console.Write("Brand: ");
        string mBrand = Console.ReadLine();

        Console.Write("Model: ");
        string mModel = Console.ReadLine();

        Console.Write("Year: ");
        int mYear = int.Parse(Console.ReadLine());

        Console.Write("Fuel type: ");
        string mFuel = Console.ReadLine();

        Console.Write("Engine size: ");
        int mEngine = int.Parse(Console.ReadLine());

        Motorcycle moto = new Motorcycle(mBrand, mModel, mYear, mFuel, mEngine);
        garage.AddVehicle(moto);


        
        Console.WriteLine("\nAdd truck:");
        Console.Write("Brand: ");
        string tBrand = Console.ReadLine();

        Console.Write("Model: ");
        string tModel = Console.ReadLine();

        Console.Write("Year: ");
        int tYear = int.Parse(Console.ReadLine());

        Console.Write("Load capacity: ");
        double tLoad = double.Parse(Console.ReadLine());

        Truck truck = new Truck(tBrand, tModel, tYear, tLoad);
        garage.AddVehicle(truck);


        
        Console.WriteLine("\n--- All vehicles ---");
        garage.ShowAllVehicles();
    }
}
