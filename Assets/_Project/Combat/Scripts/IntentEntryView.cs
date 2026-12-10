
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class IntentEntryView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text amount;
        public void Set(Sprite sprite, Color color, string amountText)
        {
            this.icon.sprite = sprite;
            this.icon.enabled = sprite != null;
            this.icon.color = color;
            this.amount.text = amountText;
            this.amount.color = color;
            this.amount.gameObject.SetActive(!string.IsNullOrEmpty(amountText));
        }
    }
}
