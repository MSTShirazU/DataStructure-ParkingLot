using System;

class Program
{
    static void Main()
    {
        CircularParking parking = new CircularParking(10);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Parking System");
            Console.WriteLine("1. Enter car");
            Console.WriteLine("2. Exit car");
            Console.WriteLine("3. Show parking status");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
            Console.Write("Choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Wait("Invalid input");
                continue;
            }

            if (choice == 0)
                break;

            Console.Clear();
            string result;

            switch (choice)
            {
                case 1:
                    Console.Write("Plate: ");
                    result = parking.EnterCar(Console.ReadLine());
                    break;

                case 2:
                    result = parking.ExitCar();
                    break;

                case 3:
                    result = parking.ShowParking();
                    break;

                default:
                    Wait("Invalid choice");
                    continue;
            }

            Wait(result);
        }
    }

    static void Wait(string message)
    {
        Console.WriteLine(message);
        Console.WriteLine();
        Console.Write("Press any key to continue...");
        Console.ReadKey();
    }
}

//Mostafa Akbarpour - 40272119