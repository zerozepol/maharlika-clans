import { polygonAmoy } from 'viem/chains';

// Ang napiling chain: Polygon (Amoy testnet muna habang dev).
// Para sa mainnet: import { polygon } at palitan ang CHAIN.
// Portable din sa Base — import { base, baseSepolia } lang.
export const CHAIN = polygonAmoy;

// Ilagay dito ang addresses pagkatapos mag-deploy:
//   cd contracts && npm run deploy:amoy
export const CONTRACTS = {
  riceToken: '' as `0x${string}` | '',
  battleRewards: '' as `0x${string}` | '',
  heroNFT: '' as `0x${string}` | '',
};
