using UnityEngine;

namespace Maharlika
{
    public enum OrderType { Idle, Move, Attack, Gather, Train }

    public enum GatherPhase { To, Work, Back }

    public class Unit : MonoBehaviour
    {
        public Side Side;
        public Role Role;
        public float Hp;
        public float MaxHp;

        public OrderType Order = OrderType.Idle;
        public Vector3 MoveTarget;
        public Unit TargetUnit;
        public Building TargetBuilding;
        public ResourceNode GatherNode;
        public Building TrainBuilding;
        public Role TrainTo;

        public GatherPhase Phase = GatherPhase.To;
        public float WorkT;
        public float LastAtk = -999f;
        public bool CarryingRice;
        public bool CarryingWater;

        private HealthBar _bar;
        private GameObject _selectionRing;

        public bool Selected
        {
            get => _selectionRing != null && _selectionRing.activeSelf;
            set { if (_selectionRing != null) _selectionRing.SetActive(value); }
        }

        public void Init(Side side, Role role, HealthBar bar, GameObject ring)
        {
            Side = side;
            Role = role;
            var s = GameConfig.Stats[role];
            Hp = s.Hp;
            MaxHp = s.Hp;
            _bar = bar;
            _selectionRing = ring;
        }

        public void SetRole(Role role)
        {
            Role = role;
            var s = GameConfig.Stats[role];
            Hp = s.Hp;
            MaxHp = s.Hp;
            EntityFactory.ApplyRoleVisual(this);
        }

        public void OrderIdle()
        {
            Order = OrderType.Idle;
            TargetUnit = null;
            TargetBuilding = null;
        }

        public void OrderMove(Vector3 to)
        {
            Order = OrderType.Move;
            MoveTarget = Flat(to);
            TargetUnit = null;
            TargetBuilding = null;
        }

        public void OrderAttackUnit(Unit u)
        {
            Order = OrderType.Attack;
            TargetUnit = u;
            TargetBuilding = null;
        }

        public void OrderAttackBuilding(Building b)
        {
            Order = OrderType.Attack;
            TargetUnit = null;
            TargetBuilding = b;
        }

        public void OrderGather(ResourceNode n)
        {
            Order = OrderType.Gather;
            GatherNode = n;
            Phase = GatherPhase.To;
            WorkT = 0;
        }

        public void OrderTrain(Building b, Role to)
        {
            Order = OrderType.Train;
            TrainBuilding = b;
            TrainTo = to;
            WorkT = 0;
            CarryingRice = false;
            CarryingWater = false;
        }

        private void Update()
        {
            var gm = GameManager.I;
            if (gm == null || gm.State != GameState.Playing) return;

            var stats = GameConfig.Stats[Role];

            switch (Order)
            {
                case OrderType.Idle:
                    UpdateIdle(stats);
                    break;
                case OrderType.Move:
                    if (MoveTowards(MoveTarget, stats.Speed, 0.3f)) OrderIdle();
                    break;
                case OrderType.Attack:
                    UpdateAttack(stats);
                    break;
                case OrderType.Gather:
                    UpdateGather(stats);
                    break;
                case OrderType.Train:
                    UpdateTrain(stats);
                    break;
            }

            if (_bar != null) _bar.SetFill(Hp / MaxHp, Side == Side.Player);
        }

        private void UpdateIdle(UnitStats stats)
        {
            if (Side == Side.Player && Role == Role.Peasant)
            {
                // Semi-auto (CoC-style): kusang pupunta sa palayan o balon
                GameManager.I.AutoAssignPeasant(this);
            }
            else if (Side == Side.Player)
            {
                var t = GameManager.I.NearestEnemyUnit(transform.position, 8f);
                if (t != null) OrderAttackUnit(t);
            }
            else if (Side == Side.Enemy)
            {
                if (GameManager.I.NearestPlayerThing(transform.position, out var u, out var b))
                {
                    if (u != null) OrderAttackUnit(u);
                    else if (b != null) OrderAttackBuilding(b);
                }
            }
        }

