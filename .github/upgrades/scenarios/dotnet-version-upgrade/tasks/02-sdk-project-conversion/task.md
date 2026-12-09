# 02-sdk-project-conversion: Convert the scoped project to SDK-style

Convert only `Source/CyanobotsGenes/CyanobotsGenes.csproj` from its legacy MSBuild format to SDK-style, preserving its existing compile items, configurations, assembly metadata, output paths, external assembly references, conditional symbols, and other required build behavior. Do not edit any `.cs` file or any other project.

## Research findings

- Assessment summary for `CyanobotsGenes.csproj`: current `net48`, proposed `net10.0`, SDK-style `False`, `ClassicClassLibrary`, 162 source files, no project dependencies, zero NuGet packages, and exactly two mandatory issues: SDK-style conversion and target framework change.
- The current project uses legacy `ToolsVersion` XML, explicit `Compile` items, explicit framework assembly references, conditional RimWorld/Unity/VEF references, custom `Debug`, `Release`, and `1.5` configurations, and a configuration-specific `LangVersion` of `7.3`.
- This task is format-only: do not change `TargetFrameworkVersion`, `LangVersion`, package versions, source files, or unrelated project/configuration files. The TFM and language update are the next task.
- Conversion must use the dedicated SDK-style conversion tool, not a manual XML rewrite. The conversion is sequential and scoped to this one project.
- There is no `packages.config` or PackageReference inventory in the assessed project; package migration is not expected.

**Done when**: Only the scoped project file has been structurally converted; its source-file set and relevant build/reference/configuration semantics are preserved; the project remains free of source-code edits; the project can be evaluated by the .NET 10 SDK tooling.
