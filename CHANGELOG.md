# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- MIT license, with credits for the code and images adapted from other projects.
- CI builds the solution on every push and pull request.
- Every merge to `main` is tagged with the next patch version and gets a GitHub release made from this changelog.
- Dependabot keeps the GitHub Actions and NuGet packages up to date (one grouped PR per ecosystem each week).

### Changed

- All projects target .NET 10 (they were on .NET 8 and 9, which reached end of support on 2026-11-10). Windows Forms projects keep their Windows target.
- README: how to build and run the examples, and up-to-date requirements.

### Fixed

- `01-10-PathOfExecution` was missing from `oop-concepts.sln`.
- The solution builds without compiler warnings.
- The README's contact link opens an email instead of a missing page.
