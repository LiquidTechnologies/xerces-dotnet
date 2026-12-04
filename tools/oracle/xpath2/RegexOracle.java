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
import java.util.ArrayList;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Set;

import org.eclipse.wst.xml.xpath2.processor.regex.Matcher;
import org.eclipse.wst.xml.xpath2.processor.regex.Pattern;
import org.eclipse.wst.xml.xpath2.processor.regex.PatternSyntaxException;

/**
 * Results of the XPath 2.0 engine's own regex package (org.eclipse.wst.xml.xpath2.processor.regex,
 * a modified JDK 8 java.util.regex) for a corpus of patterns, so the hand-written .NET replacement
 * (src/LiquidTechnologies.Xerces/XPath2/Processor/Regex) can be compared with it
 * (tests/LiquidTechnologies.XPath2.Tests/Regex/RegexOracleTest.cs). Built and run by
 * regex-oracle.sh against the engine classes xpath2-oracle.sh compiled.
 *
 * Patterns: the hand-made list below (each with the XPath flag sets "", "i", "m", "s", "x", "imsx",
 * turned into Pattern flags as AbstractRegExFunction does) and the fn:matches/replace/tokenize
 * literals of the XQTS queries (regex-xqts.txt: pattern, flags, input, replacement).
 * Strings are written with chars below U+0020, U+007F, '\\' and surrogates as \\uXXXX.
 *   C <TAB> pattern <TAB> flags <TAB> OK                       compiles
 *   C <TAB> pattern <TAB> flags <TAB> E <TAB> description <TAB> index
 *   F <TAB> pattern <TAB> flags <TAB> input <TAB> matches        every find(): start-end[,gN start-end]; separated
 *   M <TAB> pattern <TAB> flags <TAB> input <TAB> matches() lookingAt()  (0/1)
 *   R <TAB> pattern <TAB> flags <TAB> input <TAB> replacement <TAB> replaceAll() or E:<exception class>
 */
public class RegexOracle {

