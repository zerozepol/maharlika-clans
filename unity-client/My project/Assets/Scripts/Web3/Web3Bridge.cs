using System.Runtime.InteropServices;
using UnityEngine;

namespace Maharlika
{
    /// Tulay papunta sa MetaMask sa WebGL build (tingnan ang Assets/Plugins/WebGL/web3.jslib).
    /// Ang mga callback (OnConnected, OnBalances, atbp.) ay tinatawag ng jslib
    /// gamit ang SendMessage sa GameObject na pinangalanang "Web3Bridge".
    public class Web3Bridge : MonoBehaviour
    {
        public static Web3Bridge I { get; private set; }

        public string Address = "";
        public string RiceBalance = "0";
        public int HeroCount;
        public string Status = "";

        public bool ContractsConfigured =>
            Web3Config.RiceToken.Length > 0 &&
            Web3Config.BattleRewards.Length > 0 &&
            Web3Config.HeroNFT.Length > 0;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void JS_Web3Init(
            string riceToken, string rewards, string heroNft,
            string chainIdHex, string chainName, string rpcUrl, string currency);
        [DllImport("__Internal")] private static extern void JS_Web3Connect();
        [DllImport("__Internal")] private static extern void JS_Web3Claim();
        [DllImport("__Internal")] private static extern void JS_Web3MintHero(int clan);
        [DllImport("__Internal")] private static extern void JS_Web3Refresh();
#endif

        private void Awake()
        {
            I = this;
            gameObject.name = "Web3Bridge"; // kailangan ng SendMessage mula sa jslib
        }

        private void Start()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            JS_Web3Init(Web3Config.RiceToken, Web3Config.BattleRewards, Web3Config.HeroNFT,
                Web3Config.ChainIdHex, Web3Config.ChainName, Web3Config.RpcUrl, Web3Config.CurrencySymbol);
#endif
        }

        public void Connect()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Status = "Kumokonekta...";
            JS_Web3Connect();
#else
            Status = "Wallet: sa WebGL build lang gumagana";
#endif
        }

        public void ClaimVictory()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!Ready()) return;
            Status = "Ipinapadala ang claim transaction...";
            JS_Web3Claim();
#else
            Status = "Claim: sa WebGL build lang gumagana";
#endif
        }

        public void MintHero(int clan)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!Ready()) return;
            Status = "Nagmi-mint ng Hero NFT...";
            JS_Web3MintHero(clan);
#else
            Status = "Mint: sa WebGL build lang gumagana";
#endif
        }

        public void Refresh()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (ContractsConfigured && Address.Length > 0) JS_Web3Refresh();
#endif
        }

        private bool Ready()
        {
            if (Address.Length == 0)
            {
                Status = "I-connect muna ang wallet!";
                return false;
            }
            if (!ContractsConfigured)
            {
                Status = "Hindi pa naka-deploy ang contracts (tingnan ang README)";
                return false;
            }
            return true;
        }

        // ---------- Callbacks mula sa jslib ----------

        public void OnConnected(string addr)
        {
            Address = addr;
            Status = "";
            Refresh();
        }

        public void OnBalances(string riceAndHeroes)
        {
            // Format: "<rice>|<heroCount>"
            var parts = riceAndHeroes.Split('|');
            if (parts.Length == 2)
            {
                RiceBalance = parts[0];
                int.TryParse(parts[1], out HeroCount);
            }
        }

        public void OnTxDone(string hash)
        {
            Status = $"Tagumpay! Tx: {hash[..10]}...";
            GameManager.I?.ShowToast("Na-confirm ang transaction!");
            Refresh();
        }

        public void OnWeb3Error(string msg)
        {
            Status = msg.Length > 80 ? msg[..80] + "..." : msg;
        }
    }
}
