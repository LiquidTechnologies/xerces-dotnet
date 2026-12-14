/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/range/RangeComparisonTest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom.Range
{
    // PORT: Range is the enclosing test namespace here, so the DOM type gets an alias
    using Range = LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ranges.Range;

    /// <summary>
    /// This class validates the implementation of DOM Ranges.
    /// We include in this test suite examples from the DOM Spec.
    /// </summary>
    [TestFixture]
    public class RangeComparisonTest
    {
        /// <summary>
        /// Builds a set of ranges that correspond to the range example from
        /// section 2.1 of the DOM range spec.  These ranges are based on a
        /// document that looks like:
        ///
        ///     <BODY><H1>Title</H1>Blah xyz.</BODY>
        ///
        /// The ranges are as follows:
        ///  Range   Start-node  Start-Offset        End-node    End-Offset
        ///   0      "Title"     2                   "Blah.."    2
        ///   1      BODY        1                   BODY        2
        ///   2      P           0                   P           1
        ///   3      "Blah.."    0                   "Blah.."    9
        ///
        /// These ranges are in sorted order based on the boundary point
        /// of the start of each range, in document order.
        ///
        /// The ending points of the ranges are not in any particular order.
        /// These ranges cover all four boundary tests as enumerated in
        /// the DOM range specification.
        /// </summary>
        private Range[] BuildRanges()
        {
            DocumentImpl doc=new LiquidTechnologies.Xerces.Dom.DocumentImpl();

            Element body = doc.CreateElement("BODY");
            doc.AppendChild(body);
            Element h1 = doc.CreateElement("H1");
            body.AppendChild(h1);
            Text title = doc.CreateTextNode("Title");
            h1.AppendChild(title);
            Element p = doc.CreateElement("P");
            body.AppendChild(p);
            Text blah = doc.CreateTextNode("Blah xyz.");
            p.AppendChild(blah);

            // We are creating the four ranges specified in the DOM example.
            Range[] ranges = new Range[4];

            ranges[0] = doc.CreateRange();
            ranges[0].SetStart( title, 2 );
            ranges[0].SetEnd( blah, 2 );

            ranges[1] = doc.CreateRange();
            ranges[1].SetStart( body, 1 );
            ranges[1].SetEnd( body, 2 );

            ranges[2] = doc.CreateRange();
            ranges[2].SetStart( p, 0 );
            ranges[2].SetEnd( p, 1 );

            ranges[3] = doc.CreateRange();
            ranges[3].SetStart( blah, 0 );
            ranges[3].SetEnd( blah, 9 );

            return ranges;
        }

        /// <summary>
        /// This table is the set of compareBoundaryPoints results you can
        /// expect to see when comparing the start-to-start points of ranges found in
        /// the DOM Spec section 2.1.  These ranges are built by the above
        /// buildRanges() method.
        /// </summary>
        private readonly int[][] results_START_TO_START = new int[][] {
        new int[] { 0, -1, -1, -1 },  // range[0].compareBoundaryPoints( range[x] )
        new int[] { 1, 0, -1, -1 },   // range[1].compareBoundaryPoints( range[x] )
        new int[] { 1, 1, 0, -1 },    // range[2].compareBoundaryPoints( range[x] )
        new int[] { 1, 1, 1, 0 },     // range[3].compareBoundaryPoints( range[x] )
    };

        /// <summary>
        /// This table is the set of compareBoundaryPoints results you can
        /// expect to see when comparing the start-to-end points of ranges found in
        /// the DOM Spec section 2.1.  These ranges are built by the above
        /// buildRanges() method.
        /// </summary>
        private readonly int[][] results_START_TO_END = new int[][] {
        new int[] { 1, 1, 1, 1 },  // range[0].compareBoundaryPoints( range[x] ) 
        new int[] { 1, 1, 1, 1 },  // range[1].compareBoundaryPoints( range[x] ) 
        new int[] { 1, 1, 1, 1 },  // range[2].compareBoundaryPoints( range[x] ) 
        new int[] { 1, 1, 1, 1 },  // range[3].compareBoundaryPoints( range[x] ) 
    };

        /// <summary>
        /// This table is the set of compareBoundaryPoints results you can
        /// expect to see when comparing the end-to-start points of ranges found in
        /// the DOM Spec section 2.1.  These ranges are built by the above
        /// buildRanges() method.
        /// </summary>
        private readonly int[][] results_END_TO_START = new int[][] {
        new int[] { -1, -1, -1, -1 },    // range[0].compareBoundaryPoints( range[x] ) 
        new int[] { -1, -1, -1, -1 },    // range[0].compareBoundaryPoints( range[x] ) 
        new int[] { -1, -1, -1, -1 },    // range[0].compareBoundaryPoints( range[x] ) 
        new int[] { -1, -1, -1, -1 },    // range[0].compareBoundaryPoints( range[x] ) 
    };

        /// <summary>
        /// This table is the set of compareBoundaryPoints results you can
        /// expect to see when comparing the end-to-end points of ranges found in
        /// the DOM Spec section 2.1.  These ranges are built by the above
        /// buildRanges() method.
        /// </summary>
        private readonly int[][] results_END_TO_END = new int[][] {
        new int[] { 0, -1, -1, -1 },       // range[0].compareBoundaryPoints( range[x] ) 
        new int[] { 1, 0, 1, 1 },          // range[1].compareBoundaryPoints( range[x] ) 
        new int[] { 1, -1, 0, 1 },         // range[2].compareBoundaryPoints( range[x] ) 
        new int[] { 1, -1, -1, 0 },        // range[3].compareBoundaryPoints( range[x] ) 
    };

        /// <summary>
        /// Utility method used to compare the Ranges from the
        /// buildRanges() method.  The caller specifies how the ranges
        /// should be compared and what the results should be.
        /// </summary>
        private void DoTestCompare(short how, int[][] results)
        {
            // get the sample ranges
            Range[] ranges = BuildRanges();

            // Compare every pair of ranges.
            for( int i=0; i<ranges.Length; ++i )
            {
                for( int j=0; j<ranges.Length; ++j )
                {
                    int result = ranges[i].CompareBoundaryPoints( how, ranges[j] );
                    ClassicAssert.IsTrue(result == results[i][j], "Compare returned the wrong value i="+i+" j="+j + " result="+result);
                }
            }
        }

        /// <summary>
        /// Using all of the sample ranges from section 2.1 of the DOM
        /// specification, compare each starting point to every other
        /// starting point.
        /// </summary>
        [Test]
        public void TestCompareStartToStart()
        {
            DoTestCompare( RangeConstants.START_TO_START, results_START_TO_START );
        }

        /// <summary>
        /// Using all of the sample ranges from section 2.1 of the DOM
        /// specification, compare each starting point to every other
        /// ending point.
        /// </summary>
        [Test]
        public void TestCompareStartToEnd()
        {
            DoTestCompare( RangeConstants.START_TO_END, results_START_TO_END );
        }

        /// <summary>
        /// Using all of the sample ranges from section 2.1 of the DOM
        /// specification, compare each ending point to every other
        /// starting point.
        /// </summary>
        [Test]
        public void TestCompareEndToStart()
        {
            DoTestCompare( RangeConstants.END_TO_START, results_END_TO_START );
        }

        /// <summary>
        /// Using all of the sample ranges from section 2.1 of the DOM
        /// specification, compare each ending point to every other
        /// ending point.
        /// </summary>
        [Test]
        public void TestCompareEndToEnd()
        {
            DoTestCompare( RangeConstants.END_TO_END, results_END_TO_END );
        }
    }
}
