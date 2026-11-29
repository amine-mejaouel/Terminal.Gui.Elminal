# Elminal

**Elminal** brings the [Elmish](https://elmish.github.io/elmish/) architecture to
[Terminal.Gui](https://github.com/gui-cs/Terminal.Gui) with a typed, Feliz-style view DSL.

Application code describes the desired interface from immutable model state. Compatible
native Terminal.Gui controls are updated in place, so focus, selection, scrolling, event
subscriptions, and component-local state survive each Elmish render.

!!! note "A fork, continued"
    Elminal is a fork of [`Terminal.Gui.Elmish`](https://github.com/Hardt-Coded/Terminal.Gui.Elmish)
    by **Daniel Hardt**, continuing the Terminal.Gui v2 line
    ([`terminal_gui_v2_alpha`](https://github.com/Hardt-Coded/Terminal.Gui.Elmish/tree/terminal_gui_v2_alpha)).
    Thank you for the view DSL and reconciliation engine this project started from. Elminal
    targets **.NET 10** and **Terminal.Gui v2**, and is published on NuGet under the
    `Terminal.Gui.Elminal` package ID. It is an independent community project and is not
    affiliated with or endorsed by the Terminal.Gui project.

## Install

```bash
dotnet add package Terminal.Gui.Elminal
```

## A first view

```fsharp
open Terminal.Gui.Elminal

View.Button(fun p ->
  p.Text $"Count: {model.Count}"
  p.Accepting(fun _ -> dispatch (TerminalMsg.ofMsg Increment)))
```

## Start here

- [Build your first application](getting-started.md) — a counter with buttons and a quit action.
- [Elmish programs and lifecycle](programs.md) — simple and full programs with commands.
- [Views, layout, and styling](views-and-layout.md) — absolute, relative, and responsive layout.
- [State and events](state-and-events.md) — controlled inputs and application events.
- [Reconciliation and keys](reconciliation.md) — how retention works and why keys matter.
- [Declarative collections](collections.md) — lists, tables, and keyed rows.
- [Elmish components](components.md) — nested local state with intents.
- [Troubleshooting](troubleshooting.md) — symptom-driven fixes for common issues.

## Status

Elminal is an independent community fork released as **0.0.1**. The API tracks the
reconciled-renderer work in the repository and may evolve between versions. Pin exact
versions for production use and watch
the [releases](https://github.com/amine-mejaouel/Terminal.Gui.Elminal/releases) page for changes.

## License

Released under the [MIT License](https://github.com/amine-mejaouel/Terminal.Gui.Elminal/blob/master/LICENSE.txt).
