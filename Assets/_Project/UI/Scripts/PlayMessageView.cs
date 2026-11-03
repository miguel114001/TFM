using System.Collections;
using TMPro;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class PlayMessageView : MonoBehaviour
    {
        [SerializeField] private TMP_Text messageText;
        private Coroutine hideCoroutine;

        public void Show(string text, float seconds)
        {
            if (!this.isActiveAndEnabled)
            {
                return;
            }
            this.StopHideCoroutine();
            this.messageText.text = text;
            if (seconds > 0f)
            {
                this.hideCoroutine = this.StartCoroutine(this.HideAfter(seconds));
            }
        }

        public void Clear()
        {
            this.StopHideCoroutine();
            if (this.messageText != null)
            {
                this.messageText.text = string.Empty;
            }
        }

        private IEnumerator HideAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            this.Clear();
        }

        private void StopHideCoroutine()
        {
            if (this.hideCoroutine != null)
            {
                this.StopCoroutine(this.hideCoroutine);
                this.hideCoroutine = null;
            }
        }

        private void OnDisable()
        {
            this.Clear();
        }
    }
}
