# XML Schema 1.1: the merged Java source

The .NET XSD 1.1 port is generated from one Java tree: Xerces-J `main` plus the
`xml-schema-1.1-dev` branch. This page records how that tree was made, so it can be checked and
redone when either side changes upstream. The plan is [plans/Xsd11PortPlan.md](plans/Xsd11PortPlan.md).

## Where it is

Branch `xsd11-merge` of the apache/xerces-j clone `D:\XercesWork\xerces-j`, pushed to this
repository as the branch `xerces-j/xsd11-merge`. This repository started as a copy of
apache/xerces-j, so the branch shares its history back to `d1046958c`. In the clone, `origin` is
apache/xerces-j and `fork` is this repository. To get the branch on another machine, clone
apache/xerces-j, add this repository as `fork`, then `git fetch fork xerces-j/xsd11-merge` and
`git switch -c xsd11-merge fork/xerces-j/xsd11-merge`.

| Commit | What |

| Commit | What |
|---|---|
| `ad185cad8` | Merge `origin/xml-schema-1.1-dev` (`39b2c6be6`, last code change 2024-07-15) into `main` at `d1046958c` (the commit the 2.12.3 port is generated from) |
| `063e19957` | The schema11 build in the source (below) |
| `a0c737348` | Fixes to users of APIs the 1.1 branch changed, found by main's test suite (below) |
| `12a1d2950` | The 1.1 branch's `cos-st-restricts.1.1` simple content check limited to XSD 1.1 (below) |
| `97936a066` | main's `sax.Writer` sample kept (below) |

Common ancestor of the two branches: `b17916e74` (2024-04-29). Since then the 1.1 branch added 55
source files, deleted 1 (`XS10TypeHelper`) and modified 139; `main` changed 442 source files in 96
commits.

## Updating

1. In the clone: `git fetch`, `git switch xsd11-merge`, `git merge origin/main` (or
   `origin/xml-schema-1.1-dev`), resolve as below.
2. `bash tools/oracle/xsd11/build-java.sh`, then the oracles (see `docs/Xsd11JavaBaseline.md`);
   differences from the previous oracles are either upstream changes or merge mistakes.
3. Copy the tree to `ClaudeWork\xerces-j` and regenerate the .NET port. If `parser.Version` in the
   Java `build.xml` changed, set `XercesJVersion` in `Directory.Build.props` to match: it is the
   Xerces-J part of `Impl.Version.GetVersion()`.
4. Push the updated branch: `git push fork xsd11-merge:xerces-j/xsd11-merge`. This only adds
   commits, so it never needs `--force`.

Merge with rename detection in mind: git paired unrelated files as renames (`tests/idc/AllTests.java`
with `ClassLoaderUtil.java` and `OverrideTestSuite.java`, `tests/util/FailureMesgFragments.java`
with `ErrorDV.java` and `OverrideTransformException.java`). After the merge, every file that is new
on one side only was checked to equal that side's version.

## Resolutions

General rule: `main`'s generics, Javadoc, `@Override`/`@Deprecated` and `intern()` removals are
kept; the 1.1 branch's API and behaviour changes are taken. Where the 1.1 branch moved code that
`main` later fixed, the fix was carried to the new place.

### Source conflicts (23 files)

