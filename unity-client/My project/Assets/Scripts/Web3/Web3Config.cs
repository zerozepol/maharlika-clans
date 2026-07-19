namespace Maharlika
{
    /// Parehong contracts ng Phaser version — Polygon Amoy testnet.
    /// Ilagay ang addresses pagkatapos ng `npm run deploy:amoy` sa contracts/.
    public static class Web3Config
    {
        public const string RiceToken = "";
        public const string BattleRewards = "";
        public const string HeroNFT = "";

        public const string ChainIdHex = "0x13882"; // Polygon Amoy (80002)
        public const string ChainName = "Polygon Amoy Testnet";
        public const string RpcUrl = "https://rpc-amoy.polygon.technology";
        public const string CurrencySymbol = "POL";
    }
}
