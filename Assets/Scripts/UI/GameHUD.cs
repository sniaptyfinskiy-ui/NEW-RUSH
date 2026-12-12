using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using NeonRush.InputSystem;
using NeonRush.Vehicles;
using NeonRush.Core;
using NeonRush.Systems;
using NeonRush.Player;
using NeonRush.CameraSystem;

namespace NeonRush.UI
{
    public sealed class GameHUD : MonoBehaviour
    {
        private Text speedText;
        private Text gearText;
        private Text rpmText;
        private Text fuelText;
        private Text cashText;
        private Text statusText;
        private Text wantedText;
        private Text interactionText;
        private Text eventText;
        private VehicleController car;
        private PlayerController player;
        private GameObject pausePanel;
        private GameObject mapPanel;
        private GameObject garagePanel;
        private GameObject tuningPanel;
        private Text engineUpgradeText;
        private Text tireUpgradeText;
        private Text suspensionUpgradeText;
        private Text paintUpgradeText;
        private Text weatherButtonText;
        private RectTransform mapMarker;
        private Text[] vehicleActionTexts;
        private RectTransform vehicleMapMarker;
        private RectTransform waypointMapMarker;
        private Text navigationText;
        private CanvasGroup drivingControls;
        private bool paused;

        public void Initialize(VehicleController vehicle)
        {
            car = vehicle;
            player = FindObjectOfType<PlayerController>();

            GameObject canvasObject = new GameObject("HUD_Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventObject = new GameObject("EventSystem");
                eventObject.AddComponent<EventSystem>();
                eventObject.AddComponent<StandaloneInputModule>();
            }

            speedText = MakeText(canvas.transform, "000 km/h", new Vector2(0.86f, 0.91f), new Vector2(280, 76), 42, TextAnchor.MiddleRight);
            gearText = MakeText(canvas.transform, "D1", new Vector2(0.86f, 0.84f), new Vector2(100, 46), 25, TextAnchor.MiddleRight);
            rpmText = MakeText(canvas.transform, "RPM 0850", new Vector2(0.86f, 0.80f), new Vector2(220, 38), 18, TextAnchor.MiddleRight);
            fuelText = MakeText(canvas.transform, "FUEL 55 L", new Vector2(0.86f, 0.76f), new Vector2(220, 36), 17, TextAnchor.MiddleRight);
            cashText = MakeText(canvas.transform, "₽ 25 000", new Vector2(0.87f, 0.97f), new Vector2(260, 38), 18, TextAnchor.MiddleRight);
            statusText = MakeText(canvas.transform, "NEON RUSH  •  OFFLINE", new Vector2(0.5f, 0.97f), new Vector2(420, 38), 16, TextAnchor.MiddleCenter);
            wantedText = MakeText(canvas.transform, "", new Vector2(0.5f, 0.91f), new Vector2(300, 42), 22, TextAnchor.MiddleCenter);
            interactionText = MakeText(canvas.transform, "", new Vector2(0.5f, 0.29f), new Vector2(560, 56), 20, TextAnchor.MiddleCenter);
            eventText = MakeText(canvas.transform, "", new Vector2(0.5f, 0.87f), new Vector2(700, 42), 18, TextAnchor.MiddleCenter);
            navigationText = MakeText(canvas.transform, "", new Vector2(0.5f, 0.81f), new Vector2(420, 34), 16, TextAnchor.MiddleCenter);

            GameObject controlsRoot = new GameObject("DrivingControls");
            RectTransform controlsRect = controlsRoot.AddComponent<RectTransform>();
            controlsRect.SetParent(canvas.transform, false);
            controlsRect.anchorMin = Vector2.zero;
            controlsRect.anchorMax = Vector2.one;
            controlsRect.offsetMin = Vector2.zero;
            controlsRect.offsetMax = Vector2.zero;
            Transform controls = controlsRoot.transform;
            drivingControls = controlsRoot.AddComponent<CanvasGroup>();

            MakeTouchButton(controls, "◀", TouchAction.Left, new Vector2(0.10f, 0.18f), new Vector2(118, 100));
            MakeTouchButton(controls, "▶", TouchAction.Right, new Vector2(0.23f, 0.18f), new Vector2(118, 100));
            MakeTouchButton(controls, "GAS", TouchAction.Throttle, new Vector2(0.91f, 0.22f), new Vector2(142, 116));
            MakeTouchButton(controls, "BRAKE", TouchAction.Brake, new Vector2(0.77f, 0.18f), new Vector2(126, 96));
            MakeTouchButton(controls, "HANDBRAKE", TouchAction.Handbrake, new Vector2(0.63f, 0.14f), new Vector2(145, 78));
            MakeTouchButton(controls, "ENTER", TouchAction.Interact, new Vector2(0.48f, 0.13f), new Vector2(150, 76));
            MakeTouchButton(controls, "CAM", TouchAction.Camera, new Vector2(0.92f, 0.82f), new Vector2(112, 72));
            MakeTouchButton(controls, "LIGHTS", TouchAction.Lights, new Vector2(0.80f, 0.82f), new Vector2(124, 72));
            MakeTouchButton(controls, "PHOTO", TouchAction.Photo, new Vector2(0.66f, 0.82f), new Vector2(124, 72));
            MakeTouchButton(controls, "CAPTURE", TouchAction.Capture, new Vector2(0.51f, 0.82f), new Vector2(132, 72));
            MakeTouchButton(controls, "MAP", TouchAction.Map, new Vector2(0.22f, 0.91f), new Vector2(112, 64));
            MakeTouchButton(controls, "MENU", TouchAction.Menu, new Vector2(0.08f, 0.91f), new Vector2(120, 64));

            BuildPausePanel(canvas.transform);
            BuildMapPanel(canvas.transform);
            BuildGaragePanel(canvas.transform);
            BuildTuningPanel(canvas.transform);
        }

