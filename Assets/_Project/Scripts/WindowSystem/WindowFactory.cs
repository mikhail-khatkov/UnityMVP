using UnityEngine;
using VContainer;

namespace UnityMVP.WindowSystem
{
    public class WindowFactory
    {
        private readonly IObjectResolver _resolver;
        private readonly WindowsConfig _config;
        private readonly WindowLayers _layers;

        public WindowFactory(IObjectResolver resolver, WindowsConfig config, WindowLayers layers)
        {
            _resolver = resolver;
            _config = config;
            _layers = layers;
        }

        public T Create<T>(IWindowService windows) where T : class, IWindowPresenter
        {
            var presenter = _resolver.Resolve<T>();
            var prefab = _config.GetPrefab(presenter.ViewType);
            var view = Object.Instantiate(prefab, _layers.Get(prefab.Layer));
            view.name = prefab.name;

            presenter.Bind(view, windows);
            return presenter;
        }
    }
}
