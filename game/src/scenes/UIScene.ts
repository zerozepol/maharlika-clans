import Phaser from 'phaser';
import {
  connectWallet,
  claimVictory,
  getRiceBalance,
  getHeroCount,
  mintHero,
  contractsConfigured,
} from '../web3/wallet';

interface HudData {
  rice: number;
  water: number;
  pop: number;
  popCap: number;
  spawnFrac: number;
  wave: number;
  nextWaveIn: number;
}

export class UIScene extends Phaser.Scene {
  resText!: Phaser.GameObjects.Text;
  waveText!: Phaser.GameObjects.Text;
  selText!: Phaser.GameObjects.Text;
  toastText!: Phaser.GameObjects.Text;
  walletText!: Phaser.GameObjects.Text;
  spawnBar!: Phaser.GameObjects.Graphics;
  address: string | null = null;
  heroCount = 0;

  constructor() {
    super('ui');
  }

  create() {
    const W = 1280;
    const H = 720;

    // Top bar
    this.add.rectangle(W / 2, 28, W, 56, 0x14180f, 0.95).setDepth(10);
    this.resText = this.txt(16, 10, '', 18).setDepth(11);
    this.add.text(16, 34, 'Peasant spawn:', { fontFamily: 'monospace', fontSize: '12px', color: '#8a9a78' }).setDepth(11);
    this.spawnBar = this.add.graphics().setDepth(11);
    this.waveText = this.txt(480, 10, '', 16).setDepth(11);
    this.walletText = this.txt(880, 10, '', 14).setDepth(11);

    this.button(1180, 28, 170, 36, 'Connect Wallet', async () => {
      try {
        this.walletStatus('Kumokonekta...');
        this.address = await connectWallet();
        await this.refreshWallet();
      } catch (e) {
        this.walletStatus(shortErr(e));
      }
    });

    // Bottom bar
    this.add.rectangle(W / 2, H - 42, W, 84, 0x14180f, 0.95).setDepth(10);
    this.selText = this.txt(16, H - 66, 'Wala kang napipiling unit', 14).setDepth(11);

    this.button(120, H - 26, 210, 34, 'Train Swordsman (40 rice)', () =>
      this.game.events.emit('cmd-train', 'swordsman')
    );
    this.button(350, H - 26, 230, 34, 'Train Archer (30 rice, 20 tubig)', () =>
      this.game.events.emit('cmd-train', 'archer')
    );
    this.button(560, H - 26, 170, 34, 'Summon NFT Hero', () => {
      if (!this.address) {
        this.showToast('I-connect muna ang wallet!');
        return;
      }
      if (contractsConfigured() && this.heroCount === 0) {
        this.showToast('Wala kang Hero NFT — i-mint muna!');
        return;
      }
      this.game.events.emit('cmd-hero');
    });
    this.button(740, H - 26, 160, 34, 'Mint Hero NFT', async () => {
      try {
        if (!this.address) {
          this.showToast('I-connect muna ang wallet!');
          return;
        }
        this.showToast('Nagmi-mint ng Hero NFT...');
        await mintHero(Math.floor(Math.random() * 3));
        await this.refreshWallet();
        this.showToast('Na-mint ang Hero NFT!');
      } catch (e) {
        this.showToast(shortErr(e));
      }
    });

    this.toastText = this.txt(W / 2, H - 110, '', 16)
      .setOrigin(0.5, 0.5)
      .setDepth(12)
      .setAlpha(0);

    // Game events — tanggalin ang sariling listeners sa shutdown para walang dobleng handler pag nag-restart
    const ev = this.game.events;
    const onHud = (d: HudData) => this.onHud(d);
    const onSel = (c: Record<string, number>) => this.onSel(c);
    const onToast = (m: string) => this.showToast(m);
    const onEnd = (victory: boolean) => this.onGameEnd(victory);
    ev.on('hud', onHud);
    ev.on('selinfo', onSel);
    ev.on('toast', onToast);
    ev.on('gameend', onEnd);
    this.events.once('shutdown', () => {
      ev.off('hud', onHud);
      ev.off('selinfo', onSel);
      ev.off('toast', onToast);
      ev.off('gameend', onEnd);
    });

    this.walletStatus('Hindi pa konektado ang wallet');
  }

  txt(x: number, y: number, s: string, size: number) {
    return this.add.text(x, y, s, {
      fontFamily: 'monospace',
      fontSize: `${size}px`,
      color: '#e8eadd',
    });
  }

