using UnityEngine;

namespace Maharlika
{
    public class Building : MonoBehaviour
    {
        public Side Side;
        public BuildingKind Kind;
        public float Hp;
        public float MaxHp;

        private HealthBar _bar;

        public void Init(Side side, BuildingKind kind, HealthBar bar)
        {
            Side = side;
            Kind = kind;
            Hp = GameConfig.BuildingHp[kind];
            MaxHp = Hp;
            _bar = bar;
        }

        private void Update()
        {
            if (_bar != null) _bar.SetFill(Hp / MaxHp, Side == Side.Player);
        }
    }
}
