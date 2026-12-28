using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Tirt.UIToolkit.Mvvm
{
    /// <summary>
    /// Thin per-screen or HUD presenter that owns a <typeparamref name="TViewModel"/>'s lifetime, disposes it on
    /// destroy if <see cref="IDisposable"/>, and binds it as <see cref="VisualElement.dataSource"/> across Unity 6.7
    /// <see cref="PanelRenderer"/> live reloads without duplicate <see cref="OnRootBound"/> calls on the same root.
    /// Wire button clicks directly inside <see cref="OnRootBound"/>; let UXML <c>&lt;Bindings&gt;</c> handle state.
    /// </summary>
    public abstract class PanelViewPresenter<TViewModel> : MonoBehaviour
        where TViewModel : class
    {
        private PanelRenderer panelRenderer;
        private TViewModel viewModel;
        private VisualElement lastBoundRoot;

        protected virtual PanelRenderer PanelRenderer => panelRenderer;

        public TViewModel ViewModel => viewModel;

        protected abstract TViewModel CreateViewModel();

        protected virtual void OnViewModelCreated(TViewModel model) { }

        /// <summary>Called once per visual tree instance with <see cref="ViewModel"/> already assigned as dataSource.</summary>
        protected virtual void OnRootBound(VisualElement root) { }

        protected virtual bool HasCustomSurface => false;

        protected virtual void SubscribeSurface()
        {
            if (panelRenderer != null)
                panelRenderer.RegisterUIReloadCallback(HandleDirectPanelReload);
        }

        protected virtual void UnsubscribeSurface()
        {
            if (panelRenderer != null)
                panelRenderer.UnregisterUIReloadCallback(HandleDirectPanelReload);
        }

        protected void BindRoot(VisualElement root)
        {
            if (root == null || viewModel == null)
                return;

            root.dataSource = viewModel;
            if (ReferenceEquals(lastBoundRoot, root))
                return;

            lastBoundRoot = root;
            OnRootBound(root);
        }

        protected void ResetBoundRoot() => lastBoundRoot = null;

        protected virtual void Awake()
        {
            TryGetComponent(out panelRenderer);

            if (panelRenderer == null && !HasCustomSurface)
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

        protected virtual void OnEnable() => SubscribeSurface();

        protected virtual void OnDisable()
        {
            UnsubscribeSurface();
            lastBoundRoot = null;
        }

        protected virtual void OnDestroy()
        {
            if (viewModel is IDisposable disposable)
                disposable.Dispose();
            viewModel = null;
        }

        private void HandleDirectPanelReload(PanelRenderer renderer, VisualElement root, int version) => BindRoot(root);
    }
}
