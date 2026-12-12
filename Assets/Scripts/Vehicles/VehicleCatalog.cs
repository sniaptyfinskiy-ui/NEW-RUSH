using UnityEngine;

namespace NeonRush.Vehicles
{
    [System.Serializable]
    public sealed class VehicleDefinition
    {
        public string Id;
        public string DisplayName;
        public int Price;
        public float EngineTorque;
        public float Mass;
        public bool FrontWheelDrive;
        public bool AllWheelDrive;
        public float WheelRadius;
        public float BodyWidth;
        public float BodyLength;
        public float RoofHeight;
        public Color Paint;
    }

    public static class VehicleCatalog
    {
        private static readonly VehicleDefinition[] Definitions =
        {
            new VehicleDefinition
            {
                Id = "starter_sedan", DisplayName = "NR Sedan", Price = 0,
                EngineTorque = 330f, Mass = 1420f, FrontWheelDrive = true,
                WheelRadius = 0.345f, BodyWidth = 1.86f, BodyLength = 4.35f,
                RoofHeight = 1.68f, Paint = new Color(0.035f, 0.19f, 0.42f)
            },
            new VehicleDefinition
            {
                Id = "city_hatch", DisplayName = "NR Compact", Price = 42000,
                EngineTorque = 205f, Mass = 1120f, FrontWheelDrive = true,
                WheelRadius = 0.31f, BodyWidth = 1.72f, BodyLength = 3.85f,
                RoofHeight = 1.62f, Paint = new Color(0.72f, 0.16f, 0.055f)
            },
            new VehicleDefinition
            {
                Id = "sport_coupe", DisplayName = "NR Sport", Price = 145000,
                EngineTorque = 510f, Mass = 1320f, FrontWheelDrive = false,
                WheelRadius = 0.35f, BodyWidth = 1.92f, BodyLength = 4.55f,
                RoofHeight = 1.52f, Paint = new Color(0.68f, 0.68f, 0.72f)
            },
            new VehicleDefinition
            {
                Id = "offroad_suv", DisplayName = "NR Trail", Price = 118000,
                EngineTorque = 420f, Mass = 1980f, AllWheelDrive = true,
                WheelRadius = 0.43f, BodyWidth = 2.02f, BodyLength = 4.65f,
                RoofHeight = 1.92f, Paint = new Color(0.18f, 0.29f, 0.19f)
            }
        };

        public static VehicleDefinition[] All => Definitions;

        public static VehicleDefinition Get(string id)
        {
            foreach (VehicleDefinition definition in Definitions)
                if (definition.Id == id) return definition;
            return Definitions[0];
        }
    }
}