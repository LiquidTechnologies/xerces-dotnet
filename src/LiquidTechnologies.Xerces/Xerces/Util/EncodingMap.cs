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
// (org/apache/xerces/util/EncodingMap.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using System.Collections;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// EncodingMap is a convenience class which handles conversions between IANA encoding names and
    /// Java encoding names, and vice versa. The encoding names used in XML instance documents
    /// <strong>must</strong> be the IANA encoding names specified or one of the aliases for
    /// those names which IANA defines.
    ///
    /// <table>
    ///  <caption>Mapping between IANA encoding names and Java encoding names</caption>
    ///  <tr>
    ///      <td>
    ///          <strong>Common Name</strong>
    ///      </td>
    ///      <td>
    ///          <strong>Use this name in XML files</strong>
    ///      </td>
    ///      <td>
    ///          <strong>Name Type</strong>
    ///      </td>
    ///      <td>
    ///          <strong>Xerces converts to this Java Encoder Name</strong>
    ///      </td>
    ///  </tr>
    ///  <tr>
    ///      <td>8 bit Unicode</td>
    ///      <td>UTF-8</td>
    ///      <td>IANA</td>
    ///      <td>UTF8</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin 1</td>
    ///      <td>ISO-8859-1</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-1</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin 2</td>
    ///      <td>ISO-8859-2</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-2</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin 3</td>
    ///      <td>ISO-8859-3</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-3</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin 4</td>
    ///      <td>ISO-8859-4</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-4</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin Cyrillic</td>
    ///      <td>ISO-8859-5</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-5</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin Arabic</td>
    ///      <td>ISO-8859-6</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-6</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin Greek</td>
    ///      <td>ISO-8859-7</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-7</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin Hebrew</td>
    ///      <td>ISO-8859-8</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-8</td>
    ///  </tr>
    ///  <tr>
    ///      <td>ISO Latin 5</td>
    ///      <td>ISO-8859-9</td>
    ///      <td>MIME</td>
    ///      <td>ISO-8859-9</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: US</td>
    ///      <td>ebcdic-cp-us</td>
    ///      <td>IANA</td>
    ///      <td>cp037</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Canada</td>
    ///      <td>ebcdic-cp-ca</td>
    ///      <td>IANA</td>
    ///      <td>cp037</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Netherlands</td>
    ///      <td>ebcdic-cp-nl</td>
    ///      <td>IANA</td>
    ///      <td>cp037</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Denmark</td>
    ///      <td>ebcdic-cp-dk</td>
    ///      <td>IANA</td>
    ///      <td>cp277</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Norway</td>
    ///      <td>ebcdic-cp-no</td>
    ///      <td>IANA</td>
    ///      <td>cp277</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Finland</td>
    ///      <td>ebcdic-cp-fi</td>
    ///      <td>IANA</td>
    ///      <td>cp278</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Sweden</td>
    ///      <td>ebcdic-cp-se</td>
    ///      <td>IANA</td>
    ///      <td>cp278</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Italy</td>
    ///      <td>ebcdic-cp-it</td>
    ///      <td>IANA</td>
    ///      <td>cp280</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Spain, Latin America</td>
    ///      <td>ebcdic-cp-es</td>
    ///      <td>IANA</td>
    ///      <td>cp284</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Great Britain</td>
    ///      <td>ebcdic-cp-gb</td>
    ///      <td>IANA</td>
    ///      <td>cp285</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: France</td>
    ///      <td>ebcdic-cp-fr</td>
    ///      <td>IANA</td>
    ///      <td>cp297</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Arabic</td>
    ///      <td>ebcdic-cp-ar1</td>
    ///      <td>IANA</td>
    ///      <td>cp420</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Hebrew</td>
    ///      <td>ebcdic-cp-he</td>
    ///      <td>IANA</td>
    ///      <td>cp424</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Switzerland</td>
    ///      <td>ebcdic-cp-ch</td>
    ///      <td>IANA</td>
    ///      <td>cp500</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Roece</td>
    ///      <td>ebcdic-cp-roece</td>
    ///      <td>IANA</td>
    ///      <td>cp870</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Yugoslavia</td>
    ///      <td>ebcdic-cp-yu</td>
    ///      <td>IANA</td>
    ///      <td>cp870</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Iceland</td>
    ///      <td>ebcdic-cp-is</td>
    ///      <td>IANA</td>
    ///      <td>cp871</td>
    ///  </tr>
    ///  <tr>
    ///      <td>EBCDIC: Urdu</td>
    ///      <td>ebcdic-cp-ar2</td>
    ///      <td>IANA</td>
    ///      <td>cp918</td>
    ///  </tr>
    ///  <tr>
    ///      <td>Chinese for PRC, mixed 1/2 byte</td>
    ///      <td>gb2312</td>
    ///      <td>MIME</td>
    ///      <td>GB2312</td>
    ///  </tr>
    ///  <tr>
    ///      <td>Extended Unix Code, packed for Japanese</td>
    ///      <td>euc-jp</td>
    ///      <td>MIME</td>
    ///      <td>eucjis</td>
    ///  </tr>
    ///  <tr>
    ///      <td>Japanese: iso-2022-jp</td>
    ///      <td>iso-2020-jp</td>
    ///      <td>MIME</td>
    ///      <td>JIS</td>
    ///  </tr>
    ///  <tr>
    ///      <td>Japanese: Shift JIS</td>
    ///      <td>Shift_JIS</td>
    ///      <td>MIME</td>
    ///      <td>SJIS</td>
    ///  </tr>
    ///  <tr>
    ///      <td>Chinese: Big5</td>
    ///      <td>Big5</td>
    ///      <td>MIME</td>
    ///      <td>Big5</td>
    ///  </tr>
    ///  <tr>
    ///      <td>Extended Unix Code, packed for Korean</td>
    ///      <td>euc-kr</td>
    ///      <td>MIME</td>
    ///      <td>iso2022kr</td>
    ///  </tr>
    ///  <tr>
    ///      <td>Cyrillic</td>
    ///      <td>koi8-r</td>
    ///      <td>MIME</td>
    ///      <td>koi8-r</td>
    ///  </tr>
    /// </table>
    /// </summary>
    public class EncodingMap
    {
        //
        // Data
        //
        /// <summary>fIANA2JavaMap</summary>
        protected internal static readonly Hashtable fIANA2JavaMap = new Hashtable();

        /// <summary>fJava2IANAMap</summary>
        protected internal static readonly Hashtable fJava2IANAMap = new Hashtable();

        //
        // Static initialization
        //
        static EncodingMap()
        {

            // add IANA to Java encoding mappings.
            fIANA2JavaMap["BIG5"] = "Big5";
            fIANA2JavaMap["CSBIG5"] = "Big5";
            fIANA2JavaMap["CP037"] = "CP037";
            fIANA2JavaMap["IBM037"] = "CP037";
            fIANA2JavaMap["CSIBM037"] = "CP037";
            fIANA2JavaMap["EBCDIC-CP-US"] = "CP037";
            fIANA2JavaMap["EBCDIC-CP-CA"] = "CP037";
            fIANA2JavaMap["EBCDIC-CP-NL"] = "CP037";
            fIANA2JavaMap["EBCDIC-CP-WT"] = "CP037";
            fIANA2JavaMap["IBM273"] = "CP273";
            fIANA2JavaMap["CP273"] = "CP273";
            fIANA2JavaMap["CSIBM273"] = "CP273";
            fIANA2JavaMap["IBM277"] = "CP277";
            fIANA2JavaMap["CP277"] = "CP277";
            fIANA2JavaMap["CSIBM277"] = "CP277";
            fIANA2JavaMap["EBCDIC-CP-DK"] = "CP277";
            fIANA2JavaMap["EBCDIC-CP-NO"] = "CP277";
            fIANA2JavaMap["IBM278"] = "CP278";
            fIANA2JavaMap["CP278"] = "CP278";
            fIANA2JavaMap["CSIBM278"] = "CP278";
            fIANA2JavaMap["EBCDIC-CP-FI"] = "CP278";
            fIANA2JavaMap["EBCDIC-CP-SE"] = "CP278";
            fIANA2JavaMap["IBM280"] = "CP280";
            fIANA2JavaMap["CP280"] = "CP280";
            fIANA2JavaMap["CSIBM280"] = "CP280";
            fIANA2JavaMap["EBCDIC-CP-IT"] = "CP280";
            fIANA2JavaMap["IBM284"] = "CP284";
            fIANA2JavaMap["CP284"] = "CP284";
            fIANA2JavaMap["CSIBM284"] = "CP284";
            fIANA2JavaMap["EBCDIC-CP-ES"] = "CP284";
            fIANA2JavaMap["EBCDIC-CP-GB"] = "CP285";
            fIANA2JavaMap["IBM285"] = "CP285";
            fIANA2JavaMap["CP285"] = "CP285";
            fIANA2JavaMap["CSIBM285"] = "CP285";
            fIANA2JavaMap["EBCDIC-JP-KANA"] = "CP290";
            fIANA2JavaMap["IBM290"] = "CP290";
            fIANA2JavaMap["CP290"] = "CP290";
            fIANA2JavaMap["CSIBM290"] = "CP290";
            fIANA2JavaMap["EBCDIC-CP-FR"] = "CP297";
            fIANA2JavaMap["IBM297"] = "CP297";
            fIANA2JavaMap["CP297"] = "CP297";
            fIANA2JavaMap["CSIBM297"] = "CP297";
            fIANA2JavaMap["EBCDIC-CP-AR1"] = "CP420";
            fIANA2JavaMap["IBM420"] = "CP420";
            fIANA2JavaMap["CP420"] = "CP420";
            fIANA2JavaMap["CSIBM420"] = "CP420";
            fIANA2JavaMap["EBCDIC-CP-HE"] = "CP424";
            fIANA2JavaMap["IBM424"] = "CP424";
            fIANA2JavaMap["CP424"] = "CP424";
            fIANA2JavaMap["CSIBM424"] = "CP424";
            fIANA2JavaMap["IBM437"] = "CP437";
            fIANA2JavaMap["437"] = "CP437";
            fIANA2JavaMap["CP437"] = "CP437";
            fIANA2JavaMap["CSPC8CODEPAGE437"] = "CP437";
            fIANA2JavaMap["EBCDIC-CP-CH"] = "CP500";
            fIANA2JavaMap["IBM500"] = "CP500";
            fIANA2JavaMap["CP500"] = "CP500";
            fIANA2JavaMap["CSIBM500"] = "CP500";
            fIANA2JavaMap["EBCDIC-CP-CH"] = "CP500";
            fIANA2JavaMap["EBCDIC-CP-BE"] = "CP500";
            fIANA2JavaMap["IBM775"] = "CP775";
            fIANA2JavaMap["CP775"] = "CP775";
            fIANA2JavaMap["CSPC775BALTIC"] = "CP775";
            fIANA2JavaMap["IBM850"] = "CP850";
            fIANA2JavaMap["850"] = "CP850";
            fIANA2JavaMap["CP850"] = "CP850";
            fIANA2JavaMap["CSPC850MULTILINGUAL"] = "CP850";
            fIANA2JavaMap["IBM852"] = "CP852";
            fIANA2JavaMap["852"] = "CP852";
            fIANA2JavaMap["CP852"] = "CP852";
            fIANA2JavaMap["CSPCP852"] = "CP852";
            fIANA2JavaMap["IBM855"] = "CP855";
            fIANA2JavaMap["855"] = "CP855";
            fIANA2JavaMap["CP855"] = "CP855";
            fIANA2JavaMap["CSIBM855"] = "CP855";
            fIANA2JavaMap["IBM857"] = "CP857";
            fIANA2JavaMap["857"] = "CP857";
            fIANA2JavaMap["CP857"] = "CP857";
            fIANA2JavaMap["CSIBM857"] = "CP857";
            fIANA2JavaMap["IBM00858"] = "CP858";
            fIANA2JavaMap["CP00858"] = "CP858";
            fIANA2JavaMap["CCSID00858"] = "CP858";
            fIANA2JavaMap["IBM860"] = "CP860";
            fIANA2JavaMap["860"] = "CP860";
            fIANA2JavaMap["CP860"] = "CP860";
            fIANA2JavaMap["CSIBM860"] = "CP860";
            fIANA2JavaMap["IBM861"] = "CP861";
            fIANA2JavaMap["861"] = "CP861";
            fIANA2JavaMap["CP861"] = "CP861";
            fIANA2JavaMap["CP-IS"] = "CP861";
            fIANA2JavaMap["CSIBM861"] = "CP861";
            fIANA2JavaMap["IBM862"] = "CP862";
            fIANA2JavaMap["862"] = "CP862";
            fIANA2JavaMap["CP862"] = "CP862";
            fIANA2JavaMap["CSPC862LATINHEBREW"] = "CP862";
            fIANA2JavaMap["IBM863"] = "CP863";
            fIANA2JavaMap["863"] = "CP863";
            fIANA2JavaMap["CP863"] = "CP863";
            fIANA2JavaMap["CSIBM863"] = "CP863";
            fIANA2JavaMap["IBM864"] = "CP864";
            fIANA2JavaMap["CP864"] = "CP864";
            fIANA2JavaMap["CSIBM864"] = "CP864";
            fIANA2JavaMap["IBM865"] = "CP865";
            fIANA2JavaMap["865"] = "CP865";
            fIANA2JavaMap["CP865"] = "CP865";
            fIANA2JavaMap["CSIBM865"] = "CP865";
            fIANA2JavaMap["IBM866"] = "CP866";
            fIANA2JavaMap["866"] = "CP866";
            fIANA2JavaMap["CP866"] = "CP866";
            fIANA2JavaMap["CSIBM866"] = "CP866";
            fIANA2JavaMap["IBM868"] = "CP868";
            fIANA2JavaMap["CP868"] = "CP868";
            fIANA2JavaMap["CSIBM868"] = "CP868";
            fIANA2JavaMap["CP-AR"] = "CP868";
            fIANA2JavaMap["IBM869"] = "CP869";
            fIANA2JavaMap["CP869"] = "CP869";
            fIANA2JavaMap["CSIBM869"] = "CP869";
            fIANA2JavaMap["CP-GR"] = "CP869";
            fIANA2JavaMap["IBM870"] = "CP870";
            fIANA2JavaMap["CP870"] = "CP870";
            fIANA2JavaMap["CSIBM870"] = "CP870";
            fIANA2JavaMap["EBCDIC-CP-ROECE"] = "CP870";
            fIANA2JavaMap["EBCDIC-CP-YU"] = "CP870";
            fIANA2JavaMap["IBM871"] = "CP871";
            fIANA2JavaMap["CP871"] = "CP871";
            fIANA2JavaMap["CSIBM871"] = "CP871";
            fIANA2JavaMap["EBCDIC-CP-IS"] = "CP871";
            fIANA2JavaMap["IBM918"] = "CP918";
            fIANA2JavaMap["CP918"] = "CP918";
            fIANA2JavaMap["CSIBM918"] = "CP918";
            fIANA2JavaMap["EBCDIC-CP-AR2"] = "CP918";
            fIANA2JavaMap["IBM00924"] = "CP924";
            fIANA2JavaMap["CP00924"] = "CP924";
            fIANA2JavaMap["CCSID00924"] = "CP924";
            // is this an error???
            fIANA2JavaMap["EBCDIC-LATIN9--EURO"] = "CP924";
            fIANA2JavaMap["IBM1026"] = "CP1026";
            fIANA2JavaMap["CP1026"] = "CP1026";
            fIANA2JavaMap["CSIBM1026"] = "CP1026";
            fIANA2JavaMap["IBM01140"] = "Cp1140";
            fIANA2JavaMap["CP01140"] = "Cp1140";
            fIANA2JavaMap["CCSID01140"] = "Cp1140";
            fIANA2JavaMap["IBM01141"] = "Cp1141";
            fIANA2JavaMap["CP01141"] = "Cp1141";
            fIANA2JavaMap["CCSID01141"] = "Cp1141";
            fIANA2JavaMap["IBM01142"] = "Cp1142";
            fIANA2JavaMap["CP01142"] = "Cp1142";
            fIANA2JavaMap["CCSID01142"] = "Cp1142";
            fIANA2JavaMap["IBM01143"] = "Cp1143";
            fIANA2JavaMap["CP01143"] = "Cp1143";
            fIANA2JavaMap["CCSID01143"] = "Cp1143";
            fIANA2JavaMap["IBM01144"] = "Cp1144";
            fIANA2JavaMap["CP01144"] = "Cp1144";
            fIANA2JavaMap["CCSID01144"] = "Cp1144";
            fIANA2JavaMap["IBM01145"] = "Cp1145";
            fIANA2JavaMap["CP01145"] = "Cp1145";
            fIANA2JavaMap["CCSID01145"] = "Cp1145";
            fIANA2JavaMap["IBM01146"] = "Cp1146";
            fIANA2JavaMap["CP01146"] = "Cp1146";
            fIANA2JavaMap["CCSID01146"] = "Cp1146";
            fIANA2JavaMap["IBM01147"] = "Cp1147";
            fIANA2JavaMap["CP01147"] = "Cp1147";
            fIANA2JavaMap["CCSID01147"] = "Cp1147";
            fIANA2JavaMap["IBM01148"] = "Cp1148";
            fIANA2JavaMap["CP01148"] = "Cp1148";
            fIANA2JavaMap["CCSID01148"] = "Cp1148";
            fIANA2JavaMap["IBM01149"] = "Cp1149";
            fIANA2JavaMap["CP01149"] = "Cp1149";
            fIANA2JavaMap["CCSID01149"] = "Cp1149";
            fIANA2JavaMap["EUC-JP"] = "EUCJIS";
            fIANA2JavaMap["CSEUCPKDFMTJAPANESE"] = "EUCJIS";
            fIANA2JavaMap["EXTENDED_UNIX_CODE_PACKED_FORMAT_FOR_JAPANESE"] = "EUCJIS";
            fIANA2JavaMap["EUC-KR"] = "KSC5601";
            fIANA2JavaMap["CSEUCKR"] = "KSC5601";
            fIANA2JavaMap["KS_C_5601-1987"] = "KS_C_5601-1987";
            fIANA2JavaMap["ISO-IR-149"] = "KS_C_5601-1987";
            fIANA2JavaMap["KS_C_5601-1989"] = "KS_C_5601-1987";
            fIANA2JavaMap["KSC_5601"] = "KS_C_5601-1987";
            fIANA2JavaMap["KOREAN"] = "KS_C_5601-1987";
            fIANA2JavaMap["CSKSC56011987"] = "KS_C_5601-1987";
            fIANA2JavaMap["GB2312"] = "GB2312";
            fIANA2JavaMap["CSGB2312"] = "GB2312";
            fIANA2JavaMap["ISO-2022-JP"] = "JIS";
            fIANA2JavaMap["CSISO2022JP"] = "JIS";
            fIANA2JavaMap["ISO-2022-KR"] = "ISO2022KR";
            fIANA2JavaMap["CSISO2022KR"] = "ISO2022KR";
            fIANA2JavaMap["ISO-2022-CN"] = "ISO2022CN";

            fIANA2JavaMap["X0201"] = "JIS0201";
            fIANA2JavaMap["CSISO13JISC6220JP"] = "JIS0201";
            fIANA2JavaMap["X0208"] = "JIS0208";
            fIANA2JavaMap["ISO-IR-87"] = "JIS0208";
            fIANA2JavaMap["X0208dbiJIS_X0208-1983"] = "JIS0208";
            fIANA2JavaMap["CSISO87JISX0208"] = "JIS0208";
            fIANA2JavaMap["X0212"] = "JIS0212";
            fIANA2JavaMap["ISO-IR-159"] = "JIS0212";
            fIANA2JavaMap["CSISO159JISX02121990"] = "JIS0212";
            fIANA2JavaMap["GB18030"] = "GB18030";
            fIANA2JavaMap["GBK"] = "GBK";
            fIANA2JavaMap["CP936"] = "GBK";
            fIANA2JavaMap["MS936"] = "GBK";
            fIANA2JavaMap["WINDOWS-936"] = "GBK";
            fIANA2JavaMap["SHIFT_JIS"] = "SJIS";
            fIANA2JavaMap["CSSHIFTJIS"] = "SJIS";
            fIANA2JavaMap["MS_KANJI"] = "SJIS";
            fIANA2JavaMap["WINDOWS-31J"] = "MS932";
            fIANA2JavaMap["CSWINDOWS31J"] = "MS932";

            // Add support for Cp1252 and its friends
            fIANA2JavaMap["WINDOWS-1250"] = "Cp1250";
            fIANA2JavaMap["WINDOWS-1251"] = "Cp1251";
            fIANA2JavaMap["WINDOWS-1252"] = "Cp1252";
            fIANA2JavaMap["WINDOWS-1253"] = "Cp1253";
            fIANA2JavaMap["WINDOWS-1254"] = "Cp1254";
            fIANA2JavaMap["WINDOWS-1255"] = "Cp1255";
            fIANA2JavaMap["WINDOWS-1256"] = "Cp1256";
            fIANA2JavaMap["WINDOWS-1257"] = "Cp1257";
            fIANA2JavaMap["WINDOWS-1258"] = "Cp1258";
            fIANA2JavaMap["TIS-620"] = "TIS620";

            fIANA2JavaMap["ISO-8859-1"] = "ISO8859_1";
            fIANA2JavaMap["ISO-IR-100"] = "ISO8859_1";
            fIANA2JavaMap["ISO_8859-1"] = "ISO8859_1";
            fIANA2JavaMap["LATIN1"] = "ISO8859_1";
            fIANA2JavaMap["CSISOLATIN1"] = "ISO8859_1";
            fIANA2JavaMap["L1"] = "ISO8859_1";
            fIANA2JavaMap["IBM819"] = "ISO8859_1";
            fIANA2JavaMap["CP819"] = "ISO8859_1";

            fIANA2JavaMap["ISO-8859-2"] = "ISO8859_2";
            fIANA2JavaMap["ISO-IR-101"] = "ISO8859_2";
            fIANA2JavaMap["ISO_8859-2"] = "ISO8859_2";
            fIANA2JavaMap["LATIN2"] = "ISO8859_2";
            fIANA2JavaMap["CSISOLATIN2"] = "ISO8859_2";
            fIANA2JavaMap["L2"] = "ISO8859_2";

            fIANA2JavaMap["ISO-8859-3"] = "ISO8859_3";
            fIANA2JavaMap["ISO-IR-109"] = "ISO8859_3";
            fIANA2JavaMap["ISO_8859-3"] = "ISO8859_3";
            fIANA2JavaMap["LATIN3"] = "ISO8859_3";
            fIANA2JavaMap["CSISOLATIN3"] = "ISO8859_3";
            fIANA2JavaMap["L3"] = "ISO8859_3";

            fIANA2JavaMap["ISO-8859-4"] = "ISO8859_4";
            fIANA2JavaMap["ISO-IR-110"] = "ISO8859_4";
            fIANA2JavaMap["ISO_8859-4"] = "ISO8859_4";
            fIANA2JavaMap["LATIN4"] = "ISO8859_4";
            fIANA2JavaMap["CSISOLATIN4"] = "ISO8859_4";
            fIANA2JavaMap["L4"] = "ISO8859_4";

            fIANA2JavaMap["ISO-8859-5"] = "ISO8859_5";
            fIANA2JavaMap["ISO-IR-144"] = "ISO8859_5";
            fIANA2JavaMap["ISO_8859-5"] = "ISO8859_5";
            fIANA2JavaMap["CYRILLIC"] = "ISO8859_5";
            fIANA2JavaMap["CSISOLATINCYRILLIC"] = "ISO8859_5";

            fIANA2JavaMap["ISO-8859-6"] = "ISO8859_6";
            fIANA2JavaMap["ISO-IR-127"] = "ISO8859_6";
            fIANA2JavaMap["ISO_8859-6"] = "ISO8859_6";
            fIANA2JavaMap["ECMA-114"] = "ISO8859_6";
            fIANA2JavaMap["ASMO-708"] = "ISO8859_6";
            fIANA2JavaMap["ARABIC"] = "ISO8859_6";
            fIANA2JavaMap["CSISOLATINARABIC"] = "ISO8859_6";

            fIANA2JavaMap["ISO-8859-7"] = "ISO8859_7";
            fIANA2JavaMap["ISO-IR-126"] = "ISO8859_7";
            fIANA2JavaMap["ISO_8859-7"] = "ISO8859_7";
            fIANA2JavaMap["ELOT_928"] = "ISO8859_7";
            fIANA2JavaMap["ECMA-118"] = "ISO8859_7";
            fIANA2JavaMap["GREEK"] = "ISO8859_7";
            fIANA2JavaMap["CSISOLATINGREEK"] = "ISO8859_7";
            fIANA2JavaMap["GREEK8"] = "ISO8859_7";

            fIANA2JavaMap["ISO-8859-8"] = "ISO8859_8";
            fIANA2JavaMap["ISO-8859-8-I"] = "ISO8859_8"; // added since this encoding only differs w.r.t. presentation
            fIANA2JavaMap["ISO-IR-138"] = "ISO8859_8";
            fIANA2JavaMap["ISO_8859-8"] = "ISO8859_8";
            fIANA2JavaMap["HEBREW"] = "ISO8859_8";
            fIANA2JavaMap["CSISOLATINHEBREW"] = "ISO8859_8";

            fIANA2JavaMap["ISO-8859-9"] = "ISO8859_9";
            fIANA2JavaMap["ISO-IR-148"] = "ISO8859_9";
            fIANA2JavaMap["ISO_8859-9"] = "ISO8859_9";
            fIANA2JavaMap["LATIN5"] = "ISO8859_9";
            fIANA2JavaMap["CSISOLATIN5"] = "ISO8859_9";
            fIANA2JavaMap["L5"] = "ISO8859_9";

            fIANA2JavaMap["ISO-8859-13"] = "ISO8859_13";

            fIANA2JavaMap["ISO-8859-15"] = "ISO8859_15_FDIS";
            fIANA2JavaMap["ISO_8859-15"] = "ISO8859_15_FDIS";
            fIANA2JavaMap["LATIN-9"] = "ISO8859_15_FDIS";

            fIANA2JavaMap["KOI8-R"] = "KOI8_R";
            fIANA2JavaMap["CSKOI8R"] = "KOI8_R";
            fIANA2JavaMap["US-ASCII"] = "ASCII";
            fIANA2JavaMap["ISO-IR-6"] = "ASCII";
            fIANA2JavaMap["ANSI_X3.4-1968"] = "ASCII";
            fIANA2JavaMap["ANSI_X3.4-1986"] = "ASCII";
            fIANA2JavaMap["ISO_646.IRV:1991"] = "ASCII";
            fIANA2JavaMap["ASCII"] = "ASCII";
            fIANA2JavaMap["CSASCII"] = "ASCII";
            fIANA2JavaMap["ISO646-US"] = "ASCII";
            fIANA2JavaMap["US"] = "ASCII";
            fIANA2JavaMap["IBM367"] = "ASCII";
            fIANA2JavaMap["CP367"] = "ASCII";
            fIANA2JavaMap["UTF-8"] = "UTF8";
            fIANA2JavaMap["UTF-16"] = "UTF-16";
            fIANA2JavaMap["UTF-16BE"] = "UnicodeBig";
            fIANA2JavaMap["UTF-16LE"] = "UnicodeLittle";

            // support for 1047, as proposed to be added to the
            // IANA registry in
            // http://lists.w3.org/Archives/Public/ietf-charset/2002JulSep/0049.html
            fIANA2JavaMap["IBM-1047"] = "Cp1047";
            fIANA2JavaMap["IBM1047"] = "Cp1047";
            fIANA2JavaMap["CP1047"] = "Cp1047";

            // Adding new aliases as proposed in
            // http://lists.w3.org/Archives/Public/ietf-charset/2002JulSep/0058.html
            fIANA2JavaMap["IBM-37"] = "CP037";
            fIANA2JavaMap["IBM-273"] = "CP273";
            fIANA2JavaMap["IBM-277"] = "CP277";
            fIANA2JavaMap["IBM-278"] = "CP278";
            fIANA2JavaMap["IBM-280"] = "CP280";
            fIANA2JavaMap["IBM-284"] = "CP284";
            fIANA2JavaMap["IBM-285"] = "CP285";
            fIANA2JavaMap["IBM-290"] = "CP290";
            fIANA2JavaMap["IBM-297"] = "CP297";
            fIANA2JavaMap["IBM-420"] = "CP420";
            fIANA2JavaMap["IBM-424"] = "CP424";
            fIANA2JavaMap["IBM-437"] = "CP437";
            fIANA2JavaMap["IBM-500"] = "CP500";
            fIANA2JavaMap["IBM-775"] = "CP775";
            fIANA2JavaMap["IBM-850"] = "CP850";
            fIANA2JavaMap["IBM-852"] = "CP852";
            fIANA2JavaMap["IBM-855"] = "CP855";
            fIANA2JavaMap["IBM-857"] = "CP857";
            fIANA2JavaMap["IBM-858"] = "CP858";
            fIANA2JavaMap["IBM-860"] = "CP860";
            fIANA2JavaMap["IBM-861"] = "CP861";
            fIANA2JavaMap["IBM-862"] = "CP862";
            fIANA2JavaMap["IBM-863"] = "CP863";
            fIANA2JavaMap["IBM-864"] = "CP864";
            fIANA2JavaMap["IBM-865"] = "CP865";
            fIANA2JavaMap["IBM-866"] = "CP866";
            fIANA2JavaMap["IBM-868"] = "CP868";
            fIANA2JavaMap["IBM-869"] = "CP869";
            fIANA2JavaMap["IBM-870"] = "CP870";
            fIANA2JavaMap["IBM-871"] = "CP871";
            fIANA2JavaMap["IBM-918"] = "CP918";
            fIANA2JavaMap["IBM-924"] = "CP924";
            fIANA2JavaMap["IBM-1026"] = "CP1026";
            fIANA2JavaMap["IBM-1140"] = "Cp1140";
            fIANA2JavaMap["IBM-1141"] = "Cp1141";
            fIANA2JavaMap["IBM-1142"] = "Cp1142";
            fIANA2JavaMap["IBM-1143"] = "Cp1143";
            fIANA2JavaMap["IBM-1144"] = "Cp1144";
            fIANA2JavaMap["IBM-1145"] = "Cp1145";
            fIANA2JavaMap["IBM-1146"] = "Cp1146";
            fIANA2JavaMap["IBM-1147"] = "Cp1147";
            fIANA2JavaMap["IBM-1148"] = "Cp1148";
            fIANA2JavaMap["IBM-1149"] = "Cp1149";
            fIANA2JavaMap["IBM-819"] = "ISO8859_1";
            fIANA2JavaMap["IBM-367"] = "ASCII";

            // REVISIT:
            //   j:CNS11643 -> EUC-TW?
            //   ISO-2022-CN? ISO-2022-CN-EXT?

            // add Java to IANA encoding mappings
            //fJava2IANAMap.put("8859_1",    "US-ASCII"); // ?
            fJava2IANAMap["ISO8859_1"] = "ISO-8859-1";
            fJava2IANAMap["ISO8859_2"] = "ISO-8859-2";
            fJava2IANAMap["ISO8859_3"] = "ISO-8859-3";
            fJava2IANAMap["ISO8859_4"] = "ISO-8859-4";
            fJava2IANAMap["ISO8859_5"] = "ISO-8859-5";
            fJava2IANAMap["ISO8859_6"] = "ISO-8859-6";
            fJava2IANAMap["ISO8859_7"] = "ISO-8859-7";
            fJava2IANAMap["ISO8859_8"] = "ISO-8859-8";
            fJava2IANAMap["ISO8859_9"] = "ISO-8859-9";
            fJava2IANAMap["ISO8859_13"] = "ISO-8859-13";
            fJava2IANAMap["ISO8859_15"] = "ISO-8859-15";
            fJava2IANAMap["ISO8859_15_FDIS"] = "ISO-8859-15";
            fJava2IANAMap["Big5"] = "BIG5";
            fJava2IANAMap["CP037"] = "EBCDIC-CP-US";
            fJava2IANAMap["CP273"] = "IBM273";
            fJava2IANAMap["CP277"] = "EBCDIC-CP-DK";
            fJava2IANAMap["CP278"] = "EBCDIC-CP-FI";
            fJava2IANAMap["CP280"] = "EBCDIC-CP-IT";
            fJava2IANAMap["CP284"] = "EBCDIC-CP-ES";
            fJava2IANAMap["CP285"] = "EBCDIC-CP-GB";
            fJava2IANAMap["CP290"] = "EBCDIC-JP-KANA";
            fJava2IANAMap["CP297"] = "EBCDIC-CP-FR";
            fJava2IANAMap["CP420"] = "EBCDIC-CP-AR1";
            fJava2IANAMap["CP424"] = "EBCDIC-CP-HE";
            fJava2IANAMap["CP437"] = "IBM437";
            fJava2IANAMap["CP500"] = "EBCDIC-CP-CH";
            fJava2IANAMap["CP775"] = "IBM775";
            fJava2IANAMap["CP850"] = "IBM850";
            fJava2IANAMap["CP852"] = "IBM852";
            fJava2IANAMap["CP855"] = "IBM855";
            fJava2IANAMap["CP857"] = "IBM857";
            fJava2IANAMap["CP858"] = "IBM00858";
            fJava2IANAMap["CP860"] = "IBM860";
            fJava2IANAMap["CP861"] = "IBM861";
            fJava2IANAMap["CP862"] = "IBM862";
            fJava2IANAMap["CP863"] = "IBM863";
            fJava2IANAMap["CP864"] = "IBM864";
            fJava2IANAMap["CP865"] = "IBM865";
            fJava2IANAMap["CP866"] = "IBM866";
            fJava2IANAMap["CP868"] = "IBM868";
            fJava2IANAMap["CP869"] = "IBM869";
            fJava2IANAMap["CP870"] = "EBCDIC-CP-ROECE";
            fJava2IANAMap["CP871"] = "EBCDIC-CP-IS";
            fJava2IANAMap["CP918"] = "EBCDIC-CP-AR2";
            fJava2IANAMap["CP924"] = "IBM00924";
            fJava2IANAMap["CP1026"] = "IBM1026";
            fJava2IANAMap["CP1140"] = "IBM01140";
            fJava2IANAMap["CP1141"] = "IBM01141";
            fJava2IANAMap["CP1142"] = "IBM01142";
            fJava2IANAMap["CP1143"] = "IBM01143";
            fJava2IANAMap["CP1144"] = "IBM01144";
            fJava2IANAMap["CP1145"] = "IBM01145";
            fJava2IANAMap["CP1146"] = "IBM01146";
            fJava2IANAMap["CP1147"] = "IBM01147";
            fJava2IANAMap["CP1148"] = "IBM01148";
            fJava2IANAMap["CP1149"] = "IBM01149";
            fJava2IANAMap["EUCJIS"] = "EUC-JP";
            fJava2IANAMap["KS_C_5601-1987"] = "KS_C_5601-1987";
            fJava2IANAMap["GB2312"] = "GB2312";
            fJava2IANAMap["ISO2022KR"] = "ISO-2022-KR";
            fJava2IANAMap["ISO2022CN"] = "ISO-2022-CN";
            fJava2IANAMap["JIS"] = "ISO-2022-JP";
            fJava2IANAMap["KOI8_R"] = "KOI8-R";
            fJava2IANAMap["KSC5601"] = "EUC-KR";
            fJava2IANAMap["GB18030"] = "GB18030";
            fJava2IANAMap["GBK"] = "GBK";
            fJava2IANAMap["SJIS"] = "SHIFT_JIS";
            fJava2IANAMap["MS932"] = "WINDOWS-31J";
            fJava2IANAMap["UTF8"] = "UTF-8";
            fJava2IANAMap["Unicode"] = "UTF-16";
            fJava2IANAMap["UnicodeBig"] = "UTF-16BE";
            fJava2IANAMap["UnicodeLittle"] = "UTF-16LE";
            fJava2IANAMap["JIS0201"] = "X0201";
            fJava2IANAMap["JIS0208"] = "X0208";
            fJava2IANAMap["JIS0212"] = "ISO-IR-159";

            // proposed addition (see above for details):
            fJava2IANAMap["CP1047"] = "IBM1047";
        }

        // <clinit>()
        
        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public EncodingMap()
        {
        }

        //
        // Public static methods
        //
        /// <summary>Adds an IANA to Java encoding name mapping.</summary>
        /// <param name="ianaEncoding">The IANA encoding name.</param>
        /// <param name="javaEncoding">The Java encoding name.</param>
        [Obsolete("Use of this method is not recommended. Its effect is JVM wide and may cause unforeseen behaviour for other applications running in the system.")]
        public static void PutIANA2JavaMapping(string ianaEncoding, string javaEncoding)
        {
            fIANA2JavaMap[ianaEncoding] = javaEncoding;
        }

        // putIANA2JavaMapping(String,String)
        /// <summary>Returns the Java encoding name for the specified IANA encoding name.</summary>
        /// <param name="ianaEncoding">The IANA encoding name.</param>
        public static string GetIANA2JavaMapping(string ianaEncoding)
        {
            return (string)fIANA2JavaMap[ianaEncoding];
        }

        // getIANA2JavaMapping(String):String
        /// <summary>Removes an IANA to Java encoding name mapping.</summary>
        /// <param name="ianaEncoding">The IANA encoding name.</param>
        [Obsolete("Use of this method is not recommended. Its effect is JVM wide and may cause unforeseen behaviour for other applications running in the system.")]
        public static string RemoveIANA2JavaMapping(string ianaEncoding)
        {
            return (string)fIANA2JavaMap.JavaRemove(ianaEncoding);
        }

        // removeIANA2JavaMapping(String):String
        /// <summary>Adds a Java to IANA encoding name mapping.</summary>
        /// <param name="javaEncoding">The Java encoding name.</param>
        /// <param name="ianaEncoding">The IANA encoding name.</param>
        [Obsolete("Use of this method is not recommended. Its effect is JVM wide and may cause unforeseen behaviour for other applications running in the system.")]
        public static void PutJava2IANAMapping(string javaEncoding, string ianaEncoding)
        {
            fJava2IANAMap[javaEncoding] = ianaEncoding;
        }

        // putJava2IANAMapping(String,String)
        /// <summary>Returns the IANA encoding name for the specified Java encoding name.</summary>
        /// <param name="javaEncoding">The Java encoding name.</param>
        public static string GetJava2IANAMapping(string javaEncoding)
        {
            return (string)fJava2IANAMap[javaEncoding];
        }

        // getJava2IANAMapping(String):String
        /// <summary>Removes a Java to IANA encoding name mapping.</summary>
        /// <param name="javaEncoding">The Java encoding name.</param>
        [Obsolete("Use of this method is not recommended. Its effect is JVM wide and may cause unforeseen behaviour for other applications running in the system.")]
        public static string RemoveJava2IANAMapping(string javaEncoding)
        {
            return (string)fJava2IANAMap.JavaRemove(javaEncoding);
        }

        // removeJava2IANAMapping
    }
}
