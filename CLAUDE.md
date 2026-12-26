# Design Patterns

A C# / .NET 10 repo for learning software design patterns and trying out AI coding techniques. Clarity matters more than production readiness.

Each pattern has its own directory inside its parent type's directory: `src/DesignPatterns/{Architectural,Behavioral,Creational,Structural} Patterns/<Name>Pattern/`. It has its own project there, or several if the pattern needs them. The solution is `src/DesignPatterns/DesignPatterns.slnx`. `DesignPatternsEntry` is a placeholder that only prints "Hello, World!".

## Commands

Run from the repo root. Quote the paths: the category folders contain spaces.

```sh
dotnet build "src/DesignPatterns/Behavioral Patterns/StatePattern"   # one pattern
dotnet build src/DesignPatterns/DesignPatterns.slnx                  # everything
```

Pattern projects are libraries, so a plain `dotnet run` refuses them. To run a demo's `Program.cs`, rebuild it as an executable first:

```sh
dotnet build "src/DesignPatterns/Behavioral Patterns/StatePattern" --no-incremental -p:OutputType=Exe
dotnet run --no-build --project "src/DesignPatterns/Behavioral Patterns/StatePattern" -p:OutputType=Exe
```

- The Builder and Chain of Responsibility demos end with `Console.ReadKey()`, which throws when input is redirected, as it is for an agent. An exception there, after the demo output, is not a bug in the pattern.
- There are no tests. Verify a change by building its project and running its demo.

## Rules

- **Patterns are independent**: a project never references another pattern's project. Projects within the same pattern may reference each other.
- **Simplicity**: one type per file, and no types beyond the pattern's own participants and its demo. An interface or abstract class belongs only where the pattern calls for one.
- **Counter-examples are deliberate**: `SingletonDoNotUse` shows what not to do. Don't fix it.
- **Explain the why**: when you add or change a pattern, tell the user which problem it solves, which class plays which role, and when not to use it.

## Adding a pattern

Copy the shape of the nearest existing pattern; `StatePattern` is a complete small one.

1. Create a new branch from `main`, such as `pattern/observer`. Never develop a new pattern directly on `main`.
2. Create `<Name>Pattern/` in its parent type's directory, with a `net10.0` project and a `Program.cs` that demonstrates it. If the pattern needs more than one project, give each its own subdirectory of `<Name>Pattern/` and put no `.csproj` directly in `<Name>Pattern/`, because it would also compile the files in the subdirectories.
3. Add every project to its parent type's folder in `DesignPatterns.slnx`.
4. Add a `README.md` that covers the participants and uses, like the one in `ChainOfResponsibilityPattern`.
5. Link the pattern from the root `README.md`.
6. Build it and run its demo.

<!--
Adapted from https://github.com/m-jovanovic/modular-monolith/blob/main/AGENTS.md

Kept, adapted to this repo: the overall layout (overview, commands, rules),
"verify what you changed", the simplicity rule, and "copy the nearest existing example".

Left out:
- Six runtimes, conformance suite, web/, cli/: this repo is C# only.
- verify.sh / verify.ps1, architecture tests, "never weaken a test": there are no scripts or tests here.
- Compute section (Docker, parallel agents, image reuse, cloud SDK setup): builds take seconds.
- Module contracts, modular-monolith.json, cross-module data, event handlers, outbox, row locking:
  there are no modules, database or message bus.
- Result / ProblemDetails errors: there is no HTTP API.
- Schema changes: there is no database.
- Skills: there is no .agents/skills/ folder.
- Worktrees and install-hooks.sh: too much process for a solo learning repo, and there is no hook script.
- Commit authorship and zero AI attribution: that is the original author's identity and preference.
-->