| File | Resolution |
|---|---|
| `impl/xs/XSConstraints.java` | The 1.1 branch made it an abstract base with `XS10Constraints`/`XS11Constraints`. Kept `main`'s eagerly initialized empty particle (`bf2f3dc5a`) next to the 1.1 instances and constructor; the particle-restriction code that the 1.1 branch moved out goes. **`main` `eef000add` (check identity constraints in element particle restrictions) carried into `XS10Constraints.checkIDConstraintRestriction`**, which still had `// TODO`. It is the XSD 1.0 rule (derived constraints a subset of the base's); `XS11CMRestriction` has its own XSD 1.1 rule. |
| `impl/xs/XMLSchemaValidator.java` | The 1.1 branch moved the implementation to `XMLSchemaValidatorImpl` (this class is now abstract). 1.1 side taken; `main`'s generics carried to `EMPTY_TABLE` and `fLocationPairs` (`Hashtable<String, LocationArray>`, used by `main`'s `findSchemaGrammar`). `main`'s Javadoc in the moved code is not carried. `PROPERTY_DEFAULTS`: 1.1's 13 entries. |
| `impl/xs/SchemaSymbols.java` | 1.1 side (41 new constants), with `main`'s `intern()` removal (XERCESJ-1453) applied to the literals. Checked: all 161 constants of `main` present with the same values. |
| `impl/dv/xs/TypeValidator.java`, `QNameDV.java` | `getAllowedFacets` follows the 1.1 branch (moved to `TypeValidatorHelper`; the merge already removed it from the other datatype validators). `main`'s `USE_CODE_POINT_COUNT_FOR_STRING_LENGTH` helper and Javadoc kept; `QNameDV`'s `EMPTY_STRING` stays removed as on `main`. |
| `impl/dv/xs/XSSimpleTypeDecl.java` | 1.1's `getTypeValidator()` and `int` facet masks in `applyFacets`, with `main`'s `@Override`s. |
| `impl/dv/XSSimpleType.java` | 1.1's `ET_*` explicit-timezone constants added before `main`'s comment. |
| `impl/dv/xs/AbstractDateTimeDV.java` | 1.1 side (year 0 decided per type: `isSchema11Type`). |
| `impl/dv/xs/ErrorDV.java` | The 1.1 file (a rename pairing put `main`'s `FailureMesgFragments` Javadoc in it). |
| `impl/Constants.java` | `main`'s line plus 1.1's `W3C_XML_SCHEMA11_NS_URI` and `W3C_XML_SCHEMA10EX_NS_URI`, without `intern()`. |
| `impl/xpath/regex/RegularExpression.java` | 1.1's `setPattern(..., short datatypeXMLVersion)` with `main`'s Javadoc (plus the new parameter). |
| `impl/xs/SchemaGrammar.java` | 1.1's extra `setValues` argument, `main`'s `"lang"` without `intern()`. |
| `impl/xs/SubstitutionGroupHandler.java` | 1.1's `schemaVersion` parameter, `main`'s `Objects.equals` name checks (SAX filters can supply names outside the symbol table). |
| `impl/xs/XMLSchemaLoader.java`, `traversers/XSDHandler.java` | 1.1's constructor arguments, `main`'s diamond generics; `XSDHandler`'s document URI: 1.1 side. |
| `impl/xs/models/XSCMValidator.java` | `main`'s Javadoc plus 1.1's `eDeclHelper` parameter. |
| `traversers/XSDAbstractParticleTraverser.java` | Both imports. |
| `dom/NamedNodeMapImpl.java`, `traversers/XSDSimpleTypeTraverser.java` | `main` (generics, spelling). |
| `xs/ItemPSVI`, `XSAttributeDeclaration`, `XSAttributeUse`, `XSElementDeclaration` | `main`'s Javadoc and `@Deprecated`; 1.1's new `XSAttributeDeclaration.getParent()` added. |

### Other files

- `build.xml`: `main`'s, plus the 1.1 properties (`jar.charnormalizer`, `jar.xpath2`, `jar.cup`) and
  licence copies; the auto-merged 1.1 targets (`*-schema11`) stay.
- `tools/icu4j.jar`: kept (the 1.1 version; `main` deleted it, the XPath 2.0 engine needs ICU4J).
- `.classpath`, `.settings/`, `README`: deleted, as on `main`. `.gitignore`, `docs/`: `main`.
- Tests: `main`'s `tests/idc` data and `tests/util` kept (the 1.1 branch moved its versions to the
  xml-schema-1.1-tests branch); the 1.1 branch's new `tests/scd` and `tests/schema/override` added.

### The schema11 build (`063e19957`)

Ant's `jar-schema11` target changed a copy of the source before compiling (`prepare-src-schema11`).
The same changes are now in the source, and the target does nothing:
- `Constants.SCHEMA_1_1_SUPPORT = true`;
- `XSConstants`: `YEARMONTHDURATION_DT` (46), `DAYTIMEDURATION_DT` (47), `PRECISIONDECIMAL_DT` (48),
  `ANYATOMICTYPE_DT` (49).

So the ordinary `compile`/`jar` targets build the XSD 1.1 processor. XSD 1.0 is still the default
language; XSD 1.1 is chosen with `XMLSchema11Factory` or the `XML_SCHEMA_VERSION` property.

### Fixes after the merge (`a0c737348`)

Found by running `main`'s test suite on the merged tree:
- `CoreDOMImplementationImpl.getValidator` created the validator by the name
  `org.apache.xerces.impl.xs.XMLSchemaValidator`, which the 1.1 branch made abstract: DOM
  `normalizeDocument()` with schema validation failed (`IllegalAccessException`). **A bug of the 1.1
  branch** (its configurations use `XMLSchemaValidatorImpl`); now `XMLSchemaValidatorImpl`.
- `tests/.../DateDVTest` (`main`) passed a null `ValidationContext`; the 1.1 `DateDV` asks the
  context for its `TypeValidatorHelper`, so the test passes an XSD 1.0 `ValidationState`.
- `build.xml` `test`: excludes the three 1.1 test helpers with no test methods
  (`scd/BaseTest`, `schema/override/BaseOverrideTest`, `OverrideIntegrationTest`), as `main`
  already excludes `schema/config/BaseTest`.

### XSD 1.0 behaviour kept (`12a1d2950`)

Found by the XSTS oracle (`docs/Xsd11JavaBaseline.md`). The 1.1 branch (`1034a167a`, 2024-07-13)
made `XSDComplexTypeTraverser.traverseSimpleContent` reject a complex type with simple content
whose base simple type is `xs:anySimpleType` or `xs:anyAtomicType` (`cos-st-restricts.1.1`). It
did this for every schema version. XSD 1.0 allows a base of `xs:anySimpleType`, and the XSTS
expects it (`stZ007`, `stZ047`, `stZ055` are valid). 2.12.3 accepted these schemas, but the merged
build rejected them.

The check now runs only when `fSchemaHandler.fSchemaVersion == SCHEMA_VERSION_1_1`. This is a
change to the 1.1 branch's own code, so keep it when re-merging.

### main's `sax.Writer` sample kept (`97936a066`)

Found while porting the samples (Xsd11PortPlan Phase 7). The same svn sync (`1034a167a`) put back an
older `samples/sax/Writer.java`. It undid main's `725081faa`: Locator2 called directly instead of by
reflection, and the document's own encoding in the XML declaration, not always `UTF-8`. main had not
changed the file since the common ancestor, so the merge took the 1.1 branch's copy without a
conflict. `97936a066` restores main's file, which is the same as in 2.12.3.
