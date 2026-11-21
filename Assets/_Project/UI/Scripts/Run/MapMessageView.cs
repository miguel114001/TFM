using System.Collections;
using TMPro;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class MapMessageView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private float durationSeconds = 2.5f;
        private Coroutine hideRoutine;

        private void Awake()
        {
            Hide();
        }

        private void OnDisable()
        {
            if(this.hideRoutine != null)
            {
                StopCoroutine(this.hideRoutine);
                this.hideRoutine = null;
            }
            Hide();
        }

        public void Show(string text)
        {
            if(this.label == null)
            {
                Debug.LogWarning("MapMessageView: label is not assigned.", this);
                return;
            }
            this.label.enabled = true;
            this.label.text = text;
            if(this.hideRoutine != null)
            {
                StopCoroutine(this.hideRoutine);
            }
            this.hideRoutine = this.StartCoroutine(this.HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(this.durationSeconds);
            this.hideRoutine = null;
            Hide();
        }

        private void Hide()
        {
            if(this.label != null)
            {
                this.label.enabled = false;
            }
        }
    }
}
