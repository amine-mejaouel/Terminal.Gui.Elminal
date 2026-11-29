[<AutoOpen>]
module Terminal.Gui.Elminal.Tests.Helpers

open System.Runtime.CompilerServices
open Terminal.Gui.Elminal

[<Extension>]
type internal TerminalElementExt() =

  [<Extension>]
  static member GetViewBackedTE(this: TerminalElement) =
    match this with
    | ViewTE viewTe -> viewTe
    | ElmishComponentTE _ -> failwith "todo"