        private void Update()
        {
            if (VehicleSpawner.Instance != null && VehicleSpawner.Instance.Current != null)
                car = VehicleSpawner.Instance.Current;
            if (car != null)
            {
                speedText.text = Mathf.RoundToInt(car.SpeedKmh).ToString("000") + " km/h";
                gearText.text = car.CurrentGear < 0 ? "R" : "D" + car.CurrentGear;
                rpmText.text = "RPM " + Mathf.RoundToInt(car.EngineRPM).ToString("0000");
                FuelSystem fuel = car.GetComponent<FuelSystem>();
                if (fuel != null)
                {
                    fuelText.text = "FUEL " + fuel.FuelLitres.ToString("0.0") + " L";
                    fuelText.color = fuel.FuelPercent < 0.15f ? new Color(1f, 0.3f, 0.2f) : Color.white;
                }
            }
            cashText.text = "₽ " + SaveSystem.Cash.ToString("N0");
            if (weatherButtonText != null && WeatherController.Instance != null)
                weatherButtonText.text = WeatherController.Instance.Rain ? "ПОГОДА: ДОЖДЬ" : "ПОГОДА: ЯСНО";
            int stars = WantedSystem.Instance != null ? WantedSystem.Instance.Stars : 0;
            wantedText.text = stars > 0 ? "РОЗЫСК  " + new string('★', stars) : "";
            wantedText.color = new Color(1f, 0.22f, 0.18f);
            interactionText.text = player != null ? player.InteractionHint : "";
            if (DragRaceEvent.IsRacing || Time.unscaledTime < DragRaceEvent.StatusUntil)
                eventText.text = DragRaceEvent.Status;
            else if (Time.unscaledTime < DriftEventZone.StatusUntil)
                eventText.text = DriftEventZone.Status;
            else if (Time.unscaledTime < CarMeetZone.StatusUntil)
                eventText.text = CarMeetZone.Status;
            else
                eventText.text = "";

            UpdateNavigationText();

            if (MobileInput.MenuPressed)
            {
                MobileInput.MenuPressed = false;
                SetPaused(!paused);
            }
            if (MobileInput.MapPressed)
            {
                MobileInput.MapPressed = false;
                mapPanel.SetActive(!mapPanel.activeSelf);
            }
            if (Input.GetKeyDown(KeyCode.M)) mapPanel.SetActive(!mapPanel.activeSelf);
            if (MobileInput.PhotoPressed)
            {
                MobileInput.PhotoPressed = false;
                PhotoModeController.Toggle();
                drivingControls.alpha = PhotoModeController.IsActive ? 0.45f : 1f;
                statusText.text = PhotoModeController.IsActive ? "PHOTO MODE  •  DRAG TO ORBIT  •  CAPTURE / PHOTO" : "NEON RUSH  •  OFFLINE";
            }
            if (MobileInput.LightsPressed)
            {
                MobileInput.LightsPressed = false;
                VehicleLightsController lights = car != null ? car.GetComponent<VehicleLightsController>() : null;
                if (lights != null) lights.ToggleLights();
            }
            if (MobileInput.CapturePressed)
            {
                MobileInput.CapturePressed = false;
                if (PhotoModeController.IsActive)
                {
                    PhotoModeController.CaptureScreenshot();
                    statusText.text = "СНИМОК СОХРАНЁН В ПАПКУ ПРИЛОЖЕНИЯ";
                }
            }
            if (Input.GetKeyDown(KeyCode.Escape)) SetPaused(!paused);
            UpdateMapMarker();
        }

