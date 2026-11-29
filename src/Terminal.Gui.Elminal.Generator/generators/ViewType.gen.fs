module Terminal.Gui.Elminal.Generator.ViewType

let gen () =
  seq {
    yield "namespace Terminal.Gui.Elminal"
    yield ""

    yield "type internal ViewType ="

    for i in Registry.ViewTypes.orderedByInheritance do
      yield $"  | {(getDuCaseTypeName i)}"

  }
  |> CodeWriter.write "ViewType.gen.fs"
