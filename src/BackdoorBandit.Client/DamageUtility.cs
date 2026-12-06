using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

namespace DoorBreach
{
    internal static class DamageUtility
    {
        internal static void CheckWeaponAndAmmo(DamageInfo damageInfo, ref bool validDamage, List<string> validWeapons, Func<AmmoTemplate, bool> isRoundValid, Func<DamageInfo, bool> isValidLockHit)
        {
            MaterialType material = damageInfo.HittedBallisticCollider.TypeOfMaterial;

            //semi-pleb mode.  All regular doors are shootable any weapon except for reinforced doors
            //(checked before touching damageInfo.Weapon: semi-pleb must not depend on weapon data)
            if (DoorBreachPlugin.SemiPlebMode &&
                material != MaterialType.MetalThin &&
                material != MaterialType.MetalThick)
            {
                validDamage = true;
                return;
            }

            //weapon-based checks below need a weapon; no weapon -> not valid (was an NRE logged as error per hit)
            if (damageInfo.Weapon == null)
                return;

            MongoID weaponID = damageInfo.Weapon.TemplateId;

            //regular valid melee weapon check
            if (damageInfo.DamageType != EDamageType.Bullet && 
                damageInfo.DamageType != EDamageType.GrenadeFragment)
            {
                if (damageInfo.DamageType == EDamageType.Melee && 
                    DoorBreachComponent.MeleeWeapons.Contains(weaponID) && 
                    material != MaterialType.MetalThin && 
                    material != MaterialType.MetalThick)
                    validDamage = true;

                return;
            }

            AmmoTemplate bulletTemplate = Singleton<ItemFactory>.Instance.ItemTemplates[damageInfo.SourceId] as AmmoTemplate;

            if (bulletTemplate == null)
                return;

#if DEBUG
            DoorBreachComponent.Logger.LogDebug($"ammoTemplate: {bulletTemplate.Name}");
            DoorBreachComponent.Logger.LogDebug($"BB: Actual DamageType is : {damageInfo.DamageType}");
            DoorBreachComponent.Logger.LogDebug($"isValidLockHit: {isValidLockHit(damageInfo)}");
            DoorBreachComponent.Logger.LogDebug($"isRoundValid: {isRoundValid(bulletTemplate)}");
            DoorBreachComponent.Logger.LogDebug($"weapon used: {damageInfo.Weapon.LocalizedName()}, id: {damageInfo.Weapon.TemplateId}");
#endif

            //check if weapon is a shotgun and material type is metal
            if (!DoorBreachPlugin.BreachingRoundsOpenMetalDoors)
            {
                if (IsBreachingSlug(bulletTemplate) && 
                    material is MaterialType.MetalThin or MaterialType.MetalThick)
                {
                    validDamage = false;
                    return;
                }
            }

            //check if its on the validWeapons hashset and its not a shotgun.. something user added then we need to skip the isRoundValidCheck
            if (validWeapons.Contains(weaponID) && 
                !IsShotgun(damageInfo) && 
                isValidLockHit(damageInfo))
            {
                validDamage = true;
            }
            //regular valid weapon and round check
            else if (validWeapons.Contains(weaponID) && isRoundValid(bulletTemplate) && isValidLockHit(damageInfo))
            {
#if DEBUG
                DoorBreachComponent.Logger.LogDebug($"BB: Valid round detected.");
#endif
                validDamage = true;

                // Additional modifications or actions for specific cases
                if (isValidLockHit == IsValidCarTrunkLockHit)
                    damageInfo.Damage = 500;  //only so it opens the car trunk in one shot
            }
        }

        internal static void IsMarkedRoom(Door door, ref bool validDamage)
        {
            if (DoorBreachComponent.MarkedRooms.Contains(door.KeyId))
            {
                validDamage = false;
                return;
            }
            validDamage = true;
        }   
        internal static bool IsValidRound(AmmoTemplate ammo)
        {
            return DoorBreachComponent.ValidRounds.Contains(ammo._id);
        }
        internal static void CheckDoorWeaponAndAmmo(DamageInfo damageInfo, ref bool validDamage)
        {
            CheckWeaponAndAmmo(damageInfo, ref validDamage, DoorBreachComponent.ApplicableWeapons,
               ammo => IsHEGrenade(ammo) || 
                                   IsShrapnel(ammo) || 
                                   IsBreachingSlug(ammo) || 
                                   IsValidRound(ammo), IsValidDoorLockHit);
        }

