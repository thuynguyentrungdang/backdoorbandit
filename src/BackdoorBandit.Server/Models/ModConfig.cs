using System.Text.Json.Serialization;

namespace BackdoorBanditServer.Models;

public class ModConfig
{
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; set; }
    [JsonPropertyName("shotgunList")]
    public required List<string> ShotgunList { get; set; }
    [JsonPropertyName("grenadeLauncherList")]
    public required List<string> GrenadeLauncherList { get; set; }
    [JsonPropertyName("meleeWeaponList")]
    public required List<string> MeleeWeaponList { get; set; }
    [JsonPropertyName("otherWeaponList")]
    public required List<string> OtherWeaponList { get; set; }
    [JsonPropertyName("blacklistedRooms")]
    public required List<string> BlacklistedRooms { get; set; }
    [JsonPropertyName("whitelistedRounds")]
    public required List<string> WhitelistedRounds { get; set; }
    [JsonPropertyName("plebMode")]
    public required bool PlebMode { get; set; }
    [JsonPropertyName("semiPlebMode")]
    public required bool SemiPlebMode { get; set; }
    [JsonPropertyName("breachingRoundOpensMetalDoors")]
    public required bool BreachingRoundOpensMetalDoors { get; set; }
    [JsonPropertyName("openLootableContainers")]
    public required bool OpenLootableContainers { get; set; }
    [JsonPropertyName("openCarDoors")]
    public required bool OpenCarDoors { get; set; }
    [JsonPropertyName("minHitPoints")]
    public required int MinHitPoints { get; set; }
    [JsonPropertyName("maxHitPoints")]
    public required int MaxHitPoints { get; set; }
    [JsonPropertyName("explosiveTimerInSec")]
    public required int ExplosiveTimerInSec { get; set; }
    // Wire/file names below MUST match the client model (BackdoorBandit.Client/Models/ModConfig.cs)
    // and the shipped config/config.json. System.Text.Json is case-sensitive here and ignores
    // fields, so this has to be a property with exact names. Key kept as shipped: "explosionStat".
    [JsonPropertyName("explosionStat")]
    public ExplosionStats ModExplosionStats { get; set; } = new();
    public class ExplosionStats
    {
        [JsonPropertyName("ExplosionDoesDamage")]
        public bool ExplosionDoesDamage { get; set; }
        [JsonPropertyName("ExplosionRadius")]
        public int ExplosionRadius { get; set; }
        [JsonPropertyName("ExplosionDamage")]
        public int ExplosionDamage { get; set; }
    }
}