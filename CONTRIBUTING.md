# Contributing sa Maharlika Clans

Salamat sa interes! Open project ito para sa mga mahilig sa classic RTS at gustong
matuto ng web3 game dev sa pamamagitan ng paggawa. Walang token sale, walang
pangakong yaman — puro build lang.

## Saan kami nangangailangan ng tulong

- **3D artists / animators** — mula low-poly placeholder papuntang totoong
  Southeast Asian–inspired na art style; skeletal animations para sa units
- **Solidity devs** — server-authoritative rewards (EIP-712 signed vouchers),
  audit prep, gas optimization
- **Unity devs** — multiplayer (Colyseus/Nakama ang tinitingnan), pathfinding,
  fog of war, UI Toolkit migration
- **Game designers** — unit balance, tech trees, Travian-style village layer,
  Battle Realms-style yin/yang mechanics
- **Playtesters** — laruin lang at i-report ang sira via Issues

## Project structure

```
contracts/      Solidity + Hardhat (Polygon Amoy testnet)
unity-client/   Unity 6 (6000.5.4f1) + URP — ang pangunahing 3D client
game/           Phaser 3 prototype — mabilis na reference ng gameplay logic
GAMEPLAY.md     Paano laruin
```

## Setup

**Contracts:**
```bash
cd contracts && npm install && npm test   # dapat 5/5 passing
```

**Unity client:** buksan ang `unity-client/My project` sa Unity Hub
(kailangan ng Unity 6 + WebGL Build Support). Awtomatiko ang scene setup.
Build: menu **Maharlika → Build WebGL**.

**Phaser prototype:**
```bash
cd game && npm install && npm run dev     # http://localhost:5173
```

## Mahalagang malaman bago mag-code

- Lahat ng Unity game objects ay **runtime-generated** — walang scene wiring.
  Dahil dito, may `Assets/link.xml` (engine module stripping) at
  `Assets/Resources/BaseMaterials/` (shader inclusion) na kailangan sa WebGL
  builds. Huwag tanggalin ang mga ito.
- Ang mga 3D model ay nilo-load ng `ModelLibrary.cs` mula sa
  `Assets/Resources/KayKit/` na may URP material swap — para magpalit ng art,
  doon lang.
- Legacy Input API ang gamit (naka-"Both" ang Active Input Handling).
- Ang `BattleRewards.claimVictory()` ay demo-grade (cooldown lang) — ang tunay
  na disenyo ay signed vouchers; magandang unang kontribusyon ito.

## Workflow

1. Mag-open ng Issue para sa bugs o proposals
2. Fork → branch → PR na may malinaw na paliwanag
3. Para sa contracts: kailangan may tests ang bagong behavior
4. Taglish o English — parehong welcome sa Issues at PRs
