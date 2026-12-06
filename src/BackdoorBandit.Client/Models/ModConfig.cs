using System.Collections.Generic;
using Newtonsoft.Json;

namespace DoorBreach.Models;

// Wire names MUST match the server model (BackdoorBandit.Server/Models/ModConfig.cs [JsonPropertyName]).
// Explicit names so binding never depends on Newtonsoft's case-insensitive fallback.
public class ModConfig
{
    [JsonProperty("enabled")]
    public bool Enabled { get; set; }
    [JsonProperty("shotgunList")]
    public List<string> ShotgunList { get; set; }
    [JsonProperty("grenadeLauncherList")]
    public List<string> GrenadeLauncherList { get; set; }
    [JsonProperty("meleeWeaponList")]
    public List<string> MeleeWeaponList { get; set; }
    [JsonProperty("otherWeaponList")]
    public List<string> OtherWeaponList { get; set; }
    [JsonProperty("blacklistedRooms")]
    public List<string> BlacklistedRooms { get; set; }
    [JsonProperty("whitelistedRounds")]
    public List<string> WhitelistedRounds { get; set; }
    [JsonProperty("plebMode")]
    public bool PlebMode { get; set; }
    [JsonProperty("semiPlebMode")]
    public bool SemiPlebMode { get; set; }
    // Server/config key is singular "breachingRoundOpensMetalDoors".
    [JsonProperty("breachingRoundOpensMetalDoors")]
    public bool BreachingRoundsOpenMetalDoors { get; set; }
    [JsonProperty("openLootableContainers")]
    public bool OpenLootableContainers { get; set; }
    [JsonProperty("openCarDoors")]
    public bool OpenCarDoors { get; set; }
    [JsonProperty("minHitPoints")]
    public int MinHitPoints { get; set; }
    [JsonProperty("maxHitPoints")]
    public int MaxHitPoints { get; set; }
    [JsonProperty("explosiveTimerInSec")]
    public int ExplosiveTimerInSec { get; set; }
    [JsonProperty("explosionStat")]
    public ExplosionStats ModExplosionStats = new();
    public class ExplosionStats
    {
        [JsonProperty("ExplosionDoesDamage")]
        public bool ExplosionDoesDamage { get; set; }
        [JsonProperty("ExplosionRadius")]
        public int ExplosionRadius { get; set; }
        [JsonProperty("ExplosionDamage")]
        public int ExplosionDamage { get; set; }
    }
}