    static final String[] PATTERNS = {
        // literals, escapes
        "a", "abc", "", "a|b", "a|", "|", "ab|cd|", "\\.", "\\\\", "\\-", "\\^", "\\$", "\\|", "\\?", "\\*", "\\+",
        "\\{", "\\}", "\\(", "\\)", "\\[", "\\]", "\\n", "\\r", "\\t", "\\ ", "\\#", "\\_", "\\&", "\\<", "\\é",
        "\\0", "\\a", "\\e", "\\f", "\\v", "\\x41", "\\u0041", "\\cA", "\\Q", "\\E", "\\g", "\\j", "\\l", "\\o", "\\q",
        "\\y", "\\X", "\\T", "\\N", "\\L", "\\K", "\\Y", "\\%", "]", "}", "a]", "a}", "{", "{2}", "a{", "a{x}", "a{2",
        "a{2,", "a{,2}", "a{2,1}", "a{0}", "a{1,}", "a{2,3}", "a{2}?", "a{2,}+", "a{ 2}", "a{2 ,3}",
        // quantifiers
        "a*", "a+", "a?", "a*?", "a+?", "a??", "a*+", "a++", "a?+", "*", "+", "?", "a**", "a*{2}", "(a)*", "(ab)+",
        "(a|ab)(c|bcd)(d*)", "(a*)*", "(a*)+b", "(?:ab)*c", "((a)|b)+", "(a)|(b)", "x(a)?y",
        // anchors and assertions
        "^", "$", "^a", "a$", "^$", "^.*$", "\\Aa", "a\\z", "a\\Z", "\\ba", "a\\b", "\\Ba", "\\Gab", "\\R", "^*",
        "(?=a)", "(?!a)a", "a(?=b)", "(?<=a)b", "(?<!a)b", "(?<=a*)b", "(?<=a{1,3})b", "(?<=ab|c)d", "(?<=(a))b",
        "(?<=\\1)b", "(?>a+)b", "(?>a|ab)c",
        // groups and references
        "(a)\\1", "(a)\\2", "\\1(a)", "(a)(b)(c)(d)(e)(f)(g)(h)(i)(j)\\10", "(a)(b)(c)(d)(e)(f)(g)(h)(i)\\10",
        "(?<name>a)\\k<name>", "(?<n1>a)(?<n2>b)", "(?<1a>a)", "(?<a>x)(?<a>y)", "\\k<x>", "\\k", "(?:a", "(a", "a)",
        "((a)", "(?", "(?#c)", "(?$)", "(?@)", "(?i)a", "(?i:a)b", "a(?i)b", "(?-i)a", "(?x)a b", "(?s).", "(?m)^a",
        "(?d).", "(?u)é", "(?U)\\w", "(?c)a", "(?q)a", "(?i-x)a", "(?i)(a(?-i)b)c", "(a(?i)b)c",
        // dot and classes
        ".", ".+", "a.c", "[abc]", "[^abc]", "[a-c]", "[c-a]", "[a-]", "[-a]", "[a\\-z]", "[]a]", "[]", "[^]a]",
        "[[a]]", "[a[bc]]", "[^a[bc]]", "[a-z&&[^aeiou]]", "[a-z&&aeiou]", "[a-z&&]", "[&&a]", "[a&&b&&c]", "[a&b]",
        "[a&&[b]c]", "[\\d]", "[\\D]", "[\\w-]", "[\\s\\S]", "[\\i]", "[\\c\\-]", "[\\p{L}]", "[\\P{L}a]", "[a-\\d]",
        "[\\n-\\r]", "[\\t]", "[\\b]", "[\\1]", "[\\A]", "[\\Q]", "[a", "[a\\]", "[^", "[\\^a]", "[a^]", "[ ^a]",
        "[A-Z-[OI]]", "[a-z-[aeiou]]", "[a-z&&[^aeiou]]", "[\\p{IsBasicLatin}]", "[à-ÿ]", "[𝄞]",
        "[^𝄞]", "[\ud800-\udbff]", "𝄞", "𝄞+", "[Ā-Ȁ]",
        // multi-char escapes and properties
        "\\d", "\\D", "\\w", "\\W", "\\s", "\\S", "\\i", "\\I", "\\c", "\\C", "\\h", "\\H", "\\V", "\\i\\c*",
        "\\p{L}", "\\p{Lu}", "\\p{Ll}", "\\p{Lt}", "\\p{Lm}", "\\p{Lo}", "\\p{M}", "\\p{Mn}", "\\p{Mc}", "\\p{Me}",
        "\\p{N}", "\\p{Nd}", "\\p{Nl}", "\\p{No}", "\\p{P}", "\\p{Pc}", "\\p{Pd}", "\\p{Ps}", "\\p{Pe}", "\\p{Pi}",
        "\\p{Pf}", "\\p{Po}", "\\p{Z}", "\\p{Zs}", "\\p{Zl}", "\\p{Zp}", "\\p{S}", "\\p{Sm}", "\\p{Sc}", "\\p{Sk}",
        "\\p{So}", "\\p{C}", "\\p{Cc}", "\\p{Cf}", "\\p{Co}", "\\p{Cn}", "\\p{Cs}", "\\pL", "\\PL", "\\p{LC}", "\\p{LD}",
        "\\p{L1}", "\\p{all}", "\\p{ASCII}", "\\p{Alnum}", "\\p{Punct}", "\\p{Space}", "\\p{XDigit}", "\\p{Lower}",
        "\\p{IsBasicLatin}", "\\p{IsLatin-1Supplement}", "\\p{IsLatin1Supplement}", "\\p{IsLATIN_1_SUPPLEMENT}",
        "\\p{Isbasiclatin}", "\\p{IsBasic Latin}", "\\p{IsGreek}", "\\p{IsGreekandCoptic}", "\\p{IsCJKUnifiedIdeographs}",
        "\\p{IsMusicalSymbols}", "\\p{IsHighSurrogates}", "\\p{IsPrivateUse}", "\\p{IsSpecials}", "\\p{IsLatin}",
        "\\p{IsNoSuchBlock}", "\\p{InBasicLatin}", "\\p{Latin}", "\\p{L", "\\p{}", "\\p", "\\P{IsBasicLatin}",
        "\\p{javaLowerCase}", "\\p{isL}", "\\p{l}",
        // quoting
        "\\Qa.b\\E", "\\Qa.b", "\\Q\\E", "a\\Q*\\Eb", "\\Q\\\\E", "\\Q1\\E", "(a)\\Q1\\E", "\\Qa b\\E",
        // flags-sensitive
        "abc", "ABC", "[a-z]+", "[A-Z]", "[^a]", "K", "é", "É", "a b c", "[ a ]", "a\\ b", "a #b", "x  *",
        "(?<=a b)c", "^\\w+$", "^.+$", ".*", "\\s+", "a.b", "^$", "^", "$",
        // XPath-ish
        "^\\d{3}-\\d{4}$", "[\\i-[:]][\\c-[:]]*", "\\p{IsBasicLatin}+", "(\\d+)(\\.\\d+)?", "([a-z]+)@([a-z]+)\\.com",
        "^(?:(\\d+)\\s*)*$", ".*?", "((((a))))", "(a|b|c|d|e|f)+", "&#x20;", "a{0,1000}", "(?:)", "()", "(|a)",
    };

    static final String[] INPUTS = {
        "", "a", "abc", "aBc ABC abc", "hello world\nfoo bar\r\nbaz\n", "  tab\tsp ", "x1y22z333", "_a-b.c:d",
        "éÉ ÿ Ÿ", "a𝄞b𝄞𝄞c", "\ud800x", "<name:local att='v'/>",
        "{}[]()|^$.*+?\\", "aaaaab", "abcabcabc", "\n", "KK", "AbCdE",
    };

