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
// (org/apache/xerces/impl/dv/util/HexBin.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Dv.Util
{
    /// <summary>
    /// format validation
    ///
    /// This class encodes/decodes hexadecimal data
    /// </summary>
    public sealed class HexBin
    {
        private const int BASELENGTH = 128;

        private const int LOOKUPLENGTH = 16;

        private static readonly sbyte[] hexNumberTable = new sbyte[BASELENGTH];

        private static readonly char[] lookUpHexAlphabet = new char[LOOKUPLENGTH];

        static HexBin()
        {
            for (int i = 0; i < BASELENGTH; i++ ) {
                hexNumberTable[i] = -1;
            }
            for ( int i = '9'; i >= '0'; i--) {
                hexNumberTable[i] = (sbyte) (i-'0');
            }
            for ( int i = 'F'; i>= 'A'; i--) {
                hexNumberTable[i] = (sbyte) ( i-'A' + 10 );
            }
            for ( int i = 'f'; i>= 'a'; i--) {
               hexNumberTable[i] = (sbyte) ( i-'a' + 10 );
            }

            for(int i = 0; i<10; i++ ) {
                lookUpHexAlphabet[i] = (char)('0'+i);
            }
            for(int i = 10; i<=15; i++ ) {
                lookUpHexAlphabet[i] = (char)('A'+i -10);
            }
        }

        /// <summary>Encode a byte array to hex string</summary>
        /// <param name="binaryData">array of byte to encode</param>
        /// <returns>return encoded string</returns>
        public static string Encode(sbyte[] binaryData)
        {
            if (binaryData == null)
                return null;
            int lengthData   = binaryData.Length;
            int lengthEncode = lengthData * 2;
            char[] encodedData = new char[lengthEncode];
            int temp;
            for (int i = 0; i < lengthData; i++) {
                temp = binaryData[i];
                if (temp < 0)
                    temp += 256;
                encodedData[i*2] = lookUpHexAlphabet[temp >> 4];
                encodedData[i*2+1] = lookUpHexAlphabet[temp & 0xf];
            }
            return new string(encodedData);
        }

        /// <summary>Decode hex string to a byte array</summary>
        /// <param name="encoded">encoded string</param>
        /// <returns>return array of byte to encode</returns>
        public static sbyte[] Decode(string encoded)
        {
            if (encoded == null)
                return null;
            int lengthData = encoded.Length;
            if (lengthData % 2 != 0)
                return null;

            char[] binaryData = encoded.ToCharArray();
            int lengthDecode = lengthData / 2;
            sbyte[] decodedData = new sbyte[lengthDecode];
            sbyte temp1, temp2;
            char tempChar;
            for( int i = 0; i<lengthDecode; i++ ){
                tempChar = binaryData[i*2];
                temp1 = unchecked((sbyte)((tempChar < BASELENGTH) ? hexNumberTable[tempChar] : -1));
                if (temp1 == -1)
                    return null;
                tempChar = binaryData[i*2+1];
                temp2 = unchecked((sbyte)((tempChar < BASELENGTH) ? hexNumberTable[tempChar] : -1));
                if (temp2 == -1)
                    return null;
                #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                decodedData[i] = (sbyte)((temp1 << 4) | temp2);
                #pragma warning restore CS0675
            }
            return decodedData;
        }
    }
}