        private void BuildPausePanel(Transform parent)
        {
            pausePanel = CreatePanel(parent, "PausePanel", new Vector2(0.5f, 0.5f), new Vector2(560, 780), new Color(0.025f, 0.04f, 0.065f, 0.96f));
            MakeText(pausePanel.transform, "NEON RUSH", new Vector2(0.5f, 0.92f), new Vector2(480, 62), 34, TextAnchor.MiddleCenter);
            MakeText(pausePanel.transform, "ПАУЗА", new Vector2(0.5f, 0.84f), new Vector2(420, 42), 21, TextAnchor.MiddleCenter);
            MakeActionButton(pausePanel.transform, "ПРОДОЛЖИТЬ", new Vector2(0.5f, 0.70f), Resume);
            MakeActionButton(pausePanel.transform, "ГАРАЖ", new Vector2(0.5f, 0.59f), OpenGarage);
            MakeActionButton(pausePanel.transform, "КАЧЕСТВО ГРАФИКИ", new Vector2(0.5f, 0.48f), CycleGraphics);
            MakeActionButton(pausePanel.transform, "РАЗРЕШЕНИЕ", new Vector2(0.5f, 0.37f), CycleResolution);
            MakeActionButton(pausePanel.transform, "ЗВУК", new Vector2(0.5f, 0.26f), ToggleEffects);
            weatherButtonText = MakeActionButton(pausePanel.transform, "ПОГОДА: ЯСНО", new Vector2(0.5f, 0.15f), CycleWeather);
            MakeActionButton(pausePanel.transform, "СОХРАНИТЬ ИГРУ", new Vector2(0.5f, 0.04f), SaveGame);
            pausePanel.SetActive(false);
        }

