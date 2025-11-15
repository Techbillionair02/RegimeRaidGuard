using Oxide.Core;
using UnityEngine;

namespace Oxide.Plugins
{
    [Info("RegimeRaidGuard", "GaryG", "1.1.0")]
    [Description("Blocks raid tools when under 5 players unless the base owner is online and population requirement is met.")]
    public class RegimeRaidGuard : RustPlugin
    {
        private const int RequiredPlayers = 5;

        // MAIN DAMAGE HANDLER
        private void OnEntityTakeDamage(BaseCombatEntity entity, HitInfo info)
        {
            if (entity == null || info == null) return;

            var attacker = info.InitiatorPlayer;
            if (attacker == null) return;

            // Only check damage caused by RAID tools
            if (!IsRaidTool(info)) return;

            // Ignore non-base items
            if (!IsRaidableEntity(entity)) return;

            int onlineCount = BasePlayer.activePlayerList.Count;

            // FULL RAID DISABLE WHEN UNDER REQUIRED PLAYERS
            if (onlineCount < RequiredPlayers)
            {
                info.damageTypes.ScaleAll(0);
                attacker.ChatMessage("<color=#ff3b3b><b>Raiding is disabled.</b> At least 5 players must be online.</color>");
                return;
            }

            // If owners are online AND pop is 5+, raiding is allowed
            if (IsOwnerOnline(entity)) return;

            // Otherwise, block the raid tool damage
            info.damageTypes.ScaleAll(0);
            attacker.ChatMessage("<color=#ff3b3b><b>Raid blocked.</b> The base owner is offline.</color>");
        }

        // RAID TOOLS ONLY
        private bool IsRaidTool(HitInfo info)
        {
            string weapon = info.WeaponPrefab?.ShortPrefabName ?? "";

            // Rockets
            if (weapon.Contains("rocket_")) return true;

            // C4
            if (weapon.Contains("explosive.timed")) return true;

            // Satchels
            if (weapon.Contains("explosive.satchel")) return true;

            // Beancan
            if (weapon.Contains("grenade.beancan")) return true;

            // F1 grenade (optional — currently ignored)
            // if (weapon.Contains("grenade.f1")) return true;

            // HE Grenade launcher rounds
            if (weapon.Contains("40mm_he")) return true;

            // Explosive Ammo
            if (info.IsProjectile() && info.ProjectilePrefab?.ShortPrefabName.Contains("ammotype.explosive") == true)
                return true;

            return false;
        }

        // BASE STRUCTURES ONLY
        private bool IsRaidableEntity(BaseEntity ent)
        {
            if (ent is BuildingBlock) return true;
            if (ent is Door) return true;
            if (ent.ShortPrefabName.Contains("wall")) return true;
            if (ent.ShortPrefabName.Contains("door")) return true;
            if (ent.ShortPrefabName.Contains("window")) return true;
            if (ent.ShortPrefabName.Contains("floor")) return true;
            if (ent.ShortPrefabName.Contains("foundation")) return true;
            if (ent.ShortPrefabName.Contains("shutter")) return true;
            if (ent.ShortPrefabName.Contains("garage")) return true;
            if (ent.ShortPrefabName.Contains("metal")) return true;
            if (ent.ShortPrefabName.Contains("wood")) return true;
            if (ent.ShortPrefabName.Contains("hatch")) return true;
            if (ent.ShortPrefabName.Contains("ladder")) return true;
            if (ent.ShortPrefabName.Contains("cupboard")) return true;

            return false;
        }

        // CHECK IF ANY OWNER OR AUTHORIZED PLAYER IS ONLINE
        private bool IsOwnerOnline(BaseEntity entity)
        {
            // NOTE: Base players authorized on the cupboard = base owners
            BuildingPrivlidge tc = entity.GetBuildingPrivilege();

            if (tc != null)
            {
                foreach (var auth in tc.authorizedPlayers)
                {
                    ulong id = auth.userid;

                    foreach (var p in BasePlayer.activePlayerList)
                    {
                        if (p.userID == id) return true;
                    }
                }
            }

            // Fallback: Check direct ownerID
            foreach (var p in BasePlayer.activePlayerList)
            {
                if (p.userID == entity.OwnerID)
                    return true;
            }

            return false;
        }
    }
}