# Attribution and originality review

Review date: 14 December 2026. This is a provenance review of the tracked repository, not a plagiarism score or certification of independent authorship.

| Material | Source and use | Finding |
| --- | --- | --- |
| .NET Framework reference assemblies 4.8, NuGet 1.0.3 | Microsoft build-time package, referenced with `PrivateAssets=all` in both project files | The package points to Microsoft's MIT license. It is not bundled as application code. See https://www.nuget.org/packages/Microsoft.NETFramework.ReferenceAssemblies.net48/1.0.3 and https://github.com/microsoft/dotnet/blob/main/LICENSE. |
| Windows Forms, drawing, ADO.NET and SQL Server APIs | Microsoft platform components | Used through framework references; no copied library source found in tracked files. Runtime and SQL Server installation are separate prerequisites. |
| FixSteps logo and screenshots | `FixSteps/Resources/fixsteps.ico` and `Docs/screenshots/` | Repository assets; no external attribution metadata is present. The screenshots were recorded in live verification. Distribution permission for these assets has not been confirmed. |
| Product design references | Linear, Microsoft Fluent, Square and Orderry | Referenced for hierarchy, native controls and workflow ideas. No third-party component or source code from these products is included. |
| AI assistance | AI tools assisted with implementation and refinement | This notice records assistance used; it does not determine individual contribution percentages. |

Repository history records commit authorship, but it does not prove how much of the final work was written by each student or establish any teammate's contribution. Individual contribution claims require independently confirmed source records. No repository-wide source similarity service was run, so external code provenance cannot be certified from this review alone.
