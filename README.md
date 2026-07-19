# Maharlika Clans — Web3 RTS (Battle Realms-inspired)

Real-time strategy game na hango sa gameplay ng Battle Realms — peasant economy,
rice at water resources, unit training, clan warfare — na may web3 layer sa
**Polygon** (o Base).

> **Legal note:** Ang "Battle Realms" ay IP ng may-ari nito. Ang project na ito ay
> gumagamit lang ng *katulad na gameplay mechanics* (hindi copyrightable) pero may
> sariling pangalan, assets, at art — lahat procedurally generated, walang kinopya.

## Bakit Polygon?

| Chain | Gas per tx | Deploy cost | Tooling | Nota |
|---|---|---|---|---|
| **Polygon PoS** ✅ | ~$0.001–0.01 | Barya lang | Standard EVM (Hardhat/Foundry) | Pinakamura + pinaka-established para sa NFT games, permissionless |
| **Base** (alternative) | ~$0.01 malapit | Mura | Standard EVM | Malakas ang consumer distribution (Coinbase) |
| Ronin | Mura | — | EVM | Sikat sa PH (Axie) pero mas maliit ang dev ecosystem |
| Immutable zkEVM | Zero-gas trades | — | May sariling platform/SDK | Mas maraming platform lock-in, mas mahirap i-maintain |
| Skale | Zero gas | Chain rental | EVM | Kailangan mag-rent ng chain — hindi praktikal sa maliit na team |

**Desisyon:** Polygon PoS — pinakamurang kombinasyon ng gas + walang approval process +
standard EVM tooling kaya pinakamadaling i-maintain. Dahil EVM ang contracts natin,
portable sila sa Base (o Ronin) kung magbago ang isip — palit lang ng RPC sa config.

- Testnet: **Polygon Amoy** (chainId 80002) — libreng POL sa [faucet](https://faucet.polygon.technology/)
- Mainnet: Polygon (chainId 137)

## Structure

```
contracts/      Solidity + Hardhat (RiceToken, HeroNFT, BattleRewards)
unity-client/   Unity 6 WebGL — ang pangunahing 3D client (tingnan ang README nito)
game/           Vite + TypeScript + Phaser 3 — 2D prototype/reference version
```

> **Dalawang client, isang set ng contracts.** Ang `unity-client/` ang pangunahing
> direksyon (3D, mas magandang graphics); ang `game/` (Phaser) ay nananatili bilang
> mabilis na prototype at reference ng gameplay logic.

## Paano patakbuhin ang game

```bash
cd game
npm install
npm run dev     # buksan ang http://localhost:5173
```

### Gameplay (Battle Realms-style)

- **Peasants** ay awtomatikong lumalabas sa Town — habang dumarami, bumabagal ang
  spawn (signature mechanic ng Battle Realms).
- I-**drag** para pumili ng units; **right-click** para gumalaw, lumusob, o mag-ani.
- Utusan ang peasants na mag-ani ng **rice** (palayan) at **tubig** (balon).
- I-train ang peasants sa **Dojo** (Swordsman, 40 rice) o **Archery Range**
  (Archer, 30 rice + 20 tubig) — lalakad sila papunta sa building bago mag-transform.
- Bawat 30 segundo may **raider wave** mula sa kalabang kampo, palaki nang palaki.
- **Panalo:** wasakin ang enemy camp. **Talo:** bumagsak ang iyong Town.

### Web3 features

- **Connect Wallet** (MetaMask) sa Polygon Amoy
- **$RICE token** — claim 100 RICE kada panalo (may 1-day cooldown)
- **Hero NFT** — mag-mint ng hero (clan Araw/Ulan/Bakal, fully on-chain metadata),
  tapos i-summon siya in-game bilang napakalakas na unit

## Paano i-deploy ang contracts

```bash
cd contracts
npm install
npm test                          # patakbuhin muna ang tests

cp .env.example .env              # ilagay ang PRIVATE_KEY ng deployer wallet
npm run deploy:amoy               # testnet (kumuha muna ng faucet POL)
# npm run deploy:polygon          # mainnet, kapag ready na
```

Pagkatapos, kopyahin ang na-print na addresses papunta sa
`game/src/web3/config.ts`, tapos i-restart ang dev server.

> Kailangan ng `.env` na may `PRIVATE_KEY` — gumawa ng **bagong wallet na pang-deploy
> lang** at huwag gamitin ang personal wallet mo. Huwag i-commit ang `.env`.

## Roadmap papunta sa production

1. **Server-authoritative rewards** — sa ngayon, demo-grade ang `claimVictory()`
   (cooldown lang ang pumipigil). Para sa totoong laro: game server na
   nagva-validate ng match results at pumipirma ng EIP-712 vouchers.
2. **Multiplayer** — Colyseus o Nakama para sa PvP skirmish.
3. **Mas malalim na gameplay** — building construction, Battle Gear-style upgrades,
   yin/yang-style meta resource, pathfinding (A*), fog of war.
4. **Totoong art** — sprite sheets at animations kapalit ng placeholder shapes.
5. **Contract audit** bago mag-mainnet na may totoong pera.
