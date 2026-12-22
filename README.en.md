# Shuttle & Pod Settings

A unified settings mod for shuttles and transport pods in RimWorld 1.7. It automatically discovers compatible transport definitions and lets you manage cargo capacity, launch range, fuel settings, and shuttle weather restrictions in one place.

## Features

### Cargo capacity

- **Imperial Shuttle:** Detected separately through `ThingDefOf.Shuttle`. The default configured capacity is 2,000 kg.
- **Other shuttles:** Sets a separate capacity for transport definitions with `CompShuttle`, excluding the Imperial Shuttle.
- **Transport pods and other transporters:** Sets a separate capacity for definitions with `CompTransporter` but without the shuttle component.
- **Quest and per-instance capacity:** By default, individual values assigned through `massCapacityOverride` are respected. Enable the override option to make the configured global capacity take priority.

Cargo settings change `CompProperties_Transporter.massCapacity`. The optional per-instance override uses a separate getter patch.

### Launch and travel distance

- `CompProperties_Launchable.fixedLaunchDistanceMax`: Maximum shuttle/pod launch distance
- `CompProperties_Launchable.fuelPerTile`: Fuel consumed per tile
- `CompProperties_Launchable.minFuelCost`: Minimum launch fuel
- `CompProperties_Launchable.cooldownTicks`: Cooldown after launch
- `TransportShipDef.maxLaunchDistance`: World travel/return distance for shuttle transport ships

These distance values are used by different game systems and are configured separately. A distance limit of `-1` means unlimited.

### Ignore weather and environmental restrictions on shuttle launch

Enable **Ignore weather and environmental restrictions on shuttle launch** in the mod settings to launch despite current weather or an active environmental condition that explicitly blocks shuttle launches, such as a sandstorm.

- Disabled by default.
- Bypasses weather definitions and active GameConditions that are specifically marked as preventing shuttle launch.
- This option bypasses **only weather/environment launch blocks for shuttles**. Pilot requirements, completed loading, roof restrictions, insufficient fuel, excess mass, launch range, and cooldown checks remain in effect.
- It does not apply to transporters without `CompShuttle`, such as ordinary transport pods, and does not change their other launch rules.
- Turn the option off to restore vanilla weather and environmental launch restrictions.

### Launch directly to owned settlements and quest sites

When a shuttle or transport pod is selected, an additional **Launch to owned settlement or quest site** command appears. The menu separates player-owned settlements from currently existing quest sites (Sites).

- Selecting an owned settlement launches to an automatically chosen landing cell on that settlement's map. Shuttles use the shuttle landing process; ordinary transport pods use the drop-pod process.
- Selecting a quest site generates or reuses its map and arrives using the Edge Drop arrival mode.
- Launch readiness, travel range based on the lowest fuel level in the transporter group, and destination entry requirements are checked. Unavailable destinations are shown as disabled options.
- The weather/environment bypass option also applies to this direct-destination command. Other launch requirements remain in effect.

### Shuttle fuel tanks

The following values can be changed on shuttle definitions that use `CompProperties_Refuelable`:

- Maximum fuel capacity: `fuelCapacity`
- Fuel consumption rate: `fuelConsumptionRate`
- Fuel consumed per tick in rain: `fuelConsumptionPerTickInRain`
- Auto-refuel threshold: `autoRefuelPercent` (0–1)

Existing shuttles are not automatically refilled or drained.

### Transport pod fueling ports

Transport pods use fuel from fueling-port buildings. This mod only changes `CompProperties_Refuelable` on buildings with `ThingDef.building.hasFuelingPort == true`.

Configurable values include maximum fuel capacity, consumption rate, and auto-refuel threshold. Other fuel-using buildings, such as generators and worktables without a fueling port, are not affected.

### Unload shuttle passengers and cargo at once

Enable **Unload eligible shuttle passengers and cargo all at once** to unload eligible passengers and cargo continuously during the same unload tick after a shuttle lands.

- Disabled by default.
- Keeps the vanilla `ShipJob_Unload` priority and conditions, including required-pawn exclusions.
- If the landing area has insufficient space, only items that can be placed are unloaded; the next unload attempt can continue.
- Vanilla transport pods already place their contents in a single opening operation, so this option does not affect them.

## How to use

1. Enable the mod and start the game.
2. Open Options → Mod Settings → **Shuttle & Pod Settings**.
3. Enable the properties you want to change and enter values where needed.
4. Press **Apply changes**.

The Apply button saves checkbox states and numeric values to the game's mod settings file and applies the values to loaded definitions. Settings are global mod settings, not save-specific, and persist after restarting the game.

## Scope and notes

- Definition discovery runs after game definitions finish loading.
- Cargo classification priority is Imperial Shuttle → other `CompShuttle` shuttles → other `CompTransporter` transporters.
- Shared launch properties apply to definitions that contain both `CompTransporter` and `CompProperties_Launchable`.
- Shuttle transport-ship travel distance is configured separately through `TransportShipDef.maxLaunchDistance`.
- The shuttle weather bypass only affects weather and GameCondition restrictions on objects with `CompShuttle`. It does not remove pilot, loading, roof, fuel, range, or cooldown checks.
- Overriding quest-specific cargo capacity can remove intended quest bonuses or restrictions. This option is disabled by default.
- Original definition values are captured when definition loading completes. Special cases where another mod changes definitions dynamically afterward may require compatibility review.

## Development

- Target: RimWorld 1.7
- PackageId: `Lilly.ShuttlePodSettings`
- Project: `Source/ShuttlePodSettings.csproj`
- Build: root `Build.bat`
- Harmony: 3.0
- Build paths and version rules: [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)
