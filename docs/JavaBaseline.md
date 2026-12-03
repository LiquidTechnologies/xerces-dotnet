# Java test baseline

This is the acceptance target for the .NET port: every test listed here must pass in the .NET
test project.

Source: Xerces-J 2.12.3, commit `d1046958cf0d689878601da2cbd1ac42b023a7c2` (upstream `main`,
2026-11-29). Built with Ant 1.10 and Temurin JDK 25 (`-Djavac.source=1.8 -Djavac.target=1.8`) on
Windows 11, 2026-12-03.

## Summary

| Item | Result |
|---|---|
| JUnit classes (via `ant test`) | 83 classes, 405 tests: 0 failures, 0 errors |
| `jaxp.JAXPSecureProcessingTest` (excluded from `ant test` because it mutates system properties; run on its own) | 38 tests: all pass |
| Smoke tests: `sax.Counter`, `sax.Writer`, `dom.Counter`, `dom.Writer` on `data/personal.xml` | pass |
| `thread.Test` (`-dom` and SAX, 20 threads, 10 s, `data/personal-schema.xml`) | pass |
| **Total** | **84 JUnit classes, 443 tests, all passing** |

Not run: the W3C conformance suites (`get-conftests`/`run-conftests`). They are downloaded
separately and are planned for Phase 11.

## Per-class results

| Test class | Tests |
|---|---|
| `dom.DTest` | 18 |
| `dom.dom3.Test` | 8 |
| `dom.events.Test` | 1 |
| `dom.ids.Test` | 2 |
| `dom.mem.Test` | 1 |
| `dom.range.Test` | 7 |
| `dom.registry.Test` | 2 |
| `dom.rename.Test` | 2 |
| `dom.serialization.Test` | 1 |
| `dom.traversal.BasicTest` | 10 |
| `dom.traversal.ComplexTest` | 10 |
| `jaxp.JAXPSpecTest` | 6 |
| `jaxp.PropertyTest` | 3 |
| `jaxp.ValidatorDoctypeTest` | 7 |
| `org.apache.html.dom.HTMLDOMImplementationTest` | 2 |
| `org.apache.html.dom.HTMLFormElementTest` | 3 |
| `org.apache.xerces.dom.DOMNormalizerTest` | 3 |
| `org.apache.xerces.dom.DeepNodeListTest` | 3 |
| `org.apache.xerces.dom.ReadOnlyDOMTest` | 3 |
| `org.apache.xerces.dom.range.RangeComparisonTest` | 4 |
| `org.apache.xerces.dom.serialize.DocumentTypeSerializationTest` | 3 |
| `org.apache.xerces.dom.serialize.NamespaceSerializationTest` | 1 |
| `org.apache.xerces.dom.serialize.PreRootSerializationTest` | 8 |
| `org.apache.xerces.dom.serialize.SerializeDOMInTest` | 1 |
| `org.apache.xerces.dom.serialize.SerializeDOMOutTest` | 1 |
| `org.apache.xerces.dom.serialize.XmlnsSerializationTest` | 1 |
| `org.apache.xerces.dom.treewalker.TreeWalkerFirstChildTest` | 1 |
| `org.apache.xerces.impl.dtd.CachedDTDEntityTest` | 4 |
| `org.apache.xerces.impl.dtd.DTDContentModelDepthTest` | 1 |
| `org.apache.xerces.impl.dv.xs.DateDVTest` | 1 |
| `org.apache.xerces.impl.io.UTF16ReaderTest` | 2 |
| `org.apache.xerces.impl.io.UTF8ReaderTest` | 7 |
| `org.apache.xerces.impl.xpath.regex.RegexParserDepthTest` | 1 |
| `org.apache.xerces.impl.xpath.regex.RegularExpressionContextTest` | 3 |
| `org.apache.xerces.impl.xs.XSDAbstractParticleTraverserDepthTest` | 3 |
| `org.apache.xerces.impl.xs.identity.IDConstraintTest` | 27 |
| `org.apache.xerces.impl.xs.identity.IdentityConstraintRestrictionTest` | 4 |
| `org.apache.xerces.jaxp.datatype.XMLGregorianCalendarTest` | 8 |
| `org.apache.xerces.jaxp.validation.SoftReferenceGrammarPoolTest` | 2 |
| `org.apache.xerces.jaxp.validation.ValidatorNamespaceTest` | 2 |
| `org.apache.xerces.parsers.CDATABufferingTest` | 1 |
| `org.apache.xerces.util.ContextClassLoaderTest` | 2 |
| `org.apache.xerces.util.DOMUtilTest` | 2 |
| `org.apache.xerces.util.URITest` | 9 |
| `org.apache.xerces.xinclude.XIncludeDepthTest` | 4 |
| `org.apache.xml.serialize.BaseMarkupSerializerTest` | 1 |
| `org.apache.xml.serialize.CDATASerializationTest` | 1 |
| `org.apache.xml.serialize.DuplicateNamespaceDeclarationsTest` | 2 |
| `org.apache.xml.serialize.HTMLSerializerTest` | 3 |
| `org.apache.xml.serialize.IgnorableWhitespaceSerializationTest` | 1 |
| `org.apache.xml.serialize.XMLSerializerTest` | 2 |
| `schema.Test` | 1 |
| `schema.annotations.XSAttributeAnnotationsTest` | 8 |
| `schema.annotations.XSAttributeGroupAnnotationsTest` | 9 |
| `schema.annotations.XSAttributeUseAnnotationsTest` | 6 |
| `schema.annotations.XSElementAnnotationsTest` | 7 |
| `schema.annotations.XSFacetAnnotationsTest` | 16 |
| `schema.annotations.XSModelGroupAnnotationsTest` | 9 |
| `schema.annotations.XSModelGroupDefinitionAnnotationsTest` | 5 |
| `schema.annotations.XSNotationAnnotationsTest` | 5 |
| `schema.annotations.XSParticleAnnotationsTest` | 7 |
| `schema.annotations.XSWildcardAnnotationsTest` | 7 |
| `schema.config.BasicTest` | 2 |
| `schema.config.FeaturePropagationTest` | 7 |
| `schema.config.FixedAttrTest` | 1 |
| `schema.config.IdIdrefCheckingTest` | 3 |
| `schema.config.IdentityConstraintCheckingTest` | 3 |
| `schema.config.IgnoreXSIType_A_A_Test` | 6 |
| `schema.config.IgnoreXSIType_A_C_Test` | 6 |
| `schema.config.IgnoreXSIType_C_AC_Test` | 6 |
| `schema.config.IgnoreXSIType_C_A_Test` | 6 |
| `schema.config.IgnoreXSIType_C_CA_Test` | 6 |
| `schema.config.IgnoreXSIType_C_C_Test` | 6 |
| `schema.config.RootSimpleTypeDefinitionTest` | 2 |
| `schema.config.RootTypeDefinitionTest` | 10 |
| `schema.config.SurrogatePairLengthTest` | 1 |
| `schema.config.UnparsedEntityCheckingTest` | 6 |
| `schema.config.UseGrammarPoolOnly_False_Test` | 1 |
| `schema.config.UseGrammarPoolOnly_True_Test` | 1 |
| `xinclude.MalformedXPointerTest` | 4 |
| `xinclude.Test` | 41 |
| `xinclude.XIncludeCycleTest` | 1 |
| `xinclude.XPointerIncludeCycleTest` | 1 |
| `jaxp.JAXPSecureProcessingTest` | 38 |
