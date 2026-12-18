# UnityMVP — Window System on MVP + VContainer

A small Unity 6 project that shows how to build a scalable UI window system with the **Model–View–Presenter** pattern and **VContainer** dependency injection.

Any window is opened by its presenter type: `windows.Open<ShopPresenter>()`. The system creates the view from a prefab on the right Canvas layer, resolves the presenter from the DI container, and manages the window stack, visibility and lifetime.

## Features

- **Passive views behind interfaces.** Presenters depend on `IShopView` and on services, never on `MonoBehaviour`.
- **Window stack** with `Open`, `Close` and `Back` (Esc).
- **Layers:** `Screen`, `Popup`, `Overlay`. Each layer has its own Canvas root, so popups are always drawn above screens.
- **Per-window visibility rule.** `HideWindowsBelow` is set in the prefab inspector. Screens hide what is under them, popups keep it visible.
- **Payloads.** Windows that need input data implement `IPayloadReceiver<T>`: `windows.Open<ConfirmPopupPresenter, ConfirmPayload>(payload)`.
- **Dependency injection** with VContainer: services and presenters get their dependencies through constructors.
- **EditMode unit tests** for presenters, using fake views and a fake window service.
- **Assembly definitions** separate the core, the game code and the tests.

## Architecture

```mermaid
flowchart LR
    Caller["Presenter / EntryPoint"] -->|"Open&lt;T&gt;()"| Service[WindowService]
    Service --> Factory[WindowFactory]
    Factory -->|prefab by view interface| Config[WindowsConfig]
    Factory -->|Instantiate on layer| Layers[WindowLayers]
    Factory -->|"Resolve&lt;T&gt;()"| DI[VContainer]
    Factory -->|"Bind(view)"| Presenter[Presenter]
    Presenter -->|interface| View["View (MonoBehaviour)"]
    Presenter -->|interface| Model["Services / Model"]
```

Opening a window:

1. `WindowService.Open<T>()` asks `WindowFactory` to create the window.
2. The factory resolves the presenter from VContainer, finds the prefab that implements the presenter's view interface in `WindowsConfig`, and instantiates it under the matching layer.
3. The presenter is bound to the view, `OnOpen()` subscribes to view and model events.
4. The window is pushed onto the stack and visibility is recalculated from top to bottom: windows are shown until one with `HideWindowsBelow` is found, everything below it is hidden.

Closing a window calls `OnClose()` (unsubscribe), disposes the presenter, destroys the view and shows the windows below again.

## Project structure

```
Assets/
  _Project/
    Scripts/
      WindowSystem/   Core, reusable (UnityMVP.WindowSystem)
      Game/           Demo windows, services, DI bootstrap (UnityMVP.Game)
    Prefabs/Windows/  Window prefabs
    Configs/          WindowsConfig
    Scenes/           WindowSystemDemo
  Tests/EditMode/     Presenter tests (UnityMVP.Tests)
```

The core assembly knows nothing about the game: the demo windows depend on the core, not the other way around.

## Adding a new window

1. Create a view interface, e.g. `IInventoryView : IWindowView`, with events and methods for the screen.
2. Create the view `InventoryView : WindowView, IInventoryView`, make a prefab, set its layer and `HideWindowsBelow`.
3. Add the prefab to `WindowsConfig`.
4. Create `InventoryPresenter : WindowPresenter<IInventoryView>` and get services through the constructor.
5. Register it in `WindowsLifetimeScope`: `builder.Register<InventoryPresenter>(Lifetime.Transient);`
6. Open it from anywhere: `Windows.Open<InventoryPresenter>();`

## Demo

Open `Assets/_Project/Scenes/WindowSystemDemo` and press Play.

- **Main Menu** and **Shop** are screens: the shop hides the menu.
- **Settings** and **Confirm** are popups: they appear over the current screen.
- **Buy** in the shop opens a confirm popup with a payload.
- **Esc** closes the top window.

## Tests

Window → General → Test Runner → EditMode → Run All.

`ShopPresenterTests` checks the presenter without a scene: coins display, the buy button state, opening the confirm popup, spending coins on confirm, and unsubscribing on close.

## Tech

- Unity 6 (6000.3), URP, uGUI, TextMeshPro
- [VContainer](https://github.com/hadashiA/VContainer)
- Unity Input System
- Unity Test Framework (NUnit)
