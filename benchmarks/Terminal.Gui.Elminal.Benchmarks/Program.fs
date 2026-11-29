module Terminal.Gui.Elminal.Benchmarks.Program

open BenchmarkDotNet.Running

[<EntryPoint>]
let main args =
  BenchmarkSwitcher.FromAssembly(typeof<Terminal.Gui.Elminal.Benchmarks.PropertyRemovalBenchmarks>.Assembly).Run(args)
  |> ignore

  0