        private void BuildMapPanel(Transform parent)
        {
            mapPanel = CreatePanel(parent, "CityMapPanel", new Vector2(0.5f, 0.5f), new Vector2(700, 620), new Color(0.025f, 0.045f, 0.06f, 0.94f));
            MakeText(mapPanel.transform, "КАРТА ГОРОДА  •  НАЖМИТЕ ДЛЯ ЦЕЛИ", new Vector2(0.5f, 0.92f), new Vector2(620, 54), 25, TextAnchor.MiddleCenter);
            GameObject map = new GameObject("MapGrid");
            map.transform.SetParent(mapPanel.transform, false);
            RectTransform mapRect = map.AddComponent<RectTransform>();
            mapRect.anchorMin = mapRect.anchorMax = new Vector2(0.5f, 0.49f);
            mapRect.sizeDelta = new Vector2(560, 460);
            Image background = map.AddComponent<Image>();
            background.color = new Color(0.08f, 0.12f, 0.15f, 1f);
            MapClickHandler mapClickHandler = map.AddComponent<MapClickHandler>();
            mapClickHandler.MapRect = mapRect;
            mapClickHandler.OnMapClicked += SetWaypointFromMap;
            MakeMapRoad(mapRect, true, -42f);
            MakeMapRoad(mapRect, true, 0f);
            MakeMapRoad(mapRect, true, 42f);
            MakeMapRoad(mapRect, false, -42f);
            MakeMapRoad(mapRect, false, 0f);
            MakeMapRoad(mapRect, false, 42f);

            AddMapMarker(mapRect, "ГАРАЖ", new Vector3(-84f, 0f, 0f), new Color(0.15f, 0.72f, 1f));
            AddMapMarker(mapRect, "АЗС", new Vector3(-84f, 0f, -42f), new Color(1f, 0.7f, 0.12f));
            AddMapMarker(mapRect, "ДРИФТ", new Vector3(0f, 0f, -82f), new Color(0.9f, 0.22f, 0.82f));
            AddMapMarker(mapRect, "ДРЭГ", new Vector3(84f, 0f, 0f), new Color(1f, 0.28f, 0.2f));
            AddMapMarker(mapRect, "АВТОСЛЁТ", new Vector3(0f, 0f, 72f), new Color(0.25f, 0.92f, 0.58f));
            GameObject marker = new GameObject("PlayerMapMarker");
            marker.transform.SetParent(mapRect, false);
            mapMarker = marker.AddComponent<RectTransform>();
            mapMarker.sizeDelta = new Vector2(22, 22);
            Image markerImage = marker.AddComponent<Image>();
            markerImage.color = new Color(0.1f, 0.85f, 1f, 1f);
            markerImage.raycastTarget = false;

            GameObject vehicleMarker = new GameObject("OwnedVehicleMapMarker");
            vehicleMarker.transform.SetParent(mapRect, false);
            vehicleMapMarker = vehicleMarker.AddComponent<RectTransform>();
            vehicleMapMarker.sizeDelta = new Vector2(16f, 16f);
            Image vehicleMarkerImage = vehicleMarker.AddComponent<Image>();
            vehicleMarkerImage.color = new Color(1f, 0.72f, 0.12f, 1f);
            vehicleMarkerImage.raycastTarget = false;

            GameObject waypointMarker = new GameObject("WaypointMapMarker");
            waypointMarker.transform.SetParent(mapRect, false);
            waypointMapMarker = waypointMarker.AddComponent<RectTransform>();
            waypointMapMarker.sizeDelta = new Vector2(20f, 20f);
            Image waypointImage = waypointMarker.AddComponent<Image>();
            waypointImage.color = new Color(1f, 0.22f, 0.14f, 1f);
            waypointImage.raycastTarget = false;
            waypointMapMarker.gameObject.SetActive(MapWaypoint.IsSet);

            MakeText(mapPanel.transform, "ГОЛУБОЙ — ИГРОК  /  ЖЁЛТЫЙ — АВТО  /  КРАСНЫЙ — ЦЕЛЬ", new Vector2(0.5f, 0.16f), new Vector2(560, 42), 15, TextAnchor.MiddleCenter);
            MakeCompactActionButton(mapPanel.transform, "СБРОСИТЬ ЦЕЛЬ", new Vector2(0.28f, 0.08f), ClearWaypoint);
            MakeCompactActionButton(mapPanel.transform, "ЗАКРЫТЬ", new Vector2(0.72f, 0.08f), () => mapPanel.SetActive(false));
            mapPanel.SetActive(false);
        }

