using Sentinal.UIToolkit;
using UnityEngine;
using UnityEngine.UIElements;

namespace Tirt.UIToolkit.Mvvm.Sentinal
{
    /// <summary>
    /// Optional Sentinal v8 bridge presenter for screens driven by <see cref="UIToolkitSentinalView"/>.
    /// Automatically compiles only when <c>com.tirt.sentinal.uitoolkit</c> 8.x is installed.
    /// </summary>
    public abstract class SentinalPanelPresenter<TViewModel> : PanelViewPresenter<TViewModel>
        where TViewModel : class
    {
        private UIToolkitSentinalView view;

        protected UIToolkitSentinalView View => view;

        protected override PanelRenderer PanelRenderer => view != null ? view.PanelRenderer : base.PanelRenderer;

        protected override bool HasCustomSurface => view != null;

        protected virtual void OnViewOpened() { }

        protected virtual void OnViewClosed() { }

        protected override void Awake()
        {
            TryGetComponent(out view);
            if (view == null)
            {
                Debug.LogError(
                    $"{name} ({GetType().Name}) expected a {nameof(UIToolkitSentinalView)} on the same GameObject; actual: none.",
                    this
                );
            }

            base.Awake();
        }

        protected override void SubscribeSurface()
        {
            if (view == null)
                return;

            view.RootReloaded += HandleRootReloaded;
            view.Opened += HandleViewOpened;
            view.Closed += HandleViewClosed;
            BindRoot(view.RootElement);
        }

        protected override void UnsubscribeSurface()
        {
            if (view == null)
                return;

            view.RootReloaded -= HandleRootReloaded;
            view.Opened -= HandleViewOpened;
            view.Closed -= HandleViewClosed;
        }

        private void HandleRootReloaded(VisualElement root)
        {
            ResetBoundRoot();
            BindRoot(root);
        }

        private void HandleViewOpened() => OnViewOpened();

        private void HandleViewClosed() => OnViewClosed();
    }
}
