module Dec1 =

    open System
    open System.IO

    type SortMode = Ascending | Descending

    let top3 input mode =
        let sortFn =
            match mode with
            | SortMode.Descending -> Array.sortByDescending snd
            | SortMode.Ascending -> Array.sortBy snd

        File.ReadAllLines(input)
        |> Array.map int
        |> Array.countBy id
        |> sortFn
        |> Array.truncate 3
        |> Array.map fst

    let run () =
        let args = fsi.CommandLineArgs |> Array.skip 1
        let input, mode =
            match args with
            | [| input; "asc" |] -> input, SortMode.Ascending
            | [| input; "desc" |] -> input, SortMode.Descending
            | [| |] -> "input", SortMode.Descending
            | _ -> failwith "Expected two args or no args"
        printfn $"Input: {input}, Mode: {mode}"
        let topIds = top3 input mode
        topIds |> Array.iter (printfn "%d")
        let result = topIds |> Array.reduce (*)
        printfn $"{result}"

Dec1.run()
