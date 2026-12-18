using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class MainMenuPresenter : WindowPresenter<IMainMenuView>
    {
        private readonly ICurrencyService _currency;

        public MainMenuPresenter(ICurrencyService currency) => _currency = currency;

        public override bool CanCloseByBack => false;

        protected override void OnOpen()
        {
            _currency.Changed += View.SetCoins;
            View.EarnClicked += OnEarn;
            View.ShopClicked += OnShop;
            View.SettingsClicked += OnSettings;
            View.SetCoins(_currency.Coins);
        }

        protected override void OnClose()
        {
            _currency.Changed -= View.SetCoins;
            View.EarnClicked -= OnEarn;
            View.ShopClicked -= OnShop;
            View.SettingsClicked -= OnSettings;
        }

        private void OnEarn() => _currency.Add(50);
        private void OnShop() => Windows.Open<ShopPresenter>();
        private void OnSettings() => Windows.Open<SettingsPresenter>();
    }
}
