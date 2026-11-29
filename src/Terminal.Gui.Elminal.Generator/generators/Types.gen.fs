module Terminal.Gui.Elminal.Generator.Types

/// Should be called after PKey.gen() as it depends on Registry.NeededIElementInterfaces
let gen () =
  seq {
    yield "namespace Terminal.Gui.Elminal"
    yield ""

    for i in Registry.TEInterfaces.GetAllPreviouslyCreatedInterfaces() do
      if i <> "ITerminalElement" then
        let interfaceName = i.Replace("TerminalElement", "View")
        yield $"type {interfaceName} ="
        yield "  inherit IView"
        yield ""
  }
  |> CodeWriter.write "Types.gen.fs"