        private void SetWaypointFromMap(Vector2 localPoint)
        {
            Vector3 target = new Vector3(
                Mathf.Clamp(localPoint.x / 2.2f, -100f, 100f),
                0f,
                Mathf.Clamp(localPoint.y / 2.2f, -90f, 90f));
            MapWaypoint.Set(target);
            if (mapPanel != null) mapPanel.SetActive(false);
            if (statusText != null) statusText.text = "ЦЕЛЬ УСТАНОВЛЕНА";
        }

        private void ClearWaypoint()
        {
            if (!MapWaypoint.IsSet) return;
            MapWaypoint.Clear();
            if (statusText != null) statusText.text = "ЦЕЛЬ СБРОШЕНА";
        }

        private void UpdateNavigationText()
        {
            if (navigationText == null) return;
            if (!MapWaypoint.IsSet || player == null)
            {
                navigationText.text = "";
                return;
            }

            Vector3 currentPosition = player.IsDriving && player.CurrentVehicle != null
                ? player.CurrentVehicle.transform.position
                : player.transform.position;
            Vector3 delta = MapWaypoint.Position - currentPosition;
            delta.y = 0f;
            navigationText.text = "ЦЕЛЬ  •  " + delta.magnitude.ToString("0") + " м";
        }

        private void MakeMapRoad(RectTransform parent, bool vertical, float worldCoordinate)
        {
            GameObject road = new GameObject("MapRoad");
            road.transform.SetParent(parent, false);
            RectTransform rect = road.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = vertical
                ? new Vector2(worldCoordinate * 2.2f, 0f)
                : new Vector2(0f, worldCoordinate * 2.2f);
            rect.sizeDelta = vertical ? new Vector2(12, 460) : new Vector2(560, 12);
            Image image = road.AddComponent<Image>();
            image.color = new Color(0.28f, 0.34f, 0.38f, 1f);
            image.raycastTarget = false;
        }

        private void AddMapMarker(RectTransform parent, string label, Vector3 worldPosition, Color color)
        {
            GameObject marker = new GameObject("MapMarker_" + label);
            marker.transform.SetParent(parent, false);
            RectTransform rect = marker.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(worldPosition.x * 2.2f, worldPosition.z * 2.2f);
            rect.sizeDelta = new Vector2(18f, 18f);
            Image image = marker.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            MakeText(marker.transform, label, new Vector2(0.5f, 1.2f), new Vector2(120f, 24f), 13, TextAnchor.MiddleCenter);
        }

        private void UpdateMapMarker()
        {
            if (mapMarker == null || player == null) return;
            Vector3 position = player.IsDriving && player.CurrentVehicle != null
                ? player.CurrentVehicle.transform.position : player.transform.position;
            mapMarker.anchoredPosition = new Vector2(Mathf.Clamp(position.x * 2.2f, -250f, 250f), Mathf.Clamp(position.z * 2.2f, -205f, 205f));

            VehicleController ownedVehicle = VehicleSpawner.Instance != null ? VehicleSpawner.Instance.Current : null;
            if (waypointMapMarker != null)
            {
                bool hasWaypoint = MapWaypoint.IsSet;
                waypointMapMarker.gameObject.SetActive(hasWaypoint);
                if (hasWaypoint)
                {
                    Vector3 target = MapWaypoint.Position;
                    waypointMapMarker.anchoredPosition = new Vector2(
                        Mathf.Clamp(target.x * 2.2f, -250f, 250f),
                        Mathf.Clamp(target.z * 2.2f, -205f, 205f));
                }
            }
            if (vehicleMapMarker != null)
            {
                vehicleMapMarker.gameObject.SetActive(ownedVehicle != null);
                if (ownedVehicle != null)
                {
                    Vector3 carPosition = ownedVehicle.transform.position;
                    vehicleMapMarker.anchoredPosition = new Vector2(
                        Mathf.Clamp(carPosition.x * 2.2f, -250f, 250f),
                        Mathf.Clamp(carPosition.z * 2.2f, -205f, 205f));
                }
            }
        }

