"""xpath20 test harness (AbstractPsychoPathTest) and test-specific Java library code (PortingConventions 2.2)."""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

T = os.path.join(REPO, 'tests', 'LiquidTechnologies.XPath2.Tests', 'Processor') + os.sep

edit(T + 'AbstractPsychoPathTest.cs', [
# setUp/tearDown override JUnit's TestCase (a stand-in the converter's index does not know)
('''        protected internal virtual void SetUp()
        {
            base.SetUp();''', '''        protected internal override void SetUp()
        {
            base.SetUp();'''),
('''        protected internal virtual void TearDown()
        {
            base.TearDown();''', '''        protected internal override void TearDown()
        {
            base.TearDown();'''),
# Class.getResourceAsStream: the class path of the Java oracle (TestFiles/ProcessorTests)
('''                return typeof(AbstractPsychoPathTest).GetResourceAsStream("/org/eclipse/wst/xml/xpath2/processor/test/" + url.GetFile());''',
 '''                // PORT: Java AbstractPsychoPathTest.class.getResourceAsStream (the test class path)
                return Platform.GetResourceAsStream("/org/eclipse/wst/xml/xpath2/processor/test/" + url.GetFile());'''),
# new RuntimeException(cause): Java's message is cause.toString()
('''throw new Exception(e);''', '''throw new Exception(e.GetType().FullName + ": " + e.Message, e);''', 'all'),
# BufferedReader(InputStreamReader(in, UTF-8)).read(cbuf): a UTF-8 reader that keeps a BOM (Java does)
# and fills the buffer (Java's BufferedReader reads on while the file has more)
('''                BufferedReader rfreader = new BufferedReader(new InputStreamReader(
                        isrf, "UTF-8"));''', '''                // PORT: Java BufferedReader(new InputStreamReader(isrf, "UTF-8"))
                TextReader rfreader = new StreamReader(isrf, new System.Text.UTF8Encoding(false), false);'''),
('''                int nByte = rfreader.Read(cbuf);''', '''                int nByte = rfreader.ReadBlock(cbuf, 0, cbuf.Length);'''),
('''                BufferedReader xqreader = new BufferedReader(new InputStreamReader(
                        isxq, Charset.ForName("UTF-8")));''', '''                // PORT: Java BufferedReader(new InputStreamReader(isxq, Charset.forName("UTF-8")))
                TextReader xqreader = new StreamReader(isxq, new System.Text.UTF8Encoding(false), false);'''),
('''                int nByte = xqreader.Read(cbuf);''', '''                int nByte = xqreader.ReadBlock(cbuf, 0, cbuf.Length);'''),
# java.util.regex: the engine's port of it
('''            Pattern p = Pattern.Compile(REGEX_DN);
            Matcher m = p.Matcher(content);''', '''            // PORT: java.util.regex is the engine's port of it (XPath2.Processor.Regex)
            LiquidTechnologies.XPath2.Processor.Regex.Pattern p = LiquidTechnologies.XPath2.Processor.Regex.Pattern.Compile(REGEX_DN);
            LiquidTechnologies.XPath2.Processor.Regex.Matcher m = p.Matcher(content);'''),
# ByteArrayOutputStream -> MemoryStream; OutputStream.write(int)/write(byte[]); toString("UTF-8")
('''            ByteArrayOutputStream outputStream = new ByteArrayOutputStream();''',
 '''            // PORT: Java ByteArrayOutputStream
            MemoryStream outputStream = new MemoryStream();'''),
('''                    if (queueSpace) outputText.ByteStream.Write(32);
                    outputText.ByteStream.Write(aat.String_value().GetBytes("UTF-8"));''',
 '''                    if (queueSpace) outputText.ByteStream.WriteByte(32);
                    byte[] bytes = System.Text.Encoding.UTF8.GetBytes(aat.String_value());
                    outputText.ByteStream.Write(bytes, 0, bytes.Length);'''),
('''            actual = outputStream.ToString("UTF-8");''',
 '''            actual = System.Text.Encoding.UTF8.GetString(outputStream.ToArray());'''),
('''                @is = new ByteArrayInputStream(docText.GetBytes("UTF-8"));''',
 '''                // PORT: Java ByteArrayInputStream(docText.getBytes("UTF-8"))
                @is = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(docText));'''),
# <T extends AnyType> T evaluateSimpleXPath(..., Class<T> resultClass): T is not inferred from a Type
('''            XSBoolean result = EvaluateSimpleXPath(xpath, dc, domDoc, typeof(XSBoolean));''',
 '''            XSBoolean result = EvaluateSimpleXPath<XSBoolean>(xpath, dc, domDoc, typeof(XSBoolean));''', 'all'),
('''        protected internal virtual T EvaluateSimpleXPath<T>(string xpath, DynamicContext dc, Document doc, Type resultClass)
''', '''        protected internal virtual T EvaluateSimpleXPath<T>(string xpath, DynamicContext dc, Document doc, Type resultClass)
            where T : AnyType
'''),
('''resultClass.GetSimpleName()''', '''resultClass.Name'''),
])

edit(T + 'Bug269833.cs', [
('''        public static void Main(string[] args)
        {
            Bug269833 test = new Bug269833();
            try {
                test.SetUp();
                test.TestKeywordAsNodeInXpath();
            } catch (Exception e) {
                e.PrintStackTrace();
            }
        }

''', '''        // PORT: Java main(String[]) (runs the test by hand) left out: a second entry point in the test assembly.

'''),
])

edit(T + r'Testsuite\Functions\ContextCurrentDateFuncTest.cs', [
('''            DateFormat expectedFormat = new SimpleDateFormat("MM");''',
 '''            // PORT: Java new SimpleDateFormat("MM").format(expectedDate): the month, in the default time zone
            JavaCalendar expectedFormat = JavaCalendar.GetInstance();
            expectedFormat.SetTime(expectedDate);'''),
('''JavaInteger.ValueOf(expectedFormat.Format(expectedDate)).ToString()''',
 '''(expectedFormat.Get(JavaCalendar.MONTH) + 1).ToString()'''),
])
