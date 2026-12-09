# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade only `Source/CyanobotsGenes/CyanobotsGenes.csproj` from .NET Framework 4.8 to `net10.0` and set the latest compatible C# language version, preserving all user source files exactly.
**Scope**: One legacy class-library project with no project dependencies, no NuGet packages, and no assessed API or package migrations. Required changes are limited to project/configuration files.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | The assessment found one standalone project with no project dependencies. |
| Project Approach | In-place | The project has no assessed dependents and can replace its target framework directly. |

## Tasks

### 01-toolchain-verification: Verify .NET 10 toolchain

Confirm that the .NET 10 SDK and the applicable Visual Studio/MSBuild tooling are available, and inspect repository configuration relevant to SDK selection. This task is verification-only and must not modify user source files or unrelated projects.

**Done when**: A compatible .NET 10 SDK is confirmed; any relevant `global.json` or toolchain constraint is documented; no user source files are modified.

---

### 02-sdk-project-conversion: Convert the scoped project to SDK-style

Convert only `Source/CyanobotsGenes/CyanobotsGenes.csproj` from its legacy MSBuild format to SDK-style, preserving its existing compile items, configurations, assembly metadata, output paths, external assembly references, conditional symbols, and other required build behavior. Do not edit any `.cs` file or any other project.

**Done when**: Only the scoped project file has been structurally converted; its source-file set and relevant build/reference/configuration semantics are preserved; the project remains free of source-code edits; the project can be evaluated by the .NET 10 SDK tooling.

---

### 03-framework-language-target: Set .NET 10 and C# 14

Update only the converted scoped project configuration to target `net10.0` and use C# 14, the latest language version compatible with .NET 10. Preserve all user source files exactly and make no package or source-code changes. Restore/build the scoped project to identify compatibility issues, but report source/API/reference blockers rather than modifying code.

**Done when**: The scoped project declares `net10.0` and C# 14; no user source files or unrelated project files changed; restore/build results and any compatibility blockers are documented.

---

### 04-final-validation: Validate scoped project and report blockers

Run the applicable default-configuration build and tests for the scoped project, if test projects are present, and verify the final diff is limited to required project/workflow artifacts. Treat warnings as issues to report because source changes are prohibited; do not suppress or fix them in source.

**Done when**: The scoped project validation is complete; applicable tests are run or documented as unavailable; source files are unchanged; the final project/configuration diff and any build warnings, errors, or external reference blockers are reported.
