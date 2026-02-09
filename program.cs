using System;
using MiniSmartHomeLib;

namespace MiniSmartHomeConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var group = new DeviceGroup();

            var light = new SmartLight("LIGHT-001", "Desk Light");
            group.AddDevice(light);

            // Intentional error: TurnOn while offline
            try
            {
                light.TurnOn();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Caught error: {ex.Message}");
            }

            // Happy path
            light.Rename("Benji's Desk Light");
            light.SetOnline(true);
            light.TurnOn();
            light.SetBrightness(65);

            Console.WriteLine("Status after setup:");
            Console.WriteLine(light.GetStatus());

            // Turn off all via polymorphic base type usage
            group.TurnOffAll();

            Console.WriteLine("Statuses after TurnOffAll:");
            group.PrintStatuses();
        }
    }
}
