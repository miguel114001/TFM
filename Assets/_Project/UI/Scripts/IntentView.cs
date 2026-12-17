using System.Collections.Generic;
using TMPro;
using UnityEngine;
using AnadaEterna.Combat;
using AnadaEterna.Core;

namespace AnadaEterna.UI
{
    public class IntentView : MonoBehaviour
    {
        [SerializeField] private GameObject chip;
    [SerializeField] private TMP_Text actionNameText;
    [SerializeField] private Transform entriesContainer;
    [SerializeField] private IntentEntryView entryPrefab;
    [SerializeField] private UiIconSet icons;

    private static readonly IntentCategory[] displayOrder =
    {
        IntentCategory.Attack, IntentCategory.Hex, IntentCategory.Defend, IntentCategory.Heal, IntentCategory.Buff
    };
    private readonly List<IntentEntryView> entries = new List<IntentEntryView>();

    public void Show(EnemyActionData enemyAction, IntentPreview preview)
    {
        if (enemyAction == null)
        {
            this.chip.SetActive(false);
            return;
        }
        this.chip.SetActive(true);
        this.actionNameText.text = TextTable.Get(enemyAction.ActionName);

        int index = 0;
        foreach (IntentCategory category in displayOrder)
        {
            if ((enemyAction.Intent & category) == 0)
            {
                continue;
            }
            Color color = this.icons.GetIntentColor(category);
            bool shown = false;
            if (preview != null)
            {
                foreach (IntentPreviewEntry entry in preview.Entries)
                {
                    if (entry.Category != category)
                    {
                        continue;
                    }
                    Sprite sprite = entry.Status != StatusType.None
                        ? this.icons.GetStatusIcon(entry.Status)
                        : this.icons.GetIntentIcon(category);
                    GetEntry(index++).Set(sprite, color, entry.Amount.ToString());
                    shown = true;
                }
            }
            if (!shown)
            {
                GetEntry(index++).Set(this.icons.GetIntentIcon(category), color, string.Empty);
            }
        }
        for (int i = index; i < this.entries.Count; i++)
        {
            this.entries[i].gameObject.SetActive(false);
        }
    }

    private IntentEntryView GetEntry(int index)
    {
        IntentEntryView entry;
        if (index < this.entries.Count)
        {
            entry = this.entries[index];
        }
        else
        {
            entry = Instantiate(this.entryPrefab, this.entriesContainer);
            this.entries.Add(entry);
        }
        entry.gameObject.SetActive(true);
        return entry;
    }

    }
}
