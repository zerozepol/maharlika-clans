import Phaser from 'phaser';

// Lahat ng textures ay procedurally generated para walang copyrighted assets.
export class BootScene extends Phaser.Scene {
  constructor() {
    super('boot');
  }

  create() {
    const g = this.add.graphics();

    const unit = (key: string, fill: number, ring: number, r = 10) => {
      g.clear();
      g.fillStyle(ring, 1);
      g.fillCircle(r + 2, r + 2, r + 2);
      g.fillStyle(fill, 1);
      g.fillCircle(r + 2, r + 2, r);
      g.generateTexture(key, (r + 2) * 2, (r + 2) * 2);
    };

    unit('peasant', 0xd9b26f, 0x6b5836, 8);
    unit('swordsman', 0xc94f38, 0x5e2318, 10);
    unit('archer', 0x4f86c9, 0x1e3a5e, 9);
    unit('raider', 0x3a3a3f, 0x141416, 10);

    const building = (key: string, w: number, h: number, wall: number, roof: number) => {
      g.clear();
      g.fillStyle(wall, 1);
      g.fillRect(0, h * 0.35, w, h * 0.65);
      g.fillStyle(roof, 1);
      g.fillTriangle(0, h * 0.38, w, h * 0.38, w / 2, 0);
      g.lineStyle(2, 0x1a140c, 1);
      g.strokeRect(0, h * 0.35, w, h * 0.65);
      g.generateTexture(key, w, h);
    };

    building('town', 72, 64, 0x8a6a42, 0x9c3d2e);
    building('dojo', 56, 50, 0x6e4a3a, 0x37271f);
    building('range', 56, 50, 0x4a5a6e, 0x27313d);
    building('camp', 72, 64, 0x2c2c30, 0x121214);

    // Rice paddy — patse ng luntiang palay sa tubig
    g.clear();
    g.fillStyle(0x3d6b8f, 1);
    g.fillRect(0, 0, 40, 40);
    g.fillStyle(0x9fc45a, 1);
    for (let i = 0; i < 5; i++)
      for (let j = 0; j < 5; j++) g.fillRect(3 + i * 8, 3 + j * 8, 3, 5);
    g.generateTexture('rice', 40, 40);

    // Balon (well) — pinagkukunan ng tubig
    g.clear();
    g.fillStyle(0x7d7f83, 1);
    g.fillCircle(18, 18, 16);
    g.fillStyle(0x3d6b8f, 1);
    g.fillCircle(18, 18, 10);
    g.generateTexture('well', 36, 36);

    this.scene.start('battle');
  }
}
