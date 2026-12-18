using System;
using UnityMVP.Game;
using UnityMVP.WindowSystem;

namespace UnityMVP.Tests
{
    public class FakeShopView : IShopView
    {
        public int Coins { get; private set; }
        public bool BuyInteractable { get; private set; }
        public bool IsVisible { get; private set; }

        public event Action CloseClicked;
        public event Action BuyClicked;
        public event Action SettingsClicked;

        public WindowLayer Layer => WindowLayer.Screen;
        public bool HideWindowsBelow => true;

        public void Show() => IsVisible = true;
        public void Hide() => IsVisible = false;
        public void SetCoins(int coins) => Coins = coins;
        public void SetBuyInteractable(bool value) => BuyInteractable = value;

        public void ClickBuy() => BuyClicked?.Invoke();
        public void ClickSettings() => SettingsClicked?.Invoke();
        public void ClickClose() => CloseClicked?.Invoke();
    }
}
