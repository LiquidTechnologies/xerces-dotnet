/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

import java.io.File;
import java.io.FileOutputStream;
import java.io.OutputStreamWriter;
import java.io.PrintWriter;
import java.lang.reflect.Field;
import java.text.MessageFormat;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Enumeration;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.ResourceBundle;

import org.apache.xerces.util.EncodingMap;
import org.apache.xerces.util.URI;
import org.apache.xerces.util.XML11Char;
import org.apache.xerces.util.XMLChar;

/**
 * Writes the results of Xerces-J utility classes for fixed inputs, so the .NET port can be
 * compared with the Java original (tests/LiquidTechnologies.Xerces.Tests/Oracle/*).
 *
 * Build Xerces-J, then:
 *   javac -cp build/classes XercesOracle.java
 *   java -cp build/classes;. XercesOracle <output-dir>
 */
public class XercesOracle {

    public static void main(String[] args) throws Exception {
        Locale.setDefault(Locale.ROOT);
        File dir = new File(args[0]);
        dir.mkdirs();
        writeXmlChar(new File(dir, "xmlchar.txt"));
        writeNames(new File(dir, "names.txt"));
        writeUri(new File(dir, "uri.txt"));
        writeEncodingMap(new File(dir, "encodingmap.txt"));
        writeMessages(new File(dir, "messages.txt"));
    }

    static PrintWriter open(File f) throws Exception {
        return new PrintWriter(new OutputStreamWriter(new FileOutputStream(f), "UTF-8"));
    }

