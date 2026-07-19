const { ethers, network } = require("hardhat");

async function main() {
  const [deployer] = await ethers.getSigners();
  if (!deployer) {
    throw new Error("Walang deployer account. Ilagay ang PRIVATE_KEY sa contracts/.env");
  }
  console.log(`Network: ${network.name}`);
  console.log(`Deployer: ${deployer.address}`);

  const rice = await ethers.deployContract("RiceToken");
  await rice.waitForDeployment();
  console.log(`RiceToken:     ${await rice.getAddress()}`);

  const rewards = await ethers.deployContract("BattleRewards", [await rice.getAddress()]);
  await rewards.waitForDeployment();
  console.log(`BattleRewards: ${await rewards.getAddress()}`);

  const hero = await ethers.deployContract("HeroNFT");
  await hero.waitForDeployment();
  console.log(`HeroNFT:       ${await hero.getAddress()}`);

  const tx = await rice.setRewarder(await rewards.getAddress(), true);
  await tx.wait();
  console.log("BattleRewards ay naka-authorize na mag-mint ng RICE.");

  console.log("\nIlagay ang addresses na ito sa game/src/web3/config.ts");
}

main().catch((err) => {
  console.error(err);
  process.exitCode = 1;
});
