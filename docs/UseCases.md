# Xerces use cases

The main things people do with Xerces, and how each is done with the port. For each use case: what
it is for, how it is used, and its touch points (the classes, features and properties, and
handlers). Namespaces follow the port's mapping: `org.apache.xerces.*` →
`LiquidTechnologies.Xerces.*`; `org.w3c`, `org.xml`, `javax.xml` → `LiquidTechnologies.Xerces.Apis.*`.

The JAXP route (factories) and the native Xerces route (`Parsers.SAXParser`, `Parsers.DOMParser`)
reach the same parser. JAXP is portable and simpler; the native parsers take any Xerces feature or
property. The `LiquidTechnologies.Xerces.SystemXml` assembly adds .NET-shaped entry points
(`XercesXmlReader`, `XmlDocumentConverter`, `XmlResolver` adapters, StAX).

## The .NET helpers, by use case

`LiquidTechnologies.Xerces.SystemXml` has hand-written helpers that put a .NET face on each use case.
They take .NET inputs (`Stream`, `TextReader`, `XmlReader`, `XmlDocument`, `Uri`, `FileInfo`, a
path), resolve external resources with an `XmlResolver`, and report errors as .NET exceptions and
events. `samples/LiquidTechnologies.Xerces.Examples` has a short example of each (run all, or one by
number).

| # | Use case | Helper | Example |
|---|---|---|---|
| 1 | SAX parsing | `XercesSax.Parse` | `01_Sax.cs` |
| 2 | DOM parsing and serialization | `XercesDom.Load`/`Save`, `ToXmlString()`, `ToXmlDocument()` | `02_Dom.cs` |
| 3 | DTD validation | `XercesXmlReaderSettings.DtdValidation` + `ValidationEventHandler` | `03_DtdValidation.cs` |
| 4 | XML Schema 1.0 validation | `XercesSchemaSet.Add`/`Validate` → `XercesValidationResult` | `04_Xsd10Validation.cs` |
| 5 | XML Schema 1.1 validation | `new XercesSchemaSet(XercesSchemaVersion.Xsd11)` | `05_Xsd11Validation.cs` |
| 6 | Schema loading and XSModel | `XercesSchemaSet.Model`, `XSModelExtensions` | `06_SchemaModel.cs` |
| 7 | PSVI and type information | `XercesXmlReader.ElementPsvi`/`AttributePsvi` | `07_Psvi.cs` |
| 8 | Grammar caching | a compiled `XercesSchemaSet` (thread-safe); `XercesXmlReaderSettings.SchemaSet` | `08_GrammarCaching.cs` |
| 9 | XInclude | `XercesXmlReaderSettings.XIncludeAware` | `09_XInclude.cs` |
| 10 | Entity resolution and catalogs | `XmlResolver` on the settings and on `XercesSchemaSet` | `10_EntityResolution.cs` |
| 11 | Error handling | `XmlException`, `XercesValidationError`, `XercesSchemaException`, `SAXParseException.ToXmlException()` | `11_ErrorHandling.cs` |
| 12 | Secure processing and limits | `SecureProcessing`, `EntityExpansionLimit`, `MaxOccurNodeLimit`, `DtdProcessing` | `12_SecureProcessing.cs` |
| 13 | XPath 2.0 evaluation | `XercesXPath2Expression.Compile`/`Evaluate` | `13_XPath2.cs` |
| 14 | System.Xml interop | `XercesXmlReader`, `XercesSchemaSet.Validate(XmlReader)` | `14_SystemXml.cs` |

The sections below describe the Xerces API underneath: what the helpers do for you, and what to use
when a helper does not cover a case.

## The Xerces API

Feature and property IDs are strings: `http://xml.org/sax/features/...` (SAX standard) and
`http://apache.org/xml/features/...`, `http://apache.org/xml/properties/...` (Xerces). The constants
are in `LiquidTechnologies.Xerces.Impl.Constants` (prefix plus suffix) and
`LiquidTechnologies.Xerces.Apis.Javax.Xml.XMLConstants`.

## 1. SAX parsing

Streaming, event-based reading: the parser calls a handler for each start tag, end tag and run of
text. Low memory; the caller keeps whatever state it needs.

- **Use:** `SAXParserFactory.NewInstance()`, set `IsNamespaceAware = true`, `NewSAXParser()`, then
  `Parse(InputSource, DefaultHandler)`. Or `new Parsers.SAXParser()` (an `XMLReader`), set
  `ContentHandler`/`ErrorHandler`, `Parse(InputSource)`.
