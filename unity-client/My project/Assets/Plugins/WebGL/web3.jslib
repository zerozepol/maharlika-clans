// MetaMask bridge para sa Unity WebGL.
// Walang external library — direktang JSON-RPC calls sa window.ethereum.
// Function selectors (na-compute gamit ang ethers):
//   claimVictory()      -> 0x1abddf33
//   mintHero(uint8)     -> 0xaac5157d
//   balanceOf(address)  -> 0x70a08231
mergeInto(LibraryManager.library, {
  JS_Web3Init: function (rice, rewards, hero, chainId, chainName, rpc, currency) {
    window.__w3 = {
      rice: UTF8ToString(rice),
      rewards: UTF8ToString(rewards),
      hero: UTF8ToString(hero),
      chainId: UTF8ToString(chainId),
      chainName: UTF8ToString(chainName),
      rpc: UTF8ToString(rpc),
      currency: UTF8ToString(currency),
      account: null,
    };
  },

  JS_Web3Connect: function () {
    (async function () {
      try {
        if (!window.ethereum) throw new Error("Walang crypto wallet - i-install ang MetaMask");
        var cfg = window.__w3;
        var accounts = await window.ethereum.request({ method: "eth_requestAccounts" });
        if (!accounts || !accounts.length) throw new Error("Walang account na pinayagan");
        cfg.account = accounts[0];
        try {
          await window.ethereum.request({
            method: "wallet_switchEthereumChain",
            params: [{ chainId: cfg.chainId }],
          });
        } catch (switchErr) {
          await window.ethereum.request({
            method: "wallet_addEthereumChain",
            params: [{
              chainId: cfg.chainId,
              chainName: cfg.chainName,
              rpcUrls: [cfg.rpc],
              nativeCurrency: { name: cfg.currency, symbol: cfg.currency, decimals: 18 },
            }],
          });
        }
        SendMessage("Web3Bridge", "OnConnected", cfg.account);
      } catch (e) {
        SendMessage("Web3Bridge", "OnWeb3Error", e && e.message ? e.message : String(e));
      }
    })();
  },

  JS_Web3Claim: function () {
    (async function () {
      try {
        var cfg = window.__w3;
        var txHash = await window.ethereum.request({
          method: "eth_sendTransaction",
          params: [{ from: cfg.account, to: cfg.rewards, data: "0x1abddf33" }],
        });
        // Hintayin ang receipt
        for (var i = 0; i < 60; i++) {
          var receipt = await window.ethereum.request({
            method: "eth_getTransactionReceipt",
            params: [txHash],
          });
          if (receipt) {
            if (receipt.status === "0x0") throw new Error("Nag-revert ang transaction (baka cooldown pa)");
            break;
          }
          await new Promise(function (r) { setTimeout(r, 2000); });
        }
        SendMessage("Web3Bridge", "OnTxDone", txHash);
      } catch (e) {
        SendMessage("Web3Bridge", "OnWeb3Error", e && e.message ? e.message : String(e));
      }
    })();
  },

  JS_Web3MintHero: function (clan) {
    (async function () {
      try {
        var cfg = window.__w3;
        var clanHex = clan.toString(16).padStart(64, "0");
        var txHash = await window.ethereum.request({
          method: "eth_sendTransaction",
          params: [{ from: cfg.account, to: cfg.hero, data: "0xaac5157d" + clanHex }],
        });
        for (var i = 0; i < 60; i++) {
          var receipt = await window.ethereum.request({
            method: "eth_getTransactionReceipt",
            params: [txHash],
          });
          if (receipt) {
            if (receipt.status === "0x0") throw new Error("Nag-revert ang mint (baka umabot na sa wallet limit)");
            break;
          }
          await new Promise(function (r) { setTimeout(r, 2000); });
        }
        SendMessage("Web3Bridge", "OnTxDone", txHash);
      } catch (e) {
        SendMessage("Web3Bridge", "OnWeb3Error", e && e.message ? e.message : String(e));
      }
    })();
  },

  JS_Web3Refresh: function () {
    (async function () {
      try {
        var cfg = window.__w3;
        var padded = cfg.account.replace("0x", "").padStart(64, "0");
        var data = "0x70a08231" + padded;

        var riceHex = await window.ethereum.request({
          method: "eth_call",
          params: [{ to: cfg.rice, data: data }, "latest"],
        });
        var heroHex = await window.ethereum.request({
          method: "eth_call",
          params: [{ to: cfg.hero, data: data }, "latest"],
        });
        var rice = Number(BigInt(riceHex) / BigInt("1000000000000000000"));
        var heroes = Number(BigInt(heroHex));
        SendMessage("Web3Bridge", "OnBalances", rice + "|" + heroes);
      } catch (e) {
        SendMessage("Web3Bridge", "OnWeb3Error", e && e.message ? e.message : String(e));
      }
    })();
  },
});
