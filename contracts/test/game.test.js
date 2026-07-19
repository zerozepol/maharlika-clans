const { expect } = require("chai");
const { ethers } = require("hardhat");

describe("Maharlika Clans contracts", function () {
  let rice, rewards, hero, owner, player;

  beforeEach(async function () {
    [owner, player] = await ethers.getSigners();
    rice = await ethers.deployContract("RiceToken");
    rewards = await ethers.deployContract("BattleRewards", [await rice.getAddress()]);
    hero = await ethers.deployContract("HeroNFT");
    await rice.setRewarder(await rewards.getAddress(), true);
  });

  it("mints RICE on victory claim", async function () {
    await rewards.connect(player).claimVictory();
    expect(await rice.balanceOf(player.address)).to.equal(ethers.parseEther("100"));
  });

  it("blocks a second claim during cooldown", async function () {
    await rewards.connect(player).claimVictory();
    let failed = false;
    try {
      await rewards.connect(player).claimVictory();
    } catch (err) {
      failed = true;
      expect(err.message).to.include("cooldown");
    }
    expect(failed).to.equal(true);
  });

  it("random address cannot mint RICE directly", async function () {
    let failed = false;
    try {
      await rice.connect(player).mint(player.address, 1n);
    } catch (err) {
      failed = true;
      expect(err.message).to.include("not a rewarder");
    }
    expect(failed).to.equal(true);
  });

  it("mints hero NFT with clan and on-chain metadata", async function () {
    await hero.connect(player).mintHero(2);
    expect(await hero.ownerOf(1)).to.equal(player.address);
    expect(await hero.clanOf(1)).to.equal(2n);
    const uri = await hero.tokenURI(1);
    expect(uri).to.include("data:application/json;base64,");
    const json = JSON.parse(Buffer.from(uri.split(",")[1], "base64").toString());
    expect(json.name).to.include("Bakal Hero #1");
  });

  it("enforces per-wallet hero mint limit", async function () {
    await hero.connect(player).mintHero(0);
    await hero.connect(player).mintHero(1);
    await hero.connect(player).mintHero(2);
    let failed = false;
    try {
      await hero.connect(player).mintHero(0);
    } catch (err) {
      failed = true;
      expect(err.message).to.include("wallet limit");
    }
    expect(failed).to.equal(true);
  });
});