    static final String[] REPLACEMENTS = { "[$0]", "$1", "\\$", "x\\", "$", "$10", "${n}", "-", "$a", "\\\\" };

    static final String[] FLAG_SETS = { "", "i", "m", "s", "x", "imsx" };

    public static void main(String[] args) throws Exception {
        List<String[]> xqts = new ArrayList<String[]>();
        try (BufferedReader r = new BufferedReader(new InputStreamReader(new FileInputStream(args[0]), "UTF-8"))) {
            String line;
            while ((line = r.readLine()) != null) {
                String[] f = line.split("\t", -1);
                for (int i = 0; i < f.length; i++) f[i] = unesc(f[i]);
                xqts.add(f);
            }
        }
        try (PrintWriter out = new PrintWriter(new OutputStreamWriter(new FileOutputStream(args[1]), "UTF-8"))) {
            Set<String> done = new LinkedHashSet<String>();
            for (String p : PATTERNS) {
                for (String flags : FLAG_SETS) {
                    if (!done.add(p + "\t" + flags)) continue;
                    Pattern pat = compile(out, p, flags);
                    if (pat == null) continue;
                    for (String in : INPUTS) {
                        find(out, pat, p, flags, in);
                        matches(out, pat, p, flags, in);
                    }
                    if (flags.isEmpty()) {
                        for (int i = 0; i < 8; i++) {
                            for (String rep : REPLACEMENTS) replace(out, pat, p, flags, INPUTS[i], rep);
                        }
                    }
                }
            }
            for (String[] row : xqts) {
                String p = row[0], flags = row[1], in = row[2], rep = row[3];
                Pattern pat = compile(out, p, flags);
                if (pat == null) continue;
                find(out, pat, p, flags, in);
                matches(out, pat, p, flags, in);
                replace(out, pat, p, flags, in, rep);
            }
        }
    }

    /** As AbstractRegExFunction.compileAndExecute. */
    static int javaFlags(String flags) {
        int flag = Pattern.UNIX_LINES;
        if (flags.indexOf("m") >= 0) flag |= Pattern.MULTILINE;
        if (flags.indexOf("s") >= 0) flag |= Pattern.DOTALL;
        if (flags.indexOf("i") >= 0) flag |= Pattern.CASE_INSENSITIVE;
        if (flags.indexOf("x") >= 0) flag |= Pattern.IGNORE_WHITESPACE;
        return flag;
    }

    static Pattern compile(PrintWriter out, String p, String flags) {
        try {
            Pattern pat = Pattern.compile(p, javaFlags(flags));
            line(out, "C", esc(p), flags, "OK");
            return pat;
        } catch (PatternSyntaxException e) {
            line(out, "C", esc(p), flags, "E", esc(e.getDescription()), String.valueOf(e.getIndex()));
        } catch (RuntimeException e) {
            line(out, "C", esc(p), flags, "E", "!" + e.getClass().getName(), "-1");
        }
        return null;
    }

    static void find(PrintWriter out, Pattern pat, String p, String flags, String in) {
        StringBuilder sb = new StringBuilder();
        try {
            Matcher m = pat.matcher(in);
            int n = 0;
            while (m.find() && n++ < 50) {
                if (sb.length() > 0) sb.append(';');
                sb.append(m.start()).append('-').append(m.end());
                for (int g = 1; g <= m.groupCount(); g++) sb.append(',').append(m.start(g)).append('-').append(m.end(g));
            }
        } catch (RuntimeException e) {
            sb.append("!").append(e.getClass().getName());
        }
        line(out, "F", esc(p), flags, esc(in), sb.toString());
    }

    static void matches(PrintWriter out, Pattern pat, String p, String flags, String in) {
        Matcher m = pat.matcher(in);
        line(out, "M", esc(p), flags, esc(in), (m.matches() ? "1" : "0") + " " + (pat.matcher(in).lookingAt() ? "1" : "0"));
    }

    static void replace(PrintWriter out, Pattern pat, String p, String flags, String in, String rep) {
        String res;
        try {
            res = esc(pat.matcher(in).replaceAll(rep));
        } catch (RuntimeException e) {
            res = "E:" + e.getClass().getName();
        }
        line(out, "R", esc(p), flags, esc(in), esc(rep), res);
    }

    static void line(PrintWriter out, String... fields) {
        out.print(String.join("\t", fields));
        out.print('\n');
    }

    static String esc(String s) {
        StringBuilder sb = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (c < 0x20 || c == 0x7f || c == '\\' || Character.isSurrogate(c)) sb.append(String.format("\\u%04x", (int) c));
            else sb.append(c);
        }
        return sb.toString();
    }

    static String unesc(String s) {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c == '\\' && i + 5 < s.length() + 0 && s.charAt(i + 1) == 'u') {
                sb.append((char) Integer.parseInt(s.substring(i + 2, i + 6), 16));
                i += 5;
            } else {
                sb.append(c);
            }
        }
        return sb.toString();
    }
}
