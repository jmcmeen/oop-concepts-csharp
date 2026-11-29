# Object-Oriented Programming (OOP) Concepts in C#

[![CI](https://github.com/jmcmeen/oop-concepts-csharp/actions/workflows/ci.yml/badge.svg)](https://github.com/jmcmeen/oop-concepts-csharp/actions/workflows/ci.yml)

Hello World! Here you will find a set of C# projects covering OOP and other concepts in computer
science and programming using C#. These examples were developed for a college/university
object-oriented programming course. Many of the examples have comments to guide your thoughts as you learn!

## Topics

Each numbered folder is one small project, in the order the course covers them.

| Folders | Topic |
| --- | --- |
| 01 | Classes, properties, constructors and object initializers |
| 02 | Encapsulation, dependency, lists of objects, `ToString` and static members |
| 03 | Abstraction and class relationships: association, aggregation (has a), composition (owns a), null values, copy constructors |
| 04 | Inheritance (is a), custom exceptions, `Equals` and `GetHashCode` |
| 05 | Polymorphism and abstract classes |
| 06 | Generic methods and generic classes, with constraints |
| 07 | Event-driven programming with Windows Forms |
| 08 | Interfaces: `IComparable`, `IComparer`, `ICloneable`, shallow and deep copies, `IEnumerable` and `yield return` |
| 09 | Files, binary files, encodings, JSON serialization and `IDisposable` |
| 10 | `async`/`await` and the observer pattern (`IObservable`) |
| 11 | Design patterns: Singleton and Model View Presenter |
| 12 | Delegates, multicast delegates, lambda expressions and anonymous methods |
| 13 | LINQ |
| 14 | Unit testing with xUnit |

`Forms` holds larger Windows Forms apps (a circle calculator, a dice roller, a WAV player and
more), and `LabUtils` holds shared classes the examples use.

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). To work in an IDE, use
[Visual Studio 2026](https://visualstudio.microsoft.com/) or later (Visual Studio 2022 can't open
.NET 10 projects), or [VS Code](https://code.visualstudio.com/) with the C# Dev Kit extension.

Run any console example from the repository folder:

```
dotnet run --project 04-3-Shapes
```

Or open `oop-concepts.sln` in Visual Studio, right-click a project and choose
**Set as Startup Project**, then run it.

## Notes

- Run the unit tests in `14-1-UnitTesting.Tests` with `dotnet test --solution oop-concepts.sln`, or with
  Test Explorer in Visual Studio (Test, Test Explorer, Run All).
- The Windows Forms examples (`01-2-HelloForms`, `07-1-WinTroll`, `11-2-ModelViewPresenter` and
  everything in `Forms`) target Windows and only run there.
- To open the class diagram (`.cd`) files in Visual Studio, install the **Class Designer** component
  (Tools, Get Tools and Features, Individual components).

## Helpful links

- [C# language documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Microsoft Learn](https://learn.microsoft.com/)
- [W3Schools C# tutorial](https://www.w3schools.com/cs/index.php)

If you have any suggestions for additions or changes, please contact me
[here](mailto:johnmcmeen@gmail.com).

## Releases

Merges to `main` are released as patch versions. See
[CHANGELOG.md](CHANGELOG.md) and the [releases](https://github.com/jmcmeen/oop-concepts-csharp/releases).

## License

[MIT](LICENSE). Use these examples however you like, in class or anywhere else.

A few pieces come from elsewhere and keep their own notices:

- `Forms/AsyncAwait`: adapted from Grant Winney's [Surviving-WinForms](https://github.com/grantwinney/Surviving-WinForms), MIT License, Copyright (c) 2021 Grant Winney.
- `Forms/WavPlayer/WavPlayerForm.cs`: adapted from Microsoft's [`SoundPlayer` example](https://learn.microsoft.com/en-us/dotnet/api/system.media.soundplayer), MIT License, Copyright (c) Microsoft Corporation.
- `11-2-ModelViewPresenter`: structure adapted from [mrts/winforms-mvp](https://github.com/mrts/winforms-mvp).
- `LabUtils/Cards/images`: Byron Knoll's [Vector Playing Cards](https://code.google.com/archive/p/vector-playing-cards/), public domain.
