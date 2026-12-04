/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

import java.io.File;
import java.io.FileOutputStream;
import java.io.OutputStreamWriter;
import java.io.PrintWriter;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.net.URI;
import java.text.DecimalFormat;
import java.text.DecimalFormatSymbols;
import java.text.FieldPosition;
import java.util.ArrayList;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Locale;
import java.util.Random;
import java.util.Set;

/**
 * Writes the results of JDK classes that LiquidTechnologies.Xerces.Compat re-implements, for fixed
 * inputs, so the Compat classes can be compared with Java (tests/LiquidTechnologies.Xerces.Tests/
 * Oracle/*, checked by Compat/*Test.cs). JDK only: no Xerces on the class path.
 *
 *   javac -d <tmp> JdkOracle.java
 *   java -cp <tmp> JdkOracle <output-dir>
 *
 * decimalformat.txt: java.text.DecimalFormat with DecimalFormatSymbols(Locale.US), for the patterns
 * the XPath 2.0 engine's XPathDecimalFormat uses and every pattern its applyPattern calls can reach
 * from them (toPattern().replaceAll("E0", "") and toPattern().replaceAll("0\\.#", "0.0"), repeated).
 *   P <TAB> pattern <TAB> toPattern()
 *   D <TAB> pattern <TAB> double bits (hex) <TAB> format(Double)
 *   F <TAB> pattern <TAB> float bits (hex) <TAB> format(Float)        (DecimalFormat widens to double)
 *   B <TAB> pattern <TAB> BigDecimal.toString() <TAB> format(BigDecimal)
 * Then D lines that expose the digits DecimalFormat starts from (the pre-JDK 19 FloatingDecimal
 * conversion, not Double.toString's): 6,000 doubles with a 30-fraction-digit exponent pattern (no
 * rounding, every digit shown), and for those whose last digit is a 5, a pattern that rounds exactly
 * there (the tie decision).
 *
 * jdk-uri.txt: java.net.URI parsing and resolution (fn:resolve-uri, fn:doc, fn:collection). Strings are
 * written with chars below U+0020, U+007F and '\\' as \\uXXXX; "<null>" stands for null.
 *   U <TAB> string <TAB> scheme <TAB> raw authority <TAB> raw path <TAB> raw query <TAB> raw fragment
 *   U <TAB> string <TAB> E                                   (new URI(string) throws)
 *   R <TAB> base <TAB> reference <TAB> base.resolve(reference).toString()  (E: resolve throws)
 * Written with the JDK that ran the XPath 2.0 oracle (Temurin 25).
 */
public class JdkOracle {

    public static void main(String[] args) throws Exception {
        File dir = new File(args[0]);
        dir.mkdirs();
        writeDecimalFormat(new File(dir, "decimalformat.txt"));
        writeUri(new File(dir, "jdk-uri.txt"));
    }

