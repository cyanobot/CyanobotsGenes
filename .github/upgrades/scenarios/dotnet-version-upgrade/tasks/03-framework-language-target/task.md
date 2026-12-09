# 03-framework-language-target: Set .NET 10 and C# 14

Update only the converted scoped project configuration to target `net10.0` and use C# 14, the latest language version compatible with .NET 10. Preserve all user source files exactly and make no package or source-code changes. Restore/build the scoped project to identify compatibility issues, but report source/API/reference blockers rather than modifying code.

**Done when**: The scoped project declares `net10.0` and C# 14; no user source files or unrelated project files changed; restore/build results and any compatibility blockers are documented.
