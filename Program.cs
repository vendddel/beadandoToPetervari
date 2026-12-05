namespace konzolosCoreX
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Header.Show();

            List<Drone> drones = new List<Drone>
            {
                new Drone("COREX-0101-AA", 65, 500, 8000, 2),
                new Drone("COREX-0214-CM", 80, 400, 12000, 3),
                new Drone("COREX-0327-RC", 140, 200, 3000, 1),
                new Drone("COREX-0450-CG", 50, 300, 15000, 12),
                new Drone("COREX-0562-SC", 70, 800, 20000, 4)
            };


            while (true)
            {

                Console.WriteLine("\n");
                UI.Elvalasztosor();

                UI.Info("Available Drones:");
                for (int i = 0; i < drones.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {drones[i].Model}");
                }
                UI.Elvalasztosor();


                int choice = Input.Beolvasas("Select the drone you want:", 1, drones.Count);
                Drone selectedDrone = drones[choice - 1];
                Console.WriteLine("\n");


                selectedDrone.DisplayInfo();
                UI.Elvalasztosor();


                while (true)
                {
                UI.Prompt("What do you want to do next?");
                Console.WriteLine("\n");

                Console.WriteLine("1. Fly the drone");
                Console.WriteLine("2. Charge the drone");
                Console.WriteLine("3. Land the drone");
                Console.WriteLine("4. Return to main menu");

                int valasz = Input.Beolvasas("Your choice:", 1, 4);
                UI.Elvalasztosor();


                    switch (valasz)
                {
                    case 1:
                            if (selectedDrone.BatteryInHours <= 0)
                            {
                                UI.Error($"{selectedDrone.Model} has no battery. Charge it first.");
                                continue;
                            }
                        int flightTime = Input.Beolvasas("Enter flight time in hours:", 1, int.MaxValue);
                            UI.Elvalasztosor();

                            selectedDrone.Fly(flightTime);
                        continue;


                    case 2:
                        selectedDrone.Charge();
                        continue;


                    case 3:
                        selectedDrone.Land();
                        continue;

                    case 4:
                        UI.Info("Returning to main menu...");
                        break;
                }
                break;
                }
            }

        }
    }
}
