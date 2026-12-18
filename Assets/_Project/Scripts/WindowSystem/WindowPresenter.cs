using System;

namespace UnityMVP.WindowSystem
{
    public abstract class WindowPresenter<TView> : IWindowPresenter where TView : class, IWindowView
    {
        private bool _disposed;

        protected TView View { get; private set; }
        protected IWindowService Windows { get; private set; }

        public Type ViewType => typeof(TView);
        IWindowView IWindowPresenter.View => View;
        public virtual bool CanCloseByBack => true;

        public void Bind(IWindowView view, IWindowService windows)
        {
            View = view as TView
                   ?? throw new ArgumentException($"{view.GetType().Name} does not implement {typeof(TView).Name}");
            Windows = windows;
            View.CloseClicked += HandleCloseClicked;
        }

        public void Open()
        {
            OnOpen();
            View.Show();
        }

        protected abstract void OnOpen();
        protected virtual void OnClose() { }

        protected void Close() => Windows.Close(this);

        private void HandleCloseClicked() => Close();

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            OnClose();
            if (View != null)
                View.CloseClicked -= HandleCloseClicked;
        }
    }
}
