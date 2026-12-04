/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

import java.io.File;
import java.io.FileOutputStream;
import java.io.OutputStreamWriter;
import java.io.PrintWriter;
import java.util.ArrayList;
import java.util.List;

import javax.xml.transform.Source;
import javax.xml.transform.stream.StreamSource;
import javax.xml.validation.Schema;
import javax.xml.validation.Validator;

import org.apache.xerces.jaxp.validation.XMLSchemaFactory;
import org.apache.xerces.parsers.DOMParser;
import org.apache.xerces.parsers.SAXParser;
import org.w3c.dom.Element;
import org.w3c.dom.Node;
import org.w3c.dom.NodeList;
import org.xml.sax.Attributes;
import org.xml.sax.ErrorHandler;
import org.xml.sax.SAXException;
import org.xml.sax.SAXParseException;
import org.xml.sax.helpers.DefaultHandler;

/**
 * Runs the W3C conformance suites through Xerces-J and writes one line per test result, so the
 * .NET port can be compared with the Java original (tests/LiquidTechnologies.Xerces.Tests/Oracle/
 * Conformance/*.txt, Conformance/ConformanceTest.cs). The results are Xerces-J's, right or wrong:
 * the comparison is for parity, not conformance.
 *
 * Build Xerces-J, then:
 *   javac -cp build/classes;tools/xml-apis.jar ConformanceOracle.java
 *   java -Xss4m -cp .;build/classes;tools/xml-apis.jar ConformanceOracle <suites dir> <out dir> [xml|xsts]
 * (about six minutes; the committed oracle was made with -Xss4m and the default heap, which decide
 * which deeply nested XSTS tests come out as crash).
 * where the suites dir holds xmlts/xmlconf/xmlconf.xml (xmlts20130923.tar.gz) and
 * xsts/xmlschema2006-11-06/suite.xml (xsts-2007-06-20.tar.gz), both from www.w3.org.
 *
 * xmlconf.txt: uri, id, type, mode (nv = non-validating, val = validating), then the result:
 *   errors=N fatal=N, the first problem (W/E/F line:col message) and, for nv, events=count:hash
 *   (String.hashCode of the SAX event stream, adjacent characters merged).
 * xsts.txt: S (schema test) or I (instance test), the test set file, group, test name, expected
 *   validity, errors=N fatal=N and the first problem.
 * Paths below the suites dir are written relative to it.
 */
public class ConformanceOracle {

    /** The outcome of a test that exhausts the stack or heap: the .NET runner does not run it
     *  (a .NET stack overflow ends the process). */
    static final String CRASH = "crash";

    private static String fRoot;

    public static void main(String[] args) throws Exception {
        File root = new File(args[0]).getCanonicalFile();
        fRoot = root.getPath().replace('\\', '/');
        if (!fRoot.endsWith("/")) {
            fRoot += "/";
        }
        File out = new File(args[1]);
        out.mkdirs();
        if (args.length < 3 || args[2].equals("xml")) {
            xmlSuite(new File(root, "xmlts/xmlconf/xmlconf.xml"), new File(out, "xmlconf.txt"));
        }
        if (args.length < 3 || args[2].equals("xsts")) {
            xstsSuite(new File(root, "xsts/xmlschema2006-11-06/suite.xml"), new File(out, "xsts.txt"));
        }
    }

    static String uri(File f) throws Exception {
        return "file:///" + f.getCanonicalPath().replace('\\', '/');
    }

    /** Message text with the suites dir taken out of paths and URIs; tabs and line breaks as spaces. */
    static String normalize(String s) {
        if (s == null) {
            return "null";
        }
        String back = fRoot.replace('/', '\\');
        String[] forms = { "file:///" + fRoot, "file://" + fRoot, "file:/" + fRoot, fRoot, back };
        for (String form : forms) {
            s = s.replace(form, "");
        }
        return s.replace('\t', ' ').replace('\r', ' ').replace('\n', ' ');
    }

    static String relative(String uri) {
        return normalize(uri);
    }

