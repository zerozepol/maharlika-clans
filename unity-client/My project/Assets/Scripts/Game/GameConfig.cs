using System.Collections.Generic;
using UnityEngine;

namespace Maharlika
{
    public enum Side { Player, Enemy }

    public enum Role { Peasant, Swordsman, Archer, Raider, Hero }

    public enum BuildingKind { Town, Dojo, Range, Camp }

    public struct UnitStats
    {
        public float Hp;
        public float Speed;
        public float Dmg;
        public float Range;
        public float Cooldown;

        public UnitStats(float hp, float speed, float dmg, float range, float cd)
        {
            Hp = hp; Speed = speed; Dmg = dmg; Range = range; Cooldown = cd;
        }
    }

    public static class GameConfig
    {
        // Distances sa world units (1 unit ~ 20px ng lumang 2D version)
        public static readonly Dictionary<Role, UnitStats> Stats = new()
        {
            { Role.Peasant,   new UnitStats(45, 4.0f, 3, 1.0f, 0.9f) },
            { Role.Swordsman, new UnitStats(120, 4.5f, 13, 1.2f, 0.75f) },
            { Role.Archer,    new UnitStats(65, 4.2f, 9, 8.5f, 1.1f) },
            { Role.Raider,    new UnitStats(70, 3.9f, 8, 1.2f, 0.9f) },
            { Role.Hero,      new UnitStats(300, 4.8f, 26, 1.4f, 0.65f) },
        };

        public const int SwordsmanRiceCost = 40;
        public const int ArcherRiceCost = 30;
        public const int ArcherWaterCost = 20;

        public const int StartRice = 60;
        public const int StartWater = 20;

        public const int PeasantCap = 10;
        public const int PopCap = 22;

        public const float FirstWaveDelay = 45f;
        public const float WaveInterval = 40f;

        public const float GatherTime = 2.2f;
        public const int GatherAmount = 10;
        public const float TrainTime = 2.6f;

        public static readonly Dictionary<BuildingKind, float> BuildingHp = new()
        {
            { BuildingKind.Town, 600 },
            { BuildingKind.Dojo, 350 },
            { BuildingKind.Range, 350 },
            { BuildingKind.Camp, 500 },
        };

        public static Color RoleColor(Role r) => r switch
        {
            Role.Peasant => new Color(0.85f, 0.70f, 0.44f),
            Role.Swordsman => new Color(0.79f, 0.31f, 0.22f),
            Role.Archer => new Color(0.31f, 0.53f, 0.79f),
            Role.Raider => new Color(0.20f, 0.20f, 0.23f),
            Role.Hero => new Color(0.91f, 0.78f, 0.25f),
            _ => Color.white,
        };
    }
}