- **Touch points:** `Javax.Xml.Parsers.SAXParserFactory`/`SAXParser`; `Org.Xml.Sax.XMLReader`,
  `ContentHandler`, `ErrorHandler`, `EntityResolver`, `Helpers.DefaultHandler`, `Attributes`,
  `Locator`; `Ext.LexicalHandler`, `DeclHandler` (properties `http://xml.org/sax/properties/lexical-handler`,
  `.../declaration-handler`); `InputSource` (system id, `Stream` or `TextReader`).
- **Features:** `http://xml.org/sax/features/namespaces`, `.../namespace-prefixes`,
  `.../validation`, `.../external-general-entities`.
- **Samples:** `sax.Counter`, `sax.DocumentTracer`, `sax.Writer`.

## 2. DOM parsing and serialization

Read a document into a tree, change it, write it back.

- **Use:** `DocumentBuilderFactory.NewInstance()`, `IsNamespaceAware = true`,
  `NewDocumentBuilder().Parse(InputSource)` → `Document`. Or DOM Level 3 Load and Save:
  `DOMImplementationRegistry.NewInstance().GetDOMImplementation("LS")` cast to
  `DOMImplementationLS`; `CreateLSParser(...)`, `CreateLSSerializer()`; serializer options through
  `DomConfig.SetParameter("format-pretty-print", true)` etc.; output through `LSOutput`
  (`ByteStream`/`CharacterStream`/`SystemId`) or `WriteToString`.
- **Touch points:** `Org.W3c.Dom.Document`, `Element`, `Node`; `Org.W3c.Dom.Ls.LSParser`,
  `LSSerializer`, `LSInput`, `LSOutput`, `DOMConfiguration`; `Xerces.Parsers.DOMParser`;
  `Xerces.Dom.DocumentImpl`. `SystemXml.XmlDocumentConverter` copies to and from `XmlDocument`.
- **DOMConfiguration parameters:** `format-pretty-print`, `xml-declaration`,
  `namespaces`, `comments`, `cdata-sections`, `entities`, `validate`, `schema-type`,
  `schema-location`, `error-handler`, `resource-resolver`.
- **Samples:** `dom.Counter`, `dom.Writer`, `dom.DOM3`, `dom.DOMGenerate`.

## 3. DTD validation

Check a document against its `<!DOCTYPE>` grammar.

- **Use:** `DocumentBuilderFactory.IsValidating = true` (or SAX feature
  `http://xml.org/sax/features/validation`) and an `ErrorHandler`: validity errors go to
  `ErrorHandler.Error` and do not stop the parse. With no handler, JAXP prints them to the console.
- **Touch points:** `ErrorHandler`, `SAXParseException`; features
  `http://apache.org/xml/features/validation/dynamic` (validate only when a DTD is present),
  `.../nonvalidating/load-external-dtd`; `XMLGrammarPreparser` with `XML_DTD` to preparse a DTD.

## 4. XML Schema 1.0 validation

Check a document against an XSD.

- **Use (JAXP):** `new XMLSchemaFactory().NewSchema(Source)` (or
  `SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI)`); `schema.NewValidator()`;
  `validator.Validate(Source)`. The first error throws `SAXParseException` unless an
  `ErrorHandler` is set. `Schema` is thread-safe and reusable; `Validator` is not.
  `DocumentBuilderFactory.Schema`/`SAXParserFactory.Schema` validate while parsing.
- **Use (native):** features `http://xml.org/sax/features/validation` and
  `http://apache.org/xml/features/validation/schema`; schemas from `xsi:schemaLocation` or the
  properties `http://apache.org/xml/properties/schema/external-schemaLocation` /
  `.../external-noNamespaceSchemaLocation`.
- **Touch points:** `Javax.Xml.Validation.SchemaFactory`, `Schema`, `Validator`, `ValidatorHandler`;
  `Javax.Xml.Transform.Stream.StreamSource`, `Dom.DOMSource`, `Sax.SAXSource`;
  `SystemXml.Stax.XmlReaderSource`; `XercesXmlReaderSettings.Schema`. Feature
  `http://apache.org/xml/features/validation/schema-full-checking`.

## 5. XML Schema 1.1 validation

XSD 1.1 adds assertions (`xs:assert`, XPath 2.0), conditional type assignment (`xs:alternative`),
open content, `xs:override`, `xs:error`, `vc:minVersion` and more.

- **Use:** `new XMLSchema11Factory()` or
  `SchemaFactory.NewInstance("http://www.w3.org/XML/XMLSchema/v1.1")`, then as XSD 1.0. Native
  parsers: property `http://apache.org/xml/properties/validation/schema/version` =
  `http://www.w3.org/XML/XMLSchema/v1.1`. `XercesXmlReaderSettings.SchemaVersion = Xsd11`.
