using UnityEngine;
using TMPro;
using AnadaEterna.Core;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class HealthBarView : MonoBehaviour
    {

        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text valueText;


        public void Show(int current, int max)
        {
            float fraction = 0f;
            if(max > 0)
            {
                fraction = (float)current / max;
            }
            this.fillImage.fillAmount = Mathf.Clamp01(fraction);
            this.valueText.text = $"{current}/{max}";
        }

    }
}
