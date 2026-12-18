using System;
using System.Collections.Generic;
using UnityMVP.Game;
using UnityMVP.WindowSystem;

namespace UnityMVP.Tests
{
    public class FakeWindowService : IWindowService
    {
        public readonly List<Type> Opened = new();
        public readonly List<IWindowPresenter> Closed = new();
        public object LastPayload { get; private set; }

        public T Open<T>() where T : class, IWindowPresenter
        {
            Opened.Add(typeof(T));
            return null;
        }

        public T Open<T, TPayload>(TPayload payload) where T : class, IWindowPresenter, IPayloadReceiver<TPayload>
        {
            Opened.Add(typeof(T));
            LastPayload = payload;
            return null;
        }

        public void Close(IWindowPresenter window)
        {
            Closed.Add(window);
            window.Dispose();
        }

        public void Back() { }
    }
}
