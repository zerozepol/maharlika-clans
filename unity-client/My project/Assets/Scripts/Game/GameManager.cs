using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Maharlika
{
    public enum GameState { Playing, Victory, Defeat }

    public class GameManager : MonoBehaviour
    {
        public static GameManager I { get; private set; }

        public GameState State = GameState.Playing;
        public float Rice;
        public float Water;
        public int WaveIdx;
        public float NextWaveIn;
        public float SpawnFrac;
        public bool HeroSummoned;
        public bool AutoTrain = true;
        public string Toast = "";
        public float ToastUntil;

        // Travian-style auto-farm: passive production na may levels at persistence
        public int FarmLevel = 1;
        public int WellLevel = 1;
        public const float RiceCap = 2000f;
        public const float WaterCap = 1000f;
        public const float RicePerFarmLevel = 1.0f;   // kada segundo
        public const float WaterPerWellLevel = 0.5f;  // kada segundo
        public int FarmUpgradeCost => 150 * FarmLevel;
        public int WellUpgradeCost => 100 * WellLevel;

        private float _autoT;
        private float _saveT;

        public readonly List<Unit> Units = new();
        public readonly List<Building> Buildings = new();
        public readonly List<ResourceNode> Nodes = new();

        private Transform _world;
        private float _spawnT;
        private float _spawnMax;
        private float _waveT;

        private void Awake()
        {
            I = this;
        }

        private void Start()
        {
            BuildWorld();
        }

        public void Restart()
        {
            if (_world != null) Destroy(_world.gameObject);
            Units.Clear();
            Buildings.Clear();
            Nodes.Clear();
            BuildWorld();
        }

        private void BuildWorld()
        {
            State = GameState.Playing;
            Rice = GameConfig.StartRice;
            Water = GameConfig.StartWater;
            LoadVillage();
            WaveIdx = 0;
            HeroSummoned = false;
            _spawnT = 5f;
            _spawnMax = 5f;
            _waveT = GameConfig.FirstWaveDelay;
            Toast = "";

            _world = new GameObject("World").transform;
            EntityFactory.BuildEnvironment(_world);

            // Player base (kaliwa)
            Buildings.Add(EntityFactory.CreateBuilding(Side.Player, BuildingKind.Town, new Vector3(-25, 0, 0), _world));
            Buildings.Add(EntityFactory.CreateBuilding(Side.Player, BuildingKind.Dojo, new Vector3(-25, 0, 7), _world));
            Buildings.Add(EntityFactory.CreateBuilding(Side.Player, BuildingKind.Range, new Vector3(-25, 0, -7), _world));

            // Resources
            Nodes.Add(EntityFactory.CreateNode(ResourceKind.Rice, new Vector3(-17, 0, 5), _world));
            Nodes.Add(EntityFactory.CreateNode(ResourceKind.Rice, new Vector3(-17, 0, 1), _world));
            Nodes.Add(EntityFactory.CreateNode(ResourceKind.Water, new Vector3(-17, 0, -6), _world));

            // Enemy camp (kanan)
            Buildings.Add(EntityFactory.CreateBuilding(Side.Enemy, BuildingKind.Camp, new Vector3(25, 0, 0), _world));

            // Starting peasants
            for (int i = 0; i < 3; i++)
                Units.Add(EntityFactory.CreateUnit(Side.Player, Role.Peasant, new Vector3(-21 + i * 1.3f, 0, -2), _world));
        }

        private void Update()
        {
            if (State != GameState.Playing) return;
            UpdateSpawning();
            UpdateWaves();

            // Auto-farm: passive production mula sa Farm at Well levels
            Rice = Mathf.Min(Rice + FarmLevel * RicePerFarmLevel * Time.deltaTime, RiceCap);
            Water = Mathf.Min(Water + WellLevel * WaterPerWellLevel * Time.deltaTime, WaterCap);

            _autoT -= Time.deltaTime;
            if (_autoT <= 0)
            {
                _autoT = 1.5f;
                RunAutomation();
            }

            _saveT -= Time.deltaTime;
            if (_saveT <= 0)
            {
                _saveT = 30f;
                SaveVillage();
            }
        }

        // ---------- Travian-style village persistence ----------

        public void UpgradeFarm()
        {
            if (Rice < FarmUpgradeCost)
            {
                ShowToast($"Kulang ang rice — kailangan ng {FarmUpgradeCost}!");
                return;
            }
            Rice -= FarmUpgradeCost;
            FarmLevel++;
            ShowToast($"Farm Level {FarmLevel}! (+{RicePerFarmLevel:0.#} rice/seg bawat level)");
            SaveVillage();
        }

        public void UpgradeWell()
        {
            if (Rice < WellUpgradeCost)
            {
                ShowToast($"Kulang ang rice — kailangan ng {WellUpgradeCost}!");
                return;
            }
            Rice -= WellUpgradeCost;
            WellLevel++;
            ShowToast($"Well Level {WellLevel}! (+{WaterPerWellLevel:0.#} tubig/seg bawat level)");
            SaveVillage();
        }

        private void LoadVillage()
        {
            FarmLevel = PlayerPrefs.GetInt("farmLv", 1);
            WellLevel = PlayerPrefs.GetInt("wellLv", 1);
            Rice = Mathf.Max(PlayerPrefs.GetFloat("rice", GameConfig.StartRice), GameConfig.StartRice);
            Water = Mathf.Max(PlayerPrefs.GetFloat("water", GameConfig.StartWater), GameConfig.StartWater);

            // Offline accumulation (Travian-style): kalahati ng normal rate,
            // cap na 8 oras, hanggang warehouse cap
            long last = 0;
            long.TryParse(PlayerPrefs.GetString("lastSave", "0"), out last);
            if (last > 0)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                float elapsed = Mathf.Clamp(now - last, 0, 8 * 3600);
                float offRice = elapsed * FarmLevel * RicePerFarmLevel * 0.5f;
                float offWater = elapsed * WellLevel * WaterPerWellLevel * 0.5f;
                if (offRice >= 1f || offWater >= 1f)
                {
                    Rice = Mathf.Min(Rice + offRice, RiceCap);
                    Water = Mathf.Min(Water + offWater, WaterCap);
                    ShowToast($"Habang wala ka, umani ang nayon: +{(int)offRice} rice, +{(int)offWater} tubig!");
                }
            }
            Rice = Mathf.Min(Rice, RiceCap);
            Water = Mathf.Min(Water, WaterCap);
        }

        public void SaveVillage()
        {
            PlayerPrefs.SetInt("farmLv", FarmLevel);
            PlayerPrefs.SetInt("wellLv", WellLevel);
            PlayerPrefs.SetFloat("rice", Rice);
            PlayerPrefs.SetFloat("water", Water);
            PlayerPrefs.SetString("lastSave", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());
            PlayerPrefs.Save();
        }

        /// Clash of Clans-style na semi-automation: kusang dumedepensa ang mga
        /// sundalo at kusang nagte-train kapag may sobrang resources.
        private void RunAutomation()
        {
            // Auto-depensa: kapag may kalaban malapit sa base, sugurin ng mga
            // hindi abalang sundalo
            var threat = NearestEnemyNearBase(20f);
            if (threat != null)
            {
                foreach (var u in Units)
                {
                    if (u == null || u.Side != Side.Player || u.Role == Role.Peasant) continue;
                    if (u.Order == OrderType.Idle || u.Order == OrderType.Move)
                        u.OrderAttackUnit(threat);
                }
            }

            // Auto-train: gumagastos lang kapag may buffer na resources at sapat
            // ang natitirang mag-aani
            if (AutoTrain)
            {
                int peasants = Units.Count(u => u != null && u.Side == Side.Player && u.Role == Role.Peasant);
                if (peasants > 3)
                {
                    int swords = Units.Count(u => u != null && u.Side == Side.Player && u.Role == Role.Swordsman);
                    int archers = Units.Count(u => u != null && u.Side == Side.Player && u.Role == Role.Archer);
                    if (Water >= 60 && Rice >= 60 && archers * 2 <= swords) TrainUnit(Role.Archer, auto: true);
                    else if (Rice >= 90) TrainUnit(Role.Swordsman, auto: true);
                }
            }
        }

        public Unit NearestEnemyNearBase(float maxD)
        {
            Unit best = null;
            float bestD = maxD;
            foreach (var e in Units)
            {
                if (e == null || e.Side != Side.Enemy) continue;
                foreach (var b in Buildings)
                {
                    if (b == null || b.Side != Side.Player || b.Hp <= 0) continue;
                    float d = Unit.FlatDistance(e.transform.position, b.transform.position);
                    if (d < bestD) { bestD = d; best = e; }
                }
            }
            return best;
        }

        /// Isang click — buong hukbo lulusob sa enemy castle (CoC-style deploy).
        public void AttackAll()
        {
            var camp = Buildings.FirstOrDefault(b => b != null && b.Side == Side.Enemy && b.Hp > 0);
            if (camp == null) return;
            int n = 0;
            foreach (var u in Units)
            {
                if (u == null || u.Side != Side.Player || u.Role == Role.Peasant) continue;
                u.OrderAttackBuilding(camp);
                n++;
            }
            ShowToast(n > 0 ? $"Sugod! {n} mandirigma ang lumulusob!" : "Wala ka pang mandirigma — mag-train muna!");
        }

        /// Ibalik ang lahat ng sundalo sa nayon para magbantay.
        public void RallyHome()
        {
            var town = GetBuilding(BuildingKind.Town);
            if (town == null) return;
            int i = 0;
            foreach (var u in Units)
            {
                if (u == null || u.Side != Side.Player || u.Role == Role.Peasant) continue;
                float ang = i * 0.9f;
                u.OrderMove(town.transform.position + new Vector3(Mathf.Cos(ang) * 4.5f, 0, Mathf.Sin(ang) * 4.5f));
                i++;
            }
            ShowToast("Babantayan ng hukbo ang nayon.");
        }

        /// Kusang pipili ng aanihin ang peasant — 2:1 rice-tubig na ratio, at
        /// pipiliin ang node na may pinakakaunting nag-aani.
        public void AutoAssignPeasant(Unit peasant)
        {
            if (Nodes.Count == 0) return;
            int riceG = 0, waterG = 0;
            foreach (var p in Units)
            {
                if (p == null || p.Side != Side.Player || p.Role != Role.Peasant) continue;
                if (p.Order != OrderType.Gather || p.GatherNode == null) continue;
                if (p.GatherNode.Kind == ResourceKind.Rice) riceG++;
                else waterG++;
            }
            var want = riceG <= waterG * 2 ? ResourceKind.Rice : ResourceKind.Water;

            ResourceNode best = null;
            int bestCount = int.MaxValue;
            foreach (var n in Nodes)
            {
                if (n == null || n.Kind != want) continue;
                int count = Units.Count(p => p != null && p.Order == OrderType.Gather && p.GatherNode == n);
                if (count < bestCount) { bestCount = count; best = n; }
            }
            if (best != null) peasant.OrderGather(best);
        }

        private void UpdateSpawning()
        {
            int peasants = Units.Count(u => u.Side == Side.Player && u.Role == Role.Peasant);
            int pop = Units.Count(u => u.Side == Side.Player);
            var town = GetBuilding(BuildingKind.Town);
            if (town == null || peasants >= GameConfig.PeasantCap || pop >= GameConfig.PopCap)
            {
                SpawnFrac = 0;
                return;
            }

            _spawnT -= Time.deltaTime;
            SpawnFrac = 1f - _spawnT / _spawnMax;
            if (_spawnT <= 0)
            {
                var pos = town.transform.position + new Vector3(Random.Range(2f, 4f), 0, Random.Range(-2f, 2f));
                Units.Add(EntityFactory.CreateUnit(Side.Player, Role.Peasant, pos, _world));
                // Battle Realms mechanic: bumabagal ang spawn habang dumarami ang peasants
                _spawnMax = 5f + (peasants + 1) * 1f;
                _spawnT = _spawnMax;
            }
        }

        private void UpdateWaves()
        {
            var camp = GetBuilding(BuildingKind.Camp);
            if (camp == null)
            {
                NextWaveIn = 0;
                return;
            }

            _waveT -= Time.deltaTime;
            NextWaveIn = Mathf.Max(0, _waveT);
            if (_waveT <= 0)
            {
                WaveIdx++;
                _waveT = GameConfig.WaveInterval;
                int count = Mathf.Min(1 + WaveIdx / 2, 6);
                for (int i = 0; i < count; i++)
                {
                    var pos = camp.transform.position + new Vector3(-3f, 0, Random.Range(-3f, 3f));
                    var r = EntityFactory.CreateUnit(Side.Enemy, Role.Raider, pos, _world);
                    Units.Add(r);
                }
                ShowToast($"Wave {WaveIdx}: {count} raiders ang paparating!");
            }
        }

        // ---------- Commands ----------

        public void TrainUnit(Role role, bool auto = false)
        {
            if (State != GameState.Playing) return;
            int riceCost = role == Role.Swordsman ? GameConfig.SwordsmanRiceCost : GameConfig.ArcherRiceCost;
            int waterCost = role == Role.Swordsman ? 0 : GameConfig.ArcherWaterCost;
            var kind = role == Role.Swordsman ? BuildingKind.Dojo : BuildingKind.Range;

            var building = GetBuilding(kind);
            if (building == null)
            {
                if (!auto) ShowToast(kind == BuildingKind.Dojo ? "Wasak na ang Dojo!" : "Wasak na ang Archery Range!");
                return;
            }
            if (Rice < riceCost || Water < waterCost)
            {
                if (!auto) ShowToast("Kulang ang resources!");
                return;
            }

            var peasant =
                Units.FirstOrDefault(u => u.Selected && u.Role == Role.Peasant && u.Order != OrderType.Train) ??
                Units.FirstOrDefault(u => u.Side == Side.Player && u.Role == Role.Peasant && u.Order != OrderType.Train);
            if (peasant == null)
            {
                if (!auto) ShowToast("Walang available na peasant!");
                return;
            }

            Rice -= riceCost;
            Water -= waterCost;
            peasant.OrderTrain(building, role);
            ShowToast(auto ? $"Auto-train: {role}" : $"Nagte-train ang peasant bilang {role}...");
        }

        public void SummonHero()
        {
            if (State != GameState.Playing) return;
            if (HeroSummoned)
            {
                ShowToast("Isang hero lang kada laban!");
                return;
            }
            HeroSummoned = true;
            Units.Add(EntityFactory.CreateUnit(Side.Player, Role.Hero, new Vector3(-20, 0, 0), _world));
            ShowToast("Dumating ang iyong NFT Hero!");
        }

        public void ShowToast(string msg)
        {
            Toast = msg;
            ToastUntil = Time.time + 2.7f;
        }

        // ---------- Queries ----------

        public Building GetBuilding(BuildingKind kind) =>
            Buildings.FirstOrDefault(b => b != null && b.Kind == kind && b.Hp > 0);

        public Unit NearestEnemyUnit(Vector3 pos, float maxD)
        {
            Unit best = null;
            float bestD = maxD;
            foreach (var u in Units)
            {
                if (u == null || u.Side != Side.Enemy) continue;
                float d = Unit.FlatDistance(u.transform.position, pos);
                if (d < bestD) { bestD = d; best = u; }
            }
            return best;
        }

        public Unit NearestPlayerUnit(Vector3 pos, float maxD)
        {
            Unit best = null;
            float bestD = maxD;
            foreach (var u in Units)
            {
                if (u == null || u.Side != Side.Player) continue;
                float d = Unit.FlatDistance(u.transform.position, pos);
                if (d < bestD) { bestD = d; best = u; }
            }
            return best;
        }

        public bool NearestPlayerThing(Vector3 pos, out Unit unit, out Building building)
        {
            unit = null;
            building = null;
            float bestD = float.MaxValue;
            foreach (var u in Units)
            {
                if (u == null || u.Side != Side.Player) continue;
                float d = Unit.FlatDistance(u.transform.position, pos);
                if (d < bestD) { bestD = d; unit = u; }
            }
            foreach (var b in Buildings)
            {
                if (b == null || b.Side != Side.Player || b.Hp <= 0) continue;
                float d = Unit.FlatDistance(b.transform.position, pos);
                if (d < bestD) { bestD = d; unit = null; building = b; }
            }
            return unit != null || building != null;
        }

        // ---------- Damage ----------

        public void Damage(Unit target, float dmg)
        {
            if (target == null) return;
            target.Hp -= dmg;
            if (target.Hp > 0)
            {
                // Hit feedback: panandaliang pop ng rig
                var anim = target.GetComponent<UnitAnimator>();
                if (anim != null) anim.Pop();
                return;
            }
            FxFactory.Puff(target.transform.position + Vector3.up * 0.9f,
                target.Side == Side.Player
                    ? new Color(0.85f, 0.75f, 0.55f)
                    : new Color(0.35f, 0.30f, 0.35f));
            Units.Remove(target);
            Destroy(target.gameObject);
        }

        public void Damage(Building target, float dmg)
        {
            if (target == null) return;
            target.Hp -= dmg;
            if (target.Hp > 0) return;
            // Malaking usok kapag gumuho ang building
            FxFactory.Puff(target.transform.position + Vector3.up * 1.5f,
                new Color(0.45f, 0.42f, 0.38f), count: 30, size: 2.2f);
            Buildings.Remove(target);
            var kind = target.Kind;
            Destroy(target.gameObject);
            if (kind == BuildingKind.Camp) State = GameState.Victory;
            if (kind == BuildingKind.Town) State = GameState.Defeat;
            if (State != GameState.Playing) SaveVillage();
        }
    }
}