        internal static void CheckCarWeaponAndAmmo(DamageInfo damageInfo, ref bool validDamage)
        {
            CheckWeaponAndAmmo(damageInfo, ref validDamage, DoorBreachComponent.ApplicableWeapons,
                ammo => IsHEGrenade(ammo) || 
                                    IsShrapnel(ammo) || 
                                    IsBreachingSlug(ammo) || 
                                    IsValidRound(ammo), IsValidCarTrunkLockHit);
        }

        internal static void CheckLootableContainerWeaponAndAmmo(DamageInfo damageInfo, ref bool validDamage)
        {
            CheckWeaponAndAmmo(damageInfo, ref validDamage, DoorBreachComponent.ApplicableWeapons,
                ammo => IsHEGrenade(ammo) || 
                                    IsShrapnel(ammo) || 
                                    IsBreachingSlug(ammo) || 
                                    IsValidRound(ammo), IsValidContainerLockHit);
        }

        internal static bool IsShrapnel(AmmoTemplate bulletTemplate)
        {
            //check if bulletTemplate is shrapnel and we only want grenade shrapnel not bullet shrapnel
            //bulletTemplate._id = "5b44e3f4d4351e003562b3f4";
            return bulletTemplate.FragmentType == "5485a8684bdc2da71d8b4567";
        }

        internal static bool IsHEGrenade(AmmoTemplate bulletTemplate)
        {
            //check if bulletTemplate is HE Grenade if has ExplosionStrength and only one projectile
            return bulletTemplate.ExplosionStrength > 0
                && bulletTemplate.ProjectileCount == 1;
        }

        internal static bool IsBreachingSlug(AmmoTemplate bulletTemplate)
        {
            //doorbreach id: 660249a0712c1005a4a3ab41

            return bulletTemplate._id == "660249a0712c1005a4a3ab41";
        }
        internal static bool IsShotgun(DamageInfo damageInfo)
        {
            //check if weapon is a shotgun

            return (damageInfo.Weapon as Weapon)?.WeapClass == "shotgun";
        }
        internal static bool IsValidDoorLockHit(DamageInfo damageInfo)
        {
            //check if door handle area was hit
            Collider col = damageInfo.HitCollider;

            //if doorhandle exists and is hit
            if (col.GetComponentInParent<Door>().GetComponentInChildren<DoorHandle>() == null) 
                return true;
            
            Vector3 localHitPoint = col.transform.InverseTransformPoint(damageInfo.HitPoint);
            DoorHandle doorHandle = col.GetComponentInParent<Door>().GetComponentInChildren<DoorHandle>();
            Vector3 doorHandleLocalPos = doorHandle.transform.localPosition;
            float distanceToHandle = Vector3.Distance(localHitPoint, doorHandleLocalPos);
            return distanceToHandle < 0.25f;

            //if doorhandle does not exist then it is a valid hit

        }

        internal static bool IsValidCarTrunkLockHit(DamageInfo damageInfo)
        {
            //check if door handle area was hit
            Collider col = damageInfo.HitCollider;

            //if doorhandle exists and is hit
            //if doorhandle does not exist then it is a valid hit
            if (col.GetComponentInParent<Trunk>().GetComponentInChildren<DoorHandle>() == null) 
                return true;
            
            GameObject gameobj = col.GetComponentInParent<Trunk>().gameObject;

            //find child game object Lock from gameobj
            GameObject carLockObj = gameobj.transform.Find("CarLock_Hand").gameObject;
            GameObject lockObj = carLockObj.transform.Find("Lock").gameObject;

            float distanceToLock = Vector3.Distance(damageInfo.HitPoint, lockObj.transform.position);

            return distanceToLock < 0.25f;

        }

        internal static bool IsValidContainerLockHit(DamageInfo damageInfo)
        {
            //check if door handle area was hit
            Collider col = damageInfo.HitCollider;

            //if doorhandle exists and is hit
            //if doorhandle does not exist then it is a valid hit
            if (col.GetComponentInParent<LootableContainer>().GetComponentInChildren<DoorHandle>() == null) 
                return true;
            
            GameObject gameobj = col.GetComponentInParent<LootableContainer>().gameObject;

            //find child game object Lock from gameobj
            GameObject lockObj = gameobj.transform.Find("Lock").gameObject;

            float distanceToLock = Vector3.Distance(damageInfo.HitPoint, lockObj.transform.position);
            return distanceToLock < 0.25f;

        }

    }
}
