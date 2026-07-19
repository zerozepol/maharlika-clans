import Phaser from 'phaser';

export type Side = 'player' | 'enemy';
export type Role = 'peasant' | 'swordsman' | 'archer' | 'raider' | 'hero';

interface Stats {
  hp: number;
  speed: number;
  dmg: number;
  range: number;
  cd: number;
}

const STATS: Record<Role, Stats> = {
  peasant: { hp: 45, speed: 80, dmg: 3, range: 16, cd: 900 },
  swordsman: { hp: 120, speed: 90, dmg: 13, range: 20, cd: 750 },
  archer: { hp: 65, speed: 85, dmg: 9, range: 170, cd: 1100 },
  raider: { hp: 70, speed: 78, dmg: 8, range: 20, cd: 900 },
  hero: { hp: 300, speed: 95, dmg: 26, range: 24, cd: 650 },
};

const COSTS = {
  swordsman: { rice: 40, water: 0 },
  archer: { rice: 30, water: 20 },
};

const TOP_UI = 56;
const BOTTOM_UI = 636;
const PEASANT_CAP = 10;
const POP_CAP = 22;

type Order =
  | { type: 'idle' }
  | { type: 'move'; x: number; y: number }
  | { type: 'attack'; target: Unit | BuildingObj }
  | { type: 'gather'; node: Phaser.GameObjects.Image }
  | { type: 'train'; building: BuildingObj; to: 'swordsman' | 'archer' };

export class Unit extends Phaser.GameObjects.Image {
  side: Side;
  role: Role;
  hp: number;
  maxHp: number;
  order: Order = { type: 'idle' };
  gatherPhase: 'to' | 'work' | 'back' = 'to';
  workT = 0;
  lastAtk = 0;
  carry: { kind: 'rice' | 'water'; amt: number } | null = null;

  constructor(scene: Phaser.Scene, x: number, y: number, side: Side, role: Role) {
    super(scene, x, y, role);
    this.side = side;
    this.role = role;
    this.hp = STATS[role].hp;
    this.maxHp = STATS[role].hp;
    this.setDepth(2);
    scene.add.existing(this);
  }
}

export class BuildingObj extends Phaser.GameObjects.Image {
  side: Side;
  kind: 'town' | 'dojo' | 'range' | 'camp';
  hp: number;
  maxHp: number;

  constructor(
    scene: Phaser.Scene,
    x: number,
    y: number,
    side: Side,
    kind: 'town' | 'dojo' | 'range' | 'camp',
    hp: number
  ) {
    super(scene, x, y, kind);
    this.side = side;
    this.kind = kind;
    this.hp = hp;
    this.maxHp = hp;
    this.setDepth(1);
    scene.add.existing(this);
  }
}

export class BattleScene extends Phaser.Scene {
  units: Unit[] = [];
  buildings: BuildingObj[] = [];
  nodes: Phaser.GameObjects.Image[] = [];
  selected = new Set<Unit>();

  rice = 60;
  water = 20;
  spawnT = 5000;
  spawnMax = 5000;
  waveT = 45000;
  waveIdx = 0;
  hudT = 0;
  gameOver = false;
  heroSummoned = false;

  barsG!: Phaser.GameObjects.Graphics;
  selG!: Phaser.GameObjects.Graphics;
  dragStart: { x: number; y: number } | null = null;

  constructor() {
    super('battle');
  }

