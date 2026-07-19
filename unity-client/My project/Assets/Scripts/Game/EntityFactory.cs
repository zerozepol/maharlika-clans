using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Maharlika
{
    /// Gumagawa ng lahat ng visuals. Unang pipiliin ang KayKit 3D models (CC0)
    /// mula sa Assets/Resources/KayKit; kapag wala, procedural fallback.
    public static class EntityFactory
    {
        private static readonly Dictionary<Color, Material> MatCache = new();

        // Palette (ginagamit ng procedural fallback at ng mga dagdag na dekorasyon)
        private static readonly Color Wood = new(0.45f, 0.32f, 0.20f);
        private static readonly Color WoodDark = new(0.30f, 0.21f, 0.14f);
        private static readonly Color Plaster = new(0.82f, 0.75f, 0.60f);
        private static readonly Color RoofRed = new(0.55f, 0.16f, 0.12f);
        private static readonly Color RoofSlate = new(0.23f, 0.26f, 0.30f);
        private static readonly Color RoofBlack = new(0.10f, 0.10f, 0.11f);
        private static readonly Color Stone = new(0.52f, 0.51f, 0.48f);
        private static readonly Color Skin = new(0.87f, 0.67f, 0.47f);
        private static readonly Color Straw = new(0.78f, 0.66f, 0.35f);
        private static readonly Color Steel = new(0.75f, 0.78f, 0.82f);
        private static readonly Color CrimsonBanner = new(0.72f, 0.13f, 0.13f);
        private static readonly Color EnemyBanner = new(0.12f, 0.10f, 0.14f);

        /// Shader lookup na ligtas sa builds: kapag na-strip ang Shader.Find,
        /// gamitin ang default material ng render pipeline (laging kasama sa build).
        private static Shader _litShader;

        public static Shader LitShader()
        {
            if (_litShader != null) return _litShader;
            var s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            if (s == null)
            {
                // Build-safe: material asset sa Resources na siguradong kasama
                var baseMat = Resources.Load<Material>("BaseMaterials/BaseLit");
                if (baseMat != null) s = baseMat.shader;
            }
            _litShader = s;
            return s;
        }

        public static Material FlatMaterial(Color c)
        {
            if (MatCache.TryGetValue(c, out var m)) return m;
            var shader = LitShader();
            var mat = new Material(shader) { color = c };
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.12f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.12f);
            MatCache[c] = mat;
            return mat;
        }

        /// Kumikinang na material (para sa parol, apoy, atbp.) — nagba-bloom sa post-FX.
        public static Material EmissiveMaterial(Color c, float strength = 2.2f)
        {
            var mat = new Material(LitShader()) { color = c };
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", c * strength);
            return mat;
        }

        private static GameObject Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale,
            Color color, Vector3? euler = null, bool collider = false, string name = "Part")
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (euler.HasValue) go.transform.localRotation = Quaternion.Euler(euler.Value);
            go.GetComponent<Renderer>().material = FlatMaterial(color);
            return go;
        }

        // ---------- Units ----------

        public static Unit CreateUnit(Side side, Role role, Vector3 pos, Transform parent)
        {
            var go = new GameObject($"{side}_{role}");
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(pos.x, 0, pos.z);

            // Collider sa root para sa selection raycasts (anuman ang visual)
            var col = go.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 0.9f, 0);
            col.radius = 0.38f;
            col.height = 1.85f;

            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "SelectionRing";
            Object.Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(go.transform, false);
            ring.transform.localPosition = new Vector3(0, 0.03f, 0);
            ring.transform.localScale = new Vector3(1.15f, 0.014f, 1.15f);
            ring.GetComponent<Renderer>().material = FlatMaterial(new Color(0.88f, 0.95f, 0.72f));
            ring.SetActive(false);

            var bar = HealthBar.Create(go.transform, role == Role.Hero ? 2.7f : 2.25f);

            var unit = go.AddComponent<Unit>();
            unit.Init(side, role, bar, ring);
            BuildRig(unit);
            go.AddComponent<UnitAnimator>();
            return unit;
        }

        public static void ApplyRoleVisual(Unit u) => BuildRig(u);

        private static void BuildRig(Unit u)
        {
            var old = u.transform.Find("Rig");
            if (old != null) Object.Destroy(old.gameObject);

            var rig = new GameObject("Rig").transform;
            rig.SetParent(u.transform, false);

            // Subukan muna ang KayKit model
            (string model, string tex) = u.Role switch
            {
                Role.Peasant => ("Characters/RogueHooded", "rogue_texture"),
                Role.Swordsman => ("Characters/Knight", "knight_texture"),
                Role.Archer => ("Characters/Rogue", "rogue_texture"),
                Role.Raider => ("Characters/Skeleton_Warrior", "skeleton_texture"),
                _ => ("Characters/Barbarian", "barbarian_texture"),
            };
            float height = u.Role == Role.Hero ? 2.25f : 1.75f;
            var spawned = ModelLibrary.Spawn(model, tex, rig, height);
            if (spawned != null)
            {
                if (u.Role == Role.Hero)
                {
                    // Sashimono banner sa likod ng hero
                    var pole = Part(PrimitiveType.Cube, rig, new Vector3(0, 1.6f, -0.35f), new Vector3(0.04f, 1.2f, 0.04f), WoodDark, name: "BannerPole");
                    var flag = Part(PrimitiveType.Cube, pole.transform, new Vector3(0, 0.38f, 0.5f), new Vector3(4.5f, 0.42f, 8f), CrimsonBanner, name: "BannerCloth");
                    flag.AddComponent<FlagSway>();
                }
                return;
            }

            // ----- Procedural fallback -----
            Color robe = u.Role switch
            {
                Role.Peasant => new Color(0.62f, 0.52f, 0.36f),
                Role.Swordsman => new Color(0.60f, 0.16f, 0.13f),
                Role.Archer => new Color(0.22f, 0.35f, 0.52f),
                Role.Raider => new Color(0.14f, 0.13f, 0.16f),
                _ => new Color(0.85f, 0.70f, 0.22f),
            };
            Part(PrimitiveType.Capsule, rig, new Vector3(0, 0.72f, 0), new Vector3(0.56f, 0.55f, 0.50f), robe, name: "Body");
            Part(PrimitiveType.Cylinder, rig, new Vector3(0, 0.32f, 0), new Vector3(0.62f, 0.28f, 0.56f), robe, name: "Skirt");
            Part(PrimitiveType.Sphere, rig, new Vector3(0, 1.42f, 0), Vector3.one * 0.36f, Skin, name: "Head");
            Part(PrimitiveType.Cylinder, rig, new Vector3(0, 1.62f, 0), new Vector3(0.62f, 0.05f, 0.62f), Straw, name: "Kasa");
            if (u.Role == Role.Hero) u.transform.localScale = Vector3.one * 1.22f;
        }

        // ---------- Buildings ----------

        public static Building CreateBuilding(Side side, BuildingKind kind, Vector3 pos, Transform parent)
        {
            var go = new GameObject($"{side}_{kind}");
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(pos.x, 0, pos.z);

            float size = kind is BuildingKind.Town or BuildingKind.Camp ? 4.0f : 3.0f;

            (string model, float h) = kind switch
            {
                BuildingKind.Town => ("Buildings/building_castle_red", 5.0f),
                BuildingKind.Dojo => ("Buildings/building_barracks_red", 3.4f),
                BuildingKind.Range => ("Buildings/building_archeryrange_red", 3.4f),
                _ => ("Buildings/building_castle_blue", 4.6f),
            };
            Color tint = kind == BuildingKind.Camp ? new Color(0.62f, 0.58f, 0.66f) : Color.white;
            var spawned = ModelLibrary.Spawn(model, "hexagons_medieval", go.transform, h, tint);

            if (spawned == null)
            {
                if (kind == BuildingKind.Camp) BuildCamp(go.transform, size);
                else BuildPagoda(go.transform, kind, size);
            }
            else
            {
                // Mga dagdag na dekorasyon sa paligid ng model
                if (kind == BuildingKind.Camp)
                {
                    CampExtras(go.transform, size);
                }
                else
                {
                    var bpole = Part(PrimitiveType.Cube, go.transform, new Vector3(size * 0.62f, size * 0.5f, size * 0.52f), new Vector3(0.07f, size, 0.07f), WoodDark, name: "BannerPole");
                    var flag = Part(PrimitiveType.Cube, bpole.transform, new Vector3(0, 0.34f, 2.6f), new Vector3(2.6f, 0.26f, 4.6f), CrimsonBanner, name: "Banner");
                    flag.AddComponent<FlagSway>();
                }
                if (kind == BuildingKind.Range)
                    ModelLibrary.Spawn("Buildings/target", "hexagons_medieval", go.transform, 1.1f)
                        ?.transform.Translate(2.2f, 0, -1.4f);
                if (kind == BuildingKind.Dojo)
                    ModelLibrary.Spawn("Buildings/weaponrack", "hexagons_medieval", go.transform, 1.0f)
                        ?.transform.Translate(2.0f, 0, 1.4f);
            }

            var col = go.AddComponent<BoxCollider>();
            col.center = new Vector3(0, size * 0.5f, 0);
            col.size = new Vector3(size, size, size);

            var bar = HealthBar.Create(go.transform, size + 1.6f, 2.8f);

            var b = go.AddComponent<Building>();
            b.Init(side, kind, bar);
            return b;
        }

        private static void CampExtras(Transform t, float size)
        {
            // Palisade spikes sa paligid ng enemy castle
            int n = 12;
            for (int i = 0; i < n; i++)
            {
                float ang = i / (float)n * Mathf.PI * 2f;
                float r = size * 0.85f;
                float h = 1.4f + ((i * 7) % 3) * 0.22f;
                Part(PrimitiveType.Cylinder, t,
                    new Vector3(Mathf.Cos(ang) * r, h * 0.5f, Mathf.Sin(ang) * r),
                    new Vector3(0.24f, h * 0.5f, 0.24f), WoodDark, name: "Log");
            }
            // Tent at barrel mula sa pack
            ModelLibrary.Spawn("Buildings/tent", "hexagons_medieval", t, 1.6f)
                ?.transform.Translate(2.6f, 0, 1.8f);
            ModelLibrary.Spawn("Buildings/barrel", "hexagons_medieval", t, 0.8f)
                ?.transform.Translate(-2.4f, 0, 1.6f);
            // Brazier na may apoy
            Part(PrimitiveType.Cylinder, t, new Vector3(-size * 0.55f, 0.35f, size * 0.40f), new Vector3(0.35f, 0.18f, 0.35f), Stone, name: "Brazier");
            var ember = Part(PrimitiveType.Sphere, t, new Vector3(-size * 0.55f, 0.55f, size * 0.40f), new Vector3(0.26f, 0.20f, 0.26f), new Color(0.98f, 0.45f, 0.12f), name: "Ember");
            ember.GetComponent<Renderer>().material = EmissiveMaterial(new Color(0.98f, 0.45f, 0.12f), 2.6f);
            FxFactory.Fire(t, new Vector3(-size * 0.55f, 0.62f, size * 0.40f));
            // Madilim na banner
            var pole = Part(PrimitiveType.Cube, t, new Vector3(size * 0.5f, size * 0.6f, 0), new Vector3(0.08f, size * 1.2f, 0.08f), WoodDark, name: "BannerPole");
            var flag = Part(PrimitiveType.Cube, pole.transform, new Vector3(0, 0.36f, 2.4f), new Vector3(2.4f, 0.24f, 4.4f), EnemyBanner, name: "Banner");
            flag.AddComponent<FlagSway>();
        }

        // ---------- Procedural building fallbacks ----------

        private static void BuildPagoda(Transform t, BuildingKind kind, float size)
        {
            Color roof = kind == BuildingKind.Town ? RoofRed : kind == BuildingKind.Dojo ? RoofSlate : new Color(0.20f, 0.30f, 0.42f);
            Part(PrimitiveType.Cube, t, new Vector3(0, 0.12f, 0), new Vector3(size * 1.25f, 0.24f, size * 1.25f), Stone, name: "Platform");
            Part(PrimitiveType.Cube, t, new Vector3(0, size * 0.36f, 0), new Vector3(size * 0.92f, size * 0.52f, size * 0.92f), Plaster, name: "Walls");
            float y1 = size * 0.66f;
            RoofTier(t, y1, size * 1.35f, size * 0.16f, roof);
            Part(PrimitiveType.Cube, t, new Vector3(0, y1 + size * 0.20f, 0), new Vector3(size * 0.55f, size * 0.34f, size * 0.55f), Plaster, name: "Upper");
            RoofTier(t, y1 + size * 0.40f, size * 0.85f, size * 0.13f, roof);
        }

        private static void RoofTier(Transform t, float y, float width, float thick, Color roof)
        {
            Part(PrimitiveType.Cube, t, new Vector3(0, y + thick * 1.4f, 0), new Vector3(width * 0.62f, thick, width * 0.62f), roof, name: "RoofTop");
            float off = width * 0.36f;
            Part(PrimitiveType.Cube, t, new Vector3(0, y, off), new Vector3(width, thick, width * 0.42f), roof, new Vector3(18f, 0, 0), name: "EaveN");
            Part(PrimitiveType.Cube, t, new Vector3(0, y, -off), new Vector3(width, thick, width * 0.42f), roof, new Vector3(-18f, 0, 0), name: "EaveS");
            Part(PrimitiveType.Cube, t, new Vector3(off, y, 0), new Vector3(width * 0.42f, thick, width), roof, new Vector3(0, 0, 18f), name: "EaveE");
            Part(PrimitiveType.Cube, t, new Vector3(-off, y, 0), new Vector3(width * 0.42f, thick, width), roof, new Vector3(0, 0, -18f), name: "EaveW");
        }

        private static void BuildCamp(Transform t, float size)
        {
            Part(PrimitiveType.Cube, t, new Vector3(0, 0.10f, 0), new Vector3(size * 1.3f, 0.2f, size * 1.3f), new Color(0.18f, 0.15f, 0.12f), name: "Dirt");
            Part(PrimitiveType.Cube, t, new Vector3(0, size * 0.30f, 0), new Vector3(size * 0.85f, size * 0.45f, size * 0.85f), RoofBlack, new Vector3(0, 45f, 0), name: "Tent");
            CampExtras(t, size);
        }

        // ---------- Resource nodes ----------

        public static ResourceNode CreateNode(ResourceKind kind, Vector3 pos, Transform parent)
        {
            var go = new GameObject($"Node_{kind}");
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(pos.x, 0, pos.z);

            GameObject spawned = kind == ResourceKind.Rice
                ? ModelLibrary.Spawn("Buildings/building_grain", "hexagons_medieval", go.transform, 0.9f, maxFootprint: 3.6f)
                : ModelLibrary.Spawn("Buildings/building_well_red", "hexagons_medieval", go.transform, 2.2f, maxFootprint: 3.0f);

            if (spawned == null)
            {
                if (kind == ResourceKind.Rice)
                {
                    Part(PrimitiveType.Cube, go.transform, new Vector3(0, 0.03f, 0), new Vector3(3.2f, 0.08f, 3.2f), new Color(0.22f, 0.38f, 0.46f), name: "Paddy");
                    for (int i = 0; i < 4; i++)
                        for (int j = 0; j < 4; j++)
                        {
                            float x = -1.1f + i * 0.75f;
                            float z = -1.1f + j * 0.75f;
                            Part(PrimitiveType.Cube, go.transform, new Vector3(x, 0.38f, z), new Vector3(0.13f, 0.62f, 0.13f), new Color(0.55f, 0.72f, 0.30f), name: "Stalk");
                        }
                }
                else
                {
                    Part(PrimitiveType.Cylinder, go.transform, new Vector3(0, 0.35f, 0), new Vector3(1.5f, 0.35f, 1.5f), Stone, name: "Rim");
                    Part(PrimitiveType.Cylinder, go.transform, new Vector3(0, 0.72f, 0), new Vector3(1.1f, 0.02f, 1.1f), new Color(0.22f, 0.38f, 0.46f), name: "WaterTop");
                }
            }

            var col = go.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 0.5f, 0);
            col.size = new Vector3(3.2f, 1f, 3.2f);

            return go.AddComponent<ResourceNode>();
        }

        // ---------- Arrow ----------

        public static void SpawnArrow(Vector3 from, Vector3 to)
        {
            var arrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(arrow.GetComponent<Collider>());
            arrow.transform.position = from + Vector3.up * 1.3f;
            arrow.transform.localScale = new Vector3(0.05f, 0.05f, 0.5f);
            arrow.transform.LookAt(to + Vector3.up * 1.0f);
            arrow.GetComponent<Renderer>().material = FlatMaterial(new Color(0.85f, 0.80f, 0.65f));
            GameManager.I.StartCoroutine(ArrowFly(arrow, to + Vector3.up * 1.0f));
        }

        private static IEnumerator ArrowFly(GameObject arrow, Vector3 to)
        {
            var from = arrow.transform.position;
            for (float t = 0; t < 1f; t += Time.deltaTime / 0.14f)
            {
                if (arrow == null) yield break;
                var p = Vector3.Lerp(from, to, t);
                p.y += Mathf.Sin(t * Mathf.PI) * 0.6f;
                arrow.transform.position = p;
                yield return null;
            }
            Object.Destroy(arrow);
        }

        // ---------- Environment ----------

        public static void BuildEnvironment(Transform parent)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(parent);
            ground.transform.localScale = new Vector3(6.6f, 1, 3.6f);
            var groundMat = new Material(LitShader());
            groundMat.mainTexture = FxFactory.GroundTexture();
            groundMat.mainTextureScale = new Vector2(7f, 4f);
            if (groundMat.HasProperty("_Smoothness")) groundMat.SetFloat("_Smoothness", 0.05f);
            ground.GetComponent<Renderer>().material = groundMat;

            var rnd = new System.Random(1897);
            float R(float a, float b) => (float)(rnd.NextDouble() * (b - a) + a);

            // Dirt path mula sa nayon papunta sa kampo
            for (int i = 0; i < 22; i++)
            {
                float t = i / 21f;
                float x = Mathf.Lerp(-22f, 22f, t);
                float z = Mathf.Sin(t * Mathf.PI * 1.4f) * 3.2f;
                Part(PrimitiveType.Cube, parent, new Vector3(x, 0.02f, z),
                    new Vector3(2.4f, 0.025f, 1.7f), new Color(0.45f, 0.37f, 0.24f),
                    new Vector3(0, R(-16, 16), 0), name: "Path");
            }

            // KayKit trees (may procedural sakura fallback/accents)
            string[] treeModels = { "Nature/tree_single_A", "Nature/tree_single_B", "Nature/trees_A_medium" };
            for (int i = 0; i < 24; i++)
            {
                float x = R(-31, 31);
                float z = R(-16.5f, 16.5f);
                if (Mathf.Abs(x) < 12 && Mathf.Abs(z) < 9) { i--; continue; }

                bool sakura = rnd.NextDouble() < 0.22;
                if (!sakura)
                {
                    var holder = new GameObject("Tree").transform;
                    holder.SetParent(parent);
                    holder.position = new Vector3(x, 0, z);
                    var m = ModelLibrary.Spawn(treeModels[rnd.Next(treeModels.Length)], "hexagons_medieval",
                        holder, R(2.2f, 3.6f), yRotation: R(0, 360));
                    if (m != null) continue;
                }
                // Sakura (o fallback) — procedural blob tree
                var trunk = Part(PrimitiveType.Cylinder, parent, new Vector3(x, 0.9f, z),
                    new Vector3(0.22f, 0.9f, 0.22f), WoodDark, name: "Trunk");
                Color leaf = sakura
                    ? new Color(0.90f, 0.62f, 0.72f)
                    : new Color(0.22f, 0.42f, 0.20f);
                Part(PrimitiveType.Sphere, trunk.transform, new Vector3(0, 1.4f, 0), new Vector3(6.5f, 1.5f, 6.5f), leaf, name: "Leaves");
            }

            // Mga bato
            for (int i = 0; i < 10; i++)
                Part(PrimitiveType.Sphere, parent, new Vector3(R(-30, 30), 0.15f, R(-15, 15)),
                    new Vector3(R(0.4f, 1.1f), R(0.25f, 0.6f), R(0.4f, 1.1f)), Stone,
                    new Vector3(0, R(0, 360), 0), name: "Rock");

            // Torii-style gate — Asian landmark sa gitna ng path
            var gate = new GameObject("Torii").transform;
            gate.SetParent(parent);
            gate.position = new Vector3(0, 0, 3.2f);
            Part(PrimitiveType.Cylinder, gate, new Vector3(-1.3f, 1.5f, 0), new Vector3(0.28f, 1.5f, 0.28f), CrimsonBanner, name: "PillarL");
            Part(PrimitiveType.Cylinder, gate, new Vector3(1.3f, 1.5f, 0), new Vector3(0.28f, 1.5f, 0.28f), CrimsonBanner, name: "PillarR");
            Part(PrimitiveType.Cube, gate, new Vector3(0, 3.1f, 0), new Vector3(3.8f, 0.28f, 0.5f), CrimsonBanner, name: "TopBeam");
            Part(PrimitiveType.Cube, gate, new Vector3(0, 2.55f, 0), new Vector3(3.0f, 0.20f, 0.32f), WoodDark, name: "MidBeam");
        }
    }
}
