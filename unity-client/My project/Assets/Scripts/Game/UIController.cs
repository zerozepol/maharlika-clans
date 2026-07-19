using System.Linq;
using UnityEngine;

namespace Maharlika
{
    /// IMGUI-based HUD, styled na parang lumang kahoy na war-room panel.
    /// Kapag gusto na ng mas sopistikadong UI: ilipat sa UI Toolkit.
    public class UIController : MonoBehaviour
    {
        private const float TopBar = 66f;
        private const float BottomBar = 100f;

        private SelectionController _sel;

        private static Texture2D _panelTex;
        private static Texture2D _btnTex;
        private static Texture2D _btnHoverTex;
        private static Texture2D _barBgTex;
        private static Texture2D _barFillTex;
        private static Texture2D _riceTex;
        private static Texture2D _waterTex;
        private GUIStyle _label;
        private GUIStyle _labelDim;
        private GUIStyle _title;
        private GUIStyle _btn;
        private GUIStyle _big;
        private GUIStyle _toast;

        public static bool PointerOverUI(Vector2 mousePos)
        {
            float guiY = Screen.height - mousePos.y;
            return guiY < TopBar || guiY > Screen.height - BottomBar;
        }

        private void Start()
        {
            _sel = GetComponent<SelectionController>();
        }

        private static Texture2D Solid(Color c)
        {
            var t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }

        private void EnsureStyles()
        {
            if (_panelTex == null)
            {
                _panelTex = Solid(new Color(0.10f, 0.08f, 0.06f, 0.94f));
                _btnTex = Solid(new Color(0.28f, 0.20f, 0.12f));
                _btnHoverTex = Solid(new Color(0.42f, 0.30f, 0.16f));
                _barBgTex = Solid(new Color(0.18f, 0.15f, 0.11f));
                _barFillTex = Solid(new Color(0.85f, 0.70f, 0.44f));
                _riceTex = Solid(new Color(0.90f, 0.78f, 0.35f));
                _waterTex = Solid(new Color(0.36f, 0.62f, 0.85f));
            }

            _label ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.93f, 0.90f, 0.80f) },
            };
            _labelDim ??= new GUIStyle(_label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Normal,
                normal = { textColor = new Color(0.72f, 0.68f, 0.58f) },
            };
            _title ??= new GUIStyle(_label)
            {
                fontSize = 15,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.83f, 0.60f, 0.30f) },
            };
            _btn ??= new GUIStyle(GUI.skin.button)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                normal = { background = _btnTex, textColor = new Color(0.93f, 0.90f, 0.80f) },
                hover = { background = _btnHoverTex, textColor = Color.white },
                active = { background = _btnHoverTex, textColor = Color.white },
            };
            _big ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 52,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.88f, 0.93f, 0.66f) },
            };
            _toast ??= new GUIStyle(_label)
            {
                fontSize = 19,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.95f, 0.88f, 0.62f) },
            };
        }

        private void OnGUI()
        {
            var gm = GameManager.I;
            if (gm == null) return;
            EnsureStyles();

            // ===== Top bar =====
            GUI.DrawTexture(new Rect(0, 0, Screen.width, TopBar), _panelTex);
            GUI.DrawTexture(new Rect(0, TopBar - 2, Screen.width, 2), _riceTex);

            // Resources na may kulay na icon
            GUI.DrawTexture(new Rect(16, 12, 16, 16), _riceTex);
            GUI.Label(new Rect(38, 9, 130, 24),
                $"{(int)gm.Rice} +{gm.FarmLevel * GameManager.RicePerFarmLevel:0.#}/s", _label);
            GUI.DrawTexture(new Rect(170, 12, 16, 16), _waterTex);
            GUI.Label(new Rect(192, 9, 130, 24),
                $"{(int)gm.Water} +{gm.WellLevel * GameManager.WaterPerWellLevel:0.#}/s", _label);
            GUI.Label(new Rect(330, 9, 160, 24),
                $"Pop {gm.Units.Count(u => u != null && u.Side == Side.Player)}/{GameConfig.PopCap}", _label);

            GUI.Label(new Rect(16, 38, 130, 20), "Peasant spawn", _labelDim);
            GUI.DrawTexture(new Rect(140, 44, 140, 9), _barBgTex);
            GUI.DrawTexture(new Rect(140, 44, 140 * Mathf.Clamp01(gm.SpawnFrac), 9), _barFillTex);

            GUI.Label(new Rect(310, 38, 320, 20),
                $"Wave {gm.WaveIdx}  •  susunod na raid: {(int)gm.NextWaveIn}s", _labelDim);

            // Travian-style upgrades: passive production levels (kanang bahagi ng row 2)
            var smallBtn = new GUIStyle(_btn) { fontSize = 12 };
            if (GUI.Button(new Rect(Screen.width - 540, 34, 160, 26),
                    $"Farm Lv{gm.FarmLevel}  ↑{gm.FarmUpgradeCost}R", smallBtn))
                gm.UpgradeFarm();
            if (GUI.Button(new Rect(Screen.width - 372, 34, 160, 26),
                    $"Well Lv{gm.WellLevel}  ↑{gm.WellUpgradeCost}R", smallBtn))
                gm.UpgradeWell();

            // Title sa gitna
            GUI.Label(new Rect(Screen.width / 2f - 140, 6, 280, 24), "MAHARLIKA CLANS", _title);
            GUI.Label(new Rect(Screen.width / 2f - 140, 28, 280, 20), "— web3 skirmish —",
                new GUIStyle(_labelDim) { alignment = TextAnchor.MiddleCenter, fontSize = 11 });

            // Wallet
            var w3 = Web3Bridge.I;
            string walletLabel = w3 == null || string.IsNullOrEmpty(w3.Address)
                ? (w3 != null && !string.IsNullOrEmpty(w3.Status) ? w3.Status : "Hindi konektado")
                : $"{Short(w3.Address)}  •  {w3.RiceBalance} RICE  •  {w3.HeroCount} hero";
            GUI.Label(new Rect(Screen.width - 560, 9, 380, 24), walletLabel,
                new GUIStyle(_labelDim) { alignment = TextAnchor.MiddleRight });
            if (GUI.Button(new Rect(Screen.width - 166, 13, 150, 40), "Connect Wallet", _btn))
                w3?.Connect();

            // ===== Bottom bar =====
            float by = Screen.height - BottomBar;
            GUI.DrawTexture(new Rect(0, by, Screen.width, BottomBar), _panelTex);
            GUI.DrawTexture(new Rect(0, by, Screen.width, 2), _riceTex);

            var summary = _sel != null ? _sel.SelectionSummary() : null;
            string selText = summary == null || summary.Count == 0
                ? "Semi-auto ang laro: kusang nag-aani at dumedepensa ang nayon. LUSUBIN kapag handa na!  •  WASD camera"
                : "Napili: " + string.Join(", ", summary.Select(kv => $"{kv.Value} {kv.Key}"));
            GUI.Label(new Rect(16, by + 8, Screen.width - 32, 22), selText, _labelDim);

            // Ang dalawang pinakamahalagang aksyon — malaki at nasa unahan
            var atkStyle = new GUIStyle(_btn) { fontSize = 15 };
            atkStyle.normal.textColor = new Color(1f, 0.85f, 0.75f);
            if (GUI.Button(new Rect(16, by + 40, 150, 46), "LUSUBIN!", atkStyle))
                gm.AttackAll();
            if (GUI.Button(new Rect(174, by + 40, 110, 46), "Umuwi", _btn))
                gm.RallyHome();

            if (GUI.Button(new Rect(300, by + 40, 165, 46), $"Swordsman ({GameConfig.SwordsmanRiceCost}R)", _btn))
                gm.TrainUnit(Role.Swordsman);
            if (GUI.Button(new Rect(473, by + 40, 175, 46), $"Archer ({GameConfig.ArcherRiceCost}R {GameConfig.ArcherWaterCost}T)", _btn))
                gm.TrainUnit(Role.Archer);
            if (GUI.Button(new Rect(656, by + 40, 150, 46), gm.AutoTrain ? "Auto-Train: ON" : "Auto-Train: OFF", _btn))
                gm.AutoTrain = !gm.AutoTrain;
            if (GUI.Button(new Rect(814, by + 40, 150, 46), "Summon Hero", _btn))
                TrySummonHero(gm);
            if (GUI.Button(new Rect(972, by + 40, 130, 46), "Mint Hero", _btn))
                TryMintHero();

            // Toast
            if (Time.time < gm.ToastUntil && !string.IsNullOrEmpty(gm.Toast))
                GUI.Label(new Rect(0, by - 52, Screen.width, 34), gm.Toast, _toast);

            // Drag rect — gintong border
            if (_sel != null && _sel.IsDragging)
            {
                var r = _sel.DragRectGui;
                GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1.5f), _riceTex);
                GUI.DrawTexture(new Rect(r.x, r.yMax, r.width, 1.5f), _riceTex);
                GUI.DrawTexture(new Rect(r.x, r.y, 1.5f, r.height), _riceTex);
                GUI.DrawTexture(new Rect(r.xMax, r.y, 1.5f, r.height), _riceTex);
            }

            // End screens
            if (gm.State != GameState.Playing) DrawEndScreen(gm);
        }

        private void TrySummonHero(GameManager gm)
        {
            var w3 = Web3Bridge.I;
            if (w3 == null || string.IsNullOrEmpty(w3.Address))
            {
                gm.ShowToast("I-connect muna ang wallet!");
                return;
            }
            if (w3.ContractsConfigured && w3.HeroCount == 0)
            {
                gm.ShowToast("Wala kang Hero NFT — i-mint muna!");
                return;
            }
            gm.SummonHero();
        }

        private void TryMintHero()
        {
            var w3 = Web3Bridge.I;
            var gm = GameManager.I;
            if (w3 == null || string.IsNullOrEmpty(w3.Address))
            {
                gm.ShowToast("I-connect muna ang wallet!");
                return;
            }
            gm.ShowToast("Nagmi-mint ng Hero NFT...");
            w3.MintHero(Random.Range(0, 3));
        }

        private void DrawEndScreen(GameManager gm)
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _panelTex);
            bool victory = gm.State == GameState.Victory;
            var style = new GUIStyle(_big);
            if (!victory) style.normal.textColor = new Color(0.91f, 0.55f, 0.50f);
            GUI.Label(new Rect(0, Screen.height / 2f - 150, Screen.width, 64),
                victory ? "PANALO KA!" : "BAGSAK ANG NAYON...", style);

            float cx = Screen.width / 2f;
            if (victory)
            {
                if (GUI.Button(new Rect(cx - 180, Screen.height / 2f - 56, 360, 52), "I-claim ang 100 $RICE (on-chain)", _btn))
                    Web3Bridge.I?.ClaimVictory();
                var w3 = Web3Bridge.I;
                if (w3 != null && !string.IsNullOrEmpty(w3.Status))
                    GUI.Label(new Rect(0, Screen.height / 2f + 74, Screen.width, 26), w3.Status,
                        new GUIStyle(_labelDim) { alignment = TextAnchor.MiddleCenter });
            }
            if (GUI.Button(new Rect(cx - 110, Screen.height / 2f + 12, 220, 48), "Maglaro Ulit", _btn))
                gm.Restart();
        }

        private static string Short(string addr) =>
            addr.Length > 10 ? $"{addr[..6]}...{addr[^4..]}" : addr;
    }
}
