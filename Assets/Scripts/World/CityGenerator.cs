using System.Collections.Generic;
using UnityEngine;
using NeonRush.Systems;
using NeonRush.AI;

namespace NeonRush.World
{
    public sealed class CityGenerator : MonoBehaviour
    {
        [Header("City layout")]
        public int BlocksPerSide = 3;
        public float BlockSize = 42f;
        public float RoadWidth = 12f;
        public int RandomSeed = 7391;

        private Material asphalt;
        private Material sidewalk;
        private Material roadLine;
        private Material concrete;
        private Material glass;
        private Material facadeA;
        private Material facadeB;
        private Material facadeC;
        private Material foliage;
        private Material lampMaterial;
        private Material bulbMaterial;
        private Mesh cubeMesh;

        public void Generate()
        {
            Random.InitState(RandomSeed);
            InitializeMaterials();
            GameObject template = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cubeMesh = template.GetComponent<MeshFilter>().sharedMesh;
            Destroy(template);

            float cityRadius = BlocksPerSide * BlockSize * 0.5f + BlockSize;
            CreateCube("CityBase", transform, new Vector3(0f, -0.2f, 0f), new Vector3(cityRadius * 2.2f, 0.35f, cityRadius * 2.2f), concrete, false);
            CreateGround();
            int half = BlocksPerSide / 2;

            for (int x = -half; x <= half; x++)
            for (int z = -half; z <= half; z++)
            {
                Vector3 center = new Vector3(x * BlockSize, 0f, z * BlockSize);
                BuildRoadCross(center);
                CreateTrafficSignal(center);
                BuildBlock(center, x, z);
                BuildStreetFurniture(center);
            }

            BuildParkingLot(new Vector3(-BlockSize * 2f, 0f, 0f));
            BuildFuelStation(new Vector3(-BlockSize * 2f, 0f, -BlockSize));
            BuildWaterfront(new Vector3(0f, 0f, cityRadius * 0.78f));
            BuildDriftArena();
            BuildDragStrip();
        }

        private void InitializeMaterials()
        {
            asphalt = MakeMaterial(new Color(0.095f, 0.105f, 0.12f), 0.05f, 0.24f);
            sidewalk = MakeMaterial(new Color(0.42f, 0.44f, 0.45f), 0.02f, 0.2f);
            roadLine = MakeMaterial(new Color(0.84f, 0.82f, 0.7f), 0f, 0.15f);
            concrete = MakeMaterial(new Color(0.19f, 0.22f, 0.21f), 0f, 0.12f);
            glass = MakeMaterial(new Color(0.055f, 0.15f, 0.2f), 0.6f, 0.68f);
            facadeA = MakeMaterial(new Color(0.48f, 0.46f, 0.42f), 0.05f, 0.22f);
            facadeB = MakeMaterial(new Color(0.3f, 0.34f, 0.37f), 0.08f, 0.25f);
            facadeC = MakeMaterial(new Color(0.55f, 0.52f, 0.46f), 0.04f, 0.2f);
            foliage = MakeMaterial(new Color(0.12f, 0.28f, 0.17f), 0f, 0.1f);
            lampMaterial = MakeMaterial(new Color(0.12f, 0.14f, 0.16f), 0.7f, 0.55f);
            bulbMaterial = MakeMaterial(new Color(0.95f, 0.82f, 0.55f), 0f, 0.7f);
        }

        private void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "CityGround";
            ground.transform.SetParent(transform, false);
            ground.transform.localPosition = new Vector3(0f, -0.04f, 0f);
            ground.transform.localScale = new Vector3(BlocksPerSide * 7.2f, 1f, BlocksPerSide * 7.2f);
            ground.GetComponent<Renderer>().sharedMaterial = concrete;
        }

