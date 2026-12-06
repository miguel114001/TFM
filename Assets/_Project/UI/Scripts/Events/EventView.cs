using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;
using AnadaEterna.Run;
using AnadaEterna.Core;

namespace AnadaEterna.UI
{
    public class EventView : MonoBehaviour
    {
        [SerializeField] private GameObject overlay;
        [SerializeField] private Image image;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private Transform optionsContainer;
        [SerializeField] private EventOptionButtonView optionButtonPrefab;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueButtonLabel;
        private readonly List<EventOptionButtonView> optionViews = new List<EventOptionButtonView>();
        public event Action<int> OptionChosen;
        public event Action ContinueRequested;
        
        private void Awake()
        {
            this.overlay.SetActive(false);
            this.continueButton.onClick.AddListener(OnContinueClicked);
        }
        private void OnDestroy()
        {
            this.continueButton.onClick.RemoveListener(OnContinueClicked);
        }
        public void Show(RunState state)
        {
            EventData eventData = state.CurrentEvent;
            if(eventData == null)
            {
                Debug.LogWarning("RunState has no current event to show.", this);
                return;
            }
            this.image.sprite = eventData.Image;
            this.image.enabled = eventData.Image != null;
            this.titleText.text = EventTextFormatter.GetTitle(eventData);
            this.descriptionText.text = EventTextFormatter.GetDescription(eventData);
            ClearOptions();
            for(int i = 0; i < eventData.Options.Count; i++)
            {
                EventOption option = eventData.Options[i];
                EventOptionButtonView optionView = Instantiate(this.optionButtonPrefab, this.optionsContainer);
                optionView.Bind(i, EventTextFormatter.GetOptionLabel(option), EventTextFormatter.GetOptionHint(option));
                optionView.SetInteractable(state.CanChooseEventOption(i));
                optionView.Clicked += OnOptionClicked;
                this.optionViews.Add(optionView);
            }
            this.continueButtonLabel.text = TextTable.Get("ui.event.continue");
            this.continueButton.gameObject.SetActive(false);
            this.overlay.SetActive(true);
        }
        public void ShowResult(EventResolution resolution)
        {
            this.descriptionText.text = EventTextFormatter.GetResultText(resolution);
            ClearOptions();
            this.continueButton.gameObject.SetActive(true);
        }
        public void Hide()
        {
            ClearOptions();
            this.overlay.SetActive(false);
        }
        private void ClearOptions()
        {
            foreach(EventOptionButtonView optionView in this.optionViews)
            {
                optionView.Clicked -= OnOptionClicked;
                optionView.gameObject.SetActive(false);
                Destroy(optionView.gameObject);
            }
            this.optionViews.Clear();
        }
        private void OnOptionClicked(int index)
        {
            OptionChosen?.Invoke(index);
        }
        private void OnContinueClicked()
        {
            ContinueRequested?.Invoke();
        }
    }
}
