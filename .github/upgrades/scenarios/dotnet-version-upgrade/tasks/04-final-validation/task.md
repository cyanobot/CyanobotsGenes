# 04-final-validation: Validate scoped project and report blockers

Run the applicable default-configuration build and tests for the scoped project, if test projects are present, and verify the final diff is limited to required project/workflow artifacts. Treat warnings as issues to report because source changes are prohibited; do not suppress or fix them in source.

## Research findings

- The only user project in the solution is `CyanobotsGenes.csproj`; test-project discovery returned no test projects.
- Final project configuration is SDK-style, targets `net10.0`, and sets `LangVersion` to `14.0`.
- Final build validation was run after the target update and failed with missing external RimWorld/Unity/Harmony/VEF assemblies and dependent types (CS0246/CS0103), not with project-file or SDK availability errors.
- The build reported up to 500 errors; representative missing namespaces/types include `RimWorld`, `Verse`, `HarmonyLib`, `Pawn_RelationsTracker`, `Pawn`, `Thing`, and `Alert`.
- The final Git diff contains no `.cs` changes. Dependency declarations were preserved; no PackageReference was added.

**Done when**: The scoped project validation is complete; applicable tests are run or documented as unavailable; source files are unchanged; the final project/configuration diff and any build warnings, errors, or external reference blockers are reported.