    static void writeUri(File f) throws Exception {
        List<String> refs = new ArrayList<String>();
        String[] fixed = { "", "#", "?", "#f", "?q", "?q#f", "/", "//", "///", "////a", "//a", "//a/", "//a?q",
            "//a#f", "//@", "//u@h:80/p", "//[::1]:8080/p", "//[fe80::1%25eth0]/", "//[::1", "//h:x/",
            "a", "a/", "./", ".", "..", "../", "./a", "../a", "a/..", "a/.", "a/./b", "a/../b", "a/b/..",
            "a/b/../..", "a/b/../../..", "/..", "/../a", "/./a", "/a/../../b", "a//b", "a///b/../c",
            "a:b", ":a", "1a:b", "a1+-.:b", "a_b:c", "a:", "a:/", "a:#f", "mailto:x@y", "urn:a:b",
            "news:comp.lang", "http://a", "http://a/", "http://a/b/c/d;p?q", "http://a/b/c/./../g",
            "HTTP://A/%7Ea", "file:///c:/x/y.xml", "file:/c:/x", "file:c:/x", "file://host/share/x",
            "jar:file:/a.jar!/b", "a/../b:c", "./b:c", "x/../../b:c", "g", "./g", "g/", "/g", "//g",
            "g?y", "g#s", "g?y#s", ";x", "g;x", "g;x?y#s", "g.", ".g", "g..", "..g", "./../g", "./g/.",
            "g/./h", "g/../h", "g;x=1/./y", "g;x=1/../y", "g?y/./x", "g?y/../x", "g#s/./x", "g#s/../x",
            "http:g", "%41", "%4", "%zz", "a%2", "a%2fb", "%", "a b", " a", "a ", "a\"b", "a<b>", "a\\b",
            "a^b", "a`b", "a{b}", "a|b", "a[b]", "a\tb", "a\nb", "a\u007fb", "\u00e9", "a\u00e9b",
            "\u3000", "a\u2028b", "\u00a0", "\ud800\udc00", "x#a#b", "x?a?b", "x#a?b", "?#", "#?",
            "http://a/b c", "http://a b/", "http://a:/", "http://a:80x/", "http://u:p@a/", "http://a@b@c/",
            "http://www.w3.org/2005/xpath-functions/collation/codepoint", "http://example.com/a?x=1&y=2",
            "urn:isbn:0451450523", "data:,a", "about:blank", "../../../../g", "/a/b/c/../../../../g",
            "\u0000", "a\u0001", "http://\u00e9.com/" };
        for (String x : fixed) refs.add(x);
        String[] segs = { "", ".", "..", "a", "b:c", "%41", "\u00e9", "c;p" };
        Random r = new Random(47);
        for (int i = 0; i < 400; i++) {
            StringBuilder sb = new StringBuilder();
            if (r.nextInt(3) == 0) sb.append('/');
            int k = 1 + r.nextInt(5);
            for (int j = 0; j < k; j++) {
                if (j > 0) sb.append('/');
                sb.append(segs[r.nextInt(segs.length)]);
            }
            if (r.nextInt(4) == 0) sb.append('/');
            if (r.nextInt(5) == 0) sb.append("?q");
            if (r.nextInt(5) == 0) sb.append("#f");
            refs.add(sb.toString());
        }
        String[] bases = { "http://a/b/c/d;p?q", "http://a", "http://a/", "http://a/b", "http://a/b/",
            "file:///c:/dir/file.xml", "file:/c:/dir/", "http://a/b/c/d/e/f/g", "//a/b", "/a/b/c", "a/b/c",
            "a", "", "urn:x:y", "mailto:x@y", "http://a/b?q#f", "http://u@a:8/b/../c/./d",
            "http://www.example.com/dir/", "http://a/b/c/d;p?q#f", "x:/a/b" };
        try (PrintWriter out = open(f)) {
            for (String x : refs) {
                URI u;
                try {
                    u = new URI(x);
                } catch (Exception e) {
                    line(out, "U", esc(x), "E");
                    continue;
                }
                line(out, "U", esc(x), esc(u.getScheme()), esc(u.getRawAuthority()), esc(u.getRawPath()),
                     esc(u.getRawQuery()), esc(u.getRawFragment()));
            }
            for (String b : bases) {
                URI base = new URI(b);
                for (String x : refs) {
                    String res;
                    try {
                        res = esc(base.resolve(x).toString());
                    } catch (Exception e) {
                        res = "E";
                    }
                    line(out, "R", esc(b), esc(x), res);
                }
            }
        }
    }

