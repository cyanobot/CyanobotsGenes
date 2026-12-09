# .NET Version Upgrade

## Strategy
**Selected**: All-at-Once
**Rationale**: The assessment found one standalone .NET Framework project with no project dependencies, making a single atomic configuration upgrade appropriate.

### Execution Constraints
- Upgrade only `Source/CyanobotsGenes/CyanobotsGenes.csproj` and required project configuration.
- Preserve all user source files exactly; do not make source-code compatibility fixes.
- Convert the legacy project format as required for .NET 10, then set the target framework and C# language version.
- Validate the .NET 10 SDK, restore/build the scoped project, and report any compatibility blockers without changing source code.

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0
- **C# Language Version**: 14.0 (latest compatible with .NET 10)
- **Scope**: Only `Source/CyanobotsGenes/CyanobotsGenes.csproj`; preserve all user source files exactly
- **Commit Strategy**: After Each Task

## Source Control
- **Source Branch**: master
- **Working Branch**: upgrade-dotnet-10
- **Branch Sync**: Auto (Merge)

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Project Approach: In-place
