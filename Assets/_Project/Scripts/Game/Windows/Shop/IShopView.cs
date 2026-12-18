using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public interface IShopView : IWindowView
    {
        event Action BuyClicked;
        event Action SettingsClicked;

        void SetCoins(int coins);
        void SetBuyInteractable(bool value);
    }
}
