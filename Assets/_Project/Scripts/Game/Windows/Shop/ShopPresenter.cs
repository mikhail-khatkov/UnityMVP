using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class ShopPresenter : WindowPresenter<IShopView>
    {
        public const int Price = 100;
        private readonly ICurrencyService _currency;

        public ShopPresenter(ICurrencyService currency) => _currency = currency;

        protected override void OnOpen()
        {
            _currency.Changed += Redraw;
            View.BuyClicked += OnBuy;
            View.SettingsClicked += OnSettings;
            Redraw(_currency.Coins);
        }

        protected override void OnClose()
        {
            _currency.Changed -= Redraw;
            View.BuyClicked -= OnBuy;
            View.SettingsClicked -= OnSettings;
        }

        private void Redraw(int coins)
        {
            View.SetCoins(coins);
            View.SetBuyInteractable(coins >= Price);
        }

        private void OnBuy() =>
            Windows.Open<ConfirmPopupPresenter, ConfirmPayload>(
                new ConfirmPayload($"Buy item for {Price} coins?", () => _currency.TrySpend(Price)));

        private void OnSettings() => Windows.Open<SettingsPresenter>();
    }
}
