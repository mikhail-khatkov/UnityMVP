using System;

namespace UnityMVP.WindowSystem
{
    public interface IWindowPresenter : IDisposable
    {
        Type ViewType { get; }
        IWindowView View { get; }
        bool CanCloseByBack { get; }

        void Bind(IWindowView view, IWindowService windows);
        void Open();
    }
}
