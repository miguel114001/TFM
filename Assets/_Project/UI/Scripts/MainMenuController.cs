using AnadaEterna.Core;
using AnadaEterna.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class MainMenuController : MonoBehaviour
    {
        private const string TitleKey = "ui.menu.title";
        private const string NewRunKey = "ui.menu.newrun";
        private const string LanguageKey = "ui.menu.language";
        private const string QuitKey = "ui.menu.quit";
        private const string CatalanKey = "ui.language.ca";
        private const string EnglishKey = "ui.language.en";
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button newRunButton;
        [SerializeField] private TMP_Text newRunLabel;
        [SerializeField] private TMP_Text languageLabel;
        [SerializeField] private Button catalanButton;
        [SerializeField] private TMP_Text catalanLabel;
        [SerializeField] private Button englishButton;
        [SerializeField] private TMP_Text englishLabel;
        [SerializeField] private Button quitButton;
        [SerializeField] private TMP_Text quitLabel;
        [SerializeField] private TMP_Text versionText;
        [SerializeField] private GameObject illustrationFrame;
        [SerializeField] private Image illustration;
        [SerializeField] private ButtonStyle catalanStyle;
        [SerializeField] private ButtonStyle englishStyle;

        private void Awake()
        {
            this.newRunButton.onClick.AddListener(OnNewRunClicked);
            this.catalanButton.onClick.AddListener(OnCatalanClicked);
            this.englishButton.onClick.AddListener(OnEnglishClicked);
            this.quitButton.onClick.AddListener(OnQuitClicked);
        } 
        private void OnDestroy()
        {
            if(this.newRunButton != null)
            {
                this.newRunButton.onClick.RemoveListener(OnNewRunClicked);
            }
            if(this.catalanButton != null)
            {
                this.catalanButton.onClick.RemoveListener(OnCatalanClicked);
            }
            if(this.englishButton != null)
            {
                this.englishButton.onClick.RemoveListener(OnEnglishClicked);
            }
            if(this.quitButton != null)
            {
                this.quitButton.onClick.RemoveListener(OnQuitClicked);
            }
        }
        private void Start()
        {
            bool hasIllustration = this.illustration != null && this.illustration.sprite != null;
            this.illustrationFrame.SetActive(hasIllustration);
            RefreshTexts();
        }
        private void RefreshTexts()
        {
            this.titleText.text = TextTable.Get(TitleKey);
            this.newRunLabel.text = TextTable.Get(NewRunKey);
            this.languageLabel.text = TextTable.Get(LanguageKey);
            this.quitLabel.text = TextTable.Get(QuitKey);
            this.catalanLabel.text = TextTable.Get(CatalanKey);
            this.englishLabel.text = TextTable.Get(EnglishKey);
            this.versionText.text = $"v{Application.version}";
            string current = TextTable.CurrentLanguage;
            bool isCatalan = current == LanguageSettings.Catalan;
            this.catalanStyle.SetStyle(isCatalan ? ButtonStyleType.Primary : ButtonStyleType.Secondary);
            this.englishStyle.SetStyle(isCatalan ? ButtonStyleType.Secondary : ButtonStyleType.Primary);
        }
        private void OnNewRunClicked()
        {
            if (RunSession.HasRun)
            {
                RunSession.End();
            }
            RunScenes.LoadMap();
        }
        private void OnCatalanClicked()
        {
            SelectLanguage(LanguageSettings.Catalan);
        }
        private void OnEnglishClicked()
        {
            SelectLanguage(LanguageSettings.English);
        }
        private void SelectLanguage(string code)
        {
            if(code == TextTable.CurrentLanguage)
            {
                return;
            }
            TextTable.SetLanguage(code);
            RefreshTexts();
        }
        private void OnQuitClicked()
        {
            Application.Quit();
        }

    }
}
