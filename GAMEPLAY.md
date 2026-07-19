# Maharlika Clans — Paano Laruin

## Ang Layunin

**Panalo:** Wasakin ang madilim na castle ng kalaban sa kanang bahagi ng mapa.
**Talo:** Kapag bumagsak ang iyong Town (ang pulang castle sa kaliwa).

## Ang Mapa

```
  [Dojo/Barracks]                                    (mga puno)
  [TOWN - pulang castle]   [Palayan]  ~torii gate~   [ENEMY CAMP -
  [Archery Range]          [Palayan]     (path)       madilim na castle,
                           [Balon]                    may apoy]
```

- **Town** — dito lumalabas ang mga peasant at dito dinadala ang naaning resources
- **Dojo (Barracks)** — dito nagiging Swordsman ang peasant
- **Archery Range** — dito nagiging Archer ang peasant
- **Palayan (grain fields)** — pinagkukunan ng rice
- **Balon (well)** — pinagkukunan ng tubig

## Semi-Automatic ang Laro (Clash of Clans style)

**Hindi mo kailangang i-micromanage** — kusang tumatakbo ang nayon:

- 🌾 **Auto-gather** — kusang pupunta ang mga peasant sa palayan at balon
  (2:1 rice-tubig ratio, kusang nagba-balance)
- 🏡 **Auto-farm (Travian-style)** — may passive production ang village mo:
  +1 rice/seg kada Farm level at +0.5 tubig/seg kada Well level, kahit walang
  peasant. I-upgrade gamit ang **Farm ↑** at **Well ↑** buttons sa taas.
  **Nag-iipon pa rin kahit sarado ang laro** (kalahating rate, hanggang 8 oras)
  at ang resources at levels mo ay **dala-dala sa bawat laban** — hindi
  nagre-reset kada match!
- 🛡️ **Auto-defend** — kapag may raider na papalapit sa base, kusang
  sasalubong ang lahat ng sundalo mo
- ⚔️ **Auto-train** (naka-ON by default, may toggle button) — kapag may sobrang
  resources at sapat ang peasants, kusang nagte-train ng swordsmen at archers

Ang kailangan mo lang gawin: **manood, maghintay ng hukbo, tapos pindutin ang
"LUSUBIN!"** kapag handa ka nang tapusin ang laban.

### Mga Button

| Button | Ginagawa |
|---|---|
| **LUSUBIN!** | Buong hukbo, lulusob sa enemy castle — isang click lang |
| **Umuwi** | Ibabalik ang lahat ng sundalo sa nayon para magbantay |
| **Swordsman (40R)** | Manual na mag-train ng swordsman |
| **Archer (30R 20T)** | Manual na mag-train ng archer |
| **Auto-Train: ON/OFF** | I-toggle ang kusang pag-te-train |
| **Summon Hero / Mint Hero** | Web3 hero features |

### Manual Controls (optional — para sa gustong full control)

| Aksyon | Paano |
|---|---|
| Pumili ng units | **I-drag ang left mouse button** (gagawa ng gintong box) |
| Pumili ng isang unit | **Left-click** sa unit |
| Galaw / Lusob / Mag-ani | **Right-click** sa lupa / kalaban / palayan o balon |
| Igalaw ang camera | **WASD** o arrow keys |
| Zoom | **Mouse scroll** |

## Ang Core Loop (Battle Realms economy, CoC-style na kontrol)

### 1. Peasants — ang buhay ng nayon
Kusang lumalabas ang mga peasant sa Town (may progress bar sa taas-kaliwa) at
**kusang nag-aani agad**. **Signature mechanic:** habang dumarami sila, bumabagal
ang spawn. Max 10 peasants, 22 total na population.

### 2. Ekonomiya — tumatakbo mag-isa
Kusang naghahati ang mga peasant sa palayan (rice) at balon (tubig). May dala
silang 10 kada biyahe pabalik sa Town. Nakikita mo ang naipon sa itaas-kaliwa
(ginto = rice, asul = tubig).

### 3. Hukbo — auto o manual
Walang "barracks queue" — **ang peasant mismo ang nagiging sundalo** (tulad sa
Battle Realms): lalakad siya papunta sa Dojo (Swordsman) o Archery Range (Archer)
bago mag-transform. Habang naka-ON ang **Auto-Train**, kusa itong nangyayari
kapag may sobrang resources; pwede ka ring mag-train manually gamit ang buttons.

### 4. Depensa — automatic
Bawat **~40 segundo** may wave ng mga skeleton raider (may countdown sa taas),
papalakas hanggang 6 kada wave. **Kusang sasalubungin** ng buong hukbo mo ang
anumang kalabang papalapit sa base. Gamitin ang **Umuwi** kung gusto mong
ibalik ang mga sundalo sa nayon.

### 5. Opensiba — isang click
Kapag may 5–8 ka nang sundalo, pindutin ang **LUSUBIN!** — buong hukbo ang
lulusob sa madilim na castle at kusang lalabanan ang mga kalaban sa daan.
Ubusin ang HP ng castle para manalo!

## Mga Unit

| Unit | HP | Atake | Abot | Nota |
|---|---|---|---|---|
| Peasant | 45 | 3 | malapit | Pang-ani, huwag ipanlaban |
| Swordsman | 120 | 13 | malapit | Pangunahing pananggalang |
| Archer | 65 | 9 | **malayo** | Ilagay sa likod ng swordsmen |
| Skeleton Raider (kalaban) | 70 | 8 | malapit | Dumarating kada wave |
| **NFT Hero** | **300** | **26** | malapit | Pinakamalakas sa laro |

## Web3 Features (kailangan ng MetaMask + deployed contracts)

- **Connect Wallet** — kumonekta sa Polygon Amoy testnet
- **Mint Hero NFT** — gumawa ng hero (random clan: Araw, Ulan, o Bakal; max 3
  kada wallet). Fully on-chain ang metadata.
- **Summon NFT Hero** — kapag may Hero NFT ka, pwede mo siyang ipatawag in-game.
  Isang beses lang kada laban, pero halos triple ng swordsman ang lakas.
- **I-claim ang 100 $RICE** — kapag nanalo ka, may button sa victory screen para
  mag-claim ng 100 RICE tokens on-chain (may 1-araw na cooldown kada wallet).

## Mga Tip Para Manalo

1. **Unang 30 segundo:** ipadala agad ang 2 peasant sa palayan at 1 sa balon.
2. **Bago dumating ang unang wave (45s):** mag-train ka na ng 1 swordsman —
   sapat na ang 40 rice na maipon agad.
3. **Panatilihing umaandar ang ekonomiya** — habang lumalaban ang sundalo,
   dapat nag-aani pa rin ang mga peasant.
4. **Mag-ipon bago lumusob** — ang 3 swordsman + 2 archer ay mas malakas kaysa
   5 solo na sugod. Sabay-sabay ang atake.
5. **Bantayan ang bagong spawn na peasants** — kapag nakalusot ang raiders sa
   base mo, sila ang unang mamamatay. Salubungin ang raiders palayo sa Town.
6. **Gamitin ang Hero** — kapag may NFT ka, ang hero ang pinakamurang paraan
   para mapalakas ang atake mo.

## Saan Ito Laruin

- **Unity (pangunahing bersyon):** buksan ang WebGL build — `npx serve` o kahit
  anong static host sa `unity-client/My project/Builds/WebGL`, o Play sa Unity editor
- **Phaser 2D prototype:** `cd game && npm run dev` → http://localhost:5173
