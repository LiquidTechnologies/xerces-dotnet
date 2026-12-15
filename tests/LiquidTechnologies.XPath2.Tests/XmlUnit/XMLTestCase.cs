// PORT-HANDWRITTEN
// Stand-in for XMLUnit 1.2 (org.custommonkey.xmlunit), for the converted xercesj/xpath20 tests: only
// XMLTestCase.assertXMLEqual(String, String, String) is used. It compares the way XMLUnit 1.2 does with
// its default settings (DifferenceEngine with ElementNameQualifier; whitespace, comments and attribute
// order not ignored) and fails with the same message, because the oracle comparison (XPath2OracleTest)
// records it: "<msg>, org.custommonkey.xmlunit.Diff\n[different] Expected ... - comparing ... at <xpath>
// to ... at <xpath>\n". Recoverable ("similar") differences before the first real one are listed as
// "[not identical]" lines, as in XMLUnit.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LiquidTechnologies.XPath2.Tests.JUnit;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.XPath2.Tests.XmlUnit
{
    /// <summary>XMLUnit's <c>XMLTestCase</c>: a JUnit <c>TestCase</c> with XML assertions.</summary>
    public abstract class XMLTestCase : TestCase
    {
        /// <summary>XMLUnit <c>assertXMLEqual(err, control, test)</c>: fails unless the documents are similar.</summary>
        public static void AssertXMLEqual(string err, string control, string test)
        {
            Diff diff = new Diff(control, test);
            if (!diff.Similar())
            {
                StringBuilder sb = new StringBuilder();
                if (!string.IsNullOrEmpty(err))
                {
                    sb.Append(err).Append(", ");
                }
                Fail(sb.Append(diff.ToString()).ToString());
            }
        }

        /// <summary>XMLUnit <c>assertXMLEqual(control, test)</c>.</summary>
        public static void AssertXMLEqual(string control, string test)
        {
            AssertXMLEqual(null, control, test);
        }
    }

    /// <summary>XMLUnit's <c>Diff</c>: the differences between a control and a test document.</summary>
    public class Diff
    {
        private readonly Document controlDoc;
        private readonly Document testDoc;
        private readonly StringBuilder messages = new StringBuilder();
        private bool similar = true;
        private bool compared;

        /// <summary>Parses both strings with a namespace-aware JAXP parser, as XMLUnit does.</summary>
        public Diff(string control, string test)
        {
            controlDoc = Parse(control);
            testDoc = Parse(test);
        }

        private static Document Parse(string xml)
        {
            DocumentBuilderFactory factory = DocumentBuilderFactory.NewInstance();
            factory.IsNamespaceAware = true;
            return factory.NewDocumentBuilder().Parse(new InputSource(new StringReader(xml)));
        }

        public bool Similar()
        {
            Compare();
            return similar;
        }

        private void Compare()
        {
            if (compared)
            {
                return;
            }
            compared = true;
            new DifferenceEngine(this).Compare(controlDoc, testDoc);
        }

        /// <summary>Records a difference; true when the comparison must stop (a non-recoverable one).</summary>
        internal bool DifferenceFound(Difference difference)
        {
            bool halt = !difference.Recoverable;
            if (halt)
            {
                similar = false;
            }
            messages.Append(halt ? "\n[different]" : "\n[not identical]");
            messages.Append(' ').Append(difference.ToString()).Append('\n');
            return halt;
        }

        public override string ToString()
        {
            Compare();
            StringBuilder buf = new StringBuilder("org.custommonkey.xmlunit.Diff");
            if (messages.Length == 0)
            {
                messages.Append("[identical]");
            }
            return buf.Append(messages.ToString()).ToString();
        }
    }

    /// <summary>XMLUnit's <c>Difference</c> kinds (<c>DifferenceConstants</c>) and one found difference.</summary>
    internal sealed class Difference
    {
        internal static readonly Difference NodeType = new Difference(19, "node type", false);
        internal static readonly Difference NamespaceUri = new Difference(17, "namespace URI", false);
        internal static readonly Difference NamespacePrefix = new Difference(18, "namespace prefix", true);
        internal static readonly Difference HasChildNodes = new Difference(20, "presence of child nodes to be", false);
        internal static readonly Difference ChildNodeListLength = new Difference(21, "number of child nodes", false);
        internal static readonly Difference ChildNodeListSequence = new Difference(22, "sequence of child nodes", true);
        internal static readonly Difference ElementTagName = new Difference(11, "element tag name", false);
        internal static readonly Difference ElementNumAttributes = new Difference(12, "number of element attributes", false);
        internal static readonly Difference AttrValueExplicitlySpecified = new Difference(1, "attribute value explicitly specified", true);
        internal static readonly Difference AttrNameNotFound = new Difference(2, "attribute name", false);
        internal static readonly Difference AttrValue = new Difference(3, "attribute value", false);
        internal static readonly Difference AttrSequence = new Difference(4, "sequence of attributes", true);
        internal static readonly Difference CdataValue = new Difference(5, "CDATA section value", false);
        internal static readonly Difference CommentValue = new Difference(6, "comment value", false);
        internal static readonly Difference DoctypeName = new Difference(7, "doctype name", false);
        internal static readonly Difference DoctypePublicId = new Difference(8, "doctype public identifier", false);
        internal static readonly Difference DoctypeSystemId = new Difference(9, "doctype system identifier", true);
        internal static readonly Difference ProcessingInstructionTarget = new Difference(13, "processing instruction target", false);
        internal static readonly Difference ProcessingInstructionData = new Difference(14, "processing instruction data", false);
        internal static readonly Difference TextValue = new Difference(15, "text value", false);
        internal static readonly Difference HasDoctypeDeclaration = new Difference(23, "presence of doctype declaration", true);

        private readonly int id;
        private readonly string description;
        private readonly NodeDetail controlDetail;
        private readonly NodeDetail testDetail;

        private Difference(int id, string description, bool recoverable)
        {
            this.id = id;
            this.description = description;
            Recoverable = recoverable;
        }

        internal Difference(Difference kind, NodeDetail controlDetail, NodeDetail testDetail)
            : this(kind.id, kind.description, kind.Recoverable)
        {
            this.controlDetail = controlDetail;
            this.testDetail = testDetail;
        }

        internal bool Recoverable { get; }

        public override string ToString()
        {
            StringBuilder buf = new StringBuilder();
            if (controlDetail == null || testDetail == null)
            {
                buf.Append("Difference (#").Append(id).Append(") ").Append(description);
            }
            else
            {
                buf.Append("Expected ").Append(description)
                   .Append(" '").Append(controlDetail.Value)
                   .Append("' but was '").Append(testDetail.Value)
                   .Append("' - comparing ");
                NodeDescriptor.AppendNodeDetail(buf, controlDetail);
                buf.Append(" to ");
                NodeDescriptor.AppendNodeDetail(buf, testDetail);
            }
            return buf.ToString();
        }
    }

    internal sealed class NodeDetail
    {
        internal NodeDetail(string value, Node node, string xpathLocation)
        {
            Value = value;
            Node = node;
            XpathLocation = xpathLocation;
        }

        internal string Value { get; }

        internal Node Node { get; }

        internal string XpathLocation { get; }
    }

    /// <summary>XMLUnit's <c>NodeDescriptor</c>: the short form of a node in a difference message.</summary>
    internal static class NodeDescriptor
    {
        internal static void AppendNodeDetail(StringBuilder buf, NodeDetail detail)
        {
            AppendNodeDetail(buf, detail.Node, true);
            buf.Append(" at ").Append(detail.XpathLocation);
        }

        private static void AppendNodeDetail(StringBuilder buf, Node node, bool notRecursing)
        {
            if (node == null)
            {
                return;
            }
            if (notRecursing)
            {
                buf.Append('<');
            }
            switch (node.NodeType)
            {
                case NodeConstants.ATTRIBUTE_NODE:
                    AppendElementDetail(buf, ((Attr)node).OwnerElement, false);
                    buf.Append(' ').Append(node.NodeName).Append("=\"").Append(node.NodeValue).Append("\"...");
                    break;
                case NodeConstants.ELEMENT_NODE:
                    AppendElementDetail(buf, node, notRecursing);
                    break;
                case NodeConstants.TEXT_NODE:
                case NodeConstants.CDATA_SECTION_NODE:
                    AppendElementDetail(buf, node.ParentNode, false);
                    buf.Append(" ...>").Append(node.NodeValue).Append("</");
                    AppendElementDetail(buf, node.ParentNode, false);
                    break;
                case NodeConstants.PROCESSING_INSTRUCTION_NODE:
                    buf.Append('?').Append(((ProcessingInstruction)node).Target).Append(' ')
                       .Append(((ProcessingInstruction)node).Data).Append('?');
                    break;
                case NodeConstants.COMMENT_NODE:
                    buf.Append("!--").Append(node.NodeValue).Append("--");
                    break;
                case NodeConstants.DOCUMENT_TYPE_NODE:
                    buf.Append("!DOCTYPE ").Append(((DocumentType)node).Name);
                    break;
                case NodeConstants.DOCUMENT_NODE:
                    buf.Append("#document");
                    break;
                default:
                    buf.Append("!--NodeType ").Append(node.NodeType).Append(' ').Append(node.NodeName)
                       .Append('/').Append(node.NodeValue).Append("--");
                    break;
            }
            if (notRecursing)
            {
                buf.Append('>');
            }
        }

        private static void AppendElementDetail(StringBuilder buf, Node node, bool notRecursing)
        {
            buf.Append(node.NodeName);
            if (notRecursing)
            {
                buf.Append("...");
            }
        }
    }

    /// <summary>XMLUnit's <c>XpathNodeTracker</c>: the XPath location of the node being compared.</summary>
    internal sealed class XpathNodeTracker
    {
        private readonly List<TrackingEntry> levels = new List<TrackingEntry>();
        private TrackingEntry current;

        internal XpathNodeTracker()
        {
            Indent();
        }

        internal void Indent()
        {
            current?.ClearTrackedAttribute();
            current = new TrackingEntry();
            levels.Add(current);
        }

        internal void Outdent()
        {
            levels.RemoveAt(levels.Count - 1);
            current = levels[levels.Count - 1];
        }

        internal void ClearTrackedAttribute()
        {
            current.ClearTrackedAttribute();
        }

        internal void Visited(Node node)
        {
            switch (node.NodeType)
            {
                case NodeConstants.ATTRIBUTE_NODE:
                    current.TrackAttribute(NameOf(node));
                    break;
                case NodeConstants.ELEMENT_NODE:
                    current.TrackNode(node, NameOf(node));
                    break;
                case NodeConstants.COMMENT_NODE:
                    current.TrackNode(node, "comment()");
                    break;
                case NodeConstants.PROCESSING_INSTRUCTION_NODE:
                    current.TrackNode(node, "processing-instruction()");
                    break;
                case NodeConstants.CDATA_SECTION_NODE:
                case NodeConstants.TEXT_NODE:
                    current.TrackNode(node, "text()");
                    break;
            }
        }

        /// <summary>Indexes a child list up front, so test nodes get their real positions when matched out of order.</summary>
        internal void PreloadChildList(List<Node> nodes)
        {
            current.Preloading = true;
            foreach (Node n in nodes)
            {
                Visited(n);
            }
            current.Preloading = false;
        }

        internal string ToXpathString()
        {
            StringBuilder buf = new StringBuilder();
            foreach (TrackingEntry e in levels)
            {
                e.AppendEntryTo(buf);
            }
            return buf.ToString();
        }

        private static string NameOf(Node node)
        {
            string name = node.LocalName;
            return string.IsNullOrEmpty(name) ? node.NodeName : name;
        }

        private sealed class TrackingEntry
        {
            private readonly Dictionary<string, int> counts = new Dictionary<string, int>();
            private Dictionary<Node, int> preloaded;
            private string currentValue;
            private int currentOccurrence;
            private string currentAttribute;

            internal bool Preloading { get; set; }

            internal void TrackNode(Node node, string value)
            {
                if (preloaded == null || Preloading)
                {
                    counts.TryGetValue(value, out int n);
                    counts[value] = ++n;
                    currentOccurrence = n;
                    if (Preloading)
                    {
                        if (preloaded == null)
                        {
                            preloaded = new Dictionary<Node, int>(ReferenceEqualityComparer.Instance);
                        }
                        preloaded[node] = n;
                    }
                }
                else
                {
                    preloaded.TryGetValue(node, out currentOccurrence);
                }
                currentValue = value;
                currentAttribute = null;
            }

            internal void TrackAttribute(string name)
            {
                currentAttribute = name;
            }

            internal void ClearTrackedAttribute()
            {
                currentAttribute = null;
            }

            internal void AppendEntryTo(StringBuilder buf)
            {
                if (currentValue == null)
                {
                    return;
                }
                buf.Append('/').Append(currentValue).Append('[').Append(currentOccurrence).Append(']');
                if (currentAttribute != null)
                {
                    buf.Append("/@").Append(currentAttribute);
                }
            }
        }

        private sealed class ReferenceEqualityComparer : IEqualityComparer<Node>
        {
            internal static readonly ReferenceEqualityComparer Instance = new ReferenceEqualityComparer();

            public bool Equals(Node x, Node y)
            {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(Node obj)
            {
                return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
            }
        }
    }

    /// <summary>XMLUnit 1.2's <c>DifferenceEngine</c>, with <c>ElementNameQualifier</c> and default settings.</summary>
    internal sealed class DifferenceEngine
    {
        private const string XmlnsUri = "http://www.w3.org/2000/xmlns/";

        private readonly Diff listener;
        private readonly XpathNodeTracker controlTracker = new XpathNodeTracker();
        private readonly XpathNodeTracker testTracker = new XpathNodeTracker();

        private sealed class HaltException : Exception
        {
        }

        internal DifferenceEngine(Diff listener)
        {
            this.listener = listener;
        }

        internal void Compare(Node control, Node test)
        {
            try
            {
                CompareNode(control, test);
            }
            catch (HaltException)
            {
            }
        }

        private void Compare(object expected, object actual, Node control, Node test, Difference kind)
        {
            bool unequal = expected == null ? actual != null : !expected.Equals(actual);
            if (unequal)
            {
                NodeDetail controlDetail = new NodeDetail(ValueOf(expected), control, controlTracker.ToXpathString());
                NodeDetail testDetail = new NodeDetail(ValueOf(actual), test, testTracker.ToXpathString());
                if (listener.DifferenceFound(new Difference(kind, controlDetail, testDetail)))
                {
                    throw new HaltException();
                }
            }
        }

        // Java String.valueOf of the compared values (String, Short, Integer, Boolean)
        private static string ValueOf(object o)
        {
            switch (o)
            {
                case null:
                    return "null";
                case bool b:
                    return b ? "true" : "false";
                default:
                    return Convert.ToString(o, System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        private void CompareNode(Node control, Node test)
        {
            bool comparable = CompareNodeBasics(control, test);
            bool isDocumentNode = false;
            if (comparable)
            {
                switch (control.NodeType)
                {
                    case NodeConstants.ELEMENT_NODE:
                        CompareElement((Element)control, (Element)test);
                        break;
                    case NodeConstants.CDATA_SECTION_NODE:
                    case NodeConstants.TEXT_NODE:
                        Compare(((CharacterData)control).Data, ((CharacterData)test).Data, control, test,
                                control.NodeType == NodeConstants.CDATA_SECTION_NODE ? Difference.CdataValue : Difference.TextValue);
                        break;
                    case NodeConstants.COMMENT_NODE:
                        Compare(((CharacterData)control).Data, ((CharacterData)test).Data, control, test, Difference.CommentValue);
                        break;
                    case NodeConstants.DOCUMENT_TYPE_NODE:
                        CompareDocumentType((DocumentType)control, (DocumentType)test);
                        break;
                    case NodeConstants.PROCESSING_INSTRUCTION_NODE:
                        ProcessingInstruction cpi = (ProcessingInstruction)control;
                        ProcessingInstruction tpi = (ProcessingInstruction)test;
                        Compare(cpi.Target, tpi.Target, control, test, Difference.ProcessingInstructionTarget);
                        Compare(cpi.Data, tpi.Data, control, test, Difference.ProcessingInstructionData);
                        break;
                    case NodeConstants.DOCUMENT_NODE:
                        isDocumentNode = true;
                        CompareDocument((Document)control, (Document)test);
                        break;
                }
            }
            Compare(control.HasChildNodes(), test.HasChildNodes(), control, test, Difference.HasChildNodes);
            if (isDocumentNode)
            {
                Element controlElement = ((Document)control).DocumentElement;
                Element testElement = ((Document)test).DocumentElement;
                if (controlElement != null && testElement != null)
                {
                    CompareNode(controlElement, testElement);
                }
            }
            else
            {
                controlTracker.Indent();
                testTracker.Indent();
                CompareNodeChildren(control, test);
                controlTracker.Outdent();
                testTracker.Outdent();
            }
        }

        private bool CompareNodeBasics(Node control, Node test)
        {
            controlTracker.Visited(control);
            testTracker.Visited(test);
            short controlType = control.NodeType;
            short testType = test.NodeType;
            bool textAndCdata = IsTextOrCdata(controlType) && IsTextOrCdata(testType);
            if (!textAndCdata)
            {
                Compare(controlType, testType, control, test, Difference.NodeType);
            }
            Compare(control.NamespaceURI, test.NamespaceURI, control, test, Difference.NamespaceUri);
            Compare(control.Prefix, test.Prefix, control, test, Difference.NamespacePrefix);
            return textAndCdata || controlType == testType;
        }

        private static bool IsTextOrCdata(short type)
        {
            return type == NodeConstants.TEXT_NODE || type == NodeConstants.CDATA_SECTION_NODE;
        }

        private void CompareDocument(Document control, Document test)
        {
            DocumentType controlDoctype = control.Doctype;
            DocumentType testDoctype = test.Doctype;
            Compare(controlDoctype != null, testDoctype != null, controlDoctype, testDoctype, Difference.HasDoctypeDeclaration);
            if (controlDoctype != null && testDoctype != null)
            {
                CompareNode(controlDoctype, testDoctype);
            }
        }

        private void CompareDocumentType(DocumentType control, DocumentType test)
        {
            Compare(control.Name, test.Name, control, test, Difference.DoctypeName);
            Compare(control.PublicId, test.PublicId, control, test, Difference.DoctypePublicId);
            Compare(control.SystemId, test.SystemId, control, test, Difference.DoctypeSystemId);
        }

        private void CompareNodeChildren(Node control, Node test)
        {
            if (control.HasChildNodes() && test.HasChildNodes())
            {
                List<Node> controlChildren = ToList(control.ChildNodes);
                List<Node> testChildren = ToList(test.ChildNodes);
                Compare(controlChildren.Count, testChildren.Count, control, test, Difference.ChildNodeListLength);
                CompareNodeList(controlChildren, testChildren, controlChildren.Count);
            }
        }

        private static List<Node> ToList(NodeList list)
        {
            List<Node> result = new List<Node>(list.Length);
            for (int i = 0; i < list.Length; i++)
            {
                result.Add(list.Item(i));
            }
            return result;
        }

        private void CompareNodeList(List<Node> controlChildren, List<Node> testChildren, int numNodes)
        {
            int lastTestNode = testChildren.Count - 1;
            testTracker.PreloadChildList(testChildren);
            Dictionary<int, int> matchingNodeIndexes = new Dictionary<int, int>();
            List<Node> unmatchedTestNodes = new List<Node>(testChildren);
            for (int i = 0; i < numNodes; ++i)
            {
                Node nextControl = controlChildren[i];
                bool matchOnElement = nextControl.NodeType == NodeConstants.ELEMENT_NODE;
                short findNodeType = nextControl.NodeType;
                int startAt = i > lastTestNode ? lastTestNode : i;
                int j = startAt;
                bool matchFound = false;
                while (!matchFound)
                {
                    Node t = testChildren[j];
                    if (findNodeType == t.NodeType || (IsTextOrCdata(findNodeType) && IsTextOrCdata(t.NodeType)))
                    {
                        matchFound = !matchOnElement || QualifyForComparison((Element)nextControl, (Element)t);
                    }
                    if (matchFound && !unmatchedTestNodes.Contains(t))
                    {
                        matchFound = false;
                    }
                    if (!matchFound)
                    {
                        ++j;
                        if (j > lastTestNode)
                        {
                            j = 0;
                        }
                        if (j == startAt)
                        {
                            break;
                        }
                    }
                }
                if (matchFound)
                {
                    matchingNodeIndexes[i] = j;
                    unmatchedTestNodes.Remove(testChildren[j]);
                }
            }
            for (int i = 0; i < numNodes; ++i)
            {
                Node nextControl = controlChildren[i];
                Node nextTest = null;
                int testIndex = -1;
                if (matchingNodeIndexes.TryGetValue(i, out int matched))
                {
                    nextTest = testChildren[matched];
                    testIndex = matched;
                }
                else if (unmatchedTestNodes.Count > 0)
                {
                    nextTest = unmatchedTestNodes[0];
                    testIndex = testChildren.IndexOf(nextTest);
                    unmatchedTestNodes.RemoveAt(0);
                }
                if (nextTest != null)
                {
                    CompareNode(nextControl, nextTest);
                    Compare(i, testIndex, nextControl, nextTest, Difference.ChildNodeListSequence);
                }
                else
                {
                    // XMLUnit 1.2 reports no difference for a control node left without a partner;
                    // with equal child counts (compared first, and fatal) there is none
                }
            }
        }

        // ElementNameQualifier: same namespace URI and local name
        private static bool QualifyForComparison(Element control, Element test)
        {
            return Equals(control.NamespaceURI, test.NamespaceURI)
                && UnNamespacedNodeName(control) == UnNamespacedNodeName(test);
        }

        private static bool IsNamespaced(Node node)
        {
            return !string.IsNullOrEmpty(node.NamespaceURI);
        }

        private static string UnNamespacedNodeName(Node node)
        {
            return IsNamespaced(node) ? node.LocalName : node.NodeName;
        }

        private static bool IsXmlnsAttribute(Node attr)
        {
            return "xmlns" == attr.Prefix || "xmlns" == attr.NodeName;
        }

        private static int NonXmlnsAttrLength(NamedNodeMap attributes)
        {
            int n = 0;
            for (int i = 0; i < attributes.Length; i++)
            {
                if (!IsXmlnsAttribute(attributes.Item(i)))
                {
                    n++;
                }
            }
            return n;
        }

        private void CompareElement(Element control, Element test)
        {
            Compare(UnNamespacedNodeName(control), UnNamespacedNodeName(test), control, test, Difference.ElementTagName);
            NamedNodeMap controlAttr = control.Attributes;
            NamedNodeMap testAttr = test.Attributes;
            Compare(NonXmlnsAttrLength(controlAttr), NonXmlnsAttrLength(testAttr), control, test, Difference.ElementNumAttributes);
            CompareElementAttributes(control, test, controlAttr, testAttr);
        }

        private void CompareElementAttributes(Element control, Element test, NamedNodeMap controlAttr, NamedNodeMap testAttr)
        {
            for (int i = 0; i < controlAttr.Length; ++i)
            {
                Attr nextAttr = (Attr)controlAttr.Item(i);
                if (IsXmlnsAttribute(nextAttr))
                {
                    continue;
                }
                bool namespaced = IsNamespaced(nextAttr);
                string attrName = UnNamespacedNodeName(nextAttr);
                Attr compareTo = namespaced
                    ? (Attr)testAttr.GetNamedItemNS(nextAttr.NamespaceURI, attrName)
                    : (Attr)testAttr.GetNamedItem(attrName);
                if (compareTo != null)
                {
                    CompareAttribute(nextAttr, compareTo);
                    Attr attributeItem = (Attr)testAttr.Item(i);
                    string testAttrName = attributeItem != null ? UnNamespacedNodeName(attributeItem) : "[attribute absent]";
                    Compare(attrName, testAttrName, nextAttr, compareTo, Difference.AttrSequence);
                }
                else
                {
                    Compare(attrName, null, control, test, Difference.AttrNameNotFound);
                }
            }
            controlTracker.ClearTrackedAttribute();
            testTracker.ClearTrackedAttribute();
        }

        private void CompareAttribute(Attr control, Attr test)
        {
            controlTracker.Visited(control);
            testTracker.Visited(test);
            Compare(control.Prefix, test.Prefix, control, test, Difference.NamespacePrefix);
            Compare(control.Value, test.Value, control, test, Difference.AttrValue);
            Compare(control.Specified, test.Specified, control, test, Difference.AttrValueExplicitlySpecified);
        }
    }
}
