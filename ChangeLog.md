# Change log

Changes to xerces-dotnet that users of the libraries or maintainers of the port should know about.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions are the
NuGet package versions, which come from the release tag (`.github/workflows/publish.yml`).

New entries go under **Unreleased**, grouped as Added, Changed, Deprecated, Removed, Fixed or
Security. When a release is tagged, rename **Unreleased** to the version and date and start a new
empty **Unreleased** section.

## [Unreleased]

### Changed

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
