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
// (org/apache/xerces/impl/dv/util/Base64.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Dv.Util
{
    /// <summary>
    /// This class provides encode/decode for RFC 2045 Base64 as
    /// defined by RFC 2045, N. Freed and N. Borenstein.
    /// RFC 2045: Multipurpose Internet Mail Extensions (MIME)
    /// Part One: Format of Internet Message Bodies. Reference
    /// 1996 Available at: http://www.ietf.org/rfc/rfc2045.txt
    /// This class is used by XML Schema binary format validation
    ///
    /// This implementation does not encode/decode streaming
    /// data. You need the data that you will encode/decode
    /// already on a byte arrray.
    /// </summary>
    public sealed class Base64
    {
        private const int BASELENGTH = 128;

        private const int LOOKUPLENGTH = 64;

        private const int TWENTYFOURBITGROUP = 24;

        private const int EIGHTBIT = 8;

        private const int SIXTEENBIT = 16;

        private const int SIXBIT = 6;

        private const int FOURBYTE = 4;

        private const int SIGN = -128;

        private const char PAD = '=';

        private static readonly bool fDebug = false;

        private static readonly sbyte[] base64Alphabet = new sbyte[BASELENGTH];

        private static readonly char[] lookUpBase64Alphabet = new char[LOOKUPLENGTH];

        static Base64()
        {

            for (int i = 0; i < BASELENGTH; ++i) {
                base64Alphabet[i] = -1;
            }
            for (int i = 'Z'; i >= 'A'; i--) {
                base64Alphabet[i] = (sbyte) (i-'A');
            }
            for (int i = 'z'; i>= 'a'; i--) {
                base64Alphabet[i] = (sbyte) ( i-'a' + 26);
            }

            for (int i = '9'; i >= '0'; i--) {
                base64Alphabet[i] = (sbyte) (i-'0' + 52);
            }

            base64Alphabet['+']  = 62;
            base64Alphabet['/']  = 63;

            for (int i = 0; i<=25; i++)
                lookUpBase64Alphabet[i] = (char)('A'+i);

            for (int i = 26,  j = 0; i<=51; i++, j++)
                lookUpBase64Alphabet[i] = (char)('a'+ j);

            for (int i = 52,  j = 0; i<=61; i++, j++)
                lookUpBase64Alphabet[i] = (char)('0' + j);
            lookUpBase64Alphabet[62] = (char)'+';
            lookUpBase64Alphabet[63] = (char)'/';
        }

        internal static bool IsWhiteSpace(char octect)
        {
            return (octect == 0x20 || octect == 0xd || octect == 0xa || octect == 0x9);
        }

        internal static bool IsPad(char octect)
        {
            return (octect == PAD);
        }

        internal static bool IsData(char octect)
        {
            return (octect < BASELENGTH && base64Alphabet[octect] != -1);
        }

        internal static bool IsBase64(char octect)
        {
            return (IsWhiteSpace(octect) || IsPad(octect) || IsData(octect));
        }

        /// <summary>Encodes hex octects into Base64</summary>
        /// <param name="binaryData">Array containing binaryData</param>
        /// <returns>Encoded Base64 array</returns>
        public static string Encode(sbyte[] binaryData)
        {

            if (binaryData == null)
                return null;

            int      lengthDataBits    = binaryData.Length*EIGHTBIT;
            if (lengthDataBits == 0) {
                return "";
            }

            int      fewerThan24bits   = lengthDataBits%TWENTYFOURBITGROUP;
            int      numberTriplets    = lengthDataBits/TWENTYFOURBITGROUP;
            int      numberQuartet     = fewerThan24bits != 0 ? numberTriplets+1 : numberTriplets;
            char[] encodedData= null;

            encodedData = new char[numberQuartet*4];

            sbyte k=0, l=0, b1=0,b2=0,b3=0;

            int encodedIndex = 0;
            int dataIndex   = 0;
            if (fDebug) {
                Console.Out.WriteLine("number of triplets = " + numberTriplets );
            }

            for (int i=0; i<numberTriplets; i++) {
                b1 = binaryData[dataIndex++];
                b2 = binaryData[dataIndex++];
                b3 = binaryData[dataIndex++];

                if (fDebug) {
                    Console.Out.WriteLine( "b1= " + b1 +", b2= " + b2 + ", b3= " + b3 );
                }

                l  = (sbyte)(b2 & 0x0f);
                k  = (sbyte)(b1 & 0x03);

                sbyte val1 = ((b1 & SIGN)==0)?(sbyte)(b1>>2):(sbyte)((b1)>>2^0xc0);

                sbyte val2 = ((b2 & SIGN)==0)?(sbyte)(b2>>4):(sbyte)((b2)>>4^0xf0);
                sbyte val3 = ((b3 & SIGN)==0)?(sbyte)(b3>>6):(sbyte)((b3)>>6^0xfc);

                if (fDebug) {
                    Console.Out.WriteLine( "val2 = " + val2 );
                    Console.Out.WriteLine( "k4   = " + (k<<4));
                    #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                    Console.Out.WriteLine( "vak  = " + (val2 | (k<<4)));
                    #pragma warning restore CS0675
                }

                encodedData[encodedIndex++] = lookUpBase64Alphabet[ val1 ];
                #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                encodedData[encodedIndex++] = lookUpBase64Alphabet[ val2 | ( k<<4 )];
                #pragma warning restore CS0675
                #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                encodedData[encodedIndex++] = lookUpBase64Alphabet[ (l <<2 ) | val3 ];
                #pragma warning restore CS0675
                encodedData[encodedIndex++] = lookUpBase64Alphabet[ b3 & 0x3f ];
            }

            // form integral number of 6-bit groups
            if (fewerThan24bits == EIGHTBIT) {
                b1 = binaryData[dataIndex];
                k = (sbyte) ( b1 &0x03 );
                if (fDebug) {
                    Console.Out.WriteLine("b1=" + b1);
                    Console.Out.WriteLine("b1<<2 = " + (b1>>2) );
                }
                sbyte val1 = ((b1 & SIGN)==0)?(sbyte)(b1>>2):(sbyte)((b1)>>2^0xc0);
                encodedData[encodedIndex++] = lookUpBase64Alphabet[ val1 ];
                encodedData[encodedIndex++] = lookUpBase64Alphabet[ k<<4 ];
                encodedData[encodedIndex++] = PAD;
                encodedData[encodedIndex++] = PAD;
            } else if (fewerThan24bits == SIXTEENBIT) {
                b1 = binaryData[dataIndex];
                b2 = binaryData[dataIndex +1 ];
                l = ( sbyte ) ( b2 &0x0f );
                k = ( sbyte ) ( b1 &0x03 );

                sbyte val1 = ((b1 & SIGN)==0)?(sbyte)(b1>>2):(sbyte)((b1)>>2^0xc0);
                sbyte val2 = ((b2 & SIGN)==0)?(sbyte)(b2>>4):(sbyte)((b2)>>4^0xf0);

                encodedData[encodedIndex++] = lookUpBase64Alphabet[ val1 ];
                #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                encodedData[encodedIndex++] = lookUpBase64Alphabet[ val2 | ( k<<4 )];
                #pragma warning restore CS0675
                encodedData[encodedIndex++] = lookUpBase64Alphabet[ l<<2 ];
                encodedData[encodedIndex++] = PAD;
            }

            return new string(encodedData);
        }

        /// <summary>Decodes Base64 data into octects</summary>
        /// <param name="encoded">string containing Base64 data</param>
        /// <returns>Array containind decoded data.</returns>
        public static sbyte[] Decode(string encoded)
        {

            if (encoded == null)
                return null;

            char[] base64Data = encoded.ToCharArray();
            // remove white spaces
            int len = RemoveWhiteSpace(base64Data);

            if (len%FOURBYTE != 0) {
                return null;//should be divisible by four
            }

            int      numberQuadruple    = (len/FOURBYTE );

            if (numberQuadruple == 0)
                return new sbyte[0];

            sbyte[] decodedData= null;
            sbyte     b1=0,b2=0,b3=0,b4=0;
            char     d1=' ',d2=' ',d3=' ',d4=' ';

            int i = 0;
            int encodedIndex = 0;
            int dataIndex    = 0;
            decodedData      = new sbyte[ (numberQuadruple)*3];

            for (; i<numberQuadruple-1; i++) {

                if (!IsData( (d1 = base64Data[dataIndex++]) )||
                    !IsData( (d2 = base64Data[dataIndex++]) )||
                    !IsData( (d3 = base64Data[dataIndex++]) )||
                    !IsData( (d4 = base64Data[dataIndex++]) ))
                    return null;//if found "no data" just return null

                b1 = base64Alphabet[d1];
                b2 = base64Alphabet[d2];
                b3 = base64Alphabet[d3];
                b4 = base64Alphabet[d4];

                decodedData[encodedIndex++] = (sbyte)(  b1 <<2 | b2>>4 ) ;
                decodedData[encodedIndex++] = (sbyte)(((b2 & 0xf)<<4 ) |( (b3>>2) & 0xf) );
                #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                decodedData[encodedIndex++] = (sbyte)( b3<<6 | b4 );
                #pragma warning restore CS0675
            }

            if (!IsData( (d1 = base64Data[dataIndex++]) ) ||
                !IsData( (d2 = base64Data[dataIndex++]) )) {
                return null;//if found "no data" just return null
            }

            b1 = base64Alphabet[d1];
            b2 = base64Alphabet[d2];

            d3 = base64Data[dataIndex++];
            d4 = base64Data[dataIndex++];
            if (!IsData( (d3 ) ) ||
                !IsData( (d4 ) )) {//Check if they are PAD characters
                if (IsPad( d3 ) && IsPad( d4)) {               //Two PAD e.g. 3c[Pad][Pad]
                    if ((b2 & 0xf) != 0)//last 4 bits should be zero
                        return null;
                    sbyte[] tmp = new sbyte[ i*3 + 1 ];
                    Array.Copy( decodedData, 0, tmp, 0, i*3 );
                    tmp[encodedIndex]   = (sbyte)(  b1 <<2 | b2>>4 ) ;
                    return tmp;
                } else if (!IsPad( d3) && IsPad(d4)) {               //One PAD  e.g. 3cQ[Pad]
                    b3 = base64Alphabet[ d3 ];
                    if ((b3 & 0x3 ) != 0)//last 2 bits should be zero
                        return null;
                    sbyte[] tmp = new sbyte[ i*3 + 2 ];
                    Array.Copy( decodedData, 0, tmp, 0, i*3 );
                    tmp[encodedIndex++] = (sbyte)(  b1 <<2 | b2>>4 );
                    tmp[encodedIndex]   = (sbyte)(((b2 & 0xf)<<4 ) |( (b3>>2) & 0xf) );
                    return tmp;
                } else {
                    return null;//an error  like "3c[Pad]r", "3cdX", "3cXd", "3cXX" where X is non data
                }
            } else { //No PAD e.g 3cQl
                b3 = base64Alphabet[ d3 ];
                b4 = base64Alphabet[ d4 ];
                decodedData[encodedIndex++] = (sbyte)(  b1 <<2 | b2>>4 ) ;
                decodedData[encodedIndex++] = (sbyte)(((b2 & 0xf)<<4 ) |( (b3>>2) & 0xf) );
                #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                decodedData[encodedIndex++] = (sbyte)( b3<<6 | b4 );
                #pragma warning restore CS0675

            }

            return decodedData;
        }

        /// <summary>remove WhiteSpace from MIME containing encoded Base64 data.</summary>
        /// <param name="data">the byte array of base64 data (with WS)</param>
        /// <returns>the new length</returns>
        internal static int RemoveWhiteSpace(char[] data)
        {
            if (data == null)
                return 0;

            // count characters that's not whitespace
            int newSize = 0;
            int len = data.Length;
            for (int i = 0; i < len; i++) {
                if (!IsWhiteSpace(data[i]))
                    data[newSize++] = data[i];
            }
            return newSize;
        }
    }
}
