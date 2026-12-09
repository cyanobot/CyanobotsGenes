# 03-framework-language-target: Set .NET 10 and C# 14

Update only the converted scoped project configuration to target `net10.0` and use C# 14, the latest language version compatible with .NET 10. Preserve all user source files exactly and make no package or source-code changes. Restore/build the scoped project to identify compatibility issues, but report source/API/reference blockers rather than modifying code.

## Research findings

- The converted project is `Source/CyanobotsGenes/CyanobotsGenes.csproj` and currently has a single project-local `<TargetFramework>net48</TargetFramework>` property.
- `get_project_dependencies` found no imported local MSBuild props/targets that define or override the target framework or language version. Relevant assembly references remain project-local, including Microsoft.CSharp, System.Net.Http, System.Data.DataSetExtensions, and the external VEF assembly.
- The conversion removed the old configuration-specific `<LangVersion>7.3</LangVersion>` entry; this task must add project-local `<LangVersion>14.0</LangVersion>` so all configurations use the requested C# version.
- The assessment found zero NuGet packages and zero API/package migration issues. No dependency updates are permitted.
- The requested change is a single-TFM replacement, so retain singular `<TargetFramework>` rather than introducing multi-targeting. No source compatibility edits are allowed.

**Done when**: The scoped project declares `net10.0` and C# 14; no user source files or unrelated project files changed; restore/build results and any compatibility blockers are documented.