        private void BuildRoadCross(Vector3 center)
        {
            CreateCube("Road_NS", transform, center + new Vector3(0f, 0.02f, 0f), new Vector3(RoadWidth, 0.12f, BlockSize + 1f), asphalt, false);
            CreateCube("Road_EW", transform, center + new Vector3(0f, 0.025f, 0f), new Vector3(BlockSize + 1f, 0.12f, RoadWidth), asphalt, false);

            float sidewalkOffset = RoadWidth * 0.5f + 1.15f;
            for (int side = -1; side <= 1; side += 2)
            {
                CreateCube("Sidewalk_NS", transform, center + new Vector3(side * sidewalkOffset, 0.1f, 0f),
                    new Vector3(2.2f, 0.22f, BlockSize), sidewalk, false);
                CreateCube("Sidewalk_EW", transform, center + new Vector3(0f, 0.1f, side * sidewalkOffset),
                    new Vector3(BlockSize, 0.22f, 2.2f), sidewalk, false);
            }

            for (int stripe = -3; stripe <= 3; stripe++)
            {
                CreateCube("Crosswalk_NS", transform, center + new Vector3(stripe * 0.75f, 0.105f, RoadWidth * 0.5f - 0.65f),
                    new Vector3(0.42f, 0.025f, 1.6f), roadLine, false);
                CreateCube("Crosswalk_EW", transform, center + new Vector3(RoadWidth * 0.5f - 0.65f, 0.11f, stripe * 0.75f),
                    new Vector3(1.6f, 0.025f, 0.42f), roadLine, false);
            }

            for (int line = -1; line <= 1; line += 2)
            {
                CreateCube("RoadDivider_NS", transform, center + new Vector3(line * 0.18f, 0.095f, 0f),
                    new Vector3(0.09f, 0.018f, BlockSize), roadLine, false);
                CreateCube("RoadDivider_EW", transform, center + new Vector3(0f, 0.095f, line * 0.18f),
                    new Vector3(BlockSize, 0.018f, 0.09f), roadLine, false);
            }
        }

        private void CreateTrafficSignal(Vector3 center)
        {
            GameObject signal = new GameObject("TrafficSignal");
            signal.transform.SetParent(transform, false);
            signal.transform.localPosition = center;
            signal.AddComponent<TrafficSignal>();
        }

        private void BuildBlock(Vector3 center, int gridX, int gridZ)
        {
            float offset = BlockSize * 0.34f;
            for (int i = 0; i < 4; i++)
            {
                float px = (i % 2 == 0 ? -offset : offset);
                float pz = (i < 2 ? -offset : offset);
                bool downtown = gridX == 0 && gridZ == 0;
                bool industrial = gridX == 1 && gridZ == -1;
                float height = downtown ? Random.Range(17f, 29f) : industrial ? Random.Range(8f, 14f) : Random.Range(7f, 13f);
                Vector3 size = industrial ? new Vector3(15f, height, 12f) : new Vector3(11.5f, height, 12f);
                Vector3 position = center + new Vector3(px, 0f, pz);
                BuildBuilding(position, size, downtown, industrial, gridX, gridZ, i);
            }
        }

        private void BuildBuilding(Vector3 position, Vector3 size, bool downtown, bool industrial, int gx, int gz, int index)
        {
            GameObject building = new GameObject("Building_" + gx + "_" + gz + "_" + index);
            building.transform.SetParent(transform, false);
            building.transform.localPosition = position;

            Material facade = downtown ? facadeB : industrial ? facadeA : facadeC;
            GameObject body = CreateCube("BuildingShell", building.transform, new Vector3(0f, size.y * 0.5f, 0f), size, facade, false);
            BoxCollider collider = building.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, size.y * 0.5f, 0f);
            collider.size = size;

            GameObject roof = CreateCube("RoofTrim", building.transform, new Vector3(0f, size.y + 0.12f, 0f),
                new Vector3(size.x + 0.25f, 0.24f, size.z + 0.25f), lampMaterial, false);

            Mesh windows = BuildWindowMesh(size, Mathf.Max(2, Mathf.FloorToInt(size.y / 3f)));
            if (windows != null)
            {
                GameObject windowObject = new GameObject("FacadeWindows");
                windowObject.transform.SetParent(building.transform, false);
                MeshFilter filter = windowObject.AddComponent<MeshFilter>();
                filter.sharedMesh = windows;
                MeshRenderer renderer = windowObject.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = glass;
            }

