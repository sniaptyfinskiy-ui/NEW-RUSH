using UnityEngine;
using NeonRush.Core;
using NeonRush.Vehicles;

namespace NeonRush.Systems
{
    public static class VehicleUpgradeService
    {
        private static readonly Color[] Paints =
        {
            new Color(0.035f, 0.19f, 0.42f), new Color(0.72f, 0.16f, 0.055f),
            new Color(0.68f, 0.68f, 0.72f), new Color(0.18f, 0.29f, 0.19f),
            new Color(0.12f, 0.12f, 0.15f)
        };

        public static int EngineLevel => SaveSystem.Current.engineUpgrade;
        public static int TireLevel => SaveSystem.Current.tireUpgrade;
        public static int SuspensionLevel => SaveSystem.Current.suspensionUpgrade;
        public static int PaintIndex => SaveSystem.Current.paintIndex;

        public static int EngineCost => 12000 + EngineLevel * 10000;
        public static int TireCost => 8000 + TireLevel * 7000;
        public static int SuspensionCost => 9000 + SuspensionLevel * 8000;
        public static int PaintCost => 4000;

        public static bool UpgradeEngine()
        {
            if (EngineLevel >= 3 || !GarageService.Spend(EngineCost)) return false;
            SaveSystem.Current.engineUpgrade++;
            SaveSystem.Save();
            return true;
        }

        public static bool UpgradeTires()
        {
            if (TireLevel >= 3 || !GarageService.Spend(TireCost)) return false;
            SaveSystem.Current.tireUpgrade++;
            SaveSystem.Save();
            return true;
        }

        public static bool UpgradeSuspension()
        {
            if (SuspensionLevel >= 3 || !GarageService.Spend(SuspensionCost)) return false;
            SaveSystem.Current.suspensionUpgrade++;
            SaveSystem.Save();
            return true;
        }

        public static bool ChangePaint()
        {
            if (!GarageService.Spend(PaintCost)) return false;
            SaveSystem.Current.paintIndex = (PaintIndex + 1) % Paints.Length;
            SaveSystem.Save();
            return true;
        }

        public static void Apply(VehicleController vehicle)
        {
            if (vehicle == null) return;
            VehicleDefinition profile = VehicleCatalog.Get(vehicle.VehicleId);
            vehicle.EngineTorque = profile.EngineTorque * (1f + EngineLevel * 0.12f);
            vehicle.SuspensionSpring = 36000f + SuspensionLevel * 4500f;
            vehicle.SuspensionDamper = 4600f + SuspensionLevel * 450f;
            vehicle.RefreshWheelSetup();

            foreach (WheelCollider wheel in vehicle.Wheels)
            {
                if (wheel == null) continue;
                WheelFrictionCurve forward = wheel.forwardFriction;
                forward.stiffness *= 1f + TireLevel * 0.08f;
                wheel.forwardFriction = forward;
                WheelFrictionCurve sideways = wheel.sidewaysFriction;
                sideways.stiffness *= 1f + TireLevel * 0.1f;
                wheel.sidewaysFriction = sideways;
            }

            Color paint = PaintIndex < 0 ? profile.Paint : Paints[Mathf.Clamp(PaintIndex, 0, Paints.Length - 1)];
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material paintMaterial = new Material(shader);
            paintMaterial.color = paint;
            if (paintMaterial.HasProperty("_Metallic")) paintMaterial.SetFloat("_Metallic", 0.72f);
            if (paintMaterial.HasProperty("_Smoothness")) paintMaterial.SetFloat("_Smoothness", 0.48f);
            foreach (Renderer renderer in vehicle.GetComponentsInChildren<Renderer>())
            {
                string name = renderer.gameObject.name;
                if (name.Contains("Body") || name.Contains("Hood") || name.Contains("Deck") ||
                    name.Contains("Roof") || name.Contains("Pillar"))
                    renderer.sharedMaterial = paintMaterial;
            }
        }
    }
}