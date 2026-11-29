# Elminal

**Elminal** brings the [Elmish](https://elmish.github.io/elmish/) architecture to
[Terminal.Gui](https://github.com/gui-cs/Terminal.Gui) with a typed, Feliz-style view DSL.
Native controls are reconciled in place, so focus, selection, scrolling, subscriptions, and
component-local state survive each render.

Elminal is an independent community project and is not affiliated with or endorsed by the
[Terminal.Gui](https://github.com/gui-cs/Terminal.Gui) project.

## Install

```bash
dotnet add package Terminal.Gui.Elminal
```

## Hello, Elminal

```fsharp
open Terminal.Gui.Elminal

type Model = { Count: int }

type Msg =
  | Increment
  | Decrement

let init () = { Count = 0 }

let update msg model =
  match msg with
  | Increment -> { model with Count = model.Count + 1 }
  | Decrement -> { model with Count = model.Count - 1 }

let view model dispatch =
  View.Runnable(fun (p: RunnableProps) ->
    p.Children
      [ View.Label(fun p -> p.Text $"Count: {model.Count}") :> IView
        View.Button(fun p ->
          p.Text "_Increment"
          p.Accepting(fun _ -> dispatch (TerminalMsg.ofMsg Increment)))
        :> IView
        View.Button(fun p ->
          p.Text "_Decrement"
          p.Accepting(fun _ -> dispatch (TerminalMsg.ofMsg Decrement)))
        :> IView ])
  :> IView

[<EntryPoint>]
let main _ =
  ElmishTerminal.mkSimple init update view
  |> ElmishTerminal.runTerminal

  0
```

## Documentation

The full handbook — getting started, programs, views and layout, state and events,
reconciliation, collections, components, and troubleshooting — is published at:

**https://amine-mejaouel.github.io/Terminal.Gui.Elminal/**

## Build from source

```bash
dotnet tool restore
dotnet paket restore
dotnet build Terminal.Gui.Elminal.sln
dotnet test --project src/Terminal.Gui.Elminal.Tests/Terminal.Gui.Elminal.Tests.fsproj
```

## Examples

- [`TodoApp`](examples/TodoApp/) — forms, filtering, controlled text, retained list navigation, shortcuts.
- [`DynamicListSample`](examples/DynamicListSample/) — keyed child insertion, removal, updates, reordering.
- [`MacrosSample`](examples/MacrosSample/) — menu/collection macros and nested Elmish components.
- [`PropertiesSample`](examples/PropertiesSample/) — direct generated-property syntax.

```bash
dotnet run --project examples/TodoApp/TodoApp.fsproj
```

## Credits

Elminal would not exist without the original
[`Terminal.Gui.Elmish`](https://github.com/Hardt-Coded/Terminal.Gui.Elmish), created by
**Daniel Hardt**. Thank you for the Feliz-style view DSL, the Elmish wrapper, and the
work on the Terminal.Gui v2 branch
([`terminal_gui_v2_alpha`](https://github.com/Hardt-Coded/Terminal.Gui.Elmish/tree/terminal_gui_v2_alpha))
that this fork builds upon. The original package is published as
[`Terminal.Gui.Elmish`](https://www.nuget.org/packages/Terminal.Gui.Elmish) on NuGet.

## License

Released under the [MIT License](https://github.com/amine-mejaouel/Terminal.Gui.Elminal/blob/master/LICENSE.txt). The original `Terminal.Gui.Elmish` was released
into the public domain under the Unlicense.
