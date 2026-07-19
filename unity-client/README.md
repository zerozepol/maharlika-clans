# Maharlika Clans — Unity WebGL Client

3D na bersyon ng game, pinapatakbo sa browser via WebGL. Parehong Polygon
contracts ang gamit ng Phaser version — ang client lang ang pinalitan.

## Setup (isang beses lang)

1. I-download ang [Unity Hub](https://unity.com/download) (libre).
2. Sa Unity Hub, mag-install ng **Unity 6 LTS** (6000.x) at siguraduhing naka-check
   ang **WebGL Build Support** module.
3. Unity Hub → **Add project from disk** → piliin ang folder na ito (`unity-client`).
4. Buksan ang project. Awtomatikong gagawin ng editor script ang Main scene at
   Build Settings — walang manual wiring.
5. Pindutin ang **Play** para subukan agad sa editor (naka-stub ang wallet sa editor).

## Paano mag-build para sa web

- Menu: **Maharlika → Build WebGL** (o File → Build Settings → WebGL → Build)
- Ang output ay nasa `Builds/WebGL` — i-serve ito sa kahit anong static host:
  ```bash
  npx serve Builds/WebGL
  ```
- Ang MetaMask integration ay gumagana **sa WebGL build lang** (hindi sa editor
  Play mode) dahil kailangan nito ng browser na may `window.ethereum`.

## Contracts

Ilagay ang deployed addresses sa
[Assets/Scripts/Web3/Web3Config.cs](Assets/Scripts/Web3/Web3Config.cs)
(mula sa `cd contracts && npm run deploy:amoy`).

## Paano pagandahin ang graphics (ang susunod na hakbang)

Ang lahat ng visuals ay placeholder primitives na ginagawa sa
[EntityFactory.cs](Assets/Scripts/Game/EntityFactory.cs). Para palitan ng totoong art:

1. Kumuha ng low-poly RTS asset pack (Unity Asset Store: hanapin ang
   "low poly RTS", "fantasy village", "samurai character" — marami sa $10–40 range;
   may libre ring packs sa Kenney.nl at Quaternius.com na may 3D units/buildings).
2. Gawing prefabs ang models, tapos sa `EntityFactory` palitan ang mga
   `GameObject.CreatePrimitive(...)` block ng `Object.Instantiate(prefab)`.
3. Idagdag ang animations via Animator (Idle/Walk/Attack states) — ang `Unit.cs`
   ay may malinaw na state machine na madaling i-hook sa animation triggers.

## Controls

- **Left-drag**: pumili ng units
- **Right-click**: galaw / lusob / mag-ani
- **WASD / arrows**: i-pan ang camera; **scroll**: zoom
