# Change log

Changes to xerces-dotnet that users of the libraries or maintainers of the port should know about.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions are the
NuGet package versions, which come from the release tag (`.github/workflows/publish.yml`).

New entries go under **Unreleased**, grouped as Added, Changed, Deprecated, Removed, Fixed or
Security. When a release is tagged, rename **Unreleased** to the version and date and start a new
empty **Unreleased** section.

## [Unreleased]

## [0.3.0] - 2026-12-23

### Changed

- **Lower minimum version of `System.Text.Encoding.CodePages`: 4.5.1 instead of 10.0.0.** This is the
  package's only dependency, for .NET Framework and `netstandard2.0`. Applications no longer have to
  move to 10.0.0 to use xerces-dotnet, and can still use any later version. It also brings in fewer
  other packages: only `System.Runtime.CompilerServices.Unsafe`, and no longer `System.Memory`,
  `System.Buffers`, `System.Numerics.Vectors` or `System.ValueTuple`. On .NET Framework, an
  application that uses a later version needs a binding redirect, which the build normally adds to an
  application's `.config` file.

## [0.2.0] - 2026-12-14

### Added

- **Builds for .NET Framework 4.6.2 and 4.8 and .NET 8, 10 and 11.** The package now has the four
  assemblies in `lib/net462`, `lib/net48`, `lib/net8.0`, `lib/net10.0` and `lib/net11.0` as well as
  `lib/netstandard2.0`, so a project on one of those frameworks gets the build made for it. The
  framework list is in the root `Directory.Build.props` (`RuntimeNetFrameworkVersion` and the
  properties next to it), and the tests and samples run on the five runnable ones. The package
  depends on `System.Text.Encoding.CodePages` only for .NET Framework and `netstandard2.0`: the
  .NET 8 and later runtimes have it built in.

### Changed

- **`LiquidTechnologies.Apis` is now `LiquidTechnologies.Xerces.Apis` (breaking).** The assembly with
  the DOM, SAX, StAX and JAXP interfaces is `LiquidTechnologies.Xerces.Apis.dll`, and its namespaces
  start with `LiquidTechnologies.Xerces.Apis` (for example
  `LiquidTechnologies.Xerces.Apis.Org.W3c.Dom`), so everything in the package sits under
  `LiquidTechnologies.Xerces` or `LiquidTechnologies.Xml`. Callers have to change their `using`
  lines from `LiquidTechnologies.Apis.` to `LiquidTechnologies.Xerces.Apis.` and rebuild; anything
  that names the old DLL (installers, obfuscation or merge lists, binding redirects) has to name the
  new one. Type and member names are unchanged.
- **Solution file is `Xerces.slnx`.** The solution moved from `Xerces.sln` to the XML solution
  format, which needs Visual Studio 2022 17.13 or later (or Visual Studio 2026) and .NET SDK 9.0.200
  or later. Build and test with `dotnet build Xerces.slnx` and `dotnet test Xerces.slnx`.
- **No pinned SDK.** `global.json` (which pinned .NET SDK 10.0.400) is gone, so builds use the newest
  installed .NET SDK, which has to be .NET 11 or later now that the projects target `net11.0`. The
  GitHub workflows install the .NET 11 SDK and the .NET 8 and 10 runtimes, which the tests run on.
- **Converter: `Range` is imported under an alias.** `org.w3c.dom.ranges.Range` clashes with
  `System.Range` on .NET Core 3.0 and later, so the converter now writes
  `using Range = LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges.Range;` (in `DocumentImpl.cs` and
  `RangeImpl.cs`), as it does for `Attribute`. The library pipelines (`tools/port/xerces/pipeline.sh`,
  `tools/port/xpath2/pipeline.sh`) build `netstandard2.0` only: the compiler and analyzer fixers were
  written against that target, and on the newer ones they made edits that do not compile on it. For
  the same reason the test and sample pipelines (`xerces/samples.sh`, `xerces/xsd11tests.sh`,
  `xpath2/tests.sh`, `xpath2/sample.sh`) give the fixers only the diagnostics of the project they
  regenerate, not those of the libraries it references.
