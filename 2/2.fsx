module Dec2 =

    open System
    open System.IO

    type RearrangementMode = Plain | Rearrange

    let sequence = "roygbv"
    let doubleSequence = sequence + sequence
    let lookaheads =
        Seq.toArray sequence
        |> Array.mapi (fun i c -> (c, doubleSequence[i + 1..i + 6] ))
        |> Map.ofArray

    let rearrangementKey = "rvbgyo"

    let weights =
        Seq.toArray rearrangementKey
        |> Array.mapi (fun i c -> (c, rearrangementKey.Length - i))
        |> Map.ofArray

    let rearranged steps =
        steps
        |> Array.sortByDescending (fun x -> weights[x])

    let step accumulator currentColor =
        let currentDistance, lastColor = accumulator
        let lookahead = lookaheads[lastColor]
        let delta = lookahead.IndexOf(currentColor: char) + 1
        //printfn $"{currentDistance}, {lastColor}, {currentColor}, {delta}"
        (currentDistance + delta, currentColor)

    let totalDistance steps =
        let distance, lastChar =
            steps
            |> Array.fold step (0, 'r')
        distance

    let run () =
        let args = fsi.CommandLineArgs |> Array.skip 1
        let input, mode =
            match args with
            | [| input; "rearrange" |] -> input, RearrangementMode.Rearrange
            | [| input; |] -> input, RearrangementMode.Plain
            | _ -> "input", RearrangementMode.Plain
        printfn $"Running: {input}, mode: {mode}"
        let steps = File.ReadAllLines(input) |> Array.head |> Seq.toArray
        let distance =
            match mode with
            | RearrangementMode.Rearrange -> totalDistance (rearranged steps)
            | RearrangementMode.Plain -> totalDistance steps
        printfn $"Total Distance: {distance}"



Dec2.run()