        private void UpdateAttack(UnitStats stats)
        {
            // Habang lumulusob sa building, unahin muna ang mga kalabang unit sa daan
            if (TargetBuilding != null)
            {
                var near = Side == Side.Enemy
                    ? GameManager.I.NearestPlayerUnit(transform.position, 5.5f)
                    : GameManager.I.NearestEnemyUnit(transform.position, 5.5f);
                if (near != null) OrderAttackUnit(near);
            }

            Vector3 tpos;
            float extraReach = 0f;
            if (TargetUnit != null && TargetUnit.Hp > 0)
            {
                tpos = TargetUnit.transform.position;
            }
            else if (TargetBuilding != null && TargetBuilding.Hp > 0)
            {
                tpos = TargetBuilding.transform.position;
                extraReach = 1.6f;
            }
            else
            {
                OrderIdle();
                return;
            }

            float reach = stats.Range + extraReach;
            float d = FlatDistance(transform.position, tpos);
            if (d > reach)
            {
                MoveTowards(tpos, stats.Speed, reach - 0.1f);
            }
            else if (Time.time - LastAtk >= stats.Cooldown)
            {
                LastAtk = Time.time;
                if (Role == Role.Archer) EntityFactory.SpawnArrow(transform.position, tpos);
                if (TargetUnit != null) GameManager.I.Damage(TargetUnit, stats.Dmg);
                else GameManager.I.Damage(TargetBuilding, stats.Dmg);
            }
        }

        private void UpdateGather(UnitStats stats)
        {
            if (GatherNode == null)
            {
                OrderIdle();
                return;
            }

            switch (Phase)
            {
                case GatherPhase.To:
                    if (MoveTowards(GatherNode.transform.position, stats.Speed, 1.4f))
                    {
                        Phase = GatherPhase.Work;
                        WorkT = 0;
                    }
                    break;
                case GatherPhase.Work:
                    WorkT += Time.deltaTime;
                    if (WorkT >= GameConfig.GatherTime)
                    {
                        if (GatherNode.Kind == ResourceKind.Rice) CarryingRice = true;
                        else CarryingWater = true;
                        Phase = GatherPhase.Back;
                    }
                    break;
                case GatherPhase.Back:
                    var town = GameManager.I.GetBuilding(BuildingKind.Town);
                    if (town == null)
                    {
                        OrderIdle();
                        return;
                    }
                    if (MoveTowards(town.transform.position, stats.Speed, 2.4f))
                    {
                        if (CarryingRice) GameManager.I.Rice += GameConfig.GatherAmount;
                        if (CarryingWater) GameManager.I.Water += GameConfig.GatherAmount;
                        CarryingRice = false;
                        CarryingWater = false;
                        Phase = GatherPhase.To;
                    }
                    break;
            }
        }

        private void UpdateTrain(UnitStats stats)
        {
            if (TrainBuilding == null || TrainBuilding.Hp <= 0)
            {
                OrderIdle();
                return;
            }
            float d = FlatDistance(transform.position, TrainBuilding.transform.position);
            if (d > 2.5f)
            {
                MoveTowards(TrainBuilding.transform.position, stats.Speed, 2.3f);
            }
            else
            {
                WorkT += Time.deltaTime;
                if (WorkT >= GameConfig.TrainTime)
                {
                    SetRole(TrainTo);
                    OrderIdle();
                }
            }
        }

        private bool MoveTowards(Vector3 target, float speed, float arriveDist)
        {
            target = Flat(target);
            var pos = Flat(transform.position);
            float d = Vector3.Distance(pos, target);
            if (d <= arriveDist) return true;

            var next = Vector3.MoveTowards(pos, target, speed * Time.deltaTime);
            next.x = Mathf.Clamp(next.x, -31f, 31f);
            next.z = Mathf.Clamp(next.z, -16f, 16f);
            transform.position = next;

            var dir = target - pos;
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir),
                    10f * Time.deltaTime);
            return false;
        }

        public static Vector3 Flat(Vector3 v) => new(v.x, 0, v.z);

        public static float FlatDistance(Vector3 a, Vector3 b) =>
            Vector3.Distance(Flat(a), Flat(b));
    }
}
