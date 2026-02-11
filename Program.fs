// For more information see https://aka.ms/fsharp-console-apps
open System
// Take 2 strings s1 and s2 including only letters from a to z.
// Return a new sorted string (alphabetical ascending), the longest 
// possible, containing distinct letters - each taken only once - coming from s1 or s2.
let longest (s1: string) (s2: string) = 
    s1 + s2
        |> Seq.distinct
        |> Seq.sort
        |> Seq.map string
        |> Seq.reduce (+)
// Other solutions to return a string 
// chars |> List.toArray |> System.String
// let s = System.String(List.toArray chars)
// chars |> Seq.fold (fun acc c -> acc + string c) ""

[<EntryPoint>]
let main args =
    printfn "Get the longest string"

    let s1 = "xyaabbbccccdefww"
    let s2 = "xxxxyyyyabklmopq"

    let result = longest s1 s2
    printfn "result: %s" result
    Console.ReadKey() |> ignore
    0

//     a = "xyaabbbccccdefww"
//     b = "xxxxyyyyabklmopq"
//     longest(a, b) -> "abcdefklmopqwxy"

//     a = "abcdefghijklmnopqrstuvwxyz"
//     longest(a, a) -> "abcdefghijklmnopqrstuvwxyz"