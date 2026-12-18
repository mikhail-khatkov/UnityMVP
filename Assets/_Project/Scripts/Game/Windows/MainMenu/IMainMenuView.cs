using System;
using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public interface IMainMenuView : IWindowView
    {
        event Action EarnClicked;
        event Action ShopClicked;
        event Action SettingsClicked;

        void SetCoins(int coins);
    }
}