- **Touch points:** as XSD 1.0; `ElementPSVI.FailedAssertions`, `ElementPSVI.TypeAlternative`;
  feature `http://apache.org/xml/features/validation/cta-full-xpath-checking`. Errors such as
  `cvc-assertion` arrive like any other validity error.

## 6. Schema loading and XSModel inspection

Read a schema as a component model: element and type declarations, facets, particles, annotations.
Used by code generators and schema tools.

- **Use:** `DOMImplementationRegistry.NewInstance().GetDOMImplementation("XS-Loader")` cast to
  `XSImplementation` (or `new XSImplementationImpl()`); `CreateXSLoader(null)`;
  `LoadURI(string)`, `Load(LSInput)`, `LoadURIList`. Then
  `XSModel.GetComponents(XSConstants.ELEMENT_DECLARATION)` and friends. A grammar from
  `XMLGrammarPreparser` (`XSGrammar.ToXSModel()`) gives the same model.
- **Touch points:** `Xerces.Xs.XSModel`, `XSNamedMap`, `XSObjectList`, `XSElementDeclaration`,
  `XSComplexTypeDefinition`, `XSSimpleTypeDefinition`, `XSParticle`, `XSModelGroup`,
  `XSConstants`/`XSTypeDefinitionConstants` (`short` component kinds);
  `XSLoader.Config` (`DOMConfiguration`: `error-handler`, `resource-resolver`, `validate`).
- **Samples:** `xs.QueryXS`, `xs.XSSerializer`.

## 7. PSVI and type information

After validation, ask what type each element and attribute was validated as, its normalized and
typed value, defaults applied and validity.

- **Use:** SAX: cast the parser to `PSVIProvider` and read `ElementPSVI`/call `GetAttributePSVI(i)`
  in the handler. DOM: set `http://apache.org/xml/properties/dom/document-class-name` to
  `org.apache.xerces.dom.PSVIDocumentImpl` and cast nodes to `ElementPSVI`/`AttributePSVI`; or use
  DOM Level 3 `Element.SchemaTypeInfo` (`TypeInfo`). JAXP: `ValidatorHandler.TypeInfoProvider`.
  `XercesXmlReader.ElementPsvi`/`AttributePsvi`.
- **Touch points:** `Xerces.Xs.ElementPSVI`, `AttributePSVI`, `ItemPSVI` (`Validity`,
  `ValidationAttempted`, `TypeDefinition`, `MemberTypeDefinition`, `SchemaValue`, `ErrorCodes`,
  `IsSchemaSpecified` and `SchemaDefault` for values filled in from a schema `default` or `fixed`),
  `XSValue`; `Org.W3c.Dom.TypeInfo`; feature `http://apache.org/xml/features/validation/schema/augment-psvi`.
- **Samples:** `jaxp.TypeInfoWriter`, `xni.PSVIWriter`.

## 8. Grammar caching and pools

Parse a schema or DTD once and reuse it for many documents.

- **Use:** JAXP: one `Schema`, many `Validator`s (the `Schema` holds a read-only grammar pool).
  Native: `XMLGrammarPreparser` with `RegisterPreparser(XMLGrammarDescriptionConstants.XML_SCHEMA, null)`,
  `GrammarPool = new XMLGrammarPoolImpl()`, `PreparseGrammar(type, XMLInputSource)`; then set the
  pool on parsers with property `http://apache.org/xml/properties/internal/grammar-pool`, and
  `LockPool()` to stop later documents adding grammars. `XMLGrammarCachingConfiguration` and
  `CachingParserPool` cache automatically.
- **Touch points:** `Xerces.Xni.Grammars.XMLGrammarPool`, `Grammar`, `XSGrammar`;
  `Xerces.Util.XMLGrammarPoolImpl`; `Xerces.Parsers.XMLGrammarPreparser`;
  `Xerces.Xni.Parser.XMLInputSource`.
- **Samples:** `xni.XMLGrammarBuilder`.

## 9. XInclude

Merge `xi:include`d documents (or text) into the including document.

- **Use:** `DocumentBuilderFactory.IsXIncludeAware = true` (and `IsNamespaceAware = true`), or
  feature `http://apache.org/xml/features/xinclude` on the native parsers.
  `XercesXmlReaderSettings.XIncludeAware`. `href`s resolve against the document's base URI, so
  a document read from a stream needs a system id.
- **Touch points:** features `http://apache.org/xml/features/xinclude/fixup-base-uris`,
  `.../fixup-language`; `XIncludeAwareParserConfiguration`; `xpointer` attributes
  (`element()` scheme) via `XPointerParserConfiguration`.