- **Test sources from Apache.** `tools/setup-work.sh` now clones the XML Schema 1.1 JUnit tests and
  W3C 1.1 suite from Apache's own `xml-schema-1.1-tests` branch, pinned to a commit like the other
  Java sources, in place of the `LiquidTechnologies/xerces-dotnet-tests` copy (which held the same
  commit). The folder is still `../xerces-dotnet-tests`. An existing clone can be repointed with
  `git remote set-url origin https://github.com/apache/xerces-j.git`.

## [0.1.4] - 2026-12-07

### Changed

- **Strong-named assemblies.** The four assemblies in the package are now strong-named (public key
  token `1bd166524ab3dfc5`), so strong-named .NET Framework projects can reference them. Their
  identity changes from earlier, unsigned versions: code compiled against 0.1.3 or earlier has to be
  rebuilt, and any binding redirects updated with the new public key token. The key,
  `xerces-dotnet.snk`, is in the repository on purpose; see README.md ("Building").
- **Assembly version.** `AssemblyVersion` is now the major and minor of the package version
  (`0.1.0.0` for every 0.1.x release), so on .NET Framework a newer 0.1.x release replaces an older
  one without binding redirects. The file version is still the full version (`0.1.4.0`). Breaking
  changes will come in a new minor version (0.2.0) until 1.0.

### Fixed

- **Parser version.** `LiquidTechnologies.Xerces.Impl.Version.GetVersion()` (and `fVersion`) returned
  the unreplaced placeholder `@@VERSION@@`. It now gives the Xerces-J version the port is made from
  and the package version, for example `Xerces-J 2.12.3-xml-schema-1.1 (xerces-dotnet 0.1.4)`. As in
  Xerces-J, the value is set when the library is built: from `XercesJVersion` in
  `Directory.Build.props` and the package version, which comes from the release tag.

## [0.1.3] - 2026-12-07

### Added

- **GitHub releases.** Publishing a version tag now also creates a GitHub release for it, with a
  link to the package on nuget.org and the `.nupkg` attached, so the repository's Releases section
  lists each published version. Versions with a suffix (`-preview.1`) are marked as pre-releases.

### Changed

- **Nullable reference types (Phase 1).** `LiquidTechnologies.Apis`,
  `LiquidTechnologies.Xerces.Compat` and `LiquidTechnologies.Xerces.SystemXml` now enable nullable
  reference types and build with no nullable warnings. Callers with nullable enabled will see
  the annotations; the compiled behaviour is unchanged.
  - The DOM, SAX, StAX and JAXP interfaces are annotated from their specifications: members that
    may return or accept `null` are `T?` (for example `Node.ParentNode`, `Attributes.GetValue`,
    `NamespaceContext.GetPrefix`, `SAXException.Message`, `XMLInputFactory.GetProperty`).
  - The Java-style collections in Compat allow `null` elements, keys and values, as `java.util`
    does: `Iterator.Next()` and `Enumeration.NextElement()` return `object?`, as do
    `AbstractList.Get`, `AbstractMap.Get`/`Put`, `JavaStack.Pop`/`Peek`, the reference types'
    `Get()` and `JavaWeakHashMap.Get`/`Put`/`Remove`. `JavaSystem.GetProperty(key)` returns
    `string?`, and `JavaClass.ForName` returns a non-null `Type` (it throws when the class is missing).
  - SystemXml settings and results that may be absent are nullable (`XercesXmlReaderSettings.Schema`,
    `XmlResolver`, `EntityResolver`, `XercesSchemaSet.Model`, `XercesValidationError.Key`/`SourceUri`,
    `XercesXPath2Expression.EvaluateScalar<T>`).
  - `XercesValidationError.Message` is the empty string when the underlying SAX message is `null`,
    so the .NET API never returns a null message.
  - Where Java throws a `NullPointerException`, the port still does: the code uses `!` rather than
    new null checks. The conventions are in `docs/PortingConventions.md` §8.
  - `LiquidTechnologies.Xerces` (the converted library) is not annotated yet; that is Phase 2.

## [0.1.0] to [0.1.2] - 2026-12-06 to 2026-12-07

- First releases on nuget.org as `xerces-dotnet`. They predate this change log; see the git history.
