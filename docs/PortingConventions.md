# Porting conventions: Xerces-J → C#

Every Java file is translated by these rules so the port stays a predictable 1:1 mapping of
upstream Xerces-J and later upstream fixes can be applied file by file. Where a rule says "Compat",
the helper lives in `LiquidTechnologies.Xerces.Compat`.

The Java reference tree is at `D:\XercesWork\ClaudeWork\xerces-j`. It is `main` (`d1046958`) merged
with the XML Schema 1.1 branch ([Xsd11Merge.md](Xsd11Merge.md)). The acceptance targets are
[JavaBaseline.md](JavaBaseline.md) and [Xsd11JavaBaseline.md](Xsd11JavaBaseline.md).

---

## 1. Files, namespaces and projects

### 1.1 Namespaces

| Java package | C# namespace | Rule |
|---|---|---|
| `org.apache.xerces.impl.dv.xs` | `LiquidTechnologies.Xerces.Impl.Dv.Xs` | `org.apache` → `LiquidTechnologies` |
| `org.apache.xml.serialize` | `LiquidTechnologies.Xml.Serialize` | `org.apache` → `LiquidTechnologies` |
| `org.w3c.dom.ls` | `LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls` | prefix `LiquidTechnologies.Xerces.Apis` |
| `javax.xml.parsers` | `LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers` | prefix `LiquidTechnologies.Xerces.Apis` |
| test package `dom.events` | `LiquidTechnologies.Xerces.Tests.Dom.Events` | prefix `LiquidTechnologies.Xerces.Tests` |
| test package `org.apache.xerces.util` | `LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Util` | prefix `LiquidTechnologies.Xerces.Tests` |
| `org.eclipse.wst.xml.xpath2.processor.internal.function` | `LiquidTechnologies.XPath2.Processor.Internal.Functions` | `org.eclipse.wst.xml.xpath2` → `LiquidTechnologies.XPath2`; the segment `function` → `Functions` (it clashes with the class `Function` there) |
| `java_cup.runtime` | `LiquidTechnologies.JavaCup.Runtime` | the CUP parser runtime the XPath 2.0 parser uses |
| xpath20 test package `org.eclipse.wst.xml.xpath2.processor.test` | `LiquidTechnologies.XPath2.Tests.Processor` | the segment `test` is dropped (`...Processor.Test` would clash with NUnit's `[Test]`) |
| xpath20 test package `...processor.testsuite.schema` | `LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Schemas` | `...processor.testsuite` → `...Tests.Processor.Testsuite`; the segment `schema` → `Schemas` (a namespace `Schema` hides `javax.xml.validation.Schema` inside it, where a `using` alias cannot reach) |
| `junit.framework`, `org.custommonkey.xmlunit`, `org.osgi.framework` + `org.eclipse.core.runtime` | `LiquidTechnologies.XPath2.Tests.JUnit`, `.XmlUnit`, `.Osgi` | hand-written stand-ins in the XPath2 test project (§8 Phase F) |

- PascalCase upper-cases **only the first letter** of each segment: `w3c` → `W3c`, `xpath` →
  `Xpath`, `dv` → `Dv`. Segments are never split into words.
- If a namespace segment clashes with a type it contains (e.g. `...Xpath.Regex` with class `Regex`),
  fix it with a `using` alias at the use site. Never rename the namespace.

### 1.2 Projects and folders

| Code | Project | Folder below the project |
|---|---|---|
| `org.w3c.*`, `org.xml.*`, `javax.xml.*` | `src/LiquidTechnologies.Xerces.Apis` | namespace minus `LiquidTechnologies.Xerces.Apis.` → `Org/W3c/Dom/Node.cs` |
| `org.apache.xerces.*`, `org.apache.xml.serialize` | `src/LiquidTechnologies.Xerces` | namespace minus `LiquidTechnologies.` → `Xerces/Dom/NodeImpl.cs`, `Xml/Serialize/XMLSerializer.cs` |
| Java runtime shims | `src/LiquidTechnologies.Xerces.Compat` | by topic |
| `tests/**` | `tests/LiquidTechnologies.Xerces.Tests` | Java test folder PascalCased → `Dom/Events/Test.cs` |
| .NET integration, not ported (Phase 10) | `src/LiquidTechnologies.Xerces.SystemXml` (namespace `LiquidTechnologies.Xerces.SystemXml`, hand-written) | by topic (`Stax/…`) |
| the NuGet package | `src/LiquidTechnologies.Xerces.Package` (no code; packs the four library assemblies) | — |
| `samples/**` (Java packages `sax`, `dom`, …) | `samples/LiquidTechnologies.Samples`, one console executable for all samples (`LiquidTechnologies.Samples [-Dkey=value …] sax.Counter file.xml`; a hand-written `Program` picks the sample by its Java class name) | namespace minus `LiquidTechnologies.Samples.` → `Sax/Counter.cs` |
| xercesj/xpath20 engine (`org.eclipse.wst.xml.xpath2.*`) and CUP runtime (`java_cup.runtime`) | compiled into `src/LiquidTechnologies.Xerces` | `XPath2/Processor/…` (namespace minus `LiquidTechnologies.XPath2.`), `JavaCup/Runtime/…` |
| xercesj/xpath20 tests (`org.eclipse.wst.xml.xpath2.processor.test`, `.testsuite.*`) | `tests/LiquidTechnologies.XPath2.Tests` (with the hand-written JUnit, XMLUnit and OSGi stand-ins) | `Processor/…` (namespace minus `LiquidTechnologies.XPath2.Tests.`) |
| xercesj/xpath20 `xpath2client` sample (`org.eclipse.wst.xml.xpath2.client`) | `samples/LiquidTechnologies.XPath2.Samples`, an executable whose entry point is the converted `XPathClient.Main`; its data in `xpath2client/data`, copied to the output | the project root (namespace `LiquidTechnologies.XPath2.Client`) |

- One top-level type per file, with the same file name as the Java file.
- Test data lives in `tests/LiquidTechnologies.Xerces.Tests/TestFiles/{tests,data}/…`. It is
  copied to the test output with its Java layout (`tests/…`, `data/…`), and the working directory
  is set to the output folder, so Java relative paths work unchanged. These files are marked
  `-text` in `.gitattributes`: **never edit or re-save them**, because tests compare output byte
  for byte.

### 1.3 File header
Keep the Apache license header verbatim, then add the change notice that the Apache License §4(b)
requires:

```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * ... (unchanged upstream header) ...
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/NodeImpl.java, commit 12a1d295).
```

The commit is the Java tree the file comes from: `12a1d295`, the merged XSD 1.1 tree
([Xsd11Merge.md](Xsd11Merge.md)), for Xerces, its samples and tests and the API interfaces. Files
converted before the merge said `d1046958` (main); their headers were updated once the port was
regenerated from the merged tree. The API source zip is the same in both.

The XPath 2.0 engine and its tests keep their EPL header (`/*******…` banner) the same way.

### 1.4 Excluded code
Do not port: `org.apache.html.dom`, `org.apache.wml.*`, `org.apache.xerces.dom3.as` (and
`dom/ASDOMImplementationImpl`, `dom/ASModelImpl`, `parsers/DOMASBuilderImpl`),
`util/XMLCatalogResolver`, Java serialization code, and `ClassLoaderUtil`'s html/wml prefixes.
Samples left out: the Swing samples (`ui.*`, `dom.traversal.IteratorView`/`TreeWalkerView`) and
`jaxp.InlineSchemaValidator`, which selects its schemas with `javax.xml.xpath` (the JDK's XPath,
not part of Xerces); a `PORT` note in the samples `Program.cs` records it.
`org.w3c.dom.html` contributes only the `HTMLDocument` interface (used by `OutputFormat`).

---

## 2. Type and member naming

| Java | C# |
|---|---|
| Class and interface names | **Unchanged**, with no `I` prefix (`Node`, `NodeImpl`, `XMLEntityScanner`) |
| Methods | PascalCase (`appendChild` → `AppendChild`) |
| No-parameter `T getX()` / `boolean isX()` | Property `X` / `IsX` (the `Is` is kept), with a setter if a matching `void setX(T)` exists (rules in §2.1) |
| Fields (any visibility) | **Unchanged** (`fSymbolTable`, `fCurrentEntity`, `length`) |
| `static final` constants | **Unchanged** UPPER_CASE (`ELEMENT_NODE`, `SCHEMA_1_1_SUPPORT`) |
| Parameters and locals | Unchanged; prefix with `@` if a C# keyword (`@base`, `@object`, `@params`, `@string`, `@event`, `@internal`, `@checked`, `@fixed`, `@lock`, `@namespace`, `@operator`, `@out`, `@ref`, `@in`, `@is`, `@as`) |
| Inner and nested types | Unchanged names |

### 2.1 Getters and setters → properties
1. A public or protected **instance** no-arg `getX()` becomes property `X`; `isX()` becomes
   property `IsX` (e.g. `NamespaceSupport.isNamespaceDeclUris()` → `IsNamespaceDeclUris`).
   - A `setX(T)` with the same type becomes its setter.
   - A setter that throws (e.g. `setNodeValue` → `DOMException`) is still a property setter.
2. These **stay methods** (`GetX()`/`SetX()`):
   - getters with parameters
   - static getters
   - setters with no matching getter, or whose type differs from the getter's. **Call sites
     too:** SAX1 `Parser.setEntityResolver(r)` stays `parser.SetEntityResolver(r)` even though
     other types have an `EntityResolver` property (the converter guesses from names, so check)
   - no-arg methods named `get…` that build a new object or do significant work, where the API
     does not define them as an attribute
   - Rule of thumb: if the DOM/SAX IDL or the Javadoc calls it an *attribute*, it is a property
     (`getChildNodes` → `ChildNodes`, `getOwnerDocument` → `OwnerDocument`).
3. In interfaces, declare `{ get; }` or `{ get; set; }`. Implementations must match (an implementor
   may add a setter the interface does not declare).
4. Clashes (fix and record in §2.2):
   - **CS0542**, a member named like its enclosing type (e.g. `Version.getVersion()`): keep it as
     method `GetVersion()`.
   - A property name equal to a nested type, or to another method on the type: keep the Java
     getter as a `GetX()` method.
   - `getX()` overloaded with `getX(int)`: property `X` plus method `GetX(int)`.
   - Getter and setter with different visibility: property with an access modifier on the setter
     (`protected set`). If that is impossible, use methods.
5. A Java field and a new property can't share a name except by case. Java fields are
   lower-case/`f`-prefixed, so they don't clash.

### 2.2 Recorded deviations
Every case where the rules above did not give a direct mapping is listed here, with the Java and C#
names.

| Java | C# | Reason |
|---|---|---|
| `org.apache.xerces.impl.Version.getVersion()` (static) | `Version.GetVersion()` | static getter; also CS0542 |
| `NodeFilter.SHOW_ALL = 0xFFFFFFFF` | `unchecked((int)0xFFFFFFFF)` | C# hex literal is `uint` |
| `ValidatorHandler` (abstract, `implements ContentHandler`) | declares the 11 `ContentHandler` members `abstract` | C# abstract classes must declare unimplemented interface members |
| `XMLOutputFactory.newInstance(String, ClassLoader)` returns `XMLInputFactory` | kept | upstream quirk, kept 1:1 |
| `Attributes2Impl.addAttribute` | corrected (SAX 2.0.2/JDK logic) | xml-apis 1.4.01 throws on a new instance and never grows its arrays |
| `TransformerException.getCause()` (overrides `Throwable`) | non-override `virtual Exception Cause` | no `Cause` member on `System.Exception`; the cause is also passed as `InnerException` |
| `TransformerException`/`DatatypeConfigurationException` JDK 1.3 `printStackTrace` reflection | removed; one `PrintStackTrace(TextWriter)` that prints location + `ToString()` | `ToString()` already includes inner exceptions |
| `DatatypeFactory.newDuration(long)` inner-block locals `seconds`, `minutes`, `hours`, `days` | `iSeconds`, … | CS0136: C# forbids a nested local shadowing a later outer local |
| `getClass().getPackage().getSpecificationTitle()/Version()` (JAXP messages) | `JaxpInfo.SpecificationTitle/Version` | no jar manifest |
| `javax.xml.*.FactoryFinder`, `SecuritySupport`, `FilePathToURI`, `SchemaFactoryFinder`, `org.xml.sax.helpers.NewInstance` | one shared internal copy each in `LiquidTechnologies.Xerces.Apis` (root namespace) | Java has a copy per package; class loaders and `META-INF/services` are dropped (§4.5) |
| `util.URI.fgLookupTable` (`byte[]`, flag `0x80`) | `byte[]` (unsigned) | `PATH_CHARACTERS` is `0x80`, which does not fit a C# `sbyte` |
| `util.URI` overrides `equals` but not `hashCode` | `GetHashCode() => base.GetHashCode()` | keeps Java's identity hash; silences CS0659 |
| `DOMInputSource(Node, String)` catches `NoSuchMethodError` | catch removed | only raised by DOM Level 1 implementations on a Java class path |
| `XNIException.fException = this` field initialiser | set in the constructor (converter rule, §3.1); `Cause` is a non-override `virtual` | C# field initialisers cannot use `this` |
| `SoftReference` / `ReferenceQueue` (`SoftReferenceSymbolTable`) | Compat `SoftReference` holds its value **strongly**; `Clear()` enqueues | a JVM may keep soft references until memory runs out, so this is valid Java behaviour; no GC-driven eviction |
| anonymous classes (`ErrorHandlerWrapper` `XMLLocator`, `XMLErrorReporter` `ErrorHandler`) | private nested classes (`SAXExceptionLocator`, `SAXErrorHandlerProxy`) | C# has no anonymous classes |
| `parsers.ObjectFactory`/`SecuritySupport`, `impl.dv.ObjectFactory`/`SecuritySupport` (one copy per package; also `dom`, `xinclude`, `xml.serialize`) | one shared internal hand-written copy in `LiquidTechnologies.Xerces` (`Xerces/ObjectFactory.cs`): system property, then the fallback class; `SecuritySupport` also has the file helpers `SecureProcessingConfiguration` uses (`GetFileExists`, `GetLastModified`, `GetFileInputStream`) | class loaders, `xerces.properties` and `META-INF/services` are dropped (§4.5) |
| `XMLDTDDescription.setPossibleRoots(Vector)` | removed; `SetPossibleRoots(ArrayList)` remains | `Vector` and `ArrayList` both map to `ArrayList` |
| `DTDGrammar.endDTD` local `ArrayList<String> elements` | raw `ArrayList` | passed to `setPossibleRoots(ArrayList)` |
| `XMLEntityManager` `GET_USER_DIR_SYSTEM_PROPERTY` (`PrivilegedAction`) | `JavaSystem.GetProperty("user.dir")` called directly | no security manager (§4.5) |
| `XMLEntityScanner.END_OF_DOCUMENT_ENTITY` (anonymous `EOFException` subclass without a stack trace) | `new EndOfStreamException()` | anonymous class; the stack-trace override is a JVM optimisation |
| `XMLEntityManager.createReader` Java-encoding fallback (`new InputStreamReader(in, javaEncoding)`) | `JavaCharset.NewInputStreamReader(in, ENCODING)` (the IANA name) | .NET looks encodings up by IANA name |
| `AbstractSAXParser` SAX1 `Parser.setEntityResolver`/`setDTDHandler`/`setErrorHandler` | explicit interface implementations | the SAX2 `XMLReader` members of the same name became properties |
| fields assigned but never read (`DTDGrammar.fEpsilonIndex`, `DFAContentModel.fTransTableSize`) | kept, inside `#pragma warning disable CS0414` | kept 1:1 with Java |
| fields never assigned (`XMLDTDProcessor.fPerformValidation`) | kept, inside `#pragma warning disable CS0649` | kept 1:1 with Java |
| `DTDParser` (abstract) declares `startContentModel(String, short)` but not the interface's `startContentModel(String, Augmentations)` | the latter is declared `public abstract` | §3.1; the overload has the same arity, so the converter compares parameter types |
| samples packages `sax`, `dom`, `jaxp`, `xni`, `simpletype`, `socket`, `xs` (`sax.Counter`, `xni.parser.CSVConfiguration`) | `LiquidTechnologies.Samples.Sax`, `.Dom`, … (project `samples/LiquidTechnologies.Samples`) | samples are not APIs; the default rule (§1.1) would give `LiquidTechnologies.Xerces.Apis.Sax` |
| sample `xni.ObjectFactory`/`SecuritySupport` (a fourth copy) | not ported: the xni samples load a configuration with `JavaClass.NewInstance(JavaClass.ForName(name))` (hand fix) | the shared copy is internal to the library |
| `XMLDTDProcessor.fNDataDeclNotations`/`fNotationEnumVals`, `ValidationState.fIdRefTable` and `checkIDRefID`'s `HashSet` | Compat `JavaHashMap` (the `HashSet` as its keys) | their iteration order decides which error is reported first (Phase 11) |
| `XSDComplexTypeTraverser.ComplexTypeRecoverableError.getMessage()` | field `msgKey` | Java's message is null after the no-arg constructor; .NET's `Message` never is |
| `sax.Writer` imports `sax.helpers.AttributesImpl` by name | `using AttributesImpl = …Samples.Sax.Helpers.AttributesImpl;` | the single-type import hides `org.xml.sax.helpers.AttributesImpl` in Java |
| XPath2 `DefaultStaticContext.set_variable` (`protected`), widened to `public` in `DefaultDynamicContext` | both `public` (`xD_visibility.py`) | C# cannot change the accessibility of an override |
| XPath2 `FnCompare.compare_string` returns a `BigInteger` or `null` | `BigInteger?` (callers in `FnCompare`, `FnCodepointEqual`, `XSString` adapted; `xE_misc.py`, `xD_misc.py`) | `System.Numerics.BigInteger` is a struct |
| XPath2 anonymous classes (`XSCtrLibrary`, `DOMBuilder`, `XercesLoader`, `NodeType`, `DefaultDynamicContext`) | private nested classes `AnyAtomicTypeStandIn`, `ThrowingErrorHandler`, `NodeComparator`, `CodepointComparator` (`xD_anon.py`) | C# has no anonymous classes |
| XPath2 `XPath20TypeHelper` calls `ValidationState.setTypeValidatorHelper(TypeValidatorHelper.getInstance(1.1))` | removed, `PORT` note (`xD_misc.py`) | XSD 1.1-branch API, not in Xerces 2.12.3; the Java oracle build removes it the same way (docs/XPath2JavaBaseline.md) |
| XPath2 `FnNormalizeUnicode` probes the context class loader for ICU | the ICU normalizer is always used (`xE_misc.py`) | the ICU shims are always present (§4.6); no class loaders |
| XPath2 `XPathFlex(InputStream)`: `new InputStreamReader(in)` (platform default charset) | `JavaCharset.NewInputStreamReader(in, "UTF-8")` (`xD_misc.py`) | no platform default charset; the engine parses strings, this constructor is unused |
| XPath2 `FunctionLibrary`: `Function.signature(...)` | `global::…Functions.Function.Signature(...)` (`xE_misc.py`) | the method `Function(QName, int)` hides the type name in C# |
| XPath2 `FnNormalizeUnicode.ICUNormalizer`'s instance initializer (fills the form map) | a constructor that calls the converted `InstanceInit()` (`xE_misc.py`) | the converter moves instance initializers to a method for the constructors to call; this class has none |
| XPath2 `"" + b` / `"" + d` in `XSBoolean`, `XSDateTime`, `XSTime`, `XSDuration` string values | `b ? "true" : "false"`, `JavaDouble.ToString(d)` (`xD_format.py`) | §4.1: C# prints `True` and `0.0001` where Java prints `true` and `1.0E-4` (found by `FunctionOracleTest`) |
| XPath2 `(int)` of a double that can be infinite (`XSDuration` seconds, `FnSubsequence` start/length) | `.ToJavaInt()` (`xD_format.py`, `xE_misc.py`) | Java saturates; a C# cast does not |
| XPath2 `Math.ceil`/`floor` in `XSDouble`/`XSFloat` | Compat `JavaMath.Ceil`/`Floor` (`xD_format.py`) | .NET Framework's `Math.Ceiling(-0.5)` is +0, Java's -0 |
| XPath2 `fn:upper-case`/`fn:lower-case` (`toUpperCase()`/`toLowerCase()`) | Compat `ToJavaUpperCase()`/`ToJavaLowerCase()` (`xE_misc.py`) | §4.1: Java's full case mappings, generated from the JDK (`tools/oracle/JavaCaseGen.java`) |

---

## 3. Language mapping

### 3.1 Classes, members and inheritance
| Java | C# |
|---|---|
| Methods virtual by default | Non-`private`, non-`static`, non-`final` instance methods of non-`final` classes are **`virtual`**. Overrides use `override` (never `new`). |
| `final` class / method | `sealed` class / non-virtual method (`sealed override` if it overrides) |
| `final` field | `readonly`. Use `const` only for compile-time constants of primitive or string type |
| `final` local / parameter | drop `final` |
| `abstract` | `abstract` |
| package-private | `internal` |
| `protected` (includes package access) | `protected internal`; `internal` in a `sealed` class (CS0628) |
| `static {}` initializer | static constructor (or field initializers) |
| instance initializer `{}` | move into the constructor(s) |
| `this(...)` / `super(...)` | `: this(...)` / `: base(...)` |
| `super.m()` | `base.M()` |
| `Outer.this.x` (non-static inner class) | nested class with a `private readonly Outer outer` field. Every constructor takes `Outer outer` first (a default constructor is added if Java has none); `new Inner(...)` → `new Inner(this, ...)` (or `outer` inside another inner class), `X.this` → `outer`. Unqualified uses of outer members get `outer.` from `fix_compile.py` (CS0038/CS0120). All automatic |
| field initializer that uses `this`, reads an instance member, or sits in an inner class | moved to the start of every constructor that does not chain to `this(...)` (C# initializers cannot use `this`; Java runs them after the base constructor). Array initializers stay |
| override of a base member | keeps the base member's access (C# requires it), with a `PORT` comment when it differs from Java. A setter that overrides the setter half of a base property becomes `override T P { set {...} }` |
| `abstract class` that leaves interface methods unimplemented | declares them `public abstract`; subclasses `override` them. The file gets usings for the types in their signatures (`AbstractXMLSchema` → `XMLGrammarPool`) |
| package-private class extended by a `public` class of the same package (stax `XMLEventImpl`, `ElementImpl`) | `public`, with a `PORT` note (CS0060: a base class must be at least as accessible as its subclass) |
| `extends p.q.Name` written package-qualified (`SAXParserImpl extends javax.xml.parsers.SAXParser`, a short name shared with `org.apache.xerces.parsers.SAXParser`) | the base is the qualified type; its members are looked up there for `override` |
| single-type import of a name that clashes with a `System` type (`javax.xml.stream.events.Attribute`) | an alias using (`using Attribute = <namespace>.Attribute;`), so `Attribute` does not bind to `System.Attribute` |
| nested type used by a wider member | its access is raised to the widest signature that uses it (CS0050–CS0052) |
| outer class using a nested class's `private` member (legal in Java) | make that member `internal` |
| anonymous class | private nested class named after its role (`EntityScannerListener`). Use a lambda only where the target is a .NET delegate |
| `Reader` / `InputStream` subclass | `JavaReader` / `JavaInputStream` (Compat, see §4.4); `read()` → `override Read()` / `ReadByte()`, `read(buf, off, len)` → `override Read(...)`; `skip`/`available`/`mark`/`reset`/`markSupported`/`ready`/`close` are overrides |
| `implements I1, I2` / `extends B` | `: B, I1, I2` |
| covariant return override | Not available on netstandard2.0. Return the base type and cast at call sites. If the narrow return is public API, add a typed non-virtual helper (e.g. `CloneMapImpl`). Record it in §2.2 |
| `interface` with constants | see §3.2 |
| `@Override`, `@Deprecated` | drop `@Override`; `@Deprecated` → `[Obsolete]` |
| `equals` / `hashCode` / `toString` | `override Equals(object)` / `GetHashCode()` / `ToString()` |
| `clone()` with `Cloneable` | `protected object MemberwiseClone()` inside a `public virtual object Clone()` only where Java made `clone` public. `CloneNotSupportedException` → `NotSupportedException` |
| `finalize()` | drop (log it in §2.2 if behaviour depended on it) |

**Constructor field-initializer order.** Java runs a derived class's field initializers *after*
the base constructor; C# runs them *before*. If a base constructor calls a virtual method that
reads a derived field with an initializer, move that initializer into the derived constructor body.

### 3.2 Interface constants
netstandard2.0 does not allow static members in interfaces (verified: CS8652). Nested *types* are
allowed.
- An interface that holds **only constants** (e.g. `XSConstants`, `Constants`-style interfaces)
  becomes a `public static class` with the same name.
- An interface with **members and constants** (e.g. `Node`, `NodeFilter`, `XSTypeDefinition`): the
  interface keeps its name, and the constants move to `public static class <Name>Constants` in
  the same namespace and file. So `Node.ELEMENT_NODE` → `NodeConstants.ELEMENT_NODE`. Record each
  one in §2.2.
- Java classes that use inherited interface constants unqualified get
  `using static <Namespace>.<Name>Constants;`.
- Where two interfaces share a short name (`javax.xml.namespace.NamespaceContext`, xni
  `NamespaceContext`), the `using static` is resolved from the file's imports, and added only if
  that interface declares constants.
- A constant qualified by a class that inherits it (`XMLDTDDescription.XML_DTD`, from
  `XMLGrammarDescription`) is qualified by the constants class instead
  (`XMLGrammarDescriptionConstants.XML_DTD`; `fix_compile.py`, CS0117).

### 3.3 Statements and expressions
| Java | C# |
|---|---|
| labeled `break L;` / `continue L;` | `goto L_break;` / `goto L_continue;` with a label at the right point (one pair per loop; a label name used by two sibling loops is fine) |
| `final int X = 0;` local used as a `case` label | `const int X = 0;` (the converter does this for upper-case `final` locals with a literal value) |
| getter called only for its side effects (`node.isNullable();`) | `_ = node.IsNullable;` |
| switch fall-through | `goto case X;` (or `goto default;`). Every section must end with `break`/`return`/`throw`/`goto` |
| `>>>` / `>>>=` | C# 11 `>>>` / `>>>=` (same semantics for `int`/`long`) |
| a nested-block local with the same name as a later local of the enclosing block | rename the inner one (CS0136; legal in Java) |
| `array.length` (field, no parentheses) | `array.Length` |
| `instanceof T` | `is T` |
| `(T) x` | `(T) x` (both throw on mismatch). Use `as` only where Java tested `instanceof` first |
| `x == y` on references | Same. On two `string`-typed operands C# compares values, which is safe for symbol-table identity checks. Don't add `(object)` casts unless reference identity is semantically required |
| `synchronized (o) {}` | `lock (o) {}` |
| `synchronized` method | `[MethodImpl(MethodImplOptions.Synchronized)]` |
| `o.wait()` / `notify()` / `notifyAll()` | `Monitor.Wait(o)` / `Pulse(o)` / `PulseAll(o)` |
| `assert` | Compat `JavaAssert.Assert`, `[Conditional("JAVA_ASSERTIONS")]`: off, as Java runs without `-ea` (only the XPath2 engine and CUP have asserts) |
| `throws` clauses | drop (keep them as `<exception>` doc tags) |
| `try`-with-resources | `using` |
| `return` in a `finally` block (CS0157) | set a flag in the `finally` block and return after the `try` statement, with a `PORT` note (`XIncludeHandler`) |
| a `catch` block that throws (or calls a method that reports a fatal error) in code that recurses deeply | record the failure and throw after the `try` statement, with a `PORT` note. .NET runs a `catch` block on top of the stack of the exception it handles, so a throw from it at each level of a 100-deep XInclude chain overflows the stack (Java unwinds first) |
| `catch (A \| B e)` | `catch (Exception e) when (e is A \|\| e is B)`; plain `catch (Exception e)` when one of them is `Exception`, `RuntimeException`, `Error` or `Throwable` |
| catch order | .NET hierarchies differ: `MissingMethodException` derives from `MemberAccessException` (Java's `InstantiationException`/`IllegalAccessException` are siblings), so order the `catch` blocks derived-first (CS0160). `fix_compile` does this when the covering clause is not `catch (Exception)`, e.g. `IndexOutOfBoundsException` (→ `ArgumentOutOfRangeException`) after `IllegalArgumentException` (→ `ArgumentException`) in `FnReplace` |
| integer overflow | unchecked, same as Java (never enable `CheckForOverflowUnderflow`) |
| `(int) doubleValue` | Java saturates and maps NaN → 0; C# does not. Use `JavaMath.ToInt(double)`/`ToLong(double)` (Compat) wherever the value can be out of range or NaN |
| `byte` (signed) | `sbyte` when sign matters; otherwise `byte` with explicit masking. In stream code, `int b = stream.ReadByte()` is already 0–255 or -1, like Java's `read()` |
| `char` arithmetic | same, but add explicit `(char)` casts where C# requires them |
| `long` literal `10L`, float `1.0f`, double `1d` | same suffixes (a lowercase long suffix `10l` → `10L`, CS0078) |
| octal literal `010` | write as decimal or hex (C# has no octal) |
| `varargs T...` | `params T[]` |
| generics with raw types | Use the concrete generic type if obvious; otherwise `object`/non-generic collections |
| `? extends T` / `? super T` | generic method constraints, or `IEnumerable<T>` |
| `Class` objects, `getClass().getName()` | `Type`, `GetType().FullName` (only where it's diagnostic text) |

### 3.4 Exceptions
| Java | C# |
|---|---|
| `RuntimeException` | `Exception` (only when no better match) |
| `IllegalArgumentException` | `ArgumentException` |
| `IllegalStateException` | `InvalidOperationException` |
| `UnsupportedOperationException` | `NotSupportedException` |
| `NullPointerException` (thrown explicitly) | `ArgumentNullException` / `NullReferenceException` (keep whichever matches the Java intent) |
| `IndexOutOfBoundsException`, `ArrayIndexOutOfBoundsException` | `ArgumentOutOfRangeException` / `IndexOutOfRangeException` |
| `ClassCastException` | `InvalidCastException` |
| `NumberFormatException` | `FormatException` |
| `IOException`, `FileNotFoundException`, `UnsupportedEncodingException` | `IOException`, `FileNotFoundException`, `ArgumentException` from encoding lookup → wrap into Xerces' own exception exactly where Java does |
| `MalformedURLException` | Compat `MalformedURLException` (an `IOException`, as in Java), thrown by `JavaUrl.NewUrl` |
| `CloneNotSupportedException` | `NotSupportedException` |
| `Error` subclasses | not caught (Java `catch (Exception e)` doesn't catch `Error`; C# `catch (Exception)` catches more, which is acceptable) |
| `catch (VirtualMachineError e) { throw e; }` / `catch (ThreadDeath e) { throw e; }` before a catch-all | `catch (OutOfMemoryException e)` / `catch (System.Threading.ThreadAbortException e)`, rethrown (a .NET stack overflow cannot be caught) |
| Xerces/API exceptions (`SAXException`, `SAXParseException`, `DOMException`, `XNIException`, `LSException`, …) | ported 1:1 as classes deriving from `Exception` (Java checked → C# unchecked) |
| `e.getMessage()` / `getCause()` / `initCause()` | `Message` / `InnerException` / pass to constructor (add a ctor overload if needed) |
| `super.getMessage() == null` tests | **`Exception.Message` is never null in .NET** (it falls back to "Exception of type … was thrown."). Store the constructor's message in a field and test that instead (`SAXException`, both `FactoryConfigurationError`s). Java exceptions created without a message keep `Message == null` |
| wrapped exception (`SAXException(Exception)` etc.) | also pass it to `base(message, e)` so `InnerException` is set |
| `e.addSuppressed(x)` / `e.getSuppressed()` | `e.AddSuppressed(x)` / `e.GetSuppressed()` (Compat extensions; kept in `Exception.Data`) |
| `e.printStackTrace()` / `printStackTrace(PrintWriter)` | `e.PrintStackTrace()` / `e.PrintStackTrace(writer)` (Compat extensions, write `e.ToString()`). Java's `PrintStream` and `PrintWriter` overloads both map to `TextWriter`: keep one |

---

## 4. Java library mapping

Use the Compat helper wherever the Java and .NET behaviour differ in a way tests can see.

### 4.1 Strings and characters
| Java | C# | Note |
|---|---|---|
| `s.length()` / `s.charAt(i)` | `s.Length` / `s[i]` | |
| `s.substring(b)` / `s.substring(b, e)` | `s.Substring(b)` / `s.Substring(b, e - b)`; `s.JavaSubstring(b, e)` (Compat) where the converter could not split the arguments | **Common bug source** |
| `s.indexOf(x)` / `lastIndexOf(x)` | `IndexOf(x, StringComparison.Ordinal)` for string args, plain `IndexOf(char)` for chars | Always ordinal |
| `s.indexOf(x, from)` / `s.lastIndexOf(x, from)` | `s.JavaIndexOf(x, from)` / `s.JavaLastIndexOf(x, from)` (Compat) | Java clamps `from` (negative → 0, past the end → -1); .NET throws. .NET `LastIndexOf(string, i)` also needs the whole match to end by `i` |
| `s.concat(t)` | `string.Concat(s, t)` | Only for a `String` receiver: a receiver variable or field the Java file declares with another type keeps its own `concat` (XPath2 `ResultSequence.concat`; `string.Concat(object, object)` compiled silently) |
| `s.getChars(b, e, dst, d)` | `s.GetChars(b, e, dst, d)` (Compat) | |
| `s.equals(t)` / `equalsIgnoreCase` | `s.Equals(t, StringComparison.Ordinal)` / `s.EqualsIgnoreCase(t)` (Compat) | The instance call keeps Java's NPE on a null receiver; required by CA1307/CA1309 |
| `s.compareTo(t)` | `s.CompareToOrdinal(t)` (Compat) | Returns Java's exact value (difference of the first differing chars, else of the lengths); `string.CompareOrdinal`'s magnitude is unspecified |
| `s.startsWith` / `endsWith` | `StartsWith(x, StringComparison.Ordinal)` | culture-sensitive by default in .NET! |
| `s.toLowerCase()` / `toUpperCase()` | `ToLowerInvariant()` / `ToUpperInvariant()` | For names and keywords. Where the result is data, Compat `ToJavaLowerCase()` / `ToJavaUpperCase()` (Java's full case mappings: `ß` → `SS`, final sigma; XPath2 `fn:upper-case`/`fn:lower-case`, hand fix) |
| `s.trim()` | `s.JavaTrim()` (Compat) | Java trims chars `<= ' '`; .NET trims Unicode whitespace |
| `s.intern()` | `string.Intern(s)` | |
| `x.hashCode()` | `x.JavaHashCode()` (Compat; Java's values for `String`, boxed `Boolean`/`Long`/`Double`/`Float`, else `GetHashCode()`) | .NET randomizes string hashes per process, and `SymbolTable` must hash `String` and `char[]` the same way. The converter emits it everywhere |
| `String.valueOf(x)` / `"" + x` / `sb.append(Object)` | `x.ToString(CultureInfo.InvariantCulture)` for numbers; `JavaString.ValueOf(x)` where `x` may be null, a `bool` or a `double` | Java prints `null` as `"null"`, `true` not `True`, `1.0` not `1`. C# `+` and `StringBuilder.Append` print null as empty. Check every concatenation of an `object`. A semantic (Roslyn) scan of `src` in XSD 1.1 Phase 5 listed every remaining `bool`/`double`/`float`/`object` concatenation and `Append`; those that reach messages are fixed (`phase5/p5_fix7.py`, `phase2/p2_fix3.py`, Apis `Duration`), the rest are debug output or already Java-formatted (see Xsd11DotNetBaseline.md) |
| `s.getBytes(enc)` / `new String(bytes, enc)` | `Encoding.GetBytes` / `GetString` via `EncodingMap` | |
| `new String(byte[])` (platform charset) | `JavaString.NewString(bytes)` (Compat, UTF-8) | `byte` is `sbyte` in ported signatures |
| `s.split(regex)` | `s.JavaSplit(regex)` (Compat) | Java drops trailing empty strings |
| `s.contains(t)` | `s.IndexOf(t, StringComparison.Ordinal) >= 0` | `string.Contains(string, StringComparison)` is not in net48, and CA1307 flags `Contains(string)` |
| `s.toCharArray()` / `new String(char[], off, len)` | `ToCharArray()` / `new string(chars, off, len)` | |
| `StringBuffer` / `StringBuilder` | `StringBuilder` | `setLength(n)` → `Length = n`; `deleteCharAt(i)` → `Remove(i, 1)`; `delete(s, e)` → `Remove(s, e - s)`; `insert` → `Insert` |
| `Character.isDigit/isLetter/isWhitespace…` | `JavaCharacter.*` (Compat) | Unicode tables and whitespace definitions differ. Xerces mostly uses its own `XMLChar`, which is ported as is |
| `Character.isHighSurrogate` etc. | `char.IsHighSurrogate` etc. | |
| `Character.toChars(cp)` / `codePointAt` | `JavaCharacter.ToChars` / `char.ConvertToUtf32` | `char.ConvertFromUtf32` throws on lone surrogates; Java does not |

### 4.2 Numbers
- **All** number parsing and formatting uses `CultureInfo.InvariantCulture`, because a
  .NET Framework machine culture may use `,` as the decimal separator.
- `Integer.parseInt(s)` → `JavaInteger.ParseInt(s)` (Compat). Java rejects surrounding whitespace
  and accepts a leading `+` or `-`; `int.Parse` accepts whitespace by default.
- `Double.parseDouble` / `Float.parseFloat` → `JavaDouble.Parse` / `JavaFloat.Parse` (Compat).
  Java trims, accepts `Infinity`/`NaN`, a trailing `d`/`f`, and hex floats. Decimal literals are
  converted exactly (BigInteger, round half even, straight to `float` for `parseFloat`), because
  .NET Framework's `double.Parse` is not correctly rounded.
- `Double.toString` / `Float.toString` → `JavaDouble.ToString` / `JavaFloat.ToString` (Compat).
  These match JDK 19+ exactly (shortest digits that round to the value, at least two, closest to
  it: `4.9E-324`, `1.0E23`) and are computed exactly, so both runtimes give the same text. They
  produce canonical xs:double/xs:float values.
- `Double.compare` / `Float.compare` → `JavaDouble.Compare` / `JavaFloat.Compare`: -0.0 < 0.0 and
  NaN is the largest value. `double.CompareTo` differs on both.
- `Integer.toString(i, radix)`, `Integer.toHexString` → `Convert.ToString(i, radix)` /
  `JavaInteger.ToHexString`.
- `java.lang.Number` → `object`; `n.intValue()` / `longValue()` / `doubleValue()` →
  `JavaNumber.IntValue(n)` etc. (Compat; boxed primitives, `BigInteger`, `BigDecimal`, with Java's
  low-bits narrowing).
- `java.math.BigInteger` → `System.Numerics.BigInteger`, a value type: where Java passes or
  returns `null` (the `javax.xml.datatype` API: `Duration`, `XMLGregorianCalendar`,
  `DatatypeFactory`), use `BigInteger?`; the converter also declares locals `BigInteger?` in those
  packages, so a `null` assigned in Java still compiles. `java.math.BigDecimal` →
  `LiquidTechnologies.Xerces.Compat.BigDecimal` (unscaled `BigInteger` + `int` scale, Java
  semantics for `toString`, `toPlainString`, `compareTo`, `scale`, `precision`).
- `Math.*` → `Math.*`, except `Math.round` (Java rounds half up toward +∞: use `JavaMath.Round`)
  and `floorDiv`/`floorMod` (`JavaMath`).
- `Integer.MAX_VALUE` → `int.MaxValue`, etc.
- Octal integer literals: C# has none (`077` is decimal 77 there). The converter writes them in
  decimal where the value differs (`curChar & 077` → `curChar & 63` in the JavaCC lexer
  `XPath20ParserTokenManager`); `01` stays `01`.
- Boxed types → nullable value types: `Boolean` → `bool?`, `Integer` → `int?`, `Long` → `long?`,
  etc. `x.booleanValue()`/`intValue()` → `x.Value`; `instanceof Boolean` → `is bool`;
  `Integer.valueOf` → `JavaInteger.ValueOf` (returns `int?`). Generic arguments stay non-nullable
  (`List<Integer>` → `List<int>`). Static members use the plain type (`Float.isNaN` →
  `float.IsNaN`). `Float.floatToIntBits` → `JavaFloat.FloatToIntBits`.
- `const bool` is never used: Java `static final boolean` → `static readonly bool` (see §8).

### 4.3 Collections
| Java | C# |
|---|---|
| raw (non-generic) `Vector`/`ArrayList`/`Hashtable`, as in all of xml-commons and most of Xerces | non-generic `System.Collections.ArrayList` / `Hashtable` (`v.elements()` → `v.ToEnumeration()`, `table.get(k)` → `table[k]` (null if missing, like Java), `put` → indexer, `table.keys()` → `table.Keys.ToEnumeration()`) |
| generic `Vector<T>`, `ArrayList<T>`, `List<T>` | `List<T>` (`elementAt(i)`/`get(i)` → `[i]`, `addElement`/`add` → `Add`, `removeElementAt` → `RemoveAt`, `size()` → `Count`, `setSize(n)` → `SetSize` (Compat)). `new X<>()` → `new()` |
| generic `Hashtable<K,V>`, `HashMap<K,V>`, `Map<K,V>` | `Dictionary<K,V>`. `map.get(k)` → `map.Get(k)` (Compat; `default` if missing), `map.put(k, v)` → `map.Put(k, v)` (Compat; returns the old value), `map.remove(k)` → `map.JavaRemove(k)` |
| raw `Hashtable` `put`/`remove` whose result is used | `table.JavaPut(k, v)` / `table.JavaRemove(k)` (Compat; return the old value, as in Java) |
| `TreeMap` / `TreeSet` | `SortedDictionary` / `SortedSet` with `StringComparer.Ordinal` for string keys. A raw `new TreeMap(comparator)` → `new SortedList(JavaCollections.ToComparer(comparator))` |
| raw `TreeSet` (the XPath 2.0 engine's) | Compat `TreeSet` (an `ICollection` kept sorted by a Java `Comparator` or natural order: ordinal for strings; `First`/`Last` throw `InvalidOperationException` when empty). `c.add(x)` on a raw `Collection` → the Compat `Add` extension (`TreeSet` or `IList`) |
| `Collections.EMPTY_LIST` / `EMPTY_MAP` | `JavaCollections.EMPTY_LIST` / `EMPTY_MAP` (Compat, read-only) |
| `java.util.Properties` | Compat `JavaProperties` (a `Hashtable` with `GetProperty`/`SetProperty`/`Load`; `Load(Stream)` reads ISO-8859-1, as Java). Mapped in the hand-fix scripts, not by the converter (`Properties` is also a common property name) |
| `StringBuffer.delete(start, end)` | `sb.Delete(start, end)` (Compat extension; `end` may be past the length, as in Java) |
| setting a value while iterating a map's keys (legal in Java) | .NET throws (the enumerator is invalidated): iterate a copy, `new ArrayList(table.Keys)`, with a `PORT` note |
| `Hashtable`/`HashMap` iteration | **Order differs between Java and .NET** (and .NET Core string hashes vary per process). Where order reaches output (messages, serialization, test asserts), construct the map as Compat `JavaHashMap` (a `Hashtable` that enumerates in Java `HashMap` order; a Java `HashSet` becomes its key set) in a hand fix, or sort if Java's order was arbitrary and the test doesn't depend on it. Record it in §2.2 |
| a `HashMap` with a `null` key | `Hashtable` throws `ArgumentNullException` for a `null` key. Where the Java code stores or looks up `null` keys, construct the map as Compat `JavaNullKeyHashtable` in a hand fix (`DefaultStaticContext`, Phase G) |
| `HashSet`, `Set` | `HashSet<T>` |
| `Stack` / `Stack<T>` | `JavaStack` / `JavaStack<T>` (Compat: an `ArrayList`/`List<T>` with `Push`/`Pop`/`Peek`/`Empty`; indexable, index 0 is the bottom, as in Java). Not `System.Collections.Stack`, which enumerates top first and has no indexer |
| `c.iterator()` | `c.ToIterator()` (Compat, any `IEnumerable`) |
| raw `map.entrySet().iterator()` / `Map.Entry` | `map.ToIterator()` / `DictionaryEntry` (`getKey()`/`getValue()` → `Key`/`Value`) |
| `LinkedList` | `LinkedList<T>` or `List<T>` |
| `Iterator` / `Enumeration` | `IEnumerator<T>` where the type is internal. Where Java API returns them publicly (`XMLAttributes`, `NamespaceContext.getAllPrefixes()`), keep a ported `Iterator`/`Enumeration`-shaped interface in Compat so callers stay 1:1 |
| `Collections.unmodifiableList` | `ReadOnlyCollection<T>` |
| `Arrays.asList(a, b, …)` / `new T[a][b]` | `JavaArrays.AsList(a, b, …)` / `JavaArrays.NewArray<T[]>(a, b)` (Compat; a jagged array with every row allocated, as Java's rectangular `new`) |
| `map.putAll(m)` on a raw map | `map.PutAll(m)` (Compat) |
| `Arrays.fill` / `Arrays.equals` / `System.arraycopy` / `Arrays.sort` | `JavaArrays.Fill` / `JavaArrays.Equals` / `Array.Copy(src, srcPos, dst, dstPos, len)` / `Array.Sort` (note Java object sort is stable; `Array.Sort` is not, so use `JavaArrays.StableSort` where it matters) |
| `SoftReference`, `ReferenceQueue` | Compat `SoftReference` / `ReferenceQueue` (value held strongly; `Clear()` enqueues; see §2.2) |
| `WeakHashMap`, `WeakReference` | `ConditionalWeakTable` / `WeakReference<T>` with sweep-on-access. Record each in §2.2 |

### 4.4 I/O and URLs
- `InputStream` → `System.IO.Stream`, `Reader` → `TextReader`, `OutputStream` → `Stream`,
  `Writer`/`PrintWriter` → `TextWriter`.
- **End of stream:** Java `read(buf, off, len)` returns `-1` at EOF; .NET `Stream.Read` and
  `TextReader.Read(char[], int, int)` return `0`.
  - Every bulk-read loop must test `<= 0` (or `== 0`), with `// PORT: .NET read returns 0 at end
    of input (Java: -1)`. Single-unit `ReadByte()`/`Read()` still return -1.
  - Subclasses of `Reader` (`UTF8Reader`…) follow the .NET contract and return 0 at EOF (the
    converter turns their `return -1;` into `return 0;`). Ported tests assert 0 where Java asserts
    -1, with a `PORT` note.
  - `XMLEntityScanner.load`: Java's `count != -1` becomes `count > 0 || length == 0` (a .NET
    reader never returns 0 for a non-empty request except at EOF).
- `Reader` / `InputStream` subclasses extend Compat `JavaReader` / `JavaInputStream`, which supply
  Java's default methods: `JavaReader.Read()` via the bulk read; `JavaInputStream.Read(buf, off, len)`
  via `ReadByte()` (Java's default, stopping early on an `IOException` after the first byte);
  `Skip`/`Available`/`Mark`/`Reset`/`MarkSupported`/`Ready` with Java's defaults. On any other
  `Stream`/`TextReader`, the same names are Compat extensions (seekable streams support
  `Mark`/`Reset` through `Position`).
- Byte buffers in stream code are `byte[]` (unsigned). Code that tested the sign of a Java `byte`
  (`b < 0`, `b1 >= byte0`) is rewritten as `b >= 0x80` in the hand-fix scripts, with a `PORT` note.
- `mark`/`reset`/`markSupported` don't exist on .NET streams. Port Xerces'
  `RewindableInputStream` as is; anywhere else, wrap in `MarkableStream` (Compat).
- `FilterInputStream` / `FilterReader` subclasses extend Compat `JavaFilterInputStream` /
  `JavaFilterReader` (every call forwarded to the protected `@in`, as Java's do); in a stream
  subclass `super.read()` is `base.ReadByte()` (converter). `BufferedInputStream` → Compat
  `JavaBufferedInputStream` (Java's buffer with mark/reset over any stream). `new InputStreamReader(s,
  javaName)` → `JavaCharset.NewInputStreamReader(s, ianaName)` (hand fix). In an input stream
  subclass, `in.read()` on the wrapped stream is `@in.ReadByte()` (converter).
- `FilterOutputStream` subclasses extend Compat `JavaFilterOutputStream` (base `JavaOutputStream`:
  override `Write(int)` as Java's `write(int)`; the bulk write calls it byte by byte unless
  overridden; `Close()` flushes, then closes `@out`). The converter marks `write`/`flush`/`close`
  `override`; `byte[]` parameters and buffers are hand fixes (the converter maps `byte` to `sbyte`).
  `DataInputStream.readInt()` / `DataOutputStream.writeInt()` → Compat `JavaDataInputStream` /
  `JavaDataOutputStream` (big-endian; `ReadInt` throws `EndOfStreamException` at the end).
- `java.net.ServerSocket` / `Socket` → Compat `JavaServerSocket` (a `TcpListener` on every local
  address, `Accept()`) / `JavaSocket` (a `TcpClient`; `InputStream`/`OutputStream` properties), used
  by the socket samples. `new FileInputStream(name)` in the samples → `new FileStream(name,
  FileMode.Open, FileAccess.Read)` (hand fix).
- `java.net.URL` → `Uri`; `new URL(s)` → `JavaUrl.NewUrl(s)` (Compat: an absolute `Uri`, or
  `MalformedURLException`, an `IOException`, as Java; `new Uri(s)` would throw
  `UriFormatException`, which Xerces' `catch (IOException)` misses); `url.openConnection()` → `url.OpenConnection()` returning Compat
  `URLConnection` / `HttpURLConnection` (same member names as Java: `InputStream`, `OutputStream`,
  `URL`, `SetRequestProperty`, `SetInstanceFollowRedirects`, `SetRequestMethod`…). `file:` URLs
  open a `FileStream` (a missing file is a `FileNotFoundException`, as in Java; a directory reads as
  its sorted entry names, one per line, as Java's `FileURLConnection`); other schemes use
  `WebRequest`, and `URL` reports the redirected address after the input is read. An unknown scheme
  is an `IOException("unknown protocol: …")` (Java: `MalformedURLException`). `url.getProtocol()` /
  `getPath()` / `openStream()` → `GetProtocol()` / `GetPath()` / `OpenStream()` (Compat).
  `URLConnection.ContentType` guesses a `file:` URL's type from its extension as Java's file
  connection does (`application/xml`, `text/plain`, `content/unknown`): XInclude's `parse="text"`
  picks the encoding from it. Path/URI resolution uses Xerces' own
  `util.URI` class (ported), **not** `System.Uri`.
- In any namespace under `LiquidTechnologies.Xerces.Apis.Javax.Xml`, write `System.IO.Stream`: plain
  `Stream` resolves to the namespace `Javax.Xml.Stream`. In `Javax.Xml.Stream`, the StAX event
  types `Namespace` and `Attribute` must be written as
  `LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Namespace`/`.Attribute` (they clash with
  `Javax.Xml.Namespace` and `System.Attribute`).
- `File` parameters in API signatures → `FileInfo` (`f.getAbsolutePath()` → `f.FullName`);
  `FilePathToURI.Filepath2URI` (ported, shared internal copy) makes the `file:` URI.
- `File` → `System.IO.File`/`Path`/`FileInfo` (`exists()` → `Exists`, `getParentFile()` →
  `Directory`, `mkdirs()` → `Create()`, `File.separatorChar` → `Path.DirectorySeparatorChar`,
  `new FileOutputStream(f)` → `new FileStream(f.FullName, FileMode.Create, FileAccess.Write)`,
  `File.separator` → `Path.DirectorySeparatorChar`, a `FileInputStream` local → `FileStream`).
- `System.out` / `System.err` → `Console.Out` / `Console.Error`. Where Java passes `System.out` as
  an `OutputStream`, use `JavaSystem.Out` (Compat: standard output, replaced with
  `JavaSystem.SetOut(stream)` as Java's `System.setOut`, so tests can capture `dom.Writer`).
- `new PrintWriter(x)` / `new OutputStreamWriter(stream[, charset])` →
  `JavaWriters.PrintWriter(x)` / `JavaWriters.OutputStreamWriter(...)` (Compat). A `PrintWriter`
  around a `TextWriter` is that writer; around a `Stream` it is a `StreamWriter` (UTF-8, no BOM).
- Encodings: Compat `JavaCharset.ForName(name)` takes IANA or Java names (`UTF8`, `ISO8859_1`,
  `Cp1252`, `UnicodeBig`…), registers `CodePagesEncodingProvider` (package
  `System.Text.Encoding.CodePages`) and throws `ArgumentException` for an unknown name (Java's
  `UnsupportedEncodingException`, §3.4). `JavaCharset.ForOutput` writes no BOM where Java does not
  (UTF-8, UTF-16BE/LE). Xerces' own lookups still go through `EncodingMap`.

### 4.5 Runtime services
| Java | C# |
|---|---|
| `System.getProperty` / `setProperty` / `clearProperty` | `JavaSystem.GetProperty` / `SetProperty` / `ClearProperty` (Compat: process-wide dictionary, seeded with Java's standard keys like `line.separator`, `user.dir`, `file.separator`). Keeps the secure-processing tests 1:1 |
| `System.currentTimeMillis` / `nanoTime` | `JavaSystem.CurrentTimeMillis` / `NanoTime` |
| `System.getSecurityManager()` | `JavaSystem.GetSecurityManager()`: always null (no Java security manager) |
| `Boolean.valueOf(s)` | `JavaBoolean.ValueOf(s)` (Compat; `bool?`, true for "true" in any case) |
| `Class.forName(name)` / `c.newInstance()` / `ObjectFactory` | `JavaClass.ForName(name)` / `JavaClass.NewInstance(c)` (Compat; the converter and `fix_compile.py` emit both; `NewInstance` rethrows the constructor's exception, as Java does).
 `X.class.getName()` is the full name: `typeof(X).FullName`, not `Name`. Java class names are mapped by the namespace rules (`org.apache.xerces.parsers.SAXParser` → `LiquidTechnologies.Xerces.Parsers.SAXParser`, `$` → `+`); `JavaClass.Register(name, factory)` adds explicit entries. Keeps the property/feature values that name classes working. `ObjectFactory` is ported in reduced form on top of it |
| `META-INF/services`, `jaxp.properties`, `ClassLoader` | dropped: factories use the system property, then the built-in Xerces default (for
`SchemaFactory`: `XMLSchemaFactory` for the 1.0 languages, `XMLSchema11Factory` for
`http://www.w3.org/XML/XMLSchema/v1.1`, as the services file of Xerces-J's schema11 jar gives). The StAX `XMLInputFactory`/`XMLOutputFactory`, whose Java default is Woodstox, default to the `System.Xml`-backed factories of `LiquidTechnologies.Xerces.SystemXml.Stax` (Phase 10). `ClassLoader` parameters become `object` and are ignored. `SecureProcessingConfiguration` keeps its `${java.home}/lib/jaxp.properties` lookup, which finds nothing unless the `java.home` system property is set |
| `ResourceBundle` + `.properties` | `.properties` files copied unchanged to `src/<project>/Resources/`, named by bundle (`org.apache.xerces.impl.msg.XMLMessages.properties`, `…regex.message_fr.properties`) and embedded with `LogicalName="%(Filename)%(Extension)"`. `ResourceBundle.GetBundle(baseName, culture)` (Compat) searches loaded assemblies, follows Java's candidate chain (`_fr_FR` → `_fr` → default locale → root, but no default-locale step when the root locale is asked for) and parses with Java's rules (UTF-8 with ISO-8859-1 fallback, escapes, continuations, `\uXXXX`) |
| `MessageFormat.format` | `MessageFormat.Format` (Compat). Java quoting (`''`, `'{…}'`), a missing argument stays `{n}`, `null` prints `null`, numbers as `#,##0.###`. Typed placeholders (`{0,number}`) are not supported and throw `ArgumentException` (none in Xerces' bundles) |
| `Locale` | `CultureInfo`; `Locale.getDefault()` → `CultureInfo.CurrentUICulture` for message lookup only |
| `java.text.Collator` | `CompareInfo` |
| `AccessController.doPrivileged` | call the body directly |
| `System.exit(n)` | `Environment.Exit(n)` |
| `Runtime.getRuntime().freeMemory()`/`totalMemory()` | `JavaRuntime` (Compat; total = process working set, free = the part the managed heap does not use) |
| `java -Dkey=value` | the samples executable accepts leading `-Dkey=value` arguments and sets them with `JavaSystem.SetProperty` |
| `Thread`, `ThreadLocal` | `Thread`, `ThreadLocal<T>` |
| `Runnable`; `new Thread(r).start()`; a `Thread` subclass | Compat `JavaRunnable`; `new System.Threading.Thread(r.Run).Start()`; a class that owns a `System.Threading.Thread` running its `Run()` (hand fixes; `Thread.sleep` → `System.Threading.Thread.Sleep`) |
| `System.gc()` | `GC.Collect()` |
| `java.io.Serializable`, `readObject`/`writeObject`, `serialVersionUID` | keep `[Serializable]` only; drop the rest |
| `Objects.equals(a, b)` | `object.Equals(a, b)` |

### 4.6 XPath 2.0 engine additions
| Java | C# |
|---|---|
| `java.net.URI` | Compat `JavaUri` (the JDK's parser, `resolve` and `normalize`, checked against JDK 25 in `JavaUriTest`/`Oracle/jdk-uri.txt`, including the JDK 19+ rule that an empty base path under an authority resolves as `/`). The converter maps `URI` to it only in files that import `java.net.URI` (`IMPORT_TYPE_MAP`): Xerces has its own `org.apache.xerces.util.URI` |
| `java.text.DecimalFormat`, `DecimalFormatSymbols`, `FieldPosition` | Compat classes of the same names (Java's pattern syntax, rounding and formatting; checked against JDK 25 in `JavaDecimalFormatTest`/`Oracle/decimalformat.txt`) |
| ICU4J `UCharacter`, `UTF16`, `Normalizer` | Compat shims with the members the engine calls (code points, surrogates, NFC/NFD/NFKC/NFKD via `string.Normalize`) |
| the engine's `processor.regex` package (Oracle's `java.util.regex` with XPath changes) | not ported: hand-written `Pattern`, `Matcher`, `MatchResult`, `PatternSyntaxException` in `XPath2/Processor/Regex` translate the pattern to a .NET `Regex` (see the class comment of `PatternTranslator`). `RegexOracleTest` compares compilation, `find`, `matches`/`lookingAt` and `replaceAll` with the Java package on 81,829 cases (`tools/oracle/xpath2/regex-oracle.sh`) |
| `assert c;` / `assert c : d;` | `JavaAssert.Assert(c)` / `JavaAssert.Assert(c, d)` (Compat; compiled only with `JAVA_ASSERTIONS`, like Java's `-ea`: `NodeType.dom_to_xpath` asserts false for a DocumentType node and Java goes on) |
| `java.lang.reflect.Method`, `InvocationTargetException`, `NoSuchMethodException` | `System.Reflection.MethodInfo` (only in files that import it, `IMPORT_TYPE_MAP`: Xerces has `OutputFormat.Method`; Xerces' `DOMSerializerImpl` and the `dom.Writer` sample hand fixes match the mapped name), `TargetInvocationException` (`GetTargetException()` → Compat extension), `MissingMethodException` (type map) |
| `Class.getMethod(javaName, types)` | Compat `Type.GetJavaMethod(javaName, types)`: the PascalCase method, public instance or static, inherited included; throws `MissingMethodException` (hand fix `xE_reflect.py`). `Class.isInstance` → Compat `Type.IsInstance` |
| `java.nio.charset.Charset.forName(n).encode(s)` → `ByteBuffer` (`limit()`, `get(i)`) | Compat `Charset`/`ByteBuffer` (`JavaNioCharset.cs`): `JavaCharset`'s encodings, unmappable characters become `?` as in Java |
| `List.listIterator([i])` | Compat `ListIterator` extension on `IList` (`JavaListIterator.cs`) |
| `Collection.clear()` on a raw `Collection`/`Set` (`ICollection`) | Compat `Clear(this ICollection)` (a `TreeSet`, `IList` or `IDictionary`) |
| `Collections.shuffle(list)` | Compat `JavaCollections.Shuffle` (random, not Java's sequence) |
| `String.replaceAll`/`replaceFirst(regex, repl)`, `getBytes()` | Compat `ReplaceAll`/`ReplaceFirst` (.NET regex, Java replacement syntax `$n`/`\x`), `GetBytes()` (UTF-8, `?` for unpaired surrogates) |
| `String.split(regex)` | Compat `JavaSplit` (converter rule; also used by Xerces, which had a hand fix for it) |
| `Double.isInfinite`, `Double.compare`, `new Double(String)` | `double.IsInfinity`, `JavaDouble.Compare`, `JavaDouble.Parse` (same for `Float`); a boxed `Double`'s `intValue()`/`longValue()` → `.Value.ToJavaInt()`/`.ToJavaLong()` (Java's narrowing: truncate, NaN → 0, saturate) |

---

## 5. Comments and documentation
- Convert Javadoc to XML doc comments:

  | Javadoc | XML doc |
  |---|---|
  | main description | `<summary>` |
  | `@param` | `<param>` |
  | `@return` | `<returns>` |
  | `@throws X` | `<exception cref="X">` |
  | `{@link X#m}` | `<see cref="X.M"/>` |
  | `{@code x}` / `<code>` | `<c>` |
  | `<p>` | `<para>` |

  Drop `@author`, `@version` and `@since` (keep `@deprecated` text inside `[Obsolete]`).
- Keep implementation comments verbatim, including `// REVISIT` and `// TODO` markers from
  upstream.
- Mark every deliberate behavioural difference from Java with `// PORT:` and a short reason, so
  deviations can be found with a search.

---

## 6. Tests (JUnit → NUnit 5)

| JUnit | NUnit |
|---|---|
| `extends TestCase` / JUnit 4 class | `[TestFixture] public class X` (no base class unless the Java test had a shared base) |
| `setUp()` / `tearDown()` | `[SetUp] public void SetUp()` / `[TearDown] public void TearDown()` |
| `@Before`/`@After`/`@BeforeClass`/`@AfterClass` | `[SetUp]`/`[TearDown]`/`[OneTimeSetUp]`/`[OneTimeTearDown]` |
| `public void testFoo()` / `@Test` | `[Test] public void TestFoo()` |
| `assertEquals(exp, act)` / `assertTrue` / `assertNull` / `assertSame` / `fail` | `ClassicAssert.AreEqual(exp, act)` / `IsTrue` / `IsNull` / `AreSame` / `Assert.Fail` (`using NUnit.Framework.Legacy;`, same argument order as JUnit) |
| `assertEquals(double, double, delta)` | `ClassicAssert.AreEqual(exp, act, delta)` |
| `@Test(expected = X.class)` / try-fail-catch | `Assert.Throws<X>(() => …)` or keep the try/fail/catch shape |
| `suite()` / `TestSuite` | drop |
| test with `main(String[])` only (smoke/stress programs) | keep it and add a `[Test]` that runs it with `build.xml`'s arguments and asserts success. `main` is `RunMain` returning the exit code (a `Main` would be a second entry point of the test assembly); `System.exit(n)` throws an `ExitException(n)` that `RunMain` returns, and threads Java leaves for `System.exit` to kill stop on a flag and are joined (`thread.Test`, run by `ThreadStressTest`) |
| tests that change global state (`JavaSystem` properties) | `[NonParallelizable]`, restoring state in `[TearDown]` (the assembly is not parallel by default; keep it that way) |
| `new SAXParser()` / `new DOMParser()` / JAXP factories | the default `XIncludeAwareParserConfiguration`, as in Java (Phases 3–7 selected `XML11Configuration` per fixture with a test helper until Phase 8 ported it; that workaround is gone) |
| JUnit 3 `suite()` that adds one generated test per data file (`xinclude.Test`: `test01`…`test41`) | one `[TestCaseSource]` method whose cases carry the Java names (`SetName("Test01")`) |
| `FutureTask` on a daemon thread with `get(timeout)` | `Task.Run(...)` and `Wait(timeout)` (thread-pool threads are background threads); the cause is `AggregateException.InnerException` |

| anonymous or local class in a test | private nested class after the method (`// PORT:` note), given the captured locals through its constructor |
| a new `TestCase` instance per test method (state in field initializers) | NUnit's `[assembly: FixtureLifeCycle(LifeCycle.InstancePerTestCase)]` (`TestSetup.cs`), so the tests keep JUnit's lifecycle |
| shared abstract test base (`schema/config/BaseTest`, `XercesAbstractTestCase`) | `abstract` class with `virtual` `[SetUp]`/`[TearDown]`; abstract getters become properties that subclasses `override`; JUnit's `(String name)` constructors are dropped |
| nested class named like a method of the class (`XercesAbstractTestCase.Error` vs `ErrorHandler.error`) | renamed (`ErrorFailure`), with a `PORT` note |
| test that Ant runs in its own JVM because it reads a static set at class load (`SurrogatePairLengthTest`) | ignores itself (`Assert.Ignore`) when the static already has another value; run it alone |
| `getClass().getMethod(javaName, sig)` (tests that call DOM methods by name) | `JavaReflection.GetMethod(type, javaName, sig)` (test helper: the PascalCase method, or the setter of the property for `setX`); `InvocationTargetException` → `TargetInvocationException` |
| `ByteArrayOutputStream` | `MemoryStream`; `toString("UTF-8")` → `Encoding.UTF8.GetString(s.ToArray())` |
| `Class.forName("dom.wrappers.Xerces")` (tests using the samples' `ParserWrapper`) | the test project references the samples; `TestSetup` registers the class name with `JavaClass.Register` |
| JUnit-shaped asserts the NUnit analyzer questions (NUnit2007, NUnit2031) and deprecated serializer API (CS0618) | suppressed in the test project, as the tests keep Xerces-J's shape |

- Each ported class keeps the Java class name and its test method names (PascalCased), so results
  can be checked one-for-one against [JavaBaseline.md](JavaBaseline.md).
- Tests are drafted once and then maintained by hand (they are not regenerated):
  `j2cs.py convert --root <xerces-j>/tests` → `tools/port/tests_draft.py <converted> <drafts>` (the tests are not regenerated)
  (namespaces under `LiquidTechnologies.Xerces.Tests`, `[TestFixture]`/`[Test]`/`[SetUp]`/`[TearDown]`,
  JUnit asserts → `ClassicAssert` with the message moved last) → copy into the test project and
  finish by hand. A package with its own `TestCase` base (`schema.annotations`) keeps it as the
  base class; the draft tool only drops JUnit's. A test method that needs code out of scope (the
  HTML DOM) is replaced by a `// PORT:` comment saying so.
- **The xpath20 tests are different: they are converted, not drafted, and are regenerated**
  (`tools/port/xpath2/tests.sh`; 234 files, 317,000 lines of mostly generated XQTS tests). They keep
  JUnit 3's shape: the classes extend `AbstractPsychoPathTest` → stand-in `XmlUnit.XMLTestCase` →
  stand-in `JUnit.TestCase` (hand-written, PORT-HANDWRITTEN; JUnit 4.10 / XMLUnit 1.2 messages), and
  have no NUnit attributes. `XPath2OracleTest` runs every test as JUnit's `runBare` does
  (`SetUp`, the test, `TearDown`) and compares its outcome (`PASS`, `FAIL <actual>`,
  `ERROR <class>: <message>`) with the Java oracle line, so a test that fails in Java must fail the
  same way in .NET. OSGi `Platform.getBundle`/`Bundle.getEntry` are stand-ins over the copied
  `XQTS`/`ProcessorTests` folders; the harness's Java I/O is in `tools/port/xpath2/tests/xT_harness.py`.
- **The XML Schema 1.1 JUnit tests are converted and regenerated the same way**
  (`tools/port/xerces/xsd11tests.sh`; 18 files, 371 tests, from the `xerces-dotnet-tests` checkout,
  branch `xml-schema-1.1-tests`). They are in `tests/LiquidTechnologies.Xerces.Tests/Xsd11`
  (namespace `...Tests.Xsd11`), extend the same JUnit `TestCase` stand-in (linked from the XPath2
  test project), and are run by `Xsd11/Xsd11OracleTest` against the Java oracle
  `Oracle/Xsd11/Java-xsd11-tests.txt`, with the data folder (`TestFiles/xsd11-data`) in the system
  property `org.apache.xerces.tests.dataDir`, as Ant passes it. JUnit's `AssertionFailedError` is a
  Java `Error`, which the tests' `catch (Exception ex)` does not catch; each such catch gets
  `when (!(ex is AssertionFailedError))` (`xsd11tests/xt11_catch.py`), so a failed assertion fails
  the test as in Java instead of running the catch block.
- The XML Schema 1.1 branch's own tests (`tests/scd`, `tests/schema/override`) are drafted and
  maintained by hand like the other Xerces tests. The scd classes are not run by Ant (no class
  name ends in `Test`): the two programs (`HasDefaultNamespace`, `HasTargetNamespace`: `main` →
  `RunMain`) are run by `Scd/ScdProgramsTest`, which compares their output with the Java output
  (`Oracle/Scd`, `tools/oracle/xsd11/scd-oracle.sh`), and `NoTargetNamespace.testResolveString`,
  which fails in Java, checks that it fails at the same assertion.
- Classpath resources (`getClass().getResource(...)`) are the files under the test output's
  `tests/…` folder (the Java test classpath root is `tests`): build the path from
  `TestContext.CurrentContext.TestDirectory` and pass `new Uri(path).AbsoluteUri` where Java passes
  `url.toExternalForm()` (`schema/annotations/TestCase.GetResourceURL`, which takes the package
  folder from the test class's namespace, as Java does from its package: `tests/schema/override`
  for the override tests).

---

## 7. Workflow per file
1. Translate with these rules, keeping member order and structure identical to the Java file.
2. Build. No new warnings except CS0618 (obsolete use) where the Java code used deprecated APIs.
3. Search the file for the usual bugs: `Substring(`, `IndexOf(` with strings, `== -1` after
   bulk reads, `ToString()` on numbers without a culture, switch fall-through.
4. Record any deviation in §2.2 and mark it with `// PORT:` in the code.

---

## 8. Tools, analyzers and build rules

- **Converter** `tools/port/j2cs.py` does the first mechanical pass (§2–§4 rules it can apply
  by name). It does not know types, so check: getter/setter call sites (§2.1), inner-class outer
  references (§3.1), `Vector`/`Hashtable` method calls, and `Number`/`ClassLoader` types. Never
  re-run it over files that have been hand-edited.
- **Converter rules for generated Java** (the engine's CUP parser and JFlex lexer, and the CUP
  runtime): `$` in identifiers becomes `_` (`CUP$XPathCup$actions` → `CUP_XPathCup_actions`); octal
  escapes in literals become `\uXXXX` (`\0` stays); only `getX`/`isX` with an upper-case letter
  after the prefix become properties (`get_documents()` stays a method); `new foo(` keeps a
  lower-case type name (`virtual_parse_stack`). None of these occur in Xerces, whose output is
  unchanged.
- **Converter rules added for the XPath2 engine** (Xerces still regenerates byte-identical):
  an imported type hidden by a type of the same simple name in the file's own package or an
  ancestor package (C# looks there before `using` directives) is written fully qualified with
  `global::` (the engine's `XSConstants` vs Xerces', `internal.Normalizer` vs the ICU shim);
  `new String("literal")` → the literal; `s.string()`/`s.namespace()` → `s.String()`/`s.Namespace()`;
  an unqualified `hashCode()` → `GetHashCode()`; `assert (c);` is recognised as a statement; Java
  names with `@` keyword segments are accepted in qualified names; a mapped type name followed
  by `(` that is not after `new` is a method (`error(` stays `Error(`, not `Exception(`).
  Phase E: `assert` → Compat `JavaAssert.Assert` (conditional, off as in Java) instead of
  `Debug.Assert`; `x.concat(y)` → `string.Concat(x, y)` only when the Java file does not declare
  `x` with a type other than `String` (the parsed file keeps its masked source for this lookup).
  Phase F: a `/*****` banner before `package` is the licence header, not a Javadoc (the engine's EPL
  headers had been dropped; every engine file now keeps its header, §1.3); `BigInteger.` split from
  `valueOf(` across lines; `new String()` → `""`; a `.OpenStream(` call brings in the Compat `using`;
  the xpath20 test packages and the JUnit/XMLUnit/OSGi stand-ins map as in §1.1;
  `xpath2/raw-generics.txt` holds the tests' raw-collection hints.
- **`fix_compile.py` rules added for the XPath2 engine:** `IDictionary.ContainsKey` → `Contains`;
  `ToIterator()` on a type that declares a Java `iterator()` → `Iterator()`; `double?`/`float?`
  `IntValue`/`LongValue` → `.Value.ToJavaInt()`/`.ToJavaLong()`; `new double?(string)` →
  `JavaDouble.Parse` (and `float?`); `new string(sbyte[])` → `JavaString.NewString`; a
  `map.remove(k) == null` test (CS0019 on `void`) → `JavaRemove`.
- **Raw-generics hints** `tools/port/xerces/raw-generics.txt`: per-Java-file source replacements
  applied before parsing (`path ||| old ||| new`), for Java code that mixes raw and generic
  collections in ways C# rejects (a raw `Vector` assigned to a `Vector<T>`, a `List` field that is
  really `List<Node>`). The converter warns about a hint that no longer matches, so an upstream
  change shows up. Rebuild the index after changing it.
- **Analyzers:** `.editorconfig` raises CA1304/CA1305/CA1307/CA1309/CA1310 (culture and ordinal
  string rules) to warnings, and the build must have 0 warnings. `tools/port/fix_analyzers.py`
  reads `dotnet build` output and applies the ordinal/invariant fixes of §4.1–§4.2, removes unused
  catch variables (CS0168), adds `new` for CS0108, makes `protected` members of sealed classes
  `internal` (CS0628), rethrows with `throw;` (CA2200), passes `CultureInfo.CurrentCulture` to
  `ResourceBundle.GetBundle(name)` (CA1304; Java's default locale) and wraps fields that are
  assigned but never read, or never assigned, in `#pragma warning disable CS0414`/`CS0649`:
  `dotnet build <project> 2>&1 | python fix_analyzers.py`. Java-faithful code that C# warns about
  (unreachable code CS0162, unused locals CS0219, self-assignment CS1717, sign-extended `|`
  CS0675) gets a per-line `#pragma warning disable/restore` with a `PORT` reason; `x != x` on a
  double (CS1718) becomes `double.IsNaN(x)`. In a `net48;net8.0` project, CA1307 on `IndexOf('c')`
  becomes `IndexOf("c", StringComparison.Ordinal)` (net48 has no `IndexOf(char, StringComparison)`).
  The pipeline runs it twice, as one fix can uncover another warning.
- **Nullable reference types:** `Directory.Build.props` keeps `<Nullable>disable</Nullable>`;
  `LiquidTechnologies.Xerces.Apis`, `LiquidTechnologies.Xerces.Compat` and
  `LiquidTechnologies.Xerces.SystemXml` turn it on in their own `.csproj` and must build with 0
  nullable warnings. The converted `LiquidTechnologies.Xerces` stays oblivious for now (Phase 2).
  Rules:
  - Annotate from the spec, not from the implementation: a DOM/SAX/StAX/JAXP member that may return
    or accept `null` is `T?` (`Node.ParentNode`, `Attributes.GetValue`, `NamespaceContext.GetPrefix`,
    `SAXException.Message`). Java collections may hold `null`, so raw elements, keys and values
    in Compat are `object?` (`Iterator.Next()`, `Enumeration.NextElement()`, `AbstractMap.Get`).
  - Keep Java behaviour: where Java would throw a `NullPointerException`, write `!` rather than a new
    null check (`parent!.Parse(input)`, `qAtts.GetName(i)!.Intern()`).
  - A field set by a `Setup()`/`Reset()` method that every constructor calls is declared
    non-nullable with `= null!; // PORT: set by Setup(), called from the constructors`.
  - netstandard2.0 has no `NotNullWhen`/`MaybeNull` attributes and no polyfills are added
    (`InternalsVisibleTo` to the net8.0 tests would make them ambiguous), and
    `string.IsNullOrEmpty` does not tell the compiler the string is non-null: write
    `s == null || s.Length == 0` where the flow matters.
- **CS0618** (use of `[Obsolete]` members) is suppressed in the library projects: the libraries
  implement and use the deprecated SAX1/DOM APIs they define, as Xerces-J does.
- `private const bool DEBUG = false;` guards → `private static readonly bool DEBUG = false;` (avoids
  CS0162 unreachable-code warnings while keeping the code).
- Labeled `break L;` / `continue L;` → `goto L_break;` / `goto L_continue;` with the labels
  placed after the loop / at the end of its body (the converter does this).
- **Compile fixer** `tools/port/fix_compile.py` reads `dotnet build` output and fixes the
  errors that need type information the converter lacks: array `length` → `Length`;
  `Hashtable`/`IDictionary` `Get`/`Put`/`Elements`/`KeySet`; `ArrayList`/`IList`/`List<T>`
  `Get`/`ElementAt`/`Set`/`SetElementAt`/`InsertElementAt`/`Elements`/`RemoveElement`/`AddAll`/
  `CopyInto`; `Keys()`/`Values()`; generic `new List<T>`/`Dictionary` assigned to a raw field;
  outer-member access in inner classes (CS0038/CS0120 → `outer.`); `Read()` with arguments on a
  stream → `ReadByte()`; shadowing locals (CS0136, renamed `name1`); private members used from the
  outer class (CS0122 → `internal`; among overloads, or a nested type and its constructor, the one
  whose parameter types match the message) and private nested types used by wider members (CS0050–52);
  switch fall-out/fall-through (CS8070 `break;`, CS0163 `goto case`); unreachable `catch` clauses
  (CS0160, removed with a `PORT` comment when the covering clause is `catch (Exception)`, otherwise moved ahead of it); `bool?` compared with `==` (CS0019 →
  `true.Equals(x)`); `List.remove(int)` (CS1503 → `RemoveAt`/`JavaRemoveAt`); `r.P = v` on a type
  without property `P` → `r.SetP(v)`, and the reverse `r.SetP(v)` → `r.P = v` (or `r.IsP = v`
  for an `isP()`/`setP()` pair); getter statements (CS0201 → `_ = r.P;`); a class-qualified
  inherited interface constant (CS0117 → `<Interface>Constants.NAME`, §3.2); Java's implicit
  narrowing in compound assignments and casts (CS0266/CS0221 → `unchecked((T)(…))`); inner-class
  constructors (CS7036/CS1729 → the outer `this` passed first); a local hiding a field (CS0844 →
  `this.X`); an indexer on a class with `charAt`/`elementAt` (CS0021); a static getter used as a
  property (CS0117 → `X.GetY()`); `c.newInstance()` → `JavaClass.NewInstance(c)`; an override of a
  `protected internal` library member in another assembly, the samples (CS0507 → `protected`).
  Run it until it fixes nothing (the pipeline runs it six times: declaration errors hide body
  errors). It reads a type's members from the `.cs` file named after it; where two types share a
  short name (`dom.TextImpl`, `impl.xs.opti.TextImpl`), the one in the fixed file's folder wins,
  then one whose namespace the file imports.
- **Pipeline per phase.** Files that need judgement are not hand-edited after conversion: the
  fixes are kept as small Python scripts (exact before/after text against the converter output)
  so the whole phase can be re-generated after a converter fix. Order: `j2cs.py convert` →
  hand-fix scripts → build + `fix_compile.py` (repeat) → build + `fix_analyzers.py` → build.
  `tools/port/xerces/pipeline.sh [phases]` (see [tools/port/README.md](../tools/port/README.md)) regenerates every phase's files and replays each
  phase's scripts (`tools/port/xerces/phaseN/pN_*.py`) in order; files containing
  `PORT-HANDWRITTEN` are never deleted. `tools/port/xerces/samples.sh` does the same for the samples
  (`lists/samples-*.txt`, hand fixes in `samples/ps_*.py`); it converts with an index that also holds the
  samples (`ClaudeTemp/samples-index.json`: the library index plus the sample sources), because
  samples extend other samples (`xni.UpperCaseFilter : PassThroughFilter`). `tools/port/deps.py` computes a phase's
  file list as the dependency closure of its seed classes.
- **XPath 2.0 sample.** `tools/port/xpath2/sample.sh` converts the `xpath2client` sample
  (`sample-scope.txt`, `lists/sample.txt`) into `samples/LiquidTechnologies.XPath2.Samples` with the
  hand fixes `sample/xS_*.py` (`DOC_BASE_PATH`, upstream's Eclipse workspace, becomes the program's
  folder). `tools/oracle/xpath2/xpath2client-oracle.sh` runs the Java sample (its data path pointed the
  same way) into `Oracle/Java-xpath2client.txt`, and `XPath2ClientSampleTest` compares the converted
  sample's output with it.
- **Sample oracle.** `tools/oracle/sample-oracle.sh` runs a Xerces-J sample (`sax.DocumentTracer`,
  or the one named in `sample.txt`) on the files in `Oracle/<folder>/files.txt` with the
  configuration in `configuration.txt` and the sample options in `args.txt`, and stores standard
  output, then `#stderr` and standard error (warnings and `ErrorHandler` messages);
  `SampleOracleTest` runs the ported sample and compares every line. Folders: `SaxTracer`
  (non-validating), `SaxTracerValidating` (`XML11DTDConfiguration`, `-v`), `DomWriter` and
  `DomWriterCanonical` (`dom.Writer` with `XML11Configuration`, plain and `-c`), `SaxTracerSchema`
  and `DomWriterSchema` (`XML11Configuration`, `-v -s -f`: DTD and XML Schema validation with full
  schema checking), `JaxpTypeInfoWriter` (`jaxp.TypeInfoWriter -a data/personal.xsd -i`: the
  JAXP validator's type information), `SaxTracerXInclude` (`-xi` with
  `XIncludeAwareParserConfiguration` over `tests/xinclude/tests`; an XInclude resource error whose
  reason is the platform's file-not-found text is written as `Reason: <file not found>`), and from
  Phase 9 one folder per remaining file-based sample: `DomDOM3`, `DomAddLines`, `DomElementPrinter`,
  `DomGetElementsByTagName` (`-e person -a id`), `XniTracer` (`xni.DocumentTracer` over the
  `SaxTracer` files), `XniPSVIWriter` (`xni.Writer -p xni.parser.PSVIConfiguration`), `XniCSV`
  (`xni.DocumentTracer -p xni.parser.CSVConfiguration` over `TestFiles/port/sample.csv`, an input
  Xerces-J has no file for), `XsQueryXS` and `SimpleTypeUsage` (a built-in type name in place of the
  file), and from XSD 1.1 Phase 7 `JaxpTypeInfoWriter11` (`jaxp.TypeInfoWriter -xsd11` over
  `xsd11-data/test1.xsd`, with `TestFiles/port/xsd11-assert-err.xml` failing both assertions) and
  `XsXSSerializer` (`xs.XSSerializer -version 1.1` over 1.0 and 1.1 schemas), and the type
  permutation schemas `TestFiles/port/type-permutations*.xsd` (hand-written: every way of defining
  a simple or complex type, each with a valid and an all-invalid instance) under
  `jaxp.TypeInfoWriter -f`: `JaxpTypeInfoWriterTypes` (XSD 1.0), `JaxpTypeInfoWriterTypesAs11` (the
  same schema with `-xsd11`) and `JaxpTypeInfoWriterTypes11` (the 1.1-only schema). Normalised: line
  ends (LF), the locator's identity hash, the file URI of the test files, an I/O failure's message
  and stack trace (`error: Parse error occurred`), and the order of errors reported at one location
  (they come from iterating a Java `HashSet`, e.g. missing IDREF targets, whose order Java leaves
  unspecified).
- **Java oracle.** `tools/oracle/XercesOracle.java` runs against the Xerces-J build and writes
  expected results to `tests/LiquidTechnologies.Xerces.Tests/Oracle/*.txt` (all XMLChar classes,
  name checks, URI parsing and RFC 3986 resolution, `EncodingMap`, every message bundle key raw and
  formatted). `XercesOracleTest` compares the port line by line. Extend it when a phase ports code
  whose behaviour the Xerces-J tests do not cover well. Build and run:
  `javac -cp <xerces-j>/build/classes -d <tmp> XercesOracle.java`, then
  `java -cp "<xerces-j>/build/classes;<tmp>" XercesOracle <outdir>`.
- **Test analyzers:** the test project suppresses the NUnit analyzer's "use the constraint model"
  suggestions (NUnit2002–2006, NUnit2015, NUnit2031) and its argument-order check (NUnit2007),
  because ported tests keep `ClassicAssert` and Java's argument order (§6), and CS0618, because they
  use the deprecated serializer API as Xerces-J does. `fix_analyzers.py` also runs on the test
  project's build output.
