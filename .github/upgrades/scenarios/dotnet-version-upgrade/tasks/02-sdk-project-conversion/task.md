# 02-sdk-project-conversion: Convert the scoped project to SDK-style

Convert only `Source/CyanobotsGenes/CyanobotsGenes.csproj` from its legacy MSBuild format to SDK-style, preserving its existing compile items, configurations, assembly metadata, output paths, external assembly references, conditional symbols, and other required build behavior. Do not edit any `.cs` file or any other project.

**Done when**: Only the scoped project file has been structurally converted; its source-file set and relevant build/reference/configuration semantics are preserved; the project remains free of source-code edits; the project can be evaluated by the .NET 10 SDK tooling.
