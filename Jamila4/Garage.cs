using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.Generic;

class Garage
{
    private List<Vehicle> vehicles = new List<Vehicle>();

    public void AddVehicle(Vehicle v)
    {
        vehicles.Add(v);
    }

    public void ShowAllVehicles()
    {
        foreach (var v in vehicles)
        {
            Console.WriteLine(v.GetInfo());
        }
    }
}