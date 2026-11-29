module Terminal.Gui.Elminal.Task

let inline wait<'a> (task: System.Threading.Tasks.Task<'a>) = task.GetAwaiter().GetResult()