  create() {
    this.units = [];
    this.buildings = [];
    this.nodes = [];
    this.selected = new Set();
    this.rice = 60;
    this.water = 20;
    this.spawnT = 5000;
    this.spawnMax = 5000;
    this.waveT = 45000;
    this.waveIdx = 0;
    this.gameOver = false;
    this.heroSummoned = false;
    this.dragStart = null;

    // Ground decor
    const decor = this.add.graphics().setDepth(0);
    decor.fillStyle(0x27401e, 1);
    const rnd = new Phaser.Math.RandomDataGenerator(['maharlika']);
    for (let i = 0; i < 40; i++) {
      decor.fillRect(rnd.between(0, 1240), rnd.between(70, 600), rnd.between(20, 60), rnd.between(14, 40));
    }

    // Player base (kaliwa)
    this.buildings.push(new BuildingObj(this, 140, 350, 'player', 'town', 600));
    this.buildings.push(new BuildingObj(this, 140, 210, 'player', 'dojo', 350));
    this.buildings.push(new BuildingObj(this, 140, 490, 'player', 'range', 350));

    // Resource nodes
    const addNode = (x: number, y: number, key: 'rice' | 'well', kind: 'rice' | 'water') => {
      const n = this.add.image(x, y, key).setDepth(1);
      n.setData('kind', kind);
      this.nodes.push(n);
    };
    addNode(300, 250, 'rice', 'rice');
    addNode(300, 330, 'rice', 'rice');
    addNode(300, 470, 'well', 'water');

    // Enemy camp (kanan)
    this.buildings.push(new BuildingObj(this, 1150, 350, 'enemy', 'camp', 500));

    // Starting peasants
    for (let i = 0; i < 3; i++) {
      this.units.push(new Unit(this, 220 + i * 26, 390, 'player', 'peasant'));
    }

    this.barsG = this.add.graphics().setDepth(5);
    this.selG = this.add.graphics().setDepth(6);

    this.setupInput();

    const ev = this.game.events;
    const onTrain = (role: 'swordsman' | 'archer') => this.cmdTrain(role);
    const onHero = () => this.cmdHero();
    ev.on('cmd-train', onTrain);
    ev.on('cmd-hero', onHero);
    this.events.once('shutdown', () => {
      ev.off('cmd-train', onTrain);
      ev.off('cmd-hero', onHero);
    });

    this.scene.launch('ui');
    this.emitSel();
  }

  // ---------- Input ----------

  setupInput() {
    this.input.mouse?.disableContextMenu();

    this.input.on('pointerdown', (p: Phaser.Input.Pointer) => {
      if (p.y < TOP_UI || p.y > BOTTOM_UI) return;
      if (p.rightButtonDown()) {
        this.issueCommand(p.worldX, p.worldY);
        return;
      }
      this.dragStart = { x: p.x, y: p.y };
    });

    this.input.on('pointermove', (p: Phaser.Input.Pointer) => {
      if (!this.dragStart) return;
      this.selG.clear();
      this.selG.lineStyle(1, 0xd6e8c0, 0.9);
      this.selG.strokeRect(
        Math.min(this.dragStart.x, p.x),
        Math.min(this.dragStart.y, p.y),
        Math.abs(p.x - this.dragStart.x),
        Math.abs(p.y - this.dragStart.y)
      );
    });

    this.input.on('pointerup', (p: Phaser.Input.Pointer) => {
      if (!this.dragStart) return;
      const x1 = Math.min(this.dragStart.x, p.x);
      const y1 = Math.min(this.dragStart.y, p.y);
      const w = Math.abs(p.x - this.dragStart.x);
      const h = Math.abs(p.y - this.dragStart.y);
      this.dragStart = null;
      this.selG.clear();

      this.selected.clear();
      if (w < 6 && h < 6) {
        let best: Unit | null = null;
        let bestD = 20;
        for (const u of this.units) {
          if (u.side !== 'player') continue;
          const d = Phaser.Math.Distance.Between(u.x, u.y, p.worldX, p.worldY);
          if (d < bestD) {
            bestD = d;
            best = u;
          }
        }
        if (best) this.selected.add(best);
      } else {
        for (const u of this.units) {
          if (u.side !== 'player') continue;
          if (u.x >= x1 && u.x <= x1 + w && u.y >= y1 && u.y <= y1 + h) this.selected.add(u);
        }
      }
      this.emitSel();
    });
  }

  issueCommand(x: number, y: number) {
    if (this.selected.size === 0 || this.gameOver) return;

    // Enemy target?
    let target: Unit | BuildingObj | null = null;
    for (const u of this.units) {
      if (u.side === 'enemy' && Phaser.Math.Distance.Between(u.x, u.y, x, y) < 22) target = u;
    }
    if (!target) {
      for (const b of this.buildings) {
        if (b.side === 'enemy' && Phaser.Math.Distance.Between(b.x, b.y, x, y) < 45) target = b;
      }
    }
    if (target) {
      for (const u of this.selected) u.order = { type: 'attack', target };
      return;
    }

    // Resource node?
    let node: Phaser.GameObjects.Image | null = null;
    for (const n of this.nodes) {
      if (Phaser.Math.Distance.Between(n.x, n.y, x, y) < 28) node = n;
    }
    if (node) {
      for (const u of this.selected) {
        if (u.role === 'peasant') {
          u.order = { type: 'gather', node };
          u.gatherPhase = 'to';
          u.workT = 0;
        } else {
          u.order = { type: 'move', x, y };
        }
      }
      return;
    }

    // Plain move na may formation offsets
    let i = 0;
    for (const u of this.selected) {
      const ang = (i / Math.max(1, this.selected.size)) * Math.PI * 2;
      const r = i === 0 ? 0 : 16 + 8 * Math.floor(i / 6);
      u.order = { type: 'move', x: x + Math.cos(ang) * r, y: y + Math.sin(ang) * r };
      i++;
    }
  }

