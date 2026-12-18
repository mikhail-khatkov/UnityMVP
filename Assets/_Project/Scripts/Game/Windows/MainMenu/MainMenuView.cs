using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class MainMenuView : WindowView, IMainMenuView
    {
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private Button _earnButton;
        [SerializeField] private Button _shopButton;
        [SerializeField] private Button _settingsButton;

        public event Action EarnClicked;
        public event Action ShopClicked;
        public event Action SettingsClicked;

        protected override void Awake()
        {
            base.Awake();
            _earnButton.onClick.AddListener(() => EarnClicked?.Invoke());
            _shopButton.onClick.AddListener(() => ShopClicked?.Invoke());
            _settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
        }

        public void SetCoins(int coins) => _coinsText.text = $"Coins: {coins}";
    }
}
