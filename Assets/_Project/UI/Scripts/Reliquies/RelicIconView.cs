using System.Collections;
using AnadaEterna.Run;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class RelicIconView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text fallbackLabel;
        [SerializeField, Min(1f)] private float pulseScale = 1.3f;
        [SerializeField, Min(0.05f)] private float pulseDuration = 0.35f;
        private RelicData relic;
        private TooltipView tooltip;
        private bool showingTooltip;
        private Coroutine pulseRoutine;
        public RelicData Relic => this.relic;

        public void Bind(RelicData relic, TooltipView tooltip)
        {
            this.relic = relic;
            this.tooltip = tooltip;
            bool hasIcon = relic.Icon != null;
            this.icon.sprite = relic.Icon;
            this.icon.enabled = hasIcon;
            string relicName = RelicTextFormatter.GetName(relic);
            if(hasIcon || string.IsNullOrEmpty(relicName))
            {
                this.fallbackLabel.text = string.Empty;
            }
            else
            {
                this.fallbackLabel.text = relicName.Substring(0,1);
            }
        }
        public void Pulse()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }
            if(this.pulseRoutine != null)
            {
                StopCoroutine(this.pulseRoutine);
            }
            this.pulseRoutine = StartCoroutine(PulseRoutine());
        }
        private IEnumerator PulseRoutine()
        {
            float elapsed = 0f;
            while(elapsed < this.pulseDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float wave = Mathf.Sin(Mathf.PI * Mathf.Clamp01(elapsed / this.pulseDuration));
                this.transform.localScale = Vector3.one * (1f + (this.pulseScale - 1f) * wave);
                yield return null;
            }
            this.transform.localScale = Vector3.one;
            this.pulseRoutine = null;
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            if(this.tooltip == null || this.relic == null)
            {
                return;
            }
            this.tooltip.Show(RelicTextFormatter.GetTooltip(this.relic), eventData.position);
            this.showingTooltip = true;
        }
        public void OnPointerExit(PointerEventData eventData)
        {
            HideTooltip();
        }
        private void OnDisable()
        {
            if(this.pulseRoutine != null)
            {
                StopCoroutine(this.pulseRoutine);
                this.pulseRoutine = null;
            }
            this.transform.localScale = Vector3.one;
            HideTooltip();
        }
        private void HideTooltip()
        {
            if(this.showingTooltip && this.tooltip != null)
            {
                this.tooltip.Hide();
            }
            this.showingTooltip = false;
        }
    }
}
