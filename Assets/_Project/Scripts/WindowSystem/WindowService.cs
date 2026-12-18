using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnityMVP.WindowSystem
{
    public class WindowService : IWindowService, IDisposable
    {
        private readonly WindowFactory _factory;
        private readonly List<IWindowPresenter> _stack = new();

        public WindowService(WindowFactory factory) => _factory = factory;

        public T Open<T>() where T : class, IWindowPresenter
        {
            var existing = Find<T>();
            if (existing != null)
            {
                _stack.Remove(existing);
                _stack.Add(existing);
                RefreshVisibility();
                return existing;
            }

            return Create<T>(null);
        }

        public T Open<T, TPayload>(TPayload payload)
            where T : class, IWindowPresenter, IPayloadReceiver<TPayload>
        {
            var existing = Find<T>();
            if (existing != null)
                Close(existing);

            return Create<T>(p => p.SetPayload(payload));
        }

        public void Close(IWindowPresenter window)
        {
            if (!_stack.Remove(window))
                return;

            window.Dispose();
            if (window.View is Component component && component != null)
                Object.Destroy(component.gameObject);

            RefreshVisibility();
        }

        public void Back()
        {
            if (_stack.Count == 0)
                return;

            var top = _stack[^1];
            if (top.CanCloseByBack)
                Close(top);
        }

        private T Create<T>(Action<T> beforeOpen) where T : class, IWindowPresenter
        {
            var presenter = _factory.Create<T>(this);
            beforeOpen?.Invoke(presenter);

            _stack.Add(presenter);
            presenter.Open();
            RefreshVisibility();
            return presenter;
        }

        private void RefreshVisibility()
        {
            bool hideRest = false;
            for (int i = _stack.Count - 1; i >= 0; i--)
            {
                var view = _stack[i].View;
                if (hideRest) view.Hide();
                else view.Show();

                if (view.HideWindowsBelow)
                    hideRest = true;
            }

            foreach (var presenter in _stack)
                if (presenter.View is Component component)
                    component.transform.SetAsLastSibling();
        }

        private T Find<T>() where T : class, IWindowPresenter
        {
            foreach (var presenter in _stack)
                if (presenter is T typed)
                    return typed;
            return null;
        }

        public void Dispose()
        {
            for (int i = _stack.Count - 1; i >= 0; i--)
                _stack[i].Dispose();
            _stack.Clear();
        }
    }
}
