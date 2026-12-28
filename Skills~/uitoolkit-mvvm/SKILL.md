---
name: uitoolkit-mvvm
description: Architecture and authoring guide for Unity 6.7+ UI Toolkit runtime menus, HUDs, custom controls, and native Unity.Properties data binding with Sentinal (com.tirt.sentinal.uitoolkit) and com.tirt.uitoolkit-mvvm.
---

# Unity 6.7+ UI Toolkit Architecture & Data Binding

Build Unity 6.7+ runtime UI with **native `Unity.Properties` Runtime Data Binding for state**, **direct C# event wiring for buttons/actions**, **self-contained `[UxmlElement]` controls**, and **thin `PanelViewPresenter<T>` / `SentinalPanelPresenter<T>` components** on `PanelRenderer`.

## Core Rules

1. **Presenters never duplicate state — bind values, wire events directly.**
   - Use UXML `<Bindings>` (`<ui:DataBinding>`, `<mvvm:UssClassBinding>`) for all displayed/editable state (`text`, `value`, `enabledSelf`, `OptionsList`, USS classes).
   - Wire button clicks directly in `OnRootBound(VisualElement root)` (`root.Q<Button>("quit").clicked += RequestQuit;`) — do not wrap simple button clicks in `Action` ViewModel properties + custom command bindings just to avoid `Q<T>()`.
   - Bind a plain Model or ScriptableObject directly for simple read-only HUDs; introduce a `BindableViewModel` whenever you need index↔value mapping (`OptionList<T>`), validation, or derived flags (`CanEditRenderScale`, `CanResetDefaults`).
2. **Controls own their interaction logic; USS owns all visual styling.**
   - Use `<sentinal:SpinnerElement>` (`BaseField<int>`, wraps by default) and `<sentinal:EditGatedTextField>` (submit-to-edit on by default) for gamepad/keyboard-friendly forms. Both implement `IEditModeElement` so Sentinal's Back chain cancels active edits cleanly without host tree crawls.
3. **Prefer one `PanelSettings` per Sentinal layer** (e.g. Base/Menu, Overlay/Options, Modal) for structural focus isolation via `PanelEventHandler`. Reserve shared-panel `containerElement` sub-views for lightweight inline popups or tabs.
4. **AOT Property Bags:** Add `[assembly: GeneratePropertyBagsForAssembly]` to every ViewModel assembly and `[GeneratePropertyBag]` on every ViewModel class.
5. **No suppress flags (`isReloading`, `suppressCallbacks`):** Compare incoming values against the backing model before writing so `Reload(model)` is naturally idempotent.
6. **Avoid mutable static fields** on UI scripts (`UAL0010`/`UAL0013` and Domain-Reload-OFF safety).
