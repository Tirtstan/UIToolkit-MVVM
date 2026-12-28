using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements;

namespace Tirt.UIToolkit.Mvvm
{
    /// <summary>
    /// Base class for Unity 6.7+ UI Toolkit runtime data-binding ViewModels.
    /// Implements <see cref="INotifyBindablePropertyChanged"/> and <see cref="IDataSourceViewHashProvider"/>
    /// so bindings update only when a property changes instead of polling every frame.
    /// </summary>
    public abstract class BindableViewModel : INotifyBindablePropertyChanged, IDataSourceViewHashProvider
    {
        private long viewVersion;

        public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;

        public long GetViewHashCode() => viewVersion;

        /// <summary>Assigns <paramref name="field"/> when different and notifies bindings.</summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            Notify(propertyName);
            return true;
        }

        /// <summary>Notifies Unity 6.7 bindings that <paramref name="propertyName"/> changed.</summary>
        protected void Notify([CallerMemberName] string propertyName = "")
        {
            viewVersion++;
            propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(propertyName));
        }
    }
}