        private void BuildGaragePanel(Transform parent)
        {
            garagePanel = CreatePanel(parent, "GaragePanel", new Vector2(0.5f, 0.5f), new Vector2(700, 720), new Color(0.025f, 0.04f, 0.065f, 0.97f));
            MakeText(garagePanel.transform, "ГАРАЖ  /  АВТОПАРК", new Vector2(0.5f, 0.92f), new Vector2(620, 60), 30, TextAnchor.MiddleCenter);
            VehicleDefinition[] vehicles = VehicleCatalog.All;
            vehicleActionTexts = new Text[vehicles.Length];
            float firstAnchor = 0.80f;
            float lastAnchor = 0.30f;
            float anchorStep = vehicles.Length > 1 ? (firstAnchor - lastAnchor) / (vehicles.Length - 1) : 0f;

            for (int i = 0; i < vehicles.Length; i++)
            {
                VehicleDefinition definition = vehicles[i];
                string id = definition.Id;
                float anchor = firstAnchor - anchorStep * i;
                vehicleActionTexts[i] = MakeActionButton(garagePanel.transform, GetVehicleActionLabel(definition),
                    new Vector2(0.5f, anchor), () => PurchaseAndSelectVehicle(id));
            }

            MakeActionButton(garagePanel.transform, "ТЮНИНГ", new Vector2(0.5f, 0.17f), OpenTuning);
            MakeActionButton(garagePanel.transform, "НАЗАД", new Vector2(0.5f, 0.07f), CloseGarage);
            RefreshGarageLabels();
            garagePanel.SetActive(false);
        }

        private string GetVehicleActionLabel(VehicleDefinition definition)
        {
            bool owned = SaveSystem.OwnsVehicle(definition.Id);
            bool selected = SaveSystem.Current.selectedVehicle == definition.Id;
            string action = selected ? "ВЫБРАНО" : owned ? "ВЫБРАТЬ" : "КУПИТЬ ₽" + definition.Price.ToString("N0");
            return definition.DisplayName + "  /  " + action;
        }

        private void RefreshGarageLabels()
        {
            if (vehicleActionTexts == null) return;
            VehicleDefinition[] vehicles = VehicleCatalog.All;
            int count = Mathf.Min(vehicleActionTexts.Length, vehicles.Length);
            for (int i = 0; i < count; i++)
            {
                if (vehicleActionTexts[i] != null)
                    vehicleActionTexts[i].text = GetVehicleActionLabel(vehicles[i]);
            }
        }

        private void BuildTuningPanel(Transform parent)
        {
            tuningPanel = CreatePanel(parent, "TuningPanel", new Vector2(0.5f, 0.5f), new Vector2(700, 700), new Color(0.025f, 0.04f, 0.065f, 0.97f));
            MakeText(tuningPanel.transform, "ТЮНИНГ АВТОМОБИЛЯ", new Vector2(0.5f, 0.91f), new Vector2(620, 60), 30, TextAnchor.MiddleCenter);
            engineUpgradeText = MakeActionButton(tuningPanel.transform, "", new Vector2(0.5f, 0.72f), UpgradeEngine);
            tireUpgradeText = MakeActionButton(tuningPanel.transform, "", new Vector2(0.5f, 0.55f), UpgradeTires);
            suspensionUpgradeText = MakeActionButton(tuningPanel.transform, "", new Vector2(0.5f, 0.38f), UpgradeSuspension);
            paintUpgradeText = MakeActionButton(tuningPanel.transform, "", new Vector2(0.5f, 0.21f), ChangePaint);
            MakeActionButton(tuningPanel.transform, "НАЗАД", new Vector2(0.5f, 0.07f), BackFromTuning);
            tuningPanel.SetActive(false);
            RefreshTuningLabels();
        }