  button(cx: number, cy: number, w: number, h: number, label: string, onClick: () => void) {
    const bg = this.add
      .rectangle(cx, cy, w, h, 0x3a4a2e)
      .setStrokeStyle(1, 0x6a7a58)
      .setDepth(11)
      .setInteractive({ useHandCursor: true });
    const t = this.add
      .text(cx, cy, label, { fontFamily: 'monospace', fontSize: '12px', color: '#e8eadd' })
      .setOrigin(0.5, 0.5)
      .setDepth(12);
    bg.on('pointerover', () => bg.setFillStyle(0x4c5e3c));
    bg.on('pointerout', () => bg.setFillStyle(0x3a4a2e));
    bg.on('pointerdown', (p: Phaser.Input.Pointer, _x: number, _y: number, event: Phaser.Types.Input.EventData) => {
      event.stopPropagation();
      onClick();
    });
    return { bg, t };
  }

  onHud(d: HudData) {
    this.resText.setText(`Rice: ${d.rice}   Tubig: ${d.water}   Pop: ${d.pop}/${d.popCap}`);
    this.waveText.setText(`Wave ${d.wave}  |  Susunod na raid: ${d.nextWaveIn}s`);
    this.spawnBar.clear();
    this.spawnBar.fillStyle(0x2a2e22, 1);
    this.spawnBar.fillRect(130, 38, 120, 8);
    this.spawnBar.fillStyle(0xd9b26f, 1);
    this.spawnBar.fillRect(130, 38, 120 * Phaser.Math.Clamp(d.spawnFrac, 0, 1), 8);
  }

  onSel(c: Record<string, number>) {
    const parts: string[] = [];
    if (c.peasant) parts.push(`${c.peasant} peasant`);
    if (c.swordsman) parts.push(`${c.swordsman} swordsman`);
    if (c.archer) parts.push(`${c.archer} archer`);
    if (c.hero) parts.push(`${c.hero} hero`);
    this.selText.setText(
      parts.length
        ? `Napili: ${parts.join(', ')}  |  Right-click: galaw / lusob / mag-ani`
        : 'Mag-drag para pumili ng units. Right-click para utusan.'
    );
  }

  showToast(m: string) {
    this.toastText.setText(m).setAlpha(1);
    this.tweens.killTweensOf(this.toastText);
    this.tweens.add({ targets: this.toastText, alpha: 0, delay: 2200, duration: 500 });
  }

  walletStatus(s: string) {
    this.walletText.setText(s);
  }

  async refreshWallet() {
    if (!this.address) return;
    const short = `${this.address.slice(0, 6)}...${this.address.slice(-4)}`;
    if (!contractsConfigured()) {
      this.walletStatus(`${short} (contracts: hindi pa deployed)`);
      return;
    }
    try {
      const [bal, heroes] = await Promise.all([
        getRiceBalance(this.address),
        getHeroCount(this.address),
      ]);
      this.heroCount = heroes;
      this.walletStatus(`${short}  |  ${bal} RICE  |  ${heroes} hero NFT`);
    } catch (e) {
      this.walletStatus(`${short} (${shortErr(e)})`);
    }
  }

  onGameEnd(victory: boolean) {
    const W = 1280;
    const H = 720;
    this.add.rectangle(W / 2, H / 2, W, H, 0x000000, 0.65).setDepth(20);
    this.add
      .text(W / 2, H / 2 - 90, victory ? 'PANALO KA!' : 'BAGSAK ANG NAYON...', {
        fontFamily: 'monospace',
        fontSize: '48px',
        color: victory ? '#d6e8a0' : '#e8a0a0',
      })
      .setOrigin(0.5)
      .setDepth(21);

    const status = this.txt(W / 2, H / 2 + 90, '', 14).setOrigin(0.5).setDepth(21);

    if (victory) {
      const claim = this.button(W / 2, H / 2 - 10, 300, 44, 'I-claim ang 100 $RICE (on-chain)', async () => {
        try {
          status.setText('Ipinapadala ang claim transaction...');
          const hash = await claimVictory();
          status.setText(`Na-claim! Tx: ${hash.slice(0, 14)}...`);
          await this.refreshWallet();
        } catch (e) {
          status.setText(shortErr(e));
        }
      });
      claim.bg.setDepth(21);
      claim.t.setDepth(22);
    }

    const again = this.button(W / 2, H / 2 + 50, 200, 40, 'Maglaro Ulit', () => {
      this.scene.get('battle').scene.restart();
      this.scene.restart();
    });
    again.bg.setDepth(21);
    again.t.setDepth(22);
  }
}

function shortErr(e: unknown): string {
  const m = e instanceof Error ? e.message : String(e);
  return m.length > 90 ? m.slice(0, 90) + '...' : m;
}
