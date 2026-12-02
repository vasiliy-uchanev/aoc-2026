module Dec1 =

    open System
    open System.IO

    type SortMode = Ascending | Descending

    let top3 (input: string) (mode: SortMode) =
        let sortFn =
            match mode with
            | SortMode.Ascending -> Array.sortByDescending snd
            | SortMode.Descending -> Array.sortBy snd
            | _ -> failwith "unexpected mode, try asc/desc"
        let ids = File.ReadAllLines(input) |> Array.map int
        ids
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
        let top3 = top3 input mode
        top3 |> Array.iter (printfn "%d")
        let result = top3 |> Array.reduce (fun a b -> a * b)
        printfn $"{result}"

Dec1.run()
