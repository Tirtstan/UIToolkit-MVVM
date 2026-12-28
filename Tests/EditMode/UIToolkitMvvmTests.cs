using System.Collections.Generic;
using NUnit.Framework;
using Unity.Properties;
using UnityEngine.UIElements;

namespace Tirt.UIToolkit.Mvvm.Tests
{
    public sealed class UIToolkitMvvmTests
    {
        [GeneratePropertyBag]
        private sealed class SampleViewModel : BindableViewModel
        {
            private int count;
            private bool highlighted;

            [CreateProperty]
            public int Count
            {
                get => count;
                set => SetProperty(ref count, value);
            }

            [CreateProperty]
            public bool Highlighted
            {
                get => highlighted;
                set => SetProperty(ref highlighted, value);
            }
        }

        private enum QualityMode
        {
            Low = 10,
            Medium = 20,
            High = 30,
        }

        [Test]
        public void BindableViewModelIncrementsHashAndNotifiesOnlyOnChange()
        {
            var vm = new SampleViewModel();
            var changedProps = new List<string>();
            vm.propertyChanged += (_, args) => changedProps.Add(args.propertyName.ToString());

            long initialHash = vm.GetViewHashCode();
            vm.Count = 0;
            Assert.That(vm.GetViewHashCode(), Is.EqualTo(initialHash));
            Assert.That(changedProps, Is.Empty);

            vm.Count = 5;
            Assert.That(vm.GetViewHashCode(), Is.EqualTo(initialHash + 1));
            Assert.That(changedProps, Is.EqualTo(new[] { nameof(SampleViewModel.Count) }));
        }

        [Test]
        public void OptionListMapsEnumsAndNearestNumericValuesSafely()
        {
            OptionList<QualityMode> modes = OptionList<QualityMode>.FromValues(
                new[] { QualityMode.Low, QualityMode.High },
                m => m.ToString().ToUpperInvariant()
            );

            Assert.That(modes.Labels, Is.EqualTo(new[] { "LOW", "HIGH" }));
            Assert.That(modes.IndexOf(QualityMode.High), Is.EqualTo(1));
            Assert.That(modes.IndexOf(QualityMode.Medium, allowNearest: true), Is.EqualTo(-1));
            Assert.That(modes.TryGetValue(1, out QualityMode resolved), Is.True);
            Assert.That(resolved, Is.EqualTo(QualityMode.High));

            OptionList<int> volume = OptionList.NumericRange(0, 100, 10, "{0}%");
            Assert.That(volume.Count, Is.EqualTo(11));
            Assert.That(volume.Labels[5], Is.EqualTo("50%"));
            Assert.That(volume.IndexOf(53, allowNearest: true), Is.EqualTo(5));
            Assert.That(volume.IndexOf(58, allowNearest: true), Is.EqualTo(6));
            Assert.That(volume.IndexOf(53, allowNearest: false), Is.EqualTo(-1));

            OptionList<float> scale = OptionList.NumericRange(0.5f, 1.0f, 0.25f, "{0:0%}");
            Assert.That(scale.Count, Is.EqualTo(3));
            Assert.That(scale.IndexOf(0.72f, allowNearest: true), Is.EqualTo(1));
        }
    }
}
