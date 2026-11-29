module Terminal.Gui.Elminal.Generator.Program

[<EntryPoint>]
let main _argv =
  PKey.gen ()
  Props.gen ()
  Types.gen ()
  ViewType.gen ()
  TerminalElement_viewSpecs.gen ()
  SimpleViewSpec.gen ()
  View.gen ()
  PropsHandler.gen ()

  0
