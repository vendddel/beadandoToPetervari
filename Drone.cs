using System;

namespace konzolosCoreX
{
    public class Drone
    {
        private const int MaxBatteryInHours = 18;

        public string Model { get; private set; }
        public int BatteryInHours { get; private set; }
        public int BatteryPercentage { get { return BatteryInHours * 100 / MaxBatteryInHours; } }
        public int MaxSpeed { get; private set; }
        public int MaxFlightHeight { get; private set; }
        public int MaxFlightDistance { get; private set; }
        public int Weight { get; private set; }
        public bool IsFlying { get; private set; }

        public Drone(string model, int maxSpeed, int maxFlightHeight, int maxFlightDistance, int weight)
        {
            Model = model;
            BatteryInHours = MaxBatteryInHours;
            MaxSpeed = maxSpeed;
            MaxFlightHeight = maxFlightHeight;
            MaxFlightDistance = maxFlightDistance;
            Weight = weight;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"---------- {Model} ---------- INFO:");
            Console.WriteLine($"Status: {(IsFlying ? "Flying" : "Landed")}");
            Console.WriteLine($"Battery: {BatteryInHours} hours ({BatteryPercentage}%)");
            Console.WriteLine($"Max Speed: {MaxSpeed} km/h");
            Console.WriteLine($"Max Flight Height: {MaxFlightHeight} meters");
            Console.WriteLine($"Max Flight Distance: {MaxFlightDistance} meters");
            Console.WriteLine($"Weight: {Weight} kg");
        }

        public bool Fly(int hours)
        {
            if (hours <= 0)
            {
                UI.Error("Flight time must be positive.");
                return false;
            }
            if (BatteryInHours == 0)
            {
                UI.Error($"{Model} has no battery. Charge it first.");
                return false;
            }

            int actualBattery = Math.Min(hours, BatteryInHours);
            IsFlying = true;
            BatteryInHours -= actualBattery;
            UI.Info($"{Model} flew {actualBattery}h at {MaxSpeed} km/h. Battery: {BatteryPercentage}%.");

            if (BatteryInHours == 0)
            {
                UI.Warning($"{Model} ran out of battery and is landing.");
                IsFlying = false;
            }
            return true;
        }

        public void Charge()
        {
            if (IsFlying)
            {
                UI.Error($"{Model} must land before charging.");
                return;
            }
            BatteryInHours = MaxBatteryInHours;
            UI.Info($"{Model} is fully charged.");
        }

        public void Land()
        {
            if (!IsFlying)
            {
                UI.Warning($"{Model} is already on the ground.");
                return;
            }
            IsFlying = false;
            UI.Info($"{Model} is landing.");
        }
    }
}