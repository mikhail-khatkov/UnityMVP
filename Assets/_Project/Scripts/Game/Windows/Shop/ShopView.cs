using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class ShopView : WindowView, IShopView
    {
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private Button _buyButton;
        [SerializeField] private Button _settingsButton;

        public event Action BuyClicked;
        public event Action SettingsClicked;

        protected override void Awake()
        {
            base.Awake();
            _buyButton.onClick.AddListener(() => BuyClicked?.Invoke());
            _settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
        }

        public void SetCoins(int coins) => _coinsText.text = $"Coins: {coins}";
        public void SetBuyInteractable(bool value) => _buyButton.interactable = value;
    }
}
