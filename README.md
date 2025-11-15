# RegimeRaidGuard
A custom Rust plugin developed for **Regime** to prevent unfair raiding during low server population or when base owners are offline. Ensures balanced gameplay while allowing legitimate raids when requirements are met.

---

## ✨ Features

- Blocks **all raid tool damage** (C4, rockets, satchels, bean cans, explosive ammo, 40mm HE).
- Raiding is disabled entirely when **population is below 5 players**.
- When population is 5 or more:
  - Raiding is only allowed if **any owner or TC-authorized player is online**.
- No admin, moderator, or permission bypass.
- Clean detection of:
  - Building blocks  
  - Doors  
  - Windows  
  - Foundations  
  - Ladders  
  - Cupboards  
  - And other raidable structures
- Lightweight and optimized — negligible performance impact.

---

## 📌 How It Works

### 1. Population Check  
If fewer than **5 players** are online:  
> Raiding is globally disabled.

### 2. Owner Online Check  
If any player **authorized on the TC** OR the **direct entity owner** is online:  
> Raiding is allowed normally.

### 3. Raid Tool Filtering  
The plugin detects and blocks:  
- C4  
- Rockets  
- Satchels  
- Beancan grenades  
- MLRS (if added later)  
- Explosive 5.56 ammo  
- 40mm HE rounds  
- Other explosive projectiles

---

## 💬 Player Messages

### When population is too low
Raiding is disabled. At least 5 players must be online.

shell
Copy code

### When base owner is offline
Raid blocked. The base owner must be online.

yaml
Copy code

---

## 🛠 Installation

1. Upload `RegimeRaidGuard.cs` to:  
/oxide/plugins/

markdown
Copy code
2. Reload Oxide:
oxide.reload RegimeRaidGuard

yaml
Copy code
3. No configuration required — works immediately.

---

## 🎯 Purpose

This plugin was created to:
- Protect offline players  
- Encourage fair combat  
- Prevent wipe-day abuse  
- Ensure raiding only happens when owners have a chance to defend  

Built specifically for **Regime** and optimized for fast-paced 10x gameplay.

---

## 🧩 Compatibility

✔ Works with:  
- Vanilla  
- Custom loot tables  
- Custom raid modifications  
- Raid alerts  
- TC modifications  
- Rust+ tools  

❌ Does NOT conflict with:  
- Economics  
- Kits  
- GUIShop  
- Playtime rewards  
- Discord plugins  

---

## 📚 Version

**RegimeRaidGuard v1.1.1**  
Developed by **GaryG**

---

## ❤️ Support

For updates, custom versions, or additional Regime plugins:  
Join the Discord: **https://discord.gg/7JuSjMhuGQ**
