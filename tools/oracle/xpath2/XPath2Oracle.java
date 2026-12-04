/*
 * Runs the xercesj/xpath20 JUnit 3 tests (org.eclipse.wst.xml.xpath2.processor.tests) outside
 * Eclipse and writes one line per test, so the .NET port can be compared with the Java original
 * (tests/LiquidTechnologies.XPath2.Tests/Oracle, written by tools/oracle/xpath2/xpath2-oracle.sh).
 *
 * usage: java XPath2Oracle <test-classes-dir> <out-file> [<root-dir>=<placeholder>]...
 *
 * Every TestCase subclass under <test-classes-dir> is run, in class-name order, and its test methods
 * in name order (JUnit 3 would use reflection order, which is not stable). Output (UTF-8, LF), tab-separated:
 *   <class>  <method>  PASS
 *   <class>  <method>  FAIL   <actual>     (an assertEquals of strings: the actual value)
 *   <class>  <method>  FAIL   <message>    (any other assertion failure)
 *   <class>  <method>  ERROR  <exception class>: <message>
 * Tabs, CR, LF and backslashes in the last field are written as \t \r \n \\. The file: URI and
 * path of each <root-dir> are replaced by <placeholder> (e.g. file:///XQTS/), so results do not
 * depend on where the test data lives.
 */
import java.io.File;
import java.io.FileOutputStream;
import java.io.OutputStreamWriter;
import java.io.PrintWriter;
import java.lang.reflect.Modifier;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Comparator;
import java.util.Enumeration;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

import junit.framework.AssertionFailedError;
import junit.framework.ComparisonFailure;
import junit.framework.Test;
import junit.framework.TestCase;
import junit.framework.TestFailure;
import junit.framework.TestResult;
import junit.framework.TestSuite;

public class XPath2Oracle {

    public static void main(String[] args) throws Exception {
        File classes = new File(args[0]);
        Map<String, String> roots = new LinkedHashMap<String, String>();
        for (int i = 2; i < args.length; i++) {
            int eq = args[i].indexOf('=');
            File dir = new File(args[i].substring(0, eq)).getCanonicalFile();
            String placeholder = args[i].substring(eq + 1);
            // file:/D:/x/  file:///D:/x/  D:\x\  D:/x/
            String uri = dir.toURI().toString();
            if (!uri.endsWith("/")) uri += "/";
            roots.put(uri.replace("file:/", "file:///"), placeholder);
            roots.put(uri, placeholder);
            roots.put(dir.getPath() + File.separator, placeholder);
            roots.put(dir.getPath().replace('\\', '/') + "/", placeholder);
        }

        List<String> names = new ArrayList<String>();
        collect(classes, "", names);
        Collections.sort(names);

        ClassLoader loader = XPath2Oracle.class.getClassLoader();
        int pass = 0, fail = 0, error = 0;
        try (PrintWriter out = new PrintWriter(new OutputStreamWriter(new FileOutputStream(args[1]), StandardCharsets.UTF_8))) {
            for (String name : names) {
                Class<?> c = Class.forName(name, false, loader);
                if (!TestCase.class.isAssignableFrom(c) || Modifier.isAbstract(c.getModifiers())
                        || !Modifier.isPublic(c.getModifiers())) {
                    continue;
                }
                TestSuite suite = new TestSuite(c.asSubclass(TestCase.class));
                // JUnit runs a class's methods in reflection order, which varies between builds: sort them
                List<TestCase> cases = new ArrayList<TestCase>();
                for (Enumeration<Test> e = suite.tests(); e.hasMoreElements();) {
                    Test t = e.nextElement();
                    // skip TestSuite's "warning" test for a class without tests
                    if (t instanceof TestCase && t.getClass() == c) cases.add((TestCase) t);
                }
                Collections.sort(cases, new Comparator<TestCase>() {
                    public int compare(TestCase x, TestCase y) { return x.getName().compareTo(y.getName()); }
                });
                for (TestCase tc : cases) {
                    TestResult r = new TestResult();
                    tc.run(r);
                    String line = name + "\t" + tc.getName() + "\t";
                    if (r.errorCount() > 0) {
                        Throwable th = ((TestFailure) r.errors().nextElement()).thrownException();
                        line += "ERROR\t" + esc(norm(th.getClass().getName() + ": " + th.getMessage(), roots));
                        error++;
                    } else if (r.failureCount() > 0) {
                        Throwable th = ((TestFailure) r.failures().nextElement()).thrownException();
                        String detail = th instanceof ComparisonFailure ? ((ComparisonFailure) th).getActual()
                                : ((AssertionFailedError) th).getMessage();
                        line += "FAIL\t" + esc(norm(String.valueOf(detail), roots));
                        fail++;
                    } else {
                        line += "PASS";
                        pass++;
                    }
                    out.print(line);
                    out.print('\n');
                }
            }
        }
        System.out.println("passed " + pass + ", failed " + fail + ", errors " + error + ", total " + (pass + fail + error));
    }

    private static void collect(File dir, String pkg, List<String> names) {
        File[] files = dir.listFiles();
        if (files == null) return;
        for (File f : files) {
            if (f.isDirectory()) {
                collect(f, pkg + f.getName() + ".", names);
            } else if (f.getName().endsWith(".class") && f.getName().indexOf('$') < 0) {
                names.add(pkg + f.getName().substring(0, f.getName().length() - 6));
            }
        }
    }

    private static String norm(String s, Map<String, String> roots) {
        for (Map.Entry<String, String> r : roots.entrySet()) {
            s = s.replace(r.getKey(), r.getValue());
        }
        return s;
    }

    private static String esc(String s) {
        StringBuilder b = new StringBuilder(s.length());
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            switch (ch) {
                case '\\': b.append("\\\\"); break;
                case '\t': b.append("\\t"); break;
                case '\r': b.append("\\r"); break;
                case '\n': b.append("\\n"); break;
                default: b.append(ch);
            }
        }
        return b.toString();
    }
}