    /** Collects problems; keeps the first one. */
    static class Collector extends DefaultHandler implements ErrorHandler {
        int warnings, errors, fatals;
        String firstError, firstFatal;

        static String describe(SAXParseException e) {
            return e.getLineNumber() + ":" + e.getColumnNumber() + " " + normalize(e.getMessage());
        }

        public void warning(SAXParseException e) { warnings++; }

        public void error(SAXParseException e) {
            if (errors++ == 0) {
                firstError = describe(e);
            }
        }

        public void fatalError(SAXParseException e) throws SAXException {
            if (fatals++ == 0) {
                firstFatal = describe(e);
            }
            throw e;
        }

        String result() {
            return "errors=" + errors + " fatal=" + fatals
                + "\tE " + (firstError == null ? "-" : firstError)
                + "\tF " + (firstFatal == null ? "-" : firstFatal);
        }
    }

    /** Also records the SAX event stream. */
    static class EventCollector extends Collector {
        final StringBuilder events = new StringBuilder();
        final StringBuilder text = new StringBuilder();
        int count;

        void flush() {
            if (text.length() > 0) {
                events.append("T").append(text).append('\n');
                text.setLength(0);
                count++;
            }
        }

        void event(String e) { flush(); events.append(e).append('\n'); count++; }

        public void startElement(String uri, String localName, String qName, Attributes atts) {
            StringBuilder b = new StringBuilder("S").append(uri).append('|').append(localName).append('|').append(qName);
            for (int i = 0; i < atts.getLength(); i++) {
                b.append(' ').append(atts.getURI(i)).append('|').append(atts.getQName(i)).append('=').append(atts.getValue(i));
            }
            event(b.toString());
        }

        public void endElement(String uri, String localName, String qName) { event("E" + qName); }

        public void characters(char[] ch, int start, int length) { text.append(ch, start, length); }

        public void ignorableWhitespace(char[] ch, int start, int length) { event("W" + new String(ch, start, length)); }

        public void processingInstruction(String target, String data) { event("P" + target + " " + data); }

        public void startPrefixMapping(String prefix, String uri) { event("M" + prefix + "=" + uri); }

        String result() {
            flush();
            return super.result() + "\tevents=" + count + ":" + events.toString().hashCode();
        }
    }

    // ---- XML conformance suite ----

    static void xmlSuite(File suite, File out) throws Exception {
        DOMParser dom = new DOMParser();
        dom.parse(uri(suite));
        NodeList tests = dom.getDocument().getElementsByTagName("TEST");
        try (PrintWriter w = new PrintWriter(new OutputStreamWriter(new FileOutputStream(out), "UTF-8"))) {
            for (int i = 0; i < tests.getLength(); i++) {
                Element test = (Element) tests.item(i);
                String base = test.getBaseURI();
                String uri = new java.net.URI(base).resolve(test.getAttribute("URI")).toString();
                if (uri.startsWith("file:/") && !uri.startsWith("file:///")) {
                    uri = "file:///" + uri.substring("file:/".length());
                }
                boolean namespaces = !"no".equals(test.getAttribute("NAMESPACE"));
                for (String mode : new String[] { "nv", "val" }) {
                    Collector c = mode.equals("nv") ? new EventCollector() : new Collector();
                    String outcome;
                    try {
                        SAXParser parser = new SAXParser();
                        parser.setFeature("http://xml.org/sax/features/namespaces", namespaces);
                        parser.setFeature("http://xml.org/sax/features/validation", mode.equals("val"));
                        parser.setErrorHandler(c);
                        parser.setContentHandler(c);
                        parser.parse(uri);
                        outcome = c.result();
                    } catch (SAXParseException e) {
                        outcome = c.result();
                    } catch (StackOverflowError | OutOfMemoryError e) {
                        outcome = CRASH;
                    } catch (Exception e) {
                        outcome = c.result() + "\texception " + e.getClass().getSimpleName() + ": " + normalize(e.getMessage());
                    }
                    w.println(relative(uri) + "\t" + test.getAttribute("ID") + "\t" + test.getAttribute("TYPE") + "\t" + mode + "\t" + outcome);
                }
            }
        }
    }

