using NUnit.Framework;
using UnityMVP.Game;
using UnityMVP.WindowSystem;

namespace UnityMVP.Tests
{
    public class ShopPresenterTests
    {
        private CurrencyService _currency;
        private FakeShopView _view;
        private FakeWindowService _windows;
        private ShopPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _currency = new CurrencyService();
            _view = new FakeShopView();
            _windows = new FakeWindowService();

            _presenter = new ShopPresenter(_currency);
            _presenter.Bind(_view, _windows);
            _presenter.Open();
        }

        [TearDown]
        public void TearDown() => _presenter.Dispose();

        [Test]
        public void Open_ShowsViewAndCurrentCoins()
        {
            Assert.IsTrue(_view.IsVisible);
            Assert.AreEqual(150, _view.Coins);
            Assert.IsTrue(_view.BuyInteractable);
        }

        [Test]
        public void NotEnoughCoins_BuyButtonDisabled()
        {
            _currency.TrySpend(100);

            Assert.AreEqual(50, _view.Coins);
            Assert.IsFalse(_view.BuyInteractable);
        }

        [Test]
        public void BuyClicked_OpensConfirmPopup_AndConfirmSpendsCoins()
        {
            _view.ClickBuy();

            Assert.Contains(typeof(ConfirmPopupPresenter), _windows.Opened);
            var payload = (ConfirmPayload)_windows.LastPayload;

            payload.Confirmed.Invoke();

            Assert.AreEqual(150 - ShopPresenter.Price, _currency.Coins);
            Assert.AreEqual(50, _view.Coins);
        }

        [Test]
        public void SettingsClicked_OpensSettings()
        {
            _view.ClickSettings();

            Assert.Contains(typeof(SettingsPresenter), _windows.Opened);
        }

        [Test]
        public void CloseClicked_ClosesWindow()
        {
            _view.ClickClose();

            Assert.Contains(_presenter, _windows.Closed);
        }

        [Test]
        public void AfterClose_ViewNoLongerUpdated()
        {
            _presenter.Dispose();

            _currency.Add(1000);

            Assert.AreEqual(150, _view.Coins);
        }
    }
}
