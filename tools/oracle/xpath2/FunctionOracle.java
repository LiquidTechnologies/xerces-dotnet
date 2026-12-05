/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

import java.io.BufferedReader;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.PrintWriter;
import java.util.Iterator;

import org.eclipse.wst.xml.xpath2.processor.DefaultDynamicContext;
import org.eclipse.wst.xml.xpath2.processor.DefaultEvaluator;
import org.eclipse.wst.xml.xpath2.processor.DynamicError;
import org.eclipse.wst.xml.xpath2.processor.JFlexCupParser;
import org.eclipse.wst.xml.xpath2.processor.ResultSequence;
import org.eclipse.wst.xml.xpath2.processor.StaticError;
import org.eclipse.wst.xml.xpath2.processor.StaticNameResolver;
import org.eclipse.wst.xml.xpath2.processor.XercesLoader;
import org.eclipse.wst.xml.xpath2.processor.ast.XPath;
import org.eclipse.wst.xml.xpath2.processor.function.FnFunctionLibrary;
import org.eclipse.wst.xml.xpath2.processor.function.XSCtrLibrary;
import org.eclipse.wst.xml.xpath2.processor.internal.types.AnyType;
import org.eclipse.wst.xml.xpath2.processor.internal.types.NodeType;
import org.w3c.dom.Document;
import org.w3c.dom.Node;

/**
 * Results of the XPath 2.0 engine for a corpus of expressions (functions.txt: every fn: function,
 * xs: constructor and operator), so the .NET port's function library can be compared with it
 * (tests/LiquidTechnologies.XPath2.Tests/Functions/FunctionOracleTest.cs). Built and run by
 * function-oracle.sh against the engine classes xpath2-oracle.sh compiled.
 *
 * Each expression is parsed with JFlexCupParser, checked with StaticNameResolver and evaluated with
 * DefaultEvaluator against context.xml (a fresh DefaultDynamicContext per expression, set up as
 * AbstractPsychoPathTest.setupDynamicContext does, plus the prefix p). One line per expression:
 *   expression <TAB> item ( <TAB> item )*      item = class name [ '<' node name '>' ] ':' string_value
 *   expression <TAB> (empty)                   empty sequence
 *   expression <TAB> !code                     DynamicError / StaticError code
 *   expression <TAB> !! exception class        any other exception (a defect in the engine)
 * Strings are written with chars below U+0020, above U+007E and '\\' as \\uXXXX.
 */
public class FunctionOracle {

    public static void main(String[] args) throws Exception {
        String corpus = args[0], context = args[1], out = args[2];
        XercesLoader loader = new XercesLoader();
        loader.set_validating(false);
        Document doc;
        try (FileInputStream in = new FileInputStream(context)) {
            doc = loader.load(in);
        }
        int n = 0;
        try (BufferedReader r = new BufferedReader(new InputStreamReader(new FileInputStream(corpus), "UTF-8"));
             PrintWriter w = new PrintWriter(new OutputStreamWriter(new FileOutputStream(out), "UTF-8"))) {
            String line;
            while ((line = r.readLine()) != null) {
                if (line.trim().isEmpty() || line.startsWith("#")) continue;
                w.print(esc(line));
                w.print('\t');
                w.print(evaluate(line, doc));
                w.print('\n');
                n++;
            }
        }
        System.out.println(n + " expressions");
    }

    static String evaluate(String xpath, Document doc) {
        try {
            DefaultDynamicContext dc = new DefaultDynamicContext(null, doc);
            dc.add_namespace("xs", "http://www.w3.org/2001/XMLSchema");
            dc.add_namespace("xsd", "http://www.w3.org/2001/XMLSchema");
            dc.add_namespace("fn", "http://www.w3.org/2005/xpath-functions");
            dc.add_namespace("xml", "http://www.w3.org/XML/1998/namespace");
            dc.add_namespace("p", "http://example.com/p");
            dc.add_function_library(new FnFunctionLibrary());
            dc.add_function_library(new XSCtrLibrary());
            XPath path = new JFlexCupParser().parse(xpath);
            new StaticNameResolver(dc).check(path);
            ResultSequence rs = new DefaultEvaluator(dc, doc).evaluate(path);
            if (rs.empty()) return "(empty)";
            StringBuilder sb = new StringBuilder();
            for (Iterator<?> it = rs.iterator(); it.hasNext();) {
                AnyType item = (AnyType) it.next();
                if (sb.length() > 0) sb.append('\t');
                sb.append(item.getClass().getSimpleName());
                if (item instanceof NodeType) {
                    Node node = ((NodeType) item).node_value();
                    if (node.getNodeName() != null) sb.append('<').append(esc(node.getNodeName())).append('>');
                }
                sb.append(':').append(esc(item.string_value()));
            }
            return sb.toString();
        } catch (DynamicError e) {
            return "!" + e.code();
        } catch (StaticError e) {
            return "!" + e.code();
        } catch (Throwable e) {
            return "!! " + e.getClass().getName();
        }
    }

    static String esc(String s) {
        if (s == null) return "(null)";
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c < 0x20 || c > 0x7E || c == '\\') sb.append(String.format("\\u%04X", (int) c));
            else sb.append(c);
        }
        return sb.toString();
    }
}