  // ---------- Commands mula sa UI ----------

  cmdTrain(role: 'swordsman' | 'archer') {
    if (this.gameOver) return;
    const cost = COSTS[role];
    const kind = role === 'swordsman' ? 'dojo' : 'range';
    const building = this.buildings.find((b) => b.kind === kind && b.hp > 0);
    if (!building) {
      this.toast(`Wasak na ang ${kind === 'dojo' ? 'Dojo' : 'Archery Range'}!`);
      return;
    }
    if (this.rice < cost.rice || this.water < cost.water) {
      this.toast('Kulang ang resources!');
      return;
    }
    let peasant: Unit | undefined;
    for (const u of this.selected) {
      if (u.role === 'peasant' && u.order.type !== 'train') {
        peasant = u;
        break;
      }
    }
    if (!peasant) {
      peasant = this.units.find((u) => u.side === 'player' && u.role === 'peasant' && u.order.type !== 'train');
    }
    if (!peasant) {
      this.toast('Walang available na peasant!');
      return;
    }
    this.rice -= cost.rice;
    this.water -= cost.water;
    peasant.carry = null;
    peasant.workT = 0;
    peasant.order = { type: 'train', building, to: role };
    this.toast(`Nagte-train ang peasant bilang ${role}...`);
  }

  cmdHero() {
    if (this.gameOver) return;
    if (this.heroSummoned) {
      this.toast('Isang hero lang kada laban!');
      return;
    }
    this.heroSummoned = true;
    const h = new Unit(this, 230, 350, 'player', 'hero');
    this.units.push(h);
    this.toast('Dumating ang iyong NFT Hero!');
  }

  toast(msg: string) {
    this.game.events.emit('toast', msg);
  }

  emitSel() {
    const c = { peasant: 0, swordsman: 0, archer: 0, hero: 0 };
    for (const u of this.selected) {
      if (u.role in c) (c as Record<string, number>)[u.role]++;
    }
    this.game.events.emit('selinfo', c);
  }

  // ---------- Main loop ----------

  update(time: number, delta: number) {
    if (this.gameOver) return;

    this.updateSpawning(delta);
    this.updateWaves(delta);

    for (const u of [...this.units]) {
      this.updateUnit(u, time, delta);
    }

    this.drawBars();

    this.hudT -= delta;
    if (this.hudT <= 0) {
      this.hudT = 150;
      const pop = this.units.filter((u) => u.side === 'player').length;
      this.game.events.emit('hud', {
        rice: Math.floor(this.rice),
        water: Math.floor(this.water),
        pop,
        popCap: POP_CAP,
        spawnFrac: 1 - this.spawnT / this.spawnMax,
        wave: this.waveIdx,
        nextWaveIn: Math.ceil(this.waveT / 1000),
      });
    }
  }

  updateSpawning(delta: number) {
    const peasants = this.units.filter((u) => u.side === 'player' && u.role === 'peasant').length;
    const pop = this.units.filter((u) => u.side === 'player').length;
    const town = this.buildings.find((b) => b.kind === 'town' && b.hp > 0);
    if (!town || peasants >= PEASANT_CAP || pop >= POP_CAP) return;

    this.spawnT -= delta;
    if (this.spawnT <= 0) {
      const p = new Unit(
        this,
        town.x + Phaser.Math.Between(30, 60),
        town.y + Phaser.Math.Between(-30, 30),
        'player',
        'peasant'
      );
      this.units.push(p);
      // Battle Realms mechanic: habang dumarami ang peasants, bumabagal ang spawn
      this.spawnMax = 5000 + (peasants + 1) * 1000;
      this.spawnT = this.spawnMax;
    }
  }

