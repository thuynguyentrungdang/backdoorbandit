using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DoorBreach.Patches;
using BepInEx;
using DoorBreach.Models;
using EFT.Communications;
using Newtonsoft.Json;
using SPT.Common.Http;

namespace DoorBreach
{
    [BepInPlugin("com.dvize.BackdoorBandit", "dvize.BackdoorBandit", ModInfo.Version)]
    public class DoorBreachPlugin : BaseUnityPlugin
    {
        public static bool PlebMode;
        public static bool SemiPlebMode;
        public static bool BreachingRoundsOpenMetalDoors;
        public static bool OpenLootableContainers;
        public static bool OpenCarDoors;
        public static int MinHitPoints;
        public static int MaxHitPoints;
        public static int explosiveTimerInSec;
        public static bool explosionDoesDamage;
        public static int explosionRadius;
        public static int explosionDamage;
        
        public static ModConfig ModConfig { get; set; }
        public static bool FikaInstalled { get; private set; }

        public enum GameObjectType
        {
            Door,
            Container,
            Trunk
        }

        private async void Awake()
        {
            ModConfig = await LoadFromServer();

            if (ModConfig == null)
            {
                Logger.LogError("BackdoorBandit: no server config loaded - patches NOT installed, mod inactive this session. " +
                                "Check the SPT server log for BackdoorBanditServer errors, then restart server and game.");
                return;
            }

            // Only an explicit JSON null reaches the client (a missing key fails server load); a null list would throw later in DoorBreachComponent.Awake
            // (no Hitpoints added -> nothing breachable, even in plebMode).
            ModConfig.ShotgunList = EnsureList(ModConfig.ShotgunList, "shotgunList");
            ModConfig.GrenadeLauncherList = EnsureList(ModConfig.GrenadeLauncherList, "grenadeLauncherList");
            ModConfig.MeleeWeaponList = EnsureList(ModConfig.MeleeWeaponList, "meleeWeaponList");
            ModConfig.OtherWeaponList = EnsureList(ModConfig.OtherWeaponList, "otherWeaponList");
            ModConfig.BlacklistedRooms = EnsureList(ModConfig.BlacklistedRooms, "blacklistedRooms");
            ModConfig.WhitelistedRounds = EnsureList(ModConfig.WhitelistedRounds, "whitelistedRounds");
            if (ModConfig.ModExplosionStats == null)
            {
                Logger.LogWarning("BackdoorBandit: config key 'explosionStat' missing/null - using defaults (no explosion damage).");
                ModConfig.ModExplosionStats = new ModConfig.ExplosionStats();
            }

            PlebMode = ModConfig.PlebMode;

            SemiPlebMode = ModConfig.SemiPlebMode;

            BreachingRoundsOpenMetalDoors = ModConfig.BreachingRoundsOpenMetalDoors;

            OpenLootableContainers = ModConfig.OpenLootableContainers;

            OpenCarDoors = ModConfig.OpenCarDoors;

            MinHitPoints = ModConfig.MinHitPoints;

            MaxHitPoints = ModConfig.MaxHitPoints;

            explosiveTimerInSec = ModConfig.ExplosiveTimerInSec;

            explosionDoesDamage = ModConfig.ModExplosionStats.ExplosionDoesDamage;

            explosionRadius = ModConfig.ModExplosionStats.ExplosionRadius;

            explosionDamage = ModConfig.ModExplosionStats.ExplosionDamage;

            // Read once per game launch: config edits need SPT server AND game restart.
            Logger.LogInfo($"BackdoorBandit: config loaded - plebMode={PlebMode}, semiPlebMode={SemiPlebMode}, " +
                           $"breachingRoundsOpenMetalDoors={BreachingRoundsOpenMetalDoors}, openLootableContainers={OpenLootableContainers}, " +
                           $"openCarDoors={OpenCarDoors}, minHitPoints={MinHitPoints}, maxHitPoints={MaxHitPoints}, " +
                           $"explosiveTimerInSec={explosiveTimerInSec}, explosionDoesDamage={explosionDoesDamage}, " +
                           $"explosionRadius={explosionRadius}, explosionDamage={explosionDamage}");

            new ApplyHit().Enable();
            new ActionMenuDoorPatch().Enable();
            new ActionMenuKeyCardPatch().Enable();
            new PerfectCullingNullRefPatch().Enable();
            new OnGameStartedPatch().Enable();
        }
        
        private async Task<ModConfig> LoadFromServer()
        {
            try
            {
                string payload = await RequestHandler.GetJsonAsync("/backdoorbandit/load");

                ModConfig config = JsonConvert.DeserializeObject<ModConfig>(payload);
                if (config == null)
                {
                    // Server returns "null" when its config failed to load.
                    Logger.LogError($"BackdoorBandit: server returned empty config (payload: '{payload}')");
                    NotificationManager.DisplayWarningNotification("Failed to load Backdoor Bandit server config - check the server");
                }

                return config;
            }
            catch (Exception ex)
            {
                Logger.LogError($"BackdoorBandit: failed to load server config from /backdoorbandit/load: {ex}");
                NotificationManager.DisplayWarningNotification("Failed to load Backdoor Bandit server config - check the server");

                return null;
            }
        }

        private List<string> EnsureList(List<string> list, string key)
        {
            if (list != null)
                return list;

            Logger.LogWarning($"BackdoorBandit: config key '{key}' missing/null - treated as empty list.");
            return new List<string>();
        }
    }
}