    static String esc(String s) {
        if (s == null) {
            return "<null>";
        }
        StringBuilder b = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            switch (c) {
                case '\\': b.append("\\\\"); break;
                case '\n': b.append("\\n"); break;
                case '\r': b.append("\\r"); break;
                case '\t': b.append("\\t"); break;
                default:
                    if (c < 0x20 || c > 0x7e) {
                        b.append(String.format("\\u%04x", (int) c));
                    }
                    else {
                        b.append(c);
                    }
            }
        }
        return b.toString();
    }

    // Character class flags, run-length encoded: "start end xmlMask xml11Mask" (hex).
    static void writeXmlChar(File f) throws Exception {
        PrintWriter out = open(f);
        int runStart = 0;
        String runValue = null;
        for (int c = 0; c <= 0x10000; c++) {
            String v = c == 0x10000 ? null : flags(c);
            if (runValue != null && !runValue.equals(v)) {
                out.println(Integer.toHexString(runStart) + " " + Integer.toHexString(c - 1) + " " + runValue);
                runStart = c;
            }
            if (runValue == null) {
                runStart = c;
            }
            runValue = v;
        }
        // supplementary code points used by isSupplemental / isValid(int)
        int[] sup = { 0x10000, 0x1F600, 0xEFFFF, 0x10FFFF, 0x110000 };
        for (int i = 0; i < sup.length; i++) {
            out.println("sup " + Integer.toHexString(sup[i]) + " " + XMLChar.isSupplemental(sup[i]) + " " + XMLChar.isValid(sup[i])
                + " " + XML11Char.isXML11Valid(sup[i]) + " " + XML11Char.isXML11NameStart(sup[i]) + " " + XML11Char.isXML11Name(sup[i]));
        }
        out.close();
    }

    static String flags(int c) {
        int m = 0;
        boolean[] a = { XMLChar.isValid(c), XMLChar.isInvalid(c), XMLChar.isContent(c), XMLChar.isMarkup(c),
            XMLChar.isSpace(c), XMLChar.isNameStart(c), XMLChar.isName(c), XMLChar.isNCNameStart(c),
            XMLChar.isNCName(c), XMLChar.isPubid(c), XMLChar.isHighSurrogate(c), XMLChar.isLowSurrogate(c) };
        for (int i = 0; i < a.length; i++) {
            if (a[i]) m |= 1 << i;
        }
        int n = 0;
        boolean[] b = { XML11Char.isXML11Space(c), XML11Char.isXML11Valid(c), XML11Char.isXML11Invalid(c),
            XML11Char.isXML11ValidLiteral(c), XML11Char.isXML11Content(c), XML11Char.isXML11InternalEntityContent(c),
            XML11Char.isXML11NameStart(c), XML11Char.isXML11Name(c), XML11Char.isXML11NCNameStart(c),
            XML11Char.isXML11NCName(c), XML11Char.isXML11NameHighSurrogate(c) };
        for (int i = 0; i < b.length; i++) {
            if (b[i]) n |= 1 << i;
        }
        return Integer.toHexString(m) + " " + Integer.toHexString(n);
    }

    static final String[] NAMES = {
        "", "a", "abc", "a:b", ":a", "a:", "_x", "1a", "-a", "a-b.c", "a b", "\u00e9t\u00e9", "\u0300a",
        "a\u0300", "x\u037e", "\u2070", "\u3001", "xml", "a::b", ".", "..", "\ud800\udc00", "a\ud800\udc00",
        "UTF-8", "utf-8", "ISO-8859-1", "x-foo", "1abc", "a_b", "EBCDIC-CP-US", "a.b", "a+b", "UTF8", "ISO8859_1",
    };

    static void writeNames(File f) throws Exception {
        PrintWriter out = open(f);
        for (int i = 0; i < NAMES.length; i++) {
            String s = NAMES[i];
            out.println(esc(s) + "\t" + XMLChar.isValidName(s) + " " + XMLChar.isValidNCName(s) + " " + XMLChar.isValidNmtoken(s)
                + " " + XMLChar.isValidIANAEncoding(s) + " " + XMLChar.isValidJavaEncoding(s)
                + " " + XML11Char.isXML11ValidName(s) + " " + XML11Char.isXML11ValidNCName(s) + " " + XML11Char.isXML11ValidNmtoken(s));
        }
        out.close();
    }

    static final String[] ABSOLUTE = {
        "http://www.example.com/a/b/c.xml", "http://user:pw@host:8080/p?q=1#frag", "HTTP://Host/P",
        "file:///C:/dir/file.xml", "file:/tmp/x", "urn:isbn:0451450523", "mailto:a@b.c", "news:comp.lang.java",
        "http://[::1]:80/", "http://[2001:db8::7]/c=GB?objectClass?one", "ftp://ftp.is.co.za/rfc/rfc1808.txt",
        "ldap://[2001:db8::7]/c=GB?objectClass?one", "tel:+1-816-555-1212", "telnet://192.0.2.16:80/",
        "http://a/b/c/d;p?q", "http://host:/path", "http://host:99999/path", "http://ho st/", "http://host/a b",
        "http://host/%zz", "http://host/%41", "1http://x", "http:", "http://", "//host/path", "a:b:c", "x:",
        "http://host#", "http://host?", "http://host/p/../q", "jar:file:/a.jar!/b", "http://-host/", "http://host-/",
        "http://192.168.0.1/", "http://256.0.0.1/", "http://a.b.c.d.e/", "http://host./", "http://us er@host/",
        "s3://bucket/key", "x-y+z.w://h/", "http://[::ffff:1.2.3.4]/", "http://[1::2::3]/", "http://host/\u00e9",
    };

    static final String BASE = "http://a/b/c/d;p?q";

    static final String[] RELATIVE = {
        // RFC 3986 5.4.1 normal examples
        "g:h", "g", "./g", "g/", "/g", "//g", "?y", "g?y", "#s", "g#s", "g?y#s", ";x", "g;x", "g;x?y#s", "", ".", "./",
        "..", "../", "../g", "../..", "../../", "../../g",
        // 5.4.2 abnormal examples
        "../../../g", "../../../../g", "/./g", "/../g", "g.", ".g", "g..", "..g", "./../g", "./g/.", "g/./h", "g/../h",
        "g;x=1/./y", "g;x=1/../y", "g?y/./x", "g?y/../x", "g#s/./x", "g#s/../x", "http:g",
        // others
        "a b", "%20", "g/h/../../..", "//g:80/x", "?", "#",
    };

    static final String[][] PAIRS = {
        { "file:///C:/dir/sub/base.xml", "other.xsd" },
        { "file:///C:/dir/sub/base.xml", "../up.dtd" },
        { "file:///C:/dir/sub/base.xml", "/abs/path.xml" },
        { "file:/tmp/a/b.xml", "c.xml" },
        { "urn:x:y", "z" },
        { "http://h/a/b/", "c" },
        { "http://h", "c" },
        { "http://h/a/b?q", "?r" },
        { "jar:file:/x.jar!/a/b.xml", "c.xml" },
    };

    static void writeUri(File f) throws Exception {
        PrintWriter out = open(f);
        for (int i = 0; i < ABSOLUTE.length; i++) {
            out.println("abs\t" + esc(ABSOLUTE[i]) + "\t" + describe(null, ABSOLUTE[i], false));
            out.println("absgen\t" + esc(ABSOLUTE[i]) + "\t" + describe(null, ABSOLUTE[i], true));
        }
        for (int i = 0; i < RELATIVE.length; i++) {
            out.println("rel\t" + esc(RELATIVE[i]) + "\t" + describe(BASE, RELATIVE[i], false));
        }
        for (int i = 0; i < PAIRS.length; i++) {
            out.println("pair\t" + esc(PAIRS[i][0]) + " | " + esc(PAIRS[i][1]) + "\t" + describe(PAIRS[i][0], PAIRS[i][1], false));
        }
        String[] wf = { "http://a/b", "a b", "%41", "%4", "x", "", "foo:bar", "http://[::1]/", "#f", "a#b#c" };
        for (int i = 0; i < wf.length; i++) {
            out.println("wf\t" + esc(wf[i]) + "\t" + URI.isWellFormedAddress(wf[i]));
        }
        out.close();
    }

    static String describe(String base, String spec, boolean generic) {
        try {
            URI u = base == null ? new URI(spec, generic) : new URI(new URI(base), spec);
            return esc(u.toString()) + "\t" + esc(u.getScheme()) + "|" + esc(u.getUserinfo()) + "|" + esc(u.getHost()) + "|"
                + u.getPort() + "|" + esc(u.getRegBasedAuthority()) + "|" + esc(u.getPath()) + "|" + esc(u.getQueryString()) + "|"
                + esc(u.getFragment()) + "|" + u.isGenericURI() + "|" + esc(u.getSchemeSpecificPart());
        }
        catch (Exception e) {
            return "!" + e.getClass().getName() + ": " + esc(e.getMessage());
        }
    }

    static void writeEncodingMap(File f) throws Exception {
        PrintWriter out = open(f);
        dumpMap(out, "iana2java", "fIANA2JavaMap");
        dumpMap(out, "java2iana", "fJava2IANAMap");
        out.close();
    }

    static void dumpMap(PrintWriter out, String tag, String field) throws Exception {
        Field fld = EncodingMap.class.getDeclaredField(field);
        fld.setAccessible(true);
        Map map = (Map) fld.get(null);
        List keys = new ArrayList(map.keySet());
        Collections.sort(keys);
        for (int i = 0; i < keys.size(); i++) {
            out.println(tag + "\t" + keys.get(i) + "\t" + map.get(keys.get(i)));
        }
    }

    static final String[] BUNDLES = {
        "org.apache.xerces.impl.msg.XMLMessages", "org.apache.xerces.impl.msg.XMLSchemaMessages",
        "org.apache.xerces.impl.msg.DatatypeMessages", "org.apache.xerces.impl.msg.SAXMessages",
        "org.apache.xerces.impl.msg.DOMMessages", "org.apache.xerces.impl.msg.JAXPValidationMessages",
        "org.apache.xerces.impl.msg.XIncludeMessages", "org.apache.xerces.impl.msg.XPointerMessages",
        "org.apache.xerces.impl.msg.XMLSerializerMessages", "org.apache.xerces.impl.xpath.regex.message",
    };

    static void writeMessages(File f) throws Exception {
        PrintWriter out = open(f);
        Object[] arguments = { "A0", "A1", null, "A3", "A4", "A5", "A6", "A7" };
        for (int b = 0; b < BUNDLES.length; b++) {
            writeBundle(out, BUNDLES[b], Locale.ROOT, arguments);
        }
        writeBundle(out, "org.apache.xerces.impl.xpath.regex.message", Locale.FRENCH, arguments);
        writeBundle(out, "org.apache.xerces.impl.xpath.regex.message", Locale.JAPANESE, arguments);
        out.close();
    }

    static void writeBundle(PrintWriter out, String name, Locale locale, Object[] arguments) {
        ResourceBundle bundle = ResourceBundle.getBundle(name, locale);
        List keys = new ArrayList();
        for (Enumeration e = bundle.getKeys(); e.hasMoreElements();) {
            keys.add(e.nextElement());
        }
        Collections.sort(keys);
        String tag = name.substring(name.lastIndexOf('.') + 1) + (locale.getLanguage().length() > 0 ? "_" + locale.getLanguage() : "");
        for (int i = 0; i < keys.size(); i++) {
            String key = (String) keys.get(i);
            String raw = bundle.getString(key);
            String formatted;
            try {
                formatted = MessageFormat.format(raw, arguments);
            }
            catch (IllegalArgumentException e) {
                formatted = "!IllegalArgumentException";
            }
            out.println(tag + "\t" + key + "\t" + esc(raw) + "\t" + esc(formatted));
        }
    }
}
