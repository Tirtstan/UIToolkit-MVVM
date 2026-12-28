# UI Toolkit MVVM (`com.tirt.uitoolkit-mvvm`)

Minimal Unity 6.7+ UI Toolkit Runtime Data Binding helpers built on native `Unity.Properties`.

**Philosophy:** Presenters never duplicate state — bind values declaratively in UXML (`<ui:DataBinding>`, `<mvvm:UssClassBinding>`) and wire button clicks directly in C# inside `OnRootBound`.

## Install

Requires **Unity 6.7+** (`6000.7`).

In **Window › Package Manager**, click **+ › Install package from git URL**:

```
https://github.com/Tirtstan/UIToolkit-MVVM.git#v1.0.0
```

## What Is Included

- **`BindableViewModel`**: Base class implementing `INotifyBindablePropertyChanged` and `IDataSourceViewHashProvider` so Unity 6.7 bindings update on change instead of polling every frame.
- **`PanelViewPresenter<TViewModel>`**: Thin presenter for Unity 6.7 `PanelRenderer` that owns ViewModel lifetime and re-binds `root.dataSource` across live UXML reloads. Automatically hooks into a sibling `UIToolkitViewHost` / `SentinalView` when `com.tirt.sentinal` / `com.tirt.sentinal.uitoolkit` are installed (via `versionDefines`).
- **`UssClassBinding`**: Custom `DataBinding` toggling a USS modifier class from a boolean ViewModel property (with optional `invert`).
- **`OptionList<T>` & `OptionList.NumericRange(...)`**: Type-safe mapping between domain values (enums, presets, numeric ranges) and spinner/dropdown labels + indices, with optional nearest-match loading for off-grid saved values.
- **`Skills~/uitoolkit-mvvm/SKILL.md`**: Concise architecture rules for coding agents working on Unity 6.7+ UI Toolkit screens.

## License

[MIT](LICENSE.md) © Tirt
