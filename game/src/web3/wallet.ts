import {
  createPublicClient,
  createWalletClient,
  custom,
  formatUnits,
  http,
  type Address,
} from 'viem';
import { CHAIN, CONTRACTS } from './config';

const erc20Abi = [
  {
    type: 'function',
    name: 'balanceOf',
    stateMutability: 'view',
    inputs: [{ name: 'account', type: 'address' }],
    outputs: [{ type: 'uint256' }],
  },
] as const;

const rewardsAbi = [
  {
    type: 'function',
    name: 'claimVictory',
    stateMutability: 'nonpayable',
    inputs: [],
    outputs: [],
  },
] as const;

const heroAbi = [
  {
    type: 'function',
    name: 'balanceOf',
    stateMutability: 'view',
    inputs: [{ name: 'owner', type: 'address' }],
    outputs: [{ type: 'uint256' }],
  },
  {
    type: 'function',
    name: 'mintHero',
    stateMutability: 'nonpayable',
    inputs: [{ name: 'clan', type: 'uint8' }],
    outputs: [{ type: 'uint256' }],
  },
] as const;

const publicClient = createPublicClient({ chain: CHAIN, transport: http() });

export function contractsConfigured(): boolean {
  return Boolean(CONTRACTS.riceToken && CONTRACTS.battleRewards && CONTRACTS.heroNFT);
}

function requireEthereum() {
  if (!window.ethereum) {
    throw new Error('Walang nakitang crypto wallet. I-install ang MetaMask.');
  }
  return window.ethereum;
}

function walletClient() {
  return createWalletClient({ chain: CHAIN, transport: custom(requireEthereum()) });
}

async function requireAccount(): Promise<Address> {
  const [addr] = await walletClient().requestAddresses();
  if (!addr) throw new Error('Walang naka-unlock na account sa wallet.');
  return addr;
}

export async function connectWallet(): Promise<string> {
  const client = walletClient();
  const [addr] = await client.requestAddresses();
  if (!addr) throw new Error('Walang account na pinayagan.');
  try {
    await client.switchChain({ id: CHAIN.id });
  } catch {
    try {
      await client.addChain({ chain: CHAIN });
      await client.switchChain({ id: CHAIN.id });
    } catch {
      throw new Error(`Ilipat ang wallet sa ${CHAIN.name} network.`);
    }
  }
  return addr;
}

function requireContracts() {
  if (!contractsConfigured()) {
    throw new Error('Hindi pa naka-deploy ang contracts. Tingnan ang README.');
  }
}

export async function getRiceBalance(address: string): Promise<string> {
  requireContracts();
  const bal = await publicClient.readContract({
    address: CONTRACTS.riceToken as Address,
    abi: erc20Abi,
    functionName: 'balanceOf',
    args: [address as Address],
  });
  return Number(formatUnits(bal, 18)).toLocaleString();
}

export async function getHeroCount(address: string): Promise<number> {
  requireContracts();
  const bal = await publicClient.readContract({
    address: CONTRACTS.heroNFT as Address,
    abi: heroAbi,
    functionName: 'balanceOf',
    args: [address as Address],
  });
  return Number(bal);
}

export async function claimVictory(): Promise<string> {
  requireContracts();
  const account = await requireAccount();
  const hash = await walletClient().writeContract({
    address: CONTRACTS.battleRewards as Address,
    abi: rewardsAbi,
    functionName: 'claimVictory',
    account,
  });
  await publicClient.waitForTransactionReceipt({ hash });
  return hash;
}

export async function mintHero(clan: number): Promise<string> {
  requireContracts();
  const account = await requireAccount();
  const hash = await walletClient().writeContract({
    address: CONTRACTS.heroNFT as Address,
    abi: heroAbi,
    functionName: 'mintHero',
    args: [clan],
    account,
  });
  await publicClient.waitForTransactionReceipt({ hash });
  return hash;
}