    // ---- XML Schema test suite ----

    static final String TS = "http://www.w3.org/XML/2004/xml-schema-test-suite/";
    static final String XLINK = "http://www.w3.org/1999/xlink";

    static List<Element> children(Element parent, String localName) {
        List<Element> list = new ArrayList<Element>();
        for (Node n = parent.getFirstChild(); n != null; n = n.getNextSibling()) {
            if (n.getNodeType() == Node.ELEMENT_NODE && TS.equals(n.getNamespaceURI()) && localName.equals(n.getLocalName())) {
                list.add((Element) n);
            }
        }
        return list;
    }

    static String expected(Element test) {
        List<Element> e = children(test, "expected");
        return e.isEmpty() ? "-" : e.get(0).getAttribute("validity");
    }

    static void xstsSuite(File suite, File out) throws Exception {
        DOMParser dom = new DOMParser();
        dom.setFeature("http://xml.org/sax/features/namespaces", true);
        dom.parse(uri(suite));
        try (PrintWriter w = new PrintWriter(new OutputStreamWriter(new FileOutputStream(out), "UTF-8"))) {
            for (Element ref : children(dom.getDocument().getDocumentElement(), "testSetRef")) {
                File setFile = new File(suite.getParentFile(), ref.getAttributeNS(XLINK, "href"));
                DOMParser setParser = new DOMParser();
                setParser.setFeature("http://xml.org/sax/features/namespaces", true);
                setParser.parse(uri(setFile));
                String setName = relative(uri(setFile));
                for (Element group : children(setParser.getDocument().getDocumentElement(), "testGroup")) {
                    String groupName = group.getAttribute("name");
                    Schema schema = null;
                    for (Element schemaTest : children(group, "schemaTest")) {
                        List<Source> sources = new ArrayList<Source>();
                        for (Element doc : children(schemaTest, "schemaDocument")) {
                            sources.add(new StreamSource(uri(new File(setFile.getParentFile(), doc.getAttributeNS(XLINK, "href")))));
                        }
                        Collector c = new Collector();
                        String outcome;
                        try {
                            XMLSchemaFactory factory = new XMLSchemaFactory();
                            factory.setErrorHandler(c);
                            schema = factory.newSchema(sources.toArray(new Source[0]));
                            outcome = c.result();
                        } catch (SAXParseException e) {
                            outcome = c.result();
                        } catch (StackOverflowError | OutOfMemoryError e) {
                            outcome = CRASH;
                        } catch (Exception e) {
                            outcome = c.result() + "\texception " + e.getClass().getSimpleName() + ": " + normalize(e.getMessage());
                        }
                        w.println("S\t" + setName + "\t" + groupName + "\t" + schemaTest.getAttribute("name") + "\t" + expected(schemaTest) + "\t" + outcome);
                    }
                    for (Element instanceTest : children(group, "instanceTest")) {
                        Collector c = new Collector();
                        String outcome;
                        try {
                            Schema s = schema;
                            if (s == null) {
                                XMLSchemaFactory factory = new XMLSchemaFactory();
                                factory.setErrorHandler(c);
                                s = factory.newSchema();
                            }
                            Element doc = children(instanceTest, "instanceDocument").get(0);
                            Validator validator = s.newValidator();
                            validator.setErrorHandler(c);
                            validator.validate(new StreamSource(uri(new File(setFile.getParentFile(), doc.getAttributeNS(XLINK, "href")))));
                            outcome = c.result();
                        } catch (SAXParseException e) {
                            outcome = c.result();
                        } catch (StackOverflowError | OutOfMemoryError e) {
                            outcome = CRASH;
                        } catch (Exception e) {
                            outcome = c.result() + "\texception " + e.getClass().getSimpleName() + ": " + normalize(e.getMessage());
                        }
                        w.println("I\t" + setName + "\t" + groupName + "\t" + instanceTest.getAttribute("name") + "\t" + expected(instanceTest) + "\t" + outcome);
                    }
                }
            }
        }
    }
}