            if (!industrial)
            {
                CreateCube("Entrance", building.transform, new Vector3(0f, 1.05f, size.z * 0.5f + 0.025f),
                    new Vector3(1.5f, 2.1f, 0.08f), glass, false);
                CreateCube("EntranceCanopy", building.transform, new Vector3(0f, 2.15f, size.z * 0.5f + 0.3f),
                    new Vector3(2.5f, 0.16f, 0.65f), lampMaterial, false);
            }
            else
            {
                CreateCube("LoadingDoor", building.transform, new Vector3(0f, 1.65f, size.z * 0.5f + 0.04f),
                    new Vector3(3.2f, 3.2f, 0.1f), lampMaterial, false);
            }

            bool isHome = !downtown && !industrial && index == 0;
            string buildingId = "Building_" + gx + "_" + gz + "_" + index;
            int homePrice = 85000 + (Mathf.Abs(gx) + Mathf.Abs(gz)) * 12000;
            BuildInterior(building.transform, size, position, buildingId, isHome, homePrice);
        }

        private void BuildInterior(Transform building, Vector3 size, Vector3 worldPosition, string roomName, bool isHome, int homePrice)
        {
            GameObject interior = new GameObject(roomName + "_Interior");
            interior.transform.SetParent(transform, false);
            interior.transform.localPosition = worldPosition + Vector3.down * 100f;

            Vector3 roomSize = new Vector3(Mathf.Max(7f, size.x - 1.4f), 3.2f, Mathf.Max(7f, size.z - 1.4f));
            CreateCube("InteriorFloor", interior.transform, new Vector3(0f, 0f, 0f),
                new Vector3(roomSize.x, 0.2f, roomSize.z), sidewalk, true);
            CreateCube("InteriorCeiling", interior.transform, new Vector3(0f, roomSize.y, 0f),
                new Vector3(roomSize.x, 0.18f, roomSize.z), facadeB, true);
            CreateCube("InteriorWall_Back", interior.transform, new Vector3(0f, roomSize.y * 0.5f, -roomSize.z * 0.5f),
                new Vector3(roomSize.x, roomSize.y, 0.18f), facadeB, true);
            CreateCube("InteriorWall_Left", interior.transform, new Vector3(-roomSize.x * 0.5f, roomSize.y * 0.5f, 0f),
                new Vector3(0.18f, roomSize.y, roomSize.z), facadeB, true);
            CreateCube("InteriorWall_Right", interior.transform, new Vector3(roomSize.x * 0.5f, roomSize.y * 0.5f, 0f),
                new Vector3(0.18f, roomSize.y, roomSize.z), facadeB, true);
            CreateCube("InteriorFrontWall_Left", interior.transform, new Vector3(-roomSize.x * 0.31f, roomSize.y * 0.5f, roomSize.z * 0.5f),
                new Vector3(roomSize.x * 0.38f, roomSize.y, 0.18f), facadeB, true);
            CreateCube("InteriorFrontWall_Right", interior.transform, new Vector3(roomSize.x * 0.31f, roomSize.y * 0.5f, roomSize.z * 0.5f),
                new Vector3(roomSize.x * 0.38f, roomSize.y, 0.18f), facadeB, true);

            CreateCube("InteriorSofa", interior.transform, new Vector3(-1.6f, 0.55f, -1.5f),
                new Vector3(2.4f, 0.75f, 0.9f), facadeC, true);
            CreateCube("InteriorTable", interior.transform, new Vector3(1.3f, 0.45f, -0.4f),
                new Vector3(1.5f, 0.12f, 1.1f), lampMaterial, true);
            CreateCube("InteriorCounter", interior.transform, new Vector3(2.7f, 0.55f, 2.0f),
                new Vector3(1.1f, 1.1f, 2.2f), facadeA, true);

            GameObject interiorLightObject = new GameObject("InteriorLight");
            interiorLightObject.transform.SetParent(interior.transform, false);
            interiorLightObject.transform.localPosition = new Vector3(0f, 2.85f, 0f);
            Light interiorLight = interiorLightObject.AddComponent<Light>();
            interiorLight.type = LightType.Point;
            interiorLight.range = 16f;
            interiorLight.intensity = 1.1f;
            interiorLight.enabled = false;

            GameObject outsideDestination = new GameObject("OutsideDestination");
            outsideDestination.transform.SetParent(building, false);
            outsideDestination.transform.localPosition = new Vector3(0f, 0.1f, size.z * 0.5f + 2.4f);

            GameObject insideDestination = new GameObject("InsideDestination");
            insideDestination.transform.SetParent(interior.transform, false);
            insideDestination.transform.localPosition = new Vector3(0f, 0.12f, 0f);

            InteriorPortal entryPortal = CreatePortalTrigger(building, "EnterInterior", new Vector3(0f, 1.05f, size.z * 0.5f + 0.25f),
                new Vector3(2.1f, 2.2f, 0.8f), insideDestination.transform, roomName);
            entryPortal.RoomLights = interior.GetComponentsInChildren<Light>();
            if (isHome)
            {
                HomeProperty property = entryPortal.gameObject.AddComponent<HomeProperty>();
                property.HomeId = roomName;
                property.DisplayName = "Дом " + (Mathf.Abs(worldPosition.x).ToString("0") + "-" + Mathf.Abs(worldPosition.z).ToString("0"));
                property.Price = homePrice;
                entryPortal.Property = property;
            }

            InteriorPortal exitPortal = CreatePortalTrigger(interior.transform, "ExitInterior", new Vector3(0f, 1.05f, roomSize.z * 0.5f - 0.55f),
                new Vector3(2.1f, 2.2f, 0.8f), outsideDestination.transform, "Street");
            exitPortal.RoomLights = interior.GetComponentsInChildren<Light>();
        }

        private InteriorPortal CreatePortalTrigger(Transform parent, string name, Vector3 localPosition, Vector3 size, Transform destination, string locationName)
        {
            GameObject trigger = new GameObject(name);
            trigger.transform.SetParent(parent, false);
            trigger.transform.localPosition = localPosition;
            BoxCollider collider = trigger.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = size;
            Rigidbody body = trigger.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            InteriorPortal portal = trigger.AddComponent<InteriorPortal>();
            portal.Destination = destination;
            portal.LocationName = locationName;
            return portal;
        }

        private Mesh BuildWindowMesh(Vector3 buildingSize, int floors)
        {
            List<CombineInstance> pieces = new List<CombineInstance>();
            int rows = Mathf.Clamp(floors, 2, 10);
            float floorStep = buildingSize.y / (rows + 0.5f);
            float halfX = buildingSize.x * 0.5f;
            float halfZ = buildingSize.z * 0.5f;

            for (int floor = 0; floor < rows; floor++)
            {
                float y = 1.7f + floor * floorStep;
                if (y > buildingSize.y - 0.5f) continue;
                for (int column = -1; column <= 1; column++)
                {
                    float x = column * (buildingSize.x * 0.27f);
                    AddWindow(pieces, new Vector3(x, y, halfZ + 0.035f), new Vector3(1.45f, 1.15f, 0.07f));
                    AddWindow(pieces, new Vector3(x, y, -halfZ - 0.035f), new Vector3(1.45f, 1.15f, 0.07f));
                    float z = column * (buildingSize.z * 0.27f);
                    AddWindow(pieces, new Vector3(halfX + 0.035f, y, z), new Vector3(0.07f, 1.15f, 1.45f));
                    AddWindow(pieces, new Vector3(-halfX - 0.035f, y, z), new Vector3(0.07f, 1.15f, 1.45f));
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "CombinedBuildingWindows";
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.CombineMeshes(pieces.ToArray(), true, true);
            return mesh;
        }

        private void AddWindow(List<CombineInstance> pieces, Vector3 position, Vector3 scale)
        {
            pieces.Add(new CombineInstance
            {
                mesh = cubeMesh,
                transform = Matrix4x4.TRS(position, Quaternion.identity, scale)
            });
        }

        private void BuildStreetFurniture(Vector3 center)
        {
            float lampOffset = RoadWidth * 0.5f + 2.5f;
            for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                Vector3 lampPosition = center + new Vector3(sx * lampOffset, 0f, sz * lampOffset);
                CreateStreetLamp(lampPosition);
            }

            CreateTree(center + new Vector3(-BlockSize * 0.34f, 0f, BlockSize * 0.34f));
            CreateTree(center + new Vector3(BlockSize * 0.34f, 0f, -BlockSize * 0.34f));
        }

        private void CreateStreetLamp(Vector3 position)
        {
            CreateCylinder("LampPost", transform, position + new Vector3(0f, 2.4f, 0f), new Vector3(0.08f, 2.4f, 0.08f), lampMaterial);
            CreateCube("LampArm", transform, position + new Vector3(0.45f, 4.65f, 0f), new Vector3(0.95f, 0.07f, 0.07f), lampMaterial, false);
            GameObject bulb = CreateCube("LampBulb", transform, position + new Vector3(0.88f, 4.58f, 0f), new Vector3(0.32f, 0.12f, 0.24f),
                bulbMaterial, false);
            Light light = bulb.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 9f;
            light.intensity = 0.65f;
            light.enabled = false;
        }

        private void CreateTree(Vector3 position)
        {
            CreateCylinder("TreeTrunk", transform, position + new Vector3(0f, 1.4f, 0f), new Vector3(0.22f, 1.4f, 0.22f), facadeA);
            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "TreeCrown";
            crown.transform.SetParent(transform, false);
            crown.transform.localPosition = position + new Vector3(0f, 3.0f, 0f);
            crown.transform.localScale = new Vector3(2.5f, 2.8f, 2.5f);
            crown.GetComponent<Renderer>().sharedMaterial = foliage;
            Collider crownCollider = crown.GetComponent<Collider>();
            if (crownCollider != null) Destroy(crownCollider);
        }

        private void BuildParkingLot(Vector3 center)
        {
            CreateCube("GarageAccessRoad", transform, center + new Vector3(21f, 0.02f, 0f), new Vector3(42f, 0.12f, RoadWidth), asphalt, false);
            CreateCube("ParkingLot", transform, center + new Vector3(0f, 0.04f, 0f), new Vector3(24f, 0.1f, 18f), asphalt, false);
            for (int i = -4; i <= 4; i++)
            {
                CreateCube("ParkingLine", transform, center + new Vector3(i * 2.2f, 0.105f, 0f),
                    new Vector3(0.08f, 0.02f, 7f), roadLine, false);
            }

            CreateCube("GarageWorkshop", transform, center + new Vector3(0f, 2.2f, 12f),
                new Vector3(18f, 4.4f, 5f), facadeB, false);
            CreateCube("GarageDoor", transform, center + new Vector3(0f, 1.6f, 9.42f),
                new Vector3(7f, 3.2f, 0.12f), lampMaterial, false);
            GameObject serviceZone = new GameObject("GarageServiceZone");
            serviceZone.transform.SetParent(transform, false);
            serviceZone.transform.localPosition = center + new Vector3(0f, 1.8f, 0f);
            BoxCollider serviceCollider = serviceZone.AddComponent<BoxCollider>();
            serviceCollider.isTrigger = true;
            serviceCollider.size = new Vector3(24f, 3.6f, 18f);
            Rigidbody serviceBody = serviceZone.AddComponent<Rigidbody>();
            serviceBody.isKinematic = true;
            serviceBody.useGravity = false;
            serviceZone.AddComponent<GarageServicePoint>();
        }

        private void BuildFuelStation(Vector3 center)
        {
            CreateCube("FuelStationAccess", transform, center + new Vector3(0f, 0.02f, BlockSize * 0.5f),
                new Vector3(12f, 0.12f, BlockSize), asphalt, false);
            CreateCube("FuelStationLot", transform, center + new Vector3(0f, 0.04f, 0f),
                new Vector3(24f, 0.12f, 18f), asphalt, false);
            CreateCube("FuelStationCanopy", transform, center + new Vector3(0f, 4.1f, 0f),
                new Vector3(18f, 0.35f, 12f), facadeB, false);
            for (int side = -1; side <= 1; side += 2)
            for (int end = -1; end <= 1; end += 2)
            {
                CreateCube("FuelCanopySupport", transform, center + new Vector3(side * 8f, 2.0f, end * 5f),
                    new Vector3(0.35f, 4f, 0.35f), lampMaterial, false);
            }
            for (int pump = -1; pump <= 1; pump++)
            {
                CreateCube("FuelPump", transform, center + new Vector3(pump * 5.2f, 1.0f, -1.5f),
                    new Vector3(0.8f, 2f, 0.8f), facadeC, false);
                CreateCube("FuelPumpScreen", transform, center + new Vector3(pump * 5.2f, 1.65f, -1.92f),
                    new Vector3(0.48f, 0.32f, 0.08f), glass, false);
            }

            GameObject trigger = new GameObject("FuelStationServiceZone");
            trigger.transform.SetParent(transform, false);
            trigger.transform.localPosition = center + new Vector3(0f, 2f, 0f);
            BoxCollider collider = trigger.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(24f, 4f, 18f);
            Rigidbody body = trigger.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            trigger.AddComponent<FuelStation>();
        }

        private void BuildDriftArena()
        {
            CreateCube("DriftArenaAccess", transform, new Vector3(0f, 0.02f, -60f),
                new Vector3(RoadWidth, 0.12f, 38f), asphalt, false);
            CreateCube("DriftArena", transform, new Vector3(0f, 0.04f, -82f),
                new Vector3(68f, 0.12f, 28f), asphalt, false);
            for (int i = -3; i <= 3; i++)
            {
                CreateCube("DriftArenaMarking", transform, new Vector3(i * 8f, 0.11f, -82f),
                    new Vector3(0.08f, 0.02f, 22f), roadLine, false);
            }

            GameObject trigger = new GameObject("DriftEventZone");
            trigger.transform.SetParent(transform, false);
            trigger.transform.localPosition = new Vector3(0f, 2f, -82f);
            BoxCollider collider = trigger.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(68f, 4f, 28f);
            Rigidbody body = trigger.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            trigger.AddComponent<DriftEventZone>();
        }

        private void BuildDragStrip()
        {
            CreateCube("DragStripAccess", transform, new Vector3(63f, 0.02f, 0f),
                new Vector3(42f, 0.12f, RoadWidth), asphalt, false);
            CreateCube("DragStrip", transform, new Vector3(84f, 0.04f, 0f),
                new Vector3(18f, 0.12f, 82f), asphalt, false);
            for (int i = -4; i <= 4; i++)
            {
                CreateCube("DragStripLine", transform, new Vector3(84f + i * 1.8f, 0.11f, 0f),
                    new Vector3(0.07f, 0.02f, 78f), roadLine, false);
            }

            CreateEventTrigger("DragRaceStart", new Vector3(84f, 2f, -35f), new Vector3(18f, 4f, 3f)).AddComponent<DragRaceEvent>();
            CreateEventTrigger("DragRaceFinish", new Vector3(84f, 2f, 35f), new Vector3(18f, 4f, 3f)).AddComponent<DragRaceFinish>();
        }

        private GameObject CreateEventTrigger(string name, Vector3 position, Vector3 size)
        {
            GameObject trigger = new GameObject(name);
            trigger.transform.SetParent(transform, false);
            trigger.transform.localPosition = position;
            BoxCollider collider = trigger.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = size;
            Rigidbody body = trigger.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            return trigger;
        }

        private void BuildWaterfront(Vector3 center)
        {
            CreateCube("Waterfront", transform, center + new Vector3(0f, -0.15f, 0f),
                new Vector3(BlocksPerSide * BlockSize * 1.2f, 0.2f, 18f),
                MakeMaterial(new Color(0.035f, 0.22f, 0.29f), 0.55f, 0.8f), false);
            CreateCube("WaterfrontPromenade", transform, center + new Vector3(0f, 0.08f, -10f),
                new Vector3(BlocksPerSide * BlockSize * 1.2f, 0.25f, 3f), sidewalk, false);
            GameObject meetTrigger = new GameObject("CarMeetZone");
            meetTrigger.transform.SetParent(transform, false);
            meetTrigger.transform.localPosition = center + new Vector3(0f, 2f, -10f);
            BoxCollider meetCollider = meetTrigger.AddComponent<BoxCollider>();
            meetCollider.isTrigger = true;
            meetCollider.size = new Vector3(BlocksPerSide * BlockSize * 1.2f, 4f, 4f);
            Rigidbody meetBody = meetTrigger.AddComponent<Rigidbody>();
            meetBody.isKinematic = true;
            meetBody.useGravity = false;
            meetTrigger.AddComponent<CarMeetZone>();
        }

        private GameObject CreateCube(string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool addCollider)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            if (!addCollider)
            {
                Collider collider = go.GetComponent<Collider>();
                if (collider != null) Destroy(collider);
            }
            return go;
        }

        private GameObject CreateCylinder(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return go;
        }

        private Material MakeMaterial(Color color, float metallic, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }
    }
}