        private void RefreshTuningLabels()
        {
            if (engineUpgradeText != null)
                engineUpgradeText.text = "ДВИГАТЕЛЬ  " + VehicleUpgradeService.EngineLevel + "/3  •  ₽" + VehicleUpgradeService.EngineCost.ToString("N0");
            if (tireUpgradeText != null)
                tireUpgradeText.text = "ШИНЫ  " + VehicleUpgradeService.TireLevel + "/3  •  ₽" + VehicleUpgradeService.TireCost.ToString("N0");
            if (suspensionUpgradeText != null)
                suspensionUpgradeText.text = "ПОДВЕСКА  " + VehicleUpgradeService.SuspensionLevel + "/3  •  ₽" + VehicleUpgradeService.SuspensionCost.ToString("N0");
            if (paintUpgradeText != null)
                paintUpgradeText.text = "ЦВЕТ КУЗОВА  •  ₽" + VehicleUpgradeService.PaintCost.ToString("N0");
        }

        private void OpenTuning()
        {
            garagePanel.SetActive(false);
            tuningPanel.SetActive(true);
            RefreshTuningLabels();
        }

        private void BackFromTuning()
        {
            tuningPanel.SetActive(false);
            garagePanel.SetActive(true);
            RefreshGarageLabels();
        }

        private void ApplyTuning()
        {
            if (VehicleSpawner.Instance != null && VehicleSpawner.Instance.Current != null)
            {
                VehicleUpgradeService.Apply(VehicleSpawner.Instance.Current);
                car = VehicleSpawner.Instance.Current;
            }
        }

        private void UpgradeEngine()
        {
            if (!VehicleUpgradeService.UpgradeEngine()) statusText.text = "НЕДОСТАТОЧНО СРЕДСТВ ИЛИ МАКСИМАЛЬНЫЙ УРОВЕНЬ";
            else { ApplyTuning(); RefreshTuningLabels(); }
        }

        private void UpgradeTires()
        {
            if (!VehicleUpgradeService.UpgradeTires()) statusText.text = "НЕДОСТАТОЧНО СРЕДСТВ ИЛИ МАКСИМАЛЬНЫЙ УРОВЕНЬ";
            else { ApplyTuning(); RefreshTuningLabels(); }
        }

        private void UpgradeSuspension()
        {
            if (!VehicleUpgradeService.UpgradeSuspension()) statusText.text = "НЕДОСТАТОЧНО СРЕДСТВ ИЛИ МАКСИМАЛЬНЫЙ УРОВЕНЬ";
            else { ApplyTuning(); RefreshTuningLabels(); }
        }

        private void ChangePaint()
        {
            if (!VehicleUpgradeService.ChangePaint()) statusText.text = "НЕДОСТАТОЧНО СРЕДСТВ";
            else { ApplyTuning(); RefreshTuningLabels(); }
        }

        private void OpenGarage()
        {
            paused = false;
            pausePanel.SetActive(false);
            tuningPanel.SetActive(false);
            garagePanel.SetActive(true);
            RefreshGarageLabels();
            drivingControls.alpha = 0f;
            drivingControls.interactable = false;
            drivingControls.blocksRaycasts = false;
            Time.timeScale = 0f;
            AudioListener.pause = true;
        }

        private void CloseGarage()
        {
            garagePanel.SetActive(false);
            tuningPanel.SetActive(false);
            SetPaused(false);
        }

        private void PurchaseAndSelectVehicle(string id)
        {
            if (!GarageService.PurchaseVehicle(id))
            {
                statusText.text = "НЕДОСТАТОЧНО СРЕДСТВ";
                return;
            }
            GarageService.SelectVehicle(id);
            if (VehicleSpawner.Instance != null) VehicleSpawner.Instance.SpawnSelectedVehicle();
            if (VehicleSpawner.Instance != null) car = VehicleSpawner.Instance.Current;
            RefreshGarageLabels();
            CloseGarage();
        }

