using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Maharlika
{
    public class SelectionController : MonoBehaviour
    {
        public readonly List<Unit> Selected = new();

        private Vector2 _dragStart;
        private bool _dragging;

        public bool IsDragging => _dragging && (Vector2)Input.mousePosition != _dragStart;

        public Rect DragRectGui
        {
            get
            {
                Vector2 a = _dragStart, b = Input.mousePosition;
                // GUI space: baligtad ang y
                float x = Mathf.Min(a.x, b.x);
                float y = Screen.height - Mathf.Max(a.y, b.y);
                return new Rect(x, y, Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
            }
        }

        private void Update()
        {
            var gm = GameManager.I;
            if (gm == null || gm.State != GameState.Playing) return;
            if (UIController.PointerOverUI(Input.mousePosition)) return;

            if (Input.GetMouseButtonDown(0))
            {
                _dragStart = Input.mousePosition;
                _dragging = true;
            }

            if (Input.GetMouseButtonUp(0) && _dragging)
            {
                _dragging = false;
                FinishSelect();
            }

            if (Input.GetMouseButtonDown(1))
            {
                IssueCommand();
            }
        }

        private void FinishSelect()
        {
            Vector2 end = Input.mousePosition;
            foreach (var u in Selected) if (u != null) u.Selected = false;
            Selected.Clear();

            var gm = GameManager.I;
            if (Vector2.Distance(_dragStart, end) < 8f)
            {
                // Single click: raycast sa unit
                var ray = Camera.main.ScreenPointToRay(end);
                if (Physics.Raycast(ray, out var hit, 500f))
                {
                    var u = hit.collider.GetComponentInParent<Unit>();
                    if (u != null && u.Side == Side.Player)
                    {
                        Selected.Add(u);
                        u.Selected = true;
                    }
                }
            }
            else
            {
                float x1 = Mathf.Min(_dragStart.x, end.x), x2 = Mathf.Max(_dragStart.x, end.x);
                float y1 = Mathf.Min(_dragStart.y, end.y), y2 = Mathf.Max(_dragStart.y, end.y);
                foreach (var u in gm.Units)
                {
                    if (u == null || u.Side != Side.Player) continue;
                    var sp = Camera.main.WorldToScreenPoint(u.transform.position);
                    if (sp.z > 0 && sp.x >= x1 && sp.x <= x2 && sp.y >= y1 && sp.y <= y2)
                    {
                        Selected.Add(u);
                        u.Selected = true;
                    }
                }
            }
        }

        private void IssueCommand()
        {
            Selected.RemoveAll(u => u == null);
            if (Selected.Count == 0) return;

            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            var hits = Physics.RaycastAll(ray, 500f);

            Unit enemyUnit = null;
            Building enemyBuilding = null;
            ResourceNode node = null;
            Vector3 ground = Vector3.zero;
            bool hasGround = false;

            foreach (var h in hits)
            {
                var u = h.collider.GetComponentInParent<Unit>();
                if (u != null && u.Side == Side.Enemy) enemyUnit = u;
                var b = h.collider.GetComponentInParent<Building>();
                if (b != null && b.Side == Side.Enemy) enemyBuilding = b;
                var n = h.collider.GetComponentInParent<ResourceNode>();
                if (n != null) node = n;
                if (h.collider.gameObject.name == "Ground")
                {
                    ground = h.point;
                    hasGround = true;
                }
            }

            if (enemyUnit != null)
            {
                foreach (var u in Selected) u.OrderAttackUnit(enemyUnit);
                return;
            }
            if (enemyBuilding != null)
            {
                foreach (var u in Selected) u.OrderAttackBuilding(enemyBuilding);
                return;
            }
            if (node != null)
            {
                foreach (var u in Selected)
                {
                    if (u.Role == Role.Peasant) u.OrderGather(node);
                    else u.OrderMove(node.transform.position);
                }
                return;
            }
            if (hasGround)
            {
                int i = 0;
                int n = Selected.Count;
                foreach (var u in Selected)
                {
                    float ang = (i / (float)Mathf.Max(1, n)) * Mathf.PI * 2f;
                    float r = i == 0 ? 0f : 1.0f + 0.5f * (i / 6);
                    u.OrderMove(ground + new Vector3(Mathf.Cos(ang) * r, 0, Mathf.Sin(ang) * r));
                    i++;
                }
            }
        }

        public Dictionary<Role, int> SelectionSummary()
        {
            Selected.RemoveAll(u => u == null);
            return Selected.GroupBy(u => u.Role).ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
