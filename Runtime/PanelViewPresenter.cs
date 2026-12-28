using UnityEngine;
using UnityEngine.UIElements;
#if TIRT_SENTINAL
using Sentinal;
#endif
#if TIRT_SENTINAL_UITOOLKIT
using Sentinal.UIToolkit;
#endif

namespace Tirt.UIToolkit.Mvvm
{
    /// <summary>
    /// Thin per-screen or HUD presenter that owns a <typeparamref name="TViewModel"/>'s lifetime and binds it as
    /// <see cref="VisualElement.dataSource"/> across Unity 6.7 <see cref="PanelRenderer"/> live reloads.
    /// Automatically integrates with a sibling <c>UIToolkitViewHost</c> / <c>SentinalView</c> when Sentinal is installed.
    /// Wire button clicks directly inside <see cref="OnRootBound"/>; let UXML <c>&lt;Bindings&gt;</c> handle state.
    /// </summary>
    public abstract class PanelViewPresenter<TViewModel> : MonoBehaviour
        where TViewModel : class
    {
        private PanelRenderer panelRenderer;
#if TIRT_SENTINAL_UITOOLKIT
        private UIToolkitViewHost host;
#endif
#if TIRT_SENTINAL
        private SentinalView view;
#endif
        private TViewModel viewModel;

        protected PanelRenderer PanelRenderer =>
#if TIRT_SENTINAL_UITOOLKIT
            host != null ? host.PanelRenderer : panelRenderer;
#else
            panelRenderer;
#endif

#if TIRT_SENTINAL
        protected SentinalView View => view;
#endif

        public TViewModel ViewModel => viewModel;

        protected abstract TViewModel CreateViewModel();

        protected virtual void OnViewModelCreated(TViewModel model) { }

        /// <summary>Called each time the visual tree loads or reloads with <see cref="ViewModel"/> already bound.</summary>
        protected virtual void OnRootBound(VisualElement root) { }

        protected virtual void OnViewOpened() { }

        protected virtual void OnViewClosed() { }

        protected virtual void Awake()
        {
#if TIRT_SENTINAL_UITOOLKIT
            TryGetComponent(out host);
#endif
#if TIRT_SENTINAL
            TryGetComponent(out view);
#endif
            TryGetComponent(out panelRenderer);

            bool hasSurface = panelRenderer != null;
#if TIRT_SENTINAL_UITOOLKIT
            hasSurface |= host != null;
#endif
            if (!hasSurface)
            {
                Debug.LogError(
                    $"{name} ({GetType().Name}) expected a {nameof(PanelRenderer)} on the same GameObject; actual: none.",
                    this
                );
            }

            viewModel = CreateViewModel();
            if (viewModel != null)
                OnViewModelCreated(viewModel);
        }

        protected virtual void OnEnable()
        {
#if TIRT_SENTINAL_UITOOLKIT
            if (host != null)
            {
                host.RootReloaded += HandleRootReloaded;
                BindRoot(host.RootElement);
            }
            else
#endif
            if (panelRenderer != null)
            {
                panelRenderer.RegisterUIReloadCallback(HandleDirectPanelReload);
            }

#if TIRT_SENTINAL
            if (view != null)
            {
                view.Opened += HandleViewOpened;
                view.Closed += HandleViewClosed;
            }
#endif
        }

        protected virtual void OnDisable()
        {
#if TIRT_SENTINAL_UITOOLKIT
            if (host != null)
                host.RootReloaded -= HandleRootReloaded;
            else
#endif
            if (panelRenderer != null)
                panelRenderer.UnregisterUIReloadCallback(HandleDirectPanelReload);

#if TIRT_SENTINAL
            if (view != null)
            {
                view.Opened -= HandleViewOpened;
                view.Closed -= HandleViewClosed;
            }
#endif
        }

        private void HandleRootReloaded(VisualElement root) => BindRoot(root);

        private void HandleDirectPanelReload(PanelRenderer renderer, VisualElement root, int version) => BindRoot(root);

        private void BindRoot(VisualElement root)
        {
            if (root == null || viewModel == null)
                return;

            root.dataSource = viewModel;
            OnRootBound(root);
        }

        private void HandleViewOpened() => OnViewOpened();

        private void HandleViewClosed() => OnViewClosed();
    }
}
