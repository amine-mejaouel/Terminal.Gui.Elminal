module Terminal.Gui.Elminal.Tests.NullablePropTests

open System
open NUnit.Framework
open Terminal.Gui.Elminal

// Regression test for Terminal.Gui 2.6.0, where View.AssignHotKeys changed from
// `bool` to `Nullable<bool>`. A mismatched generated handler compiles fine but
// throws MissingMethodException at render time, so this test must actually render.
[<Test>]
let ``AssignHotKeys (Nullable<bool>) is applied to the native View`` () =
  let root =
    View.Runnable(fun (p: RunnableProps) ->
      p.AssignHotKeys(Nullable true)
      p.Text "Root")
    :> IView

  use program = ElmishTester.render root

  Assert.That(program.View.AssignHotKeys.HasValue, Is.True)
  Assert.That(program.View.AssignHotKeys.Value, Is.True)

[<Test>]
let ``AssignHotKeys reset to Nullable default clears the native View`` () =
  let root =
    View.Runnable(fun (p: RunnableProps) -> p.AssignHotKeys(Nullable false)) :> IView

  use program = ElmishTester.render root

  Assert.That(program.View.AssignHotKeys.HasValue, Is.True)
  Assert.That(program.View.AssignHotKeys.Value, Is.False)