  updateWaves(delta: number) {
    const camp = this.buildings.find((b) => b.kind === 'camp' && b.hp > 0);
    if (!camp) return;

    this.waveT -= delta;
    if (this.waveT <= 0) {
      this.waveIdx++;
      this.waveT = 40000;
      const count = Math.min(1 + Math.floor(this.waveIdx / 2), 6);
      for (let i = 0; i < count; i++) {
        const r = new Unit(
          this,
          camp.x - 50,
          camp.y + Phaser.Math.Between(-50, 50),
          'enemy',
          'raider'
        );
        const tgt = this.nearestPlayerThing(r.x, r.y);
        if (tgt) r.order = { type: 'attack', target: tgt };
        this.units.push(r);
      }
      this.toast(`Wave ${this.waveIdx}: ${count} raiders ang paparating!`);
    }
  }

  nearestPlayerThing(x: number, y: number): Unit | BuildingObj | null {
    let best: Unit | BuildingObj | null = null;
    let bestD = Infinity;
    for (const u of this.units) {
      if (u.side !== 'player') continue;
      const d = Phaser.Math.Distance.Between(u.x, u.y, x, y);
      if (d < bestD) {
        bestD = d;
        best = u;
      }
    }
    for (const b of this.buildings) {
      if (b.side !== 'player' || b.hp <= 0) continue;
      const d = Phaser.Math.Distance.Between(b.x, b.y, x, y);
      if (d < bestD) {
        bestD = d;
        best = b;
      }
    }
    return best;
  }

  nearestEnemyUnit(x: number, y: number, maxD: number): Unit | null {
    let best: Unit | null = null;
    let bestD = maxD;
    for (const u of this.units) {
      if (u.side !== 'enemy') continue;
      const d = Phaser.Math.Distance.Between(u.x, u.y, x, y);
      if (d < bestD) {
        bestD = d;
        best = u;
      }
    }
    return best;
  }

  updateUnit(u: Unit, time: number, delta: number) {
    if (!u.active) return;
    const stats = STATS[u.role];

    switch (u.order.type) {
      case 'idle': {
        if (u.side === 'player' && u.role !== 'peasant') {
          const t = this.nearestEnemyUnit(u.x, u.y, 160);
          if (t) u.order = { type: 'attack', target: t };
        } else if (u.side === 'enemy') {
          const t = this.nearestPlayerThing(u.x, u.y);
          if (t) u.order = { type: 'attack', target: t };
        }
        break;
      }

      case 'move': {
        if (this.moveToward(u, u.order.x, u.order.y, stats.speed, delta, 6)) {
          u.order = { type: 'idle' };
        }
        break;
      }

      case 'attack': {
        const t = u.order.target;
        if (!t.active || t.hp <= 0) {
          u.order = { type: 'idle' };
          break;
        }
        // Raiders: mas gusto nilang lusubin ang malapit na player unit
        if (u.side === 'enemy' && !(t instanceof Unit)) {
          const near = this.units.find(
            (o) => o.side === 'player' && Phaser.Math.Distance.Between(o.x, o.y, u.x, u.y) < 110
          );
          if (near) u.order = { type: 'attack', target: near };
        }
        const cur = (u.order as Extract<Order, { type: 'attack' }>).target;
        const reach = stats.range + (cur instanceof BuildingObj ? 26 : 0);
        const d = Phaser.Math.Distance.Between(u.x, u.y, cur.x, cur.y);
        if (d > reach) {
          this.moveToward(u, cur.x, cur.y, stats.speed, delta, reach - 2);
        } else if (time - u.lastAtk >= stats.cd) {
          u.lastAtk = time;
          if (u.role === 'archer') {
            const dot = this.add.circle(u.x, u.y, 3, 0xd8e6f2).setDepth(4);
            this.tweens.add({
              targets: dot,
              x: cur.x,
              y: cur.y,
              duration: 140,
              onComplete: () => dot.destroy(),
            });
          }
          this.applyDamage(cur, stats.dmg);
        }
        break;
      }

      case 'gather': {
        const node = u.order.node;
        if (u.gatherPhase === 'to') {
          if (this.moveToward(u, node.x, node.y, stats.speed, delta, 26)) {
            u.gatherPhase = 'work';
            u.workT = 0;
          }
        } else if (u.gatherPhase === 'work') {
          u.workT += delta;
          if (u.workT >= 2200) {
            u.carry = { kind: node.getData('kind'), amt: 10 };
            u.gatherPhase = 'back';
          }
        } else {
          const town = this.buildings.find((b) => b.kind === 'town' && b.hp > 0);
          if (!town) {
            u.order = { type: 'idle' };
            break;
          }
          if (this.moveToward(u, town.x, town.y, stats.speed, delta, 45)) {
            if (u.carry) {
              if (u.carry.kind === 'rice') this.rice += u.carry.amt;
              else this.water += u.carry.amt;
              u.carry = null;
            }
            u.gatherPhase = 'to';
          }
        }
        break;
      }

      case 'train': {
        const b = u.order.building;
        if (b.hp <= 0) {
          u.order = { type: 'idle' };
          break;
        }
        const d = Phaser.Math.Distance.Between(u.x, u.y, b.x, b.y);
        if (d > 46) {
          this.moveToward(u, b.x, b.y, stats.speed, delta, 44);
        } else {
          u.workT += delta;
          if (u.workT >= 2600) {
            const to = u.order.to;
            u.role = to;
            u.setTexture(to);
            u.hp = STATS[to].hp;
            u.maxHp = STATS[to].hp;
            u.order = { type: 'idle' };
            this.emitSel();
          }
        }
        break;
      }
    }
  }