        private void SetPaused(bool value)
        {
            if (value)
            {
                PhotoModeController.SetActive(false);
                garagePanel.SetActive(false);
                tuningPanel.SetActive(false);
            }
            paused = value;
            pausePanel.SetActive(paused);
            if (paused) mapPanel.SetActive(false);
            drivingControls.alpha = paused ? 0f : 1f;
            drivingControls.interactable = !paused;
            drivingControls.blocksRaycasts = !paused;
            Time.timeScale = paused ? 0f : 1f;
            AudioListener.pause = paused;
        }

        private void Resume() => SetPaused(false);

        private void CycleGraphics()
        {
            int count = QualitySettings.names.Length;
            if (count == 0) return;
            GraphicsOptions.QualityLevel = (GraphicsOptions.QualityLevel + 1) % count;
        }

        private void CycleResolution()
        {
            float current = GraphicsOptions.ResolutionScale;
            GraphicsOptions.ResolutionScale = current > 0.92f ? 0.82f : current > 0.72f ? 0.68f : 1f;
        }

        private void ToggleEffects()
        {
            AudioOptions.EffectsVolume = AudioOptions.EffectsVolume > 0.1f ? 0f : 1f;
            AudioOptions.Apply(null);
        }

        private void CycleWeather()
        {
            if (WeatherController.Instance != null)
                WeatherController.Instance.SetRain(!WeatherController.Instance.Rain);
        }

        private void SaveGame()
        {
            ProjectStatus status = FindObjectOfType<ProjectStatus>();
            if (status != null) status.SaveCurrentState();
            else SaveSystem.Save();
            statusText.text = "ИГРА СОХРАНЕНА";
        }

        private GameObject CreatePanel(Transform parent, string name, Vector2 anchor, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            Image image = panel.AddComponent<Image>();
            image.color = color;
            return panel;
        }

        private Text MakeText(Transform parent, string value, Vector2 anchor, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject go = new GameObject("HUD_Text");
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            Text text = go.AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private void MakeTouchButton(Transform parent, string label, TouchAction action, Vector2 anchor, Vector2 size)
        {
            GameObject go = new GameObject("Touch_" + action);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            Image image = go.AddComponent<Image>();
            image.color = new Color(0.025f, 0.06f, 0.09f, 0.68f);
            go.AddComponent<TouchButton>().Action = action;
            Text text = MakeText(go.transform, label, new Vector2(0.5f, 0.5f), size, 17, TextAnchor.MiddleCenter);
            text.raycastTarget = false;
        }

        private Text MakeCompactActionButton(Transform parent, string label, Vector2 anchor, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject("Action_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(260f, 58f);
            Image image = go.AddComponent<Image>();
            image.color = new Color(0.08f, 0.28f, 0.38f, 0.95f);
            Button button = go.AddComponent<Button>();
            button.onClick.AddListener(action);
            Text text = MakeText(go.transform, label, new Vector2(0.5f, 0.5f), new Vector2(244f, 54f), 16, TextAnchor.MiddleCenter);
            text.raycastTarget = false;
            return text;
        }

        private Text MakeActionButton(Transform parent, string label, Vector2 anchor, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject("Action_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(420, 66);
            Image image = go.AddComponent<Image>();
            image.color = new Color(0.08f, 0.28f, 0.38f, 0.95f);
            Button button = go.AddComponent<Button>();
            button.onClick.AddListener(action);
            Text text = MakeText(go.transform, label, new Vector2(0.5f, 0.5f), new Vector2(400, 60), 19, TextAnchor.MiddleCenter);
            text.raycastTarget = false;
            return text;
        }
    }
}