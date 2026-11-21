using UnityEngine;
using TMPro;

namespace AnadaEterna.UI
{
    public class HealthBarView : MonoBehaviour
    {
        [SerializeField] private RectTransform fillRect;
        [SerializeField] private TMP_Text valueText;


        public void Show(int current, int max)
        {
            // float fraction = 0f;
            // if(max > 0)
            // {
            //     fraction = (float)current / max;
            // }
            float ratio = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;
            this.fillRect.anchorMax = new Vector2(ratio, 1f);
            this.valueText.text = $"{current}/{max}";
        }

    }
}