  moveToward(u: Unit, tx: number, ty: number, speed: number, delta: number, arriveDist: number): boolean {
    const d = Phaser.Math.Distance.Between(u.x, u.y, tx, ty);
    if (d <= arriveDist) return true;
    const step = (speed * delta) / 1000;
    if (step >= d) {
      u.setPosition(tx, ty);
      return true;
    }
    u.x += ((tx - u.x) / d) * step;
    u.y += ((ty - u.y) / d) * step;
    // Panatilihin sa loob ng playfield
    u.x = Phaser.Math.Clamp(u.x, 10, 1270);
    u.y = Phaser.Math.Clamp(u.y, TOP_UI + 14, BOTTOM_UI - 10);
    return false;
  }

  applyDamage(t: Unit | BuildingObj, dmg: number) {
    t.hp -= dmg;
    if (t.hp > 0) return;

    if (t instanceof Unit) {
      this.units = this.units.filter((u) => u !== t);
      if (this.selected.delete(t)) this.emitSel();
      t.destroy();
    } else {
      this.buildings = this.buildings.filter((b) => b !== t);
      const kind = t.kind;
      t.destroy();
      if (kind === 'camp') this.endGame(true);
      if (kind === 'town') this.endGame(false);
    }
  }

  endGame(victory: boolean) {
    if (this.gameOver) return;
    this.gameOver = true;
    this.barsG.clear();
    this.selG.clear();
    this.game.events.emit('gameend', victory);
  }

  drawBars() {
    const g = this.barsG;
    g.clear();

    for (const u of this.units) {
      if (this.selected.has(u)) {
        g.lineStyle(2, 0xd6e8c0, 0.9);
        g.strokeCircle(u.x, u.y, 14);
      }
      if (u.hp < u.maxHp) {
        const w = 22;
        g.fillStyle(0x1a1a1a, 0.8);
        g.fillRect(u.x - w / 2, u.y - 20, w, 4);
        g.fillStyle(u.side === 'player' ? 0x6fce58 : 0xce5844, 1);
        g.fillRect(u.x - w / 2, u.y - 20, w * (u.hp / u.maxHp), 4);
      }
      if (u.carry) {
        g.fillStyle(u.carry.kind === 'rice' ? 0xe8d84a : 0x4aa8e8, 1);
        g.fillCircle(u.x + 10, u.y - 10, 3);
      }
    }

    for (const b of this.buildings) {
      if (b.hp < b.maxHp) {
        const w = 48;
        g.fillStyle(0x1a1a1a, 0.8);
        g.fillRect(b.x - w / 2, b.y - b.height / 2 - 10, w, 5);
        g.fillStyle(b.side === 'player' ? 0x6fce58 : 0xce5844, 1);
        g.fillRect(b.x - w / 2, b.y - b.height / 2 - 10, w * (b.hp / b.maxHp), 5);
      }
    }
  }
}
