using UnityMVP.WindowSystem;

namespace UnityMVP.Game
{
    public class ConfirmPopupPresenter : WindowPresenter<IConfirmPopupView>, IPayloadReceiver<ConfirmPayload>
    {
        private ConfirmPayload _payload;

        public void SetPayload(ConfirmPayload payload) => _payload = payload;

        protected override void OnOpen()
        {
            View.SetMessage(_payload.Message);
            View.YesClicked += OnYes;
            View.NoClicked += Close;
        }

        protected override void OnClose()
        {
            View.YesClicked -= OnYes;
            View.NoClicked -= Close;
        }

        private void OnYes()
        {
            _payload.Confirmed?.Invoke();
            Close();
        }
    }
}
