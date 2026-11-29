# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.4] - 2026-11-29

### Added

- `14-1-UnitTesting` and `14-1-UnitTesting.Tests`: unit testing with xUnit (arrange/act/assert, `[Fact]`, `[Theory]` with `[InlineData]`, `Assert.Throws`, testing boundaries). CI runs the tests.

## [0.1.3] - 2026-11-29

### Added

- `08-8-IEnumerable`: making your own class work with `foreach` and LINQ by implementing `IEnumerable<T>` with `yield return`, and how `yield return` produces values on demand.

## [0.1.2] - 2026-11-29

### Added

- `06-2-GenericClasses`: writing generic classes (`Box<T>`, `Pair<TFirst, TSecond>`) and constraining a type parameter (`where T : IComparable<T>`).

## [0.1.1] - 2026-11-29

### Added

- Lessons for `05-1-Polymorphism`, `05-3-AbstractClasses`, `09-5-IDisposable` and `10-2-IObservable`.
- `12-3-LamdaExpressions` covers lambda expressions, `Func`, `Action` and captured variables, not only expression-bodied methods.

### Changed

- README: a Notes section for the Windows Forms examples and class diagrams.

## [0.1.0] - 2026-11-29

### Added

- MIT license, with credits for the code and images adapted from other projects.
- CI builds the solution on every push to `main` and every pull request, and fails on compiler warnings.
- Merges to `main` are released as patch versions, with GitHub release notes taken from this changelog.
- Dependabot keeps GitHub Actions (and any NuGet packages added later) up to date (one grouped PR per ecosystem each week).

### Changed

- All projects target .NET 10 (they were on .NET 8 and 9, which reached end of support on 2026-11-10). Windows Forms projects keep their Windows target.
- README: how to build and run the examples, and up-to-date requirements.

### Fixed

- `01-10-PathOfExecution` was missing from `oop-concepts.sln`.
- The solution builds without compiler warnings.
- The README's contact link opens an email instead of a missing page.

