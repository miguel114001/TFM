using System.Collections.Generic;
using AnadaEterna.Run;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class RelicBarView : MonoBehaviour
    {
        [SerializeField] private Transform container;
        [SerializeField] private RelicIconView iconPrefab;
        [SerializeField] private TooltipView tooltip;
        private readonly List<RelicIconView> views = new List<RelicIconView>();

        public void Show(IReadOnlyList<RelicData> relics)
        {
            Clear();
            if(relics == null)
            {
                return;
            }
            foreach(RelicData relic in relics)
            {
                if(relic == null)
                {
                    continue;
                }
                RelicIconView view = Instantiate(this.iconPrefab, this.container);
                view.Bind(relic, this.tooltip);
                this.views.Add(view);
            }
        }
        public void Pulse(RelicData relic)
        {
            foreach(RelicIconView view in this.views)
            {
                if(view != null && view.Relic == relic)
                {
                    view.Pulse();
                }
            }
        }
        public void Clear()
        {
            foreach(RelicIconView view in this.views)
            {
                if(view != null)
                {
                    view.gameObject.SetActive(false);
                    Destroy(view.gameObject);
                }
            }
            this.views.Clear();
        }
    }
}