    static String esc(String s) {
        if (s == null) return "<null>";
        StringBuilder sb = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (c < 0x20 || c == 0x7f || c == '\\') sb.append(String.format("\\u%04x", (int) c));
            else sb.append(c);
        }
        return sb.toString();
    }

    static PrintWriter open(File f) throws Exception {
        return new PrintWriter(new OutputStreamWriter(new FileOutputStream(f), "UTF-8"));
    }

    static DecimalFormat format(String pattern) {
        return new DecimalFormat(pattern, new DecimalFormatSymbols(Locale.US));
    }

    static void writeDecimalFormat(File f) throws Exception {
        // XSDecimal, XSDouble, XSFloat
        String[] seeds = { "0.####################", "0.################E0", "0.#######E0" };
        Set<String> patterns = new LinkedHashSet<String>();
        List<String> todo = new ArrayList<String>();
        for (String s : seeds) todo.add(s);
        while (!todo.isEmpty()) {
            String p = todo.remove(0);
            if (!patterns.add(p)) continue;
            String cur = format(p).toPattern();
            todo.add(cur);
            todo.add(cur.replaceAll("E0", ""));
            todo.add(cur.replaceAll("0\\.#", "0.0"));
        }

        List<Double> doubles = doubles();
        List<Float> floats = floats();
        List<BigDecimal> decimals = decimals();
        try (PrintWriter out = open(f)) {
            for (String p : patterns) {
                line(out, "P", p, format(p).toPattern());
            }
            for (String p : patterns) {
                DecimalFormat df = format(p);
                for (Double d : doubles) {
                    line(out, "D", p, Long.toHexString(Double.doubleToRawLongBits(d)), fmt(df, d));
                }
                for (Float x : floats) {
                    line(out, "F", p, Integer.toHexString(Float.floatToRawIntBits(x)), fmt(df, x));
                }
                for (BigDecimal b : decimals) {
                    line(out, "B", p, b.toString(), fmt(df, b));
                }
            }
            String rawPattern = "0.##############################E0";
            DecimalFormat raw = format(rawPattern);
            for (Double d : digitDoubles()) {
                String r = fmt(raw, d);
                line(out, "D", rawPattern, Long.toHexString(Double.doubleToRawLongBits(d)), r);
                String mant = r.substring(0, r.indexOf('E')).replace("-", "").replace(".", "");
                if (mant.length() >= 2 && mant.charAt(mant.length() - 1) == '5') {
                    StringBuilder tp = new StringBuilder("0");
                    if (mant.length() > 2) {
                        tp.append('.');
                        for (int k = 0; k < mant.length() - 2; k++) tp.append('#');
                    }
                    tp.append("E0");
                    line(out, "D", tp.toString(), Long.toHexString(Double.doubleToRawLongBits(d)), fmt(format(tp.toString()), d));
                }
            }
        }
    }

    static String fmt(DecimalFormat df, Object o) {
        return df.format(o, new StringBuffer(), new FieldPosition(0)).toString();
    }

    static void line(PrintWriter out, String... fields) {
        out.print(String.join("\t", fields));
        out.print('\n');
    }

    static List<Double> doubles() {
        List<Double> l = new ArrayList<Double>();
        double[] fixed = { 0.0, -0.0, Double.NaN, Double.POSITIVE_INFINITY, Double.NEGATIVE_INFINITY,
            Double.MIN_VALUE, -Double.MIN_VALUE, Double.MAX_VALUE, -Double.MAX_VALUE, Double.MIN_NORMAL,
            1, -1, 0.1, 0.2, 0.3, 1.0 / 3, 2.0 / 3, 0.5, 1.5, 2.5, -2.5, 123456.789, 999999.9999999999,
            1e6, -1e6, 999999.5, 1e7, 12345678.9, 0.000001, 1e-7, 1.1e-7, 3.14159265358979, 2.718281828459045,
            1e16, 1e17, 1e21, 1e22, 1e23, 9007199254740993.0, 4.35, 0.125, 0.0625, 100, 1234.5, 1.0E-5,
            5e-324, 1.7976931348623157E308, 0.1 + 0.2, 1e-300, 1e300 };
        for (double d : fixed) l.add(d);
        for (int e = -30; e <= 30; e++) {
            double d = Double.parseDouble("1e" + e);
            l.add(d);
            l.add(Math.nextUp(d));
            l.add(Math.nextDown(d));
            l.add(-d);
            l.add(5 * d);
            l.add(1.5 * d);
        }
        // ties at the 7th, 16th and 20th significant digit
        for (String s : new String[] { "1.00000005", "1.00000015", "1.00000025", "0.123456785",
                "1.0000000000000005", "1.0000000000000015", "1.2345678901234565", "12345678.5",
                "0.00000000000000000005", "0.00000000000000000015", "0.000000000000000000025" }) {
            l.add(Double.parseDouble(s));
            l.add(-Double.parseDouble(s));
        }
        Random r = new Random(42);
        for (int i = 0; i < 200; i++) {
            l.add(Double.longBitsToDouble(r.nextLong()));                                        // any double
            l.add((r.nextInt(2000001) - 1000000) / Math.pow(10, r.nextInt(12)));                 // short decimals
            l.add(r.nextDouble() * Math.pow(10, r.nextInt(50) - 25) * (r.nextBoolean() ? 1 : -1)); // wide range
        }
        return l;
    }

    static List<Double> digitDoubles() {
        List<Double> l = new ArrayList<Double>();
        Random r = new Random(45);
        while (l.size() < 6000) {
            double d;
            switch (l.size() % 8) {
                case 0: d = Double.longBitsToDouble(r.nextLong()); break;
                case 1: d = (double) (r.nextLong() >>> r.nextInt(64)); break;
                case 2: d = r.nextInt(100000000) / Math.pow(10, r.nextInt(10)); break;
                case 3: d = r.nextDouble() * Math.pow(10, r.nextInt(60) - 30); break;
                case 4: d = Float.intBitsToFloat(r.nextInt()); break;
                case 5: d = Math.scalb(1.0, r.nextInt(2098) - 1074); break;
                case 6: d = (double) (r.nextInt(1 << 24)) * Math.pow(2, r.nextInt(80) - 40); break;
                default: d = Double.longBitsToDouble((r.nextLong() & 0x000fffffffffffffL) | ((long) (1023 + r.nextInt(130) - 65) << 52));
            }
            if (!Double.isNaN(d) && !Double.isInfinite(d) && d != 0) l.add(d);
        }
        return l;
    }

    static List<Float> floats() {
        List<Float> l = new ArrayList<Float>();
        float[] fixed = { 0f, -0f, Float.NaN, Float.POSITIVE_INFINITY, Float.NEGATIVE_INFINITY,
            Float.MIN_VALUE, Float.MAX_VALUE, Float.MIN_NORMAL, 1f, -1f, 0.1f, 0.2f, 0.3f, 1f / 3, 0.5f, 1.5f,
            2.5f, 123456.79f, 999999.9f, 1e6f, -1e6f, 1e7f, 3.1415927f, 1e-7f, 16777217f, 4.35f, 1.0E-5f };
        for (float x : fixed) l.add(x);
        for (int e = -30; e <= 30; e++) {
            float x = Float.parseFloat("1e" + e);
            l.add(x);
            l.add(Math.nextUp(x));
            l.add(Math.nextDown(x));
            l.add(-x);
        }
        Random r = new Random(43);
        for (int i = 0; i < 200; i++) {
            float x = Float.intBitsToFloat(r.nextInt());
            l.add(x);
            l.add((float) ((r.nextInt(2000001) - 1000000) / Math.pow(10, r.nextInt(9))));
            l.add((float) (r.nextDouble() * Math.pow(10, r.nextInt(40) - 20)));
        }
        return l;
    }

    static List<BigDecimal> decimals() {
        List<BigDecimal> l = new ArrayList<BigDecimal>();
        String[] fixed = { "0", "0.0", "0.000", "-0", "1", "-1", "0.1", "1.5", "2.5", "-2.5", "10", "100",
            "1E+3", "1E+30", "1E-30", "123456789012345678901234567890.123456789012345678901234567890",
            "0.00000000000000000001234", "0.000000000000000000005", "0.000000000000000000015",
            "0.000000000000000000025", "0.123456789012345678905", "0.123456789012345678915",
            "-0.123456789012345678925", "999999.99999999999999999999", "1000000", "0.99999999999999999999",
            "0.999999999999999999995", "3.14159265358979323846264338327950288", "12.3400", "1.000000000000000000000001" };
        for (String s : fixed) l.add(new BigDecimal(s));
        Random r = new Random(44);
        for (int i = 0; i < 200; i++) {
            BigInteger unscaled = new BigInteger(1 + r.nextInt(120), r);
            if (r.nextBoolean()) unscaled = unscaled.negate();
            l.add(new BigDecimal(unscaled, r.nextInt(50) - 10));
        }
        return l;
    }
}