## 10. Entity resolution and catalogs

Supply external DTDs, entities and schema documents from somewhere other than their system id:
local copies, embedded resources, a cache, or nowhere (to block network access).

- **Use:** SAX `EntityResolver`/`EntityResolver2` (`DocumentBuilder.SetEntityResolver`,
  `XMLReader.EntityResolver`); XNI `XMLEntityResolver` (property
  `http://apache.org/xml/properties/internal/entity-resolver`, `XMLGrammarPreparser.EntityResolver`);
  DOM LS and JAXP validation `LSResourceResolver` (`SchemaFactory.ResourceResolver`,
  `Validator.ResourceResolver`, DOM parameter `resource-resolver`). `SystemXml.XmlResolverEntityResolver`
  makes an `XmlResolver` an `XMLEntityResolver`/`LSResourceResolver`;
  `XercesXmlReaderSettings.XmlResolver` takes one directly.
- **Catalogs:** Xerces-J's `XMLCatalogResolver` depends on the Apache xml-commons resolver and is
  not in the port. Map public/system ids with an `XmlResolver` (for example .NET's
  `XmlPreloadedResolver`) or a custom resolver.

## 11. Error handling

Tell well-formedness errors (fatal) from validity errors (recoverable) and warnings, with
locations.

- **Use:** implement `ErrorHandler` (`Warning`, `Error`, `FatalError` with `SAXParseException`:
  `Message`, `LineNumber`, `ColumnNumber`, `SystemId`). A fatal error throws `SAXParseException`
  from `Parse`; JAXP's default handler also prints `[Fatal Error] ...` to the console. DOM LS uses
  `DOMErrorHandler`/`DOMError`; XNI `XMLErrorHandler` gets the error domain and key
  (`cvc-complex-type.2.4.a`). `XercesXmlReader` maps to `XmlException` and
  `XmlSchemaValidationException`, with `XercesValidationEventArgs.Key`.
- **Touch points:** `Org.Xml.Sax.ErrorHandler`, `SAXException`, `SAXParseException`;
  `Org.W3c.Dom.DOMErrorHandler`; `Xerces.Xni.Parser.XMLErrorHandler`, `XMLParseException`;
  feature `http://apache.org/xml/features/continue-after-fatal-error`; property
  `http://apache.org/xml/properties/locale` (message language).

## 12. Secure processing and limits

Parse untrusted input without entity-expansion bombs, huge occurrence counts or network access.

- **Use:** `XMLConstants.FEATURE_SECURE_PROCESSING` on a factory; or property
  `http://apache.org/xml/properties/security-manager` = `new SecurityManager { EntityExpansionLimit = ..., MaxOccurNodeLimit = ... }`;
  feature `http://apache.org/xml/features/disallow-doctype-decl`; turn off
  `http://xml.org/sax/features/external-general-entities`, `.../external-parameter-entities`,
  `http://apache.org/xml/features/nonvalidating/load-external-dtd`; an entity resolver that refuses
  everything. `SecureProcessingConfiguration`/`SecurityConfiguration` preset these.
- **Touch points:** `Xerces.Util.SecurityManager`; `XMLConstants`; the features above.

## 13. XPath 2.0 evaluation

Evaluate XPath 2.0 expressions over a DOM, using the PsychoPath engine that XSD 1.1 assertions use.

- **Use:** load with `XPath2.Processor.XercesLoader`; `DefaultDynamicContext` with namespaces and
  function libraries (`FnFunctionLibrary`, `XSCtrLibrary`); `JFlexCupParser().Parse(expr)`;
  `StaticNameResolver.Check`; `DefaultEvaluator.Evaluate` → `ResultSequence` of `AnyType`
  (`XSInteger`, `XSString`, `NodeType`, ...). Variables via `DynamicContext`.
- **Touch points:** `LiquidTechnologies.XPath2.Processor.*`, `...Internal.Types.*`.
- **Samples:** `LiquidTechnologies.XPath2.Samples` (`XPathClient`).

## 14. System.Xml interop

Use Xerces where .NET code expects `XmlReader` and `XmlDocument`.

- **Use:** `XercesXmlReader.Create(Stream|TextReader|uri, XercesXmlReaderSettings)`;
  `XmlDocumentConverter.ToXmlDocument`/`ToXercesDocument`; `XmlResolverEntityResolver`,
  `EntityResolverXmlResolver`; StAX factories over `XmlReader`/`XmlWriter`; `XmlReaderSource` as a
  JAXP `Source`.
- **Touch points:** `LiquidTechnologies.Xerces.SystemXml`, `...SystemXml.Stax`.
