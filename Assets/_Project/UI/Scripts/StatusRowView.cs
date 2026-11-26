using System;
using System.Collections.Generic;
using AnadaEterna.Combat;
using AnadaEterna.Core;
using AnadaEterna.UI;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class StatusRowView : MonoBehaviour
    {
        private const string ShieldLabelKey = "ui.shield.label";

        [SerializeField] private StatusTagView tagPrefab;
        [SerializeField] private StatusTooltipTrigger statusTooltip;
        [SerializeField] private Color shieldBackground = new Color32(0x2D, 0x5A, 0x9E, 0xFF);
        [SerializeField] private Color shieldTextColor = Color.white;
        [SerializeField] private Color statusBackground = new Color32(0x3A, 0x3A, 0x46, 0xFF);
        [SerializeField] private Color statusTextColor = new Color32(0xE6, 0xE6, 0xEE, 0xFF);

        private readonly List<StatusTagView> tags = new List<StatusTagView>();
        private int shield;
        private readonly List<string> statuses = new List<string>();
        private bool missingPrefabWarned;

        public void ShowShield(int amount)
        {
            this.shield = Math.Max(0, amount);
            Refresh();
        }

        public void ShowStatuses(IReadOnlyList<string> entries)
        {
            this.statuses.Clear();
            if (entries != null)
            {
                foreach (string entry in entries)
                {
                    if (!string.IsNullOrEmpty(entry))
                    {
                        this.statuses.Add(entry);
                    }
                }
            }
            Refresh();
        }

        public void BindStatusTooltip(TooltipView tooltip, CombatCharacter character)
        {
            if (this.statusTooltip != null)
            {
                this.statusTooltip.Bind(tooltip, character);
            }
        }

        public void UnbindStatusTooltip()
        {
            if (this.statusTooltip != null)
            {
                this.statusTooltip.Unbind();
            }
        }

        private void Refresh()
        {
            if (this.tagPrefab == null)
            {
                if (!this.missingPrefabWarned)
                {
                    Debug.LogWarning($"{nameof(StatusRowView)} on '{this.name}' has no tag prefab assigned.", this);
                    this.missingPrefabWarned = true;
                }
                return;
            }

            int index = 0;
            if (this.shield > 0)
            {
                GetTag(index++).Set($"{TextTable.Get(ShieldLabelKey)} {this.shield}", this.shieldBackground, this.shieldTextColor);
            }
            foreach (string text in this.statuses)
            {
                GetTag(index++).Set(text, this.statusBackground, this.statusTextColor);
            }
            for (int i = index; i < this.tags.Count; i++)
            {
                this.tags[i].gameObject.SetActive(false);
            }
        }

        private StatusTagView GetTag(int index)
        {
            StatusTagView tag;
            if (index < this.tags.Count)
            {
                tag = this.tags[index];
            }
            else
            {
                tag = Instantiate(this.tagPrefab, this.transform);
                this.tags.Add(tag);
            }
            tag.gameObject.SetActive(true);
            return tag;
        }
    }
}
