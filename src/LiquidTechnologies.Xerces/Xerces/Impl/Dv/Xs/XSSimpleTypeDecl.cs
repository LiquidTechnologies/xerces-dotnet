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
// (org/apache/xerces/impl/dv/xs/XSSimpleTypeDecl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using System.Numerics;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xpath.Regex;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Assertion;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using AssertionError = LiquidTechnologies.Xerces.Impl.Xs.XMLAssertXPath2EngineImpl.AssertionError;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;
using static LiquidTechnologies.Xerces.Impl.Dv.XSSimpleTypeConstants;
using static LiquidTechnologies.Xerces.Xs.XSSimpleTypeDefinitionConstants;
using static LiquidTechnologies.Xerces.Xs.XSTypeDefinitionConstants;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    public class XSSimpleTypeDecl : XSSimpleType, TypeInfo
    {
        protected internal const short DV_STRING = PRIMITIVE_STRING;

        protected internal const short DV_BOOLEAN = PRIMITIVE_BOOLEAN;

        protected internal const short DV_DECIMAL = PRIMITIVE_DECIMAL;

        protected internal const short DV_FLOAT = PRIMITIVE_FLOAT;

        protected internal const short DV_DOUBLE = PRIMITIVE_DOUBLE;

        protected internal const short DV_DURATION = PRIMITIVE_DURATION;

        protected internal const short DV_DATETIME = PRIMITIVE_DATETIME;

        protected internal const short DV_TIME = PRIMITIVE_TIME;

        protected internal const short DV_DATE = PRIMITIVE_DATE;

        protected internal const short DV_GYEARMONTH = PRIMITIVE_GYEARMONTH;

        protected internal const short DV_GYEAR = PRIMITIVE_GYEAR;

        protected internal const short DV_GMONTHDAY = PRIMITIVE_GMONTHDAY;

        protected internal const short DV_GDAY = PRIMITIVE_GDAY;

        protected internal const short DV_GMONTH = PRIMITIVE_GMONTH;

        protected internal const short DV_HEXBINARY = PRIMITIVE_HEXBINARY;

        protected internal const short DV_BASE64BINARY = PRIMITIVE_BASE64BINARY;

        protected internal const short DV_ANYURI = PRIMITIVE_ANYURI;

        protected internal const short DV_QNAME = PRIMITIVE_QNAME;

        protected internal const short DV_PRECISIONDECIMAL = PRIMITIVE_PRECISIONDECIMAL;

        protected internal const short DV_NOTATION = PRIMITIVE_NOTATION;

        protected internal const short DV_ANYSIMPLETYPE = 0;

        protected internal const short DV_ID = DV_NOTATION + 1;

        protected internal const short DV_IDREF = DV_NOTATION + 2;

        protected internal const short DV_ENTITY = DV_NOTATION + 3;

        protected internal const short DV_INTEGER = DV_NOTATION + 4;

        protected internal const short DV_LIST = DV_NOTATION + 5;

        protected internal const short DV_UNION = DV_NOTATION + 6;

        protected internal const short DV_YEARMONTHDURATION = DV_NOTATION + 7;

        protected internal const short DV_DAYTIMEDURATION = DV_NOTATION + 8;

        protected internal const short DV_ANYATOMICTYPE = DV_NOTATION + 9;

        protected internal const short DV_ERROR = DV_NOTATION + 10;

        protected internal const short DV_DATETIMESTAMP = DV_NOTATION + 11;

        private static readonly TypeValidator[] gDVs = {
        new AnySimpleDV(),
        new StringDV(),
        new BooleanDV(),
        new DecimalDV(),
        new FloatDV(),
        new DoubleDV(),
        new DurationDV(),
        new DateTimeDV(),
        new TimeDV(),
        new DateDV(),
        new YearMonthDV(),
        new YearDV(),
        new MonthDayDV(),
        new DayDV(),
        new MonthDV(),
        new HexBinaryDV(),
        new Base64BinaryDV(),
        new AnyURIDV(),
        new QNameDV(),
        new PrecisionDecimalDV(), // XML Schema 1.1 type
        new QNameDV(),   // notation use the same one as qname
        new IDDV(),
        new IDREFDV(),
        new EntityDV(),
        new IntegerDV(),
        new ListDV(),
        new UnionDV(),
        new YearMonthDurationDV(), // XML Schema 1.1 type
        new DayTimeDurationDV(), // XML Schema 1.1 type
        new AnyAtomicDV(), // XML Schema 1.1 type
        new ErrorDV(), // XML Schema 1.1 type
        new DateTimeStampDV() //XML Schema 1.1 type
    };

        internal const short NORMALIZE_NONE = 0;

        internal const short NORMALIZE_TRIM = 1;

        internal const short NORMALIZE_FULL = 2;

        internal static readonly short[] fDVNormalizeType = {
        NORMALIZE_NONE, //AnySimpleDV(),
        NORMALIZE_FULL, //StringDV(),
        NORMALIZE_TRIM, //BooleanDV(),
        NORMALIZE_TRIM, //DecimalDV(),
        NORMALIZE_TRIM, //FloatDV(),
        NORMALIZE_TRIM, //DoubleDV(),
        NORMALIZE_TRIM, //DurationDV(),
        NORMALIZE_TRIM, //DateTimeDV(),
        NORMALIZE_TRIM, //TimeDV(),
        NORMALIZE_TRIM, //DateDV(),
        NORMALIZE_TRIM, //YearMonthDV(),
        NORMALIZE_TRIM, //YearDV(),
        NORMALIZE_TRIM, //MonthDayDV(),
        NORMALIZE_TRIM, //DayDV(),
        NORMALIZE_TRIM, //MonthDV(),
        NORMALIZE_TRIM, //HexBinaryDV(),
        NORMALIZE_NONE, //Base64BinaryDV(),  // Base64 know how to deal with spaces
        NORMALIZE_TRIM, //AnyURIDV(),
        NORMALIZE_TRIM, //QNameDV(),
        NORMALIZE_TRIM, //PrecisionDecimalDV() (Schema 1.1)
        NORMALIZE_TRIM, //QNameDV(),   // notation
        NORMALIZE_TRIM, //IDDV(),
        NORMALIZE_TRIM, //IDREFDV(),
        NORMALIZE_TRIM, //EntityDV(),
        NORMALIZE_TRIM, //IntegerDV(),
        NORMALIZE_FULL, //ListDV(),
        NORMALIZE_NONE, //UnionDV(),
        NORMALIZE_TRIM, //YearMonthDurationDV() (Schema 1.1)
        NORMALIZE_TRIM, //DayTimeDurationDV() (Schema 1.1)
        NORMALIZE_NONE, //AnyAtomicDV() (Schema 1.1)
        NORMALIZE_NONE, //ErrorDV() (Schema 1.1)
        NORMALIZE_TRIM, //DateTimeStampDV(), (Schema 1.1)
    };

        internal const short SPECIAL_PATTERN_NONE = 0;

        internal const short SPECIAL_PATTERN_NMTOKEN = 1;

        internal const short SPECIAL_PATTERN_NAME = 2;

        internal const short SPECIAL_PATTERN_NCNAME = 3;

        internal static readonly string[] SPECIAL_PATTERN_STRING = {
        "NONE", "NMTOKEN", "Name", "NCName"
    };

        internal static readonly string[] WS_FACET_STRING = {
        "preserve", "replace", "collapse"
    };

        internal static readonly string[] ET_FACET_STRING = {
        "optional", "required", "prohibited"
    };

        internal static readonly string URI_SCHEMAFORSCHEMA = "http://www.w3.org/2001/XMLSchema";

        internal const string ANY_TYPE = "anyType";

        // XML Schema 1.1 type constants
        public const short YEARMONTHDURATION_DT = 46;

        public const short DAYTIMEDURATION_DT = 47;

        public const short PRECISIONDECIMAL_DT = 48;

        public const short ANYATOMICTYPE_DT = 49;

        public const short ERROR_DT = 50;

        public const short DATETIMESTAMP_DT = 51;

        // DOM Level 3 TypeInfo Derivation Method constants
        internal const int DERIVATION_ANY = 0;

        internal const int DERIVATION_RESTRICTION = 1;

        internal const int DERIVATION_EXTENSION = 2;

        internal const int DERIVATION_UNION = 4;

        internal const int DERIVATION_LIST = 8;

        internal static readonly ValidationContext fEmptyContext = new EmptyValidationContext();

        /// <summary>PORT: Java anonymous ValidationContext.</summary>
        private sealed class EmptyValidationContext : ValidationContext
        {
                    public bool NeedFacetChecking() {
                        return true;
                    }
                    public bool NeedExtraChecking() {
                        return false;
                    }
                    public bool NeedToNormalize() {
                        return true;
                    }
                    public bool UseNamespaces() {
                        return true;
                    }
                    public bool IsEntityDeclared(string name) {
                        return false;
                    }
                    public bool IsEntityUnparsed(string name) {
                        return false;
                    }
                    public bool IsIdDeclared(string name) {
                        return false;
                    }
                    public void AddId(string name) {
                    }
                    public void AddIdRef(string name) {
                    }
                    public string GetSymbol(string symbol) {
                        return symbol.Intern();
                    }
                    public string GetURI(string prefix) {
                        return null;
                    }
                    public CultureInfo Locale
            {
                get { return CultureInfo.CurrentCulture; }
            }
                    public TypeValidatorHelper TypeValidatorHelper
            {
                get { return TypeValidatorHelper.GetInstance(Constants.SCHEMA_VERSION_1_0); }
            }
                    public short DatatypeXMLVersion
            {
                get { return Constants.XML_VERSION_1_0; }
            }

        }

        protected internal static TypeValidator[] GetGDVs()
        {
            return (TypeValidator[])gDVs.Clone();
        }

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private TypeValidator[] fDVs;

        protected internal virtual void SetDVs(TypeValidator[] dvs)
        {
            fDVs = dvs;
        }

        // Default TypeValidatorHelper
        private static TypeValidatorHelper fDefaultTypeValidatorHelper = TypeValidatorHelper.GetInstance(Constants.SCHEMA_VERSION_1_0);

        // this will be true if this is a static XSSimpleTypeDecl
        // and hence must remain immutable (i.e., applyFacets
        // may not be permitted to have any effect).
        private bool fIsImmutable = false;

        private XSSimpleTypeDecl fItemType;

        private XSSimpleTypeDecl[] fMemberTypes;

        // The most specific built-in type kind.
        private short fBuiltInKind;

        private string fTypeName;

        private string fTargetNamespace;

        private short fFinalSet = 0;

        private XSSimpleTypeDecl fBase;

        private short fVariety = -1;

        private short fValidationDV = -1;

        private short fFacetsDefined = 0;

        private short fFixedFacet = 0;

        //for constraining facets
        private short fWhiteSpace = 0;

        private short fExplicitTimezone = ET_OPTIONAL;

        //for XML Schema 1.1
        private int fLength = -1;

        private int fMinLength = -1;

        private int fMaxLength = -1;

        private int fTotalDigits = -1;

        private int fFractionDigits = -1;

        private int fMaxScale;

        //for XML Schema 1.1
        private int fMinScale;

        //for XML Schema 1.1
        private ArrayList fPattern;

        private ArrayList fPatternStr;

        private ValidatedInfo[] fEnumeration;

        private int fEnumerationSize;

        private ShortList fEnumerationTypeList;

        private ObjectList fEnumerationItemTypeList;

        private StringList fLexicalPattern;

        private StringList fLexicalEnumeration;

        private ObjectList fActualEnumeration;

        private object fMaxInclusive;

        private object fMaxExclusive;

        private object fMinExclusive;

        private object fMinInclusive;

        private ArrayList fAssertion;

        // added for XML Schema 1.1, assertions
        
        // annotations for constraining facets
        public XSAnnotation lengthAnnotation;

        public XSAnnotation minLengthAnnotation;

        public XSAnnotation maxLengthAnnotation;

        public XSAnnotation whiteSpaceAnnotation;

        public XSAnnotation totalDigitsAnnotation;

        public XSAnnotation fractionDigitsAnnotation;

        public XSObjectListImpl patternAnnotations;

        public XSObjectList enumerationAnnotations;

        public XSAnnotation maxInclusiveAnnotation;

        public XSAnnotation maxExclusiveAnnotation;

        public XSAnnotation minInclusiveAnnotation;

        public XSAnnotation minExclusiveAnnotation;

        public XSAnnotation maxScaleAnnotation;

        public XSAnnotation minScaleAnnotation;

        public XSAnnotation explicitTimezoneAnnotation;

        // facets as objects
        private XSObjectListImpl fFacets;

        // enumeration and pattern facets
        private XSObjectListImpl fMultiValueFacets;

        // simpleType annotations
        private XSObjectList fAnnotations = null;

        private short fPatternType = SPECIAL_PATTERN_NONE;

        // for fundamental facets
        private short fOrdered;

        private bool fFinite;

        private bool fBounded;

        private bool fNumeric;

        // The namespace schema information item corresponding to the target namespace
        // of the simple type definition, if it is globally declared; or null otherwise.
        private XSNamespaceItem fNamespaceItem = null;

        // context
        internal XSObject fContext = null;

        // default constructor
        public XSSimpleTypeDecl()
        {
            fDVs = gDVs;
        }

        //Create a new built-in primitive types (and id/idref/entity/integer/yearMonthDuration)
        protected internal XSSimpleTypeDecl(XSSimpleTypeDecl @base, string name, short validateDV, short ordered, bool bounded, bool finite, bool numeric, bool isImmutable, short builtInKind)
        {
            fDVs = gDVs;
            fIsImmutable = isImmutable;
            fBase = @base;
            fTypeName = name;
            fTargetNamespace = URI_SCHEMAFORSCHEMA;
            // To simplify the code for anySimpleType, we treat it as an atomic type
            fVariety = VARIETY_ATOMIC;
            fValidationDV = validateDV;
            fFacetsDefined = FACET_WHITESPACE;
            if (validateDV == DV_ANYSIMPLETYPE ||
                validateDV == DV_ANYATOMICTYPE ||
                validateDV == DV_STRING) {
                fWhiteSpace = WS_PRESERVE;
            }
            else {
                fWhiteSpace = WS_COLLAPSE;
                fFixedFacet = FACET_WHITESPACE;
            }
            this.fOrdered = ordered;
            this.fBounded = bounded;
            this.fFinite = finite;
            this.fNumeric = numeric;
            fAnnotations = null;

            // Specify the build in kind for this primitive type
            fBuiltInKind = builtInKind;
        }

        //Create a new simple type for restriction for built-in types
        protected internal XSSimpleTypeDecl(XSSimpleTypeDecl @base, string name, string uri, short finalSet, bool isImmutable, XSObjectList annotations, short builtInKind) : this(@base, name, uri, finalSet, isImmutable, annotations)
        {

            // Specify the build in kind for this built-in type
            fBuiltInKind = builtInKind;
        }

        //Create a new simple type for restriction.
        protected internal XSSimpleTypeDecl(XSSimpleTypeDecl @base, string name, string uri, short finalSet, bool isImmutable, XSObjectList annotations)
        {
            fDVs = gDVs;
            fBase = @base;
            fTypeName = name;
            fTargetNamespace = uri;
            fFinalSet = finalSet;
            fAnnotations = annotations;

            fVariety = fBase.fVariety;
            fValidationDV = fBase.fValidationDV;
            switch (fVariety) {
                case VARIETY_ATOMIC:
                    break;
                case VARIETY_LIST:
                    fItemType = fBase.fItemType;
                    break;
                case VARIETY_UNION:
                    fMemberTypes = fBase.fMemberTypes;
                    break;
            }

            // always inherit facets from the base.
            // in case a type is created, but applyFacets is not called
            fLength = fBase.fLength;
            fMinLength = fBase.fMinLength;
            fMaxLength = fBase.fMaxLength;
            fPattern = fBase.fPattern;
            fPatternStr = fBase.fPatternStr;
            fEnumeration = fBase.fEnumeration;
            fEnumerationSize = fBase.fEnumerationSize;
            fAssertion = fBase.fAssertion; // added for XML Schema 1.1
            fWhiteSpace = fBase.fWhiteSpace;
            fMaxExclusive = fBase.fMaxExclusive;
            fMaxInclusive = fBase.fMaxInclusive;
            fMinExclusive = fBase.fMinExclusive;
            fMinInclusive = fBase.fMinInclusive;
            fTotalDigits = fBase.fTotalDigits;
            fFractionDigits = fBase.fFractionDigits;
            fPatternType = fBase.fPatternType;
            fFixedFacet = fBase.fFixedFacet;
            fFacetsDefined = fBase.fFacetsDefined;
            fMaxScale = fBase.fMaxScale;
            fMinScale = fBase.fMinScale;
            fExplicitTimezone = fBase.fExplicitTimezone;

            // always inherit facet annotations in case applyFacets is not called.
            lengthAnnotation = fBase.lengthAnnotation;
            minLengthAnnotation = fBase.minLengthAnnotation;
            maxLengthAnnotation = fBase.maxLengthAnnotation;
            patternAnnotations = fBase.patternAnnotations;
            enumerationAnnotations = fBase.enumerationAnnotations;
            whiteSpaceAnnotation = fBase.whiteSpaceAnnotation;
            maxExclusiveAnnotation = fBase.maxExclusiveAnnotation;
            maxInclusiveAnnotation = fBase.maxInclusiveAnnotation;
            minExclusiveAnnotation = fBase.minExclusiveAnnotation;
            minInclusiveAnnotation = fBase.minInclusiveAnnotation;
            totalDigitsAnnotation = fBase.totalDigitsAnnotation;
            fractionDigitsAnnotation = fBase.fractionDigitsAnnotation;
            maxScaleAnnotation = fBase.maxScaleAnnotation;
            minScaleAnnotation = fBase.minScaleAnnotation;
            explicitTimezoneAnnotation = fBase.explicitTimezoneAnnotation;

            //we also set fundamental facets information in case applyFacets is not called.
            CalcFundamentalFacets();
            fIsImmutable = isImmutable;

            // Inherit from the base type
            fBuiltInKind = @base.fBuiltInKind;
        }

        //Create a new simple type for list.
        protected internal XSSimpleTypeDecl(string name, string uri, short finalSet, XSSimpleTypeDecl itemType, bool isImmutable, XSObjectList annotations)
        {
            fDVs = gDVs;
            fBase = fAnySimpleType;
            fTypeName = name;
            fTargetNamespace = uri;
            fFinalSet = finalSet;
            fAnnotations = annotations;

            fVariety = VARIETY_LIST;
            fItemType = itemType;
            fValidationDV = DV_LIST;
            fFacetsDefined = FACET_WHITESPACE;
            fFixedFacet = FACET_WHITESPACE;
            fWhiteSpace = WS_COLLAPSE;

            //setting fundamental facets
            CalcFundamentalFacets();
            fIsImmutable = isImmutable;

            // Values of this type are lists
            fBuiltInKind = XSConstants.LIST_DT;
        }

        //Create a new simple type for union.
        protected internal XSSimpleTypeDecl(string name, string uri, short finalSet, XSSimpleTypeDecl[] memberTypes, XSObjectList annotations)
        {
            fDVs = gDVs;
            fBase = fAnySimpleType;
            fTypeName = name;
            fTargetNamespace = uri;
            fFinalSet = finalSet;
            fAnnotations = annotations;

            fVariety = VARIETY_UNION;
            fMemberTypes = memberTypes;
            fValidationDV = DV_UNION;
            // even for union, we set whitespace to something
            // this will never be used, but we can use fFacetsDefined to check
            // whether applyFacets() is allwwed: it's not allowed
            // if fFacetsDefined != 0
            fFacetsDefined = FACET_WHITESPACE;
            fWhiteSpace = WS_COLLAPSE;

            //setting fundamental facets
            CalcFundamentalFacets();
            // none of the schema-defined types are unions, so just set
            // fIsImmutable to false.
            fIsImmutable = false;

            // No value can be of this type, so it's unavailable.
            fBuiltInKind = XSConstants.UNAVAILABLE_DT;
        }

        //set values for restriction.
        protected internal virtual XSSimpleTypeDecl SetRestrictionValues(XSSimpleTypeDecl @base, string name, string uri, short finalSet, XSObjectList annotations)
        {
            //decline to do anything if the object is immutable.
            if(fIsImmutable) return null;
            fBase = @base;
            fAnonymous = false;
            fTypeName = name;
            fTargetNamespace = uri;
            fFinalSet = finalSet;
            fAnnotations = annotations;

            fVariety = fBase.fVariety;
            fValidationDV = fBase.fValidationDV;
            switch (fVariety) {
                case VARIETY_ATOMIC:
                    break;
                case VARIETY_LIST:
                    fItemType = fBase.fItemType;
                    break;
                case VARIETY_UNION:
                    fMemberTypes = fBase.fMemberTypes;
                    break;
            }

            // always inherit facets from the base.
            // in case a type is created, but applyFacets is not called
            fLength = fBase.fLength;
            fMinLength = fBase.fMinLength;
            fMaxLength = fBase.fMaxLength;
            fPattern = fBase.fPattern;
            fPatternStr = fBase.fPatternStr;
            fEnumeration = fBase.fEnumeration;
            fEnumerationSize = fBase.fEnumerationSize;
            fWhiteSpace = fBase.fWhiteSpace;
            fMaxExclusive = fBase.fMaxExclusive;
            fMaxInclusive = fBase.fMaxInclusive;
            fMinExclusive = fBase.fMinExclusive;
            fMinInclusive = fBase.fMinInclusive;
            fTotalDigits = fBase.fTotalDigits;
            fFractionDigits = fBase.fFractionDigits;
            fPatternType = fBase.fPatternType;
            fFixedFacet = fBase.fFixedFacet;
            fFacetsDefined = fBase.fFacetsDefined;
            fMaxScale = fBase.fMaxScale;
            fMinScale = fBase.fMinScale;
            fExplicitTimezone = fBase.fExplicitTimezone;

            //we also set fundamental facets information in case applyFacets is not called.
            CalcFundamentalFacets();

            // Inherit from the base type
            fBuiltInKind = @base.fBuiltInKind;

            return this;
        }

        //set values for list.
        protected internal virtual XSSimpleTypeDecl SetListValues(string name, string uri, short finalSet, XSSimpleTypeDecl itemType, XSObjectList annotations)
        {
            //decline to do anything if the object is immutable.
            if(fIsImmutable) return null;
            fBase = fAnySimpleType;
            fAnonymous = false;
            fTypeName = name;
            fTargetNamespace = uri;
            fFinalSet = finalSet;
            fAnnotations = annotations;

            fVariety = VARIETY_LIST;
            fItemType = itemType;
            fValidationDV = DV_LIST;
            fFacetsDefined = FACET_WHITESPACE;
            fFixedFacet = FACET_WHITESPACE;
            fWhiteSpace = WS_COLLAPSE;

            //setting fundamental facets
            CalcFundamentalFacets();

            // Values of this type are lists
            fBuiltInKind = XSConstants.LIST_DT;

            return this;
        }

        //set values for union.
        protected internal virtual XSSimpleTypeDecl SetUnionValues(string name, string uri, short finalSet, XSSimpleTypeDecl[] memberTypes, XSObjectList annotations)
        {
            //decline to do anything if the object is immutable.
            if(fIsImmutable) return null;
            fBase = fAnySimpleType;
            fAnonymous = false;
            fTypeName = name;
            fTargetNamespace = uri;
            fFinalSet = finalSet;
            fAnnotations = annotations;

            fVariety = VARIETY_UNION;
            fMemberTypes = memberTypes;
            fValidationDV = DV_UNION;
            // even for union, we set whitespace to something
            // this will never be used, but we can use fFacetsDefined to check
            // whether applyFacets() is allwwed: it's not allowed
            // if fFacetsDefined != 0
            fFacetsDefined = FACET_WHITESPACE;
            fWhiteSpace = WS_COLLAPSE;

            //setting fundamental facets
            CalcFundamentalFacets();

            // No value can be of this type, so it's unavailable.
            fBuiltInKind = XSConstants.UNAVAILABLE_DT;

            return this;
        }

        public virtual short Type
        {
            get
            {
                return XSConstants.TYPE_DEFINITION;
            }
        }

        public virtual short TypeCategory
        {
            get
            {
                return SIMPLE_TYPE;
            }
        }

        public virtual string Name
        {
            get
            {
                return Anonymous?null:fTypeName;
            }
        }

        public virtual string TypeName
        {
            get
            {
                return fTypeName;
            }
        }

        public virtual string Namespace
        {
            get
            {
                return fTargetNamespace;
            }
        }

        public virtual short Final
        {
            get
            {
                return fFinalSet;
            }
        }

        public virtual TypeValidator TypeValidator
        {
            get
            {
                return fDVs[fValidationDV];
            }
        }

        public virtual bool IsFinal(short derivation)
        {
            return (fFinalSet & derivation) != 0;
        }

        public virtual XSTypeDefinition BaseType
        {
            get
            {
                return fBase;
            }
        }

        public virtual bool Anonymous
        {
            get
            {
                return fAnonymous || (fTypeName == null);
            }
            set
            {
                fAnonymous = value;
            }
        }

        public virtual short Variety
        {
            get
            {
                // for anySimpleType, return absent variaty
                return fValidationDV == DV_ANYSIMPLETYPE ? VARIETY_ABSENT : fVariety;
            }
        }

        public virtual bool IsIDType
        {
            get
            {
                switch (fVariety) {
                    case VARIETY_ATOMIC:
                        return fValidationDV == DV_ID;
                    case VARIETY_LIST:
                        return fItemType.IsIDType;
                    case VARIETY_UNION:
                        for (int i = 0; i < fMemberTypes.Length; i++) {
                            if (fMemberTypes[i].IsIDType)
                                return true;
                        }
                        break; // PORT: Java falls out of the switch
                }
                return false;
            }
        }

        public virtual short Whitespace
        {
            get
            {
                if (fVariety == VARIETY_UNION) {
                    throw new DatatypeException("dt-whitespace", new object[]{fTypeName});
                }
                return fWhiteSpace;
            }
        }

        public virtual short PrimitiveKind
        {
            get
            {
                if (fVariety == VARIETY_ATOMIC && fValidationDV != DV_ANYSIMPLETYPE && fValidationDV != DV_ANYATOMICTYPE) {
                    if (fValidationDV == DV_ID || fValidationDV == DV_IDREF || fValidationDV == DV_ENTITY) {
                        return DV_STRING;
                    }
                    else if (fValidationDV == DV_INTEGER) {
                        return DV_DECIMAL;
                    }
                    else if (Constants.SCHEMA_1_1_SUPPORT && (fValidationDV == DV_YEARMONTHDURATION || fValidationDV == DV_DAYTIMEDURATION)) {
                        return DV_DURATION;
                    }
                    else {
                        return fValidationDV;
                    }
                }
                else {
                    // REVISIT: error situation. runtime exception?
                    return (short)0;
                }
            }
        }

        public virtual short BuiltInKind
        {
            get
            {
                return this.fBuiltInKind;
            }
        }

        public virtual XSSimpleTypeDefinition PrimitiveType
        {
            get
            {
                if (fVariety == VARIETY_ATOMIC && fValidationDV != DV_ANYSIMPLETYPE && fValidationDV != DV_ANYATOMICTYPE) {
                    XSSimpleTypeDecl pri = this;
                    // recursively get base, until we reach anySimpleType
                    while (pri.fBase != fAnySimpleType && pri.fBase != fAnyAtomicType) {
                        pri = pri.fBase;
                    }
                    return pri;
                }
                else {
                    // REVISIT: error situation. runtime exception?
                    return null;
                }
            }
        }

        public virtual XSSimpleTypeDefinition ItemType
        {
            get
            {
                if (fVariety == VARIETY_LIST) {
                    return fItemType;
                }
                else {
                    // REVISIT: error situation. runtime exception?
                    return null;
                }
            }
        }

        public virtual XSObjectList MemberTypes
        {
            get
            {
                if (fVariety == VARIETY_UNION) {
                    return new XSObjectListImpl(fMemberTypes, fMemberTypes.Length);
                }
                else {
                    return XSObjectListImpl.EMPTY_LIST;
                }
            }
        }

        public virtual void ApplyFacets(XSFacets facets, int presentFacet, int fixedFacet, ValidationContext context)
        {
            if (context == null) {
                context = fEmptyContext;
            }
            ApplyFacets(facets, presentFacet, fixedFacet, SPECIAL_PATTERN_NONE, context);
        }

        /// <summary>built-in derived types by restriction</summary>
        internal virtual void ApplyFacets1(XSFacets facets, int presentFacet, int fixedFacet)
        {

            try {
                ApplyFacets(facets, presentFacet, fixedFacet, SPECIAL_PATTERN_NONE, fDummyContext);
            } catch (InvalidDatatypeFacetException) {
                // should never get here, internal error
                throw new Exception("internal error");
            }
            // we've now applied facets; so lock this object:
            fIsImmutable = true;
        }

        /// <summary>built-in derived types by restriction</summary>
        internal virtual void ApplyFacets1(XSFacets facets, int presentFacet, int fixedFacet, short patternType)
        {

            try {
                ApplyFacets(facets, presentFacet, fixedFacet, patternType, fDummyContext);
            } catch (InvalidDatatypeFacetException) {
                // should never get here, internal error
                throw new Exception("internal error");
            }
            // we've now applied facets; so lock this object:
            fIsImmutable = true;
        }

        /// <summary>If <c>restriction</c> is chosen, or built-in derived types by restriction</summary>
        internal virtual void ApplyFacets(XSFacets facets, int presentFacet, int fixedFacet, short patternType, ValidationContext context)
        {

            bool isXsd11 = context.TypeValidatorHelper.IsXMLSchema11;

            // if the object is immutable, should not apply facets...
            if(fIsImmutable) return;
            ValidatedInfo tempInfo = new ValidatedInfo();

            // clear facets. because we always inherit facets in the constructor
            // REVISIT: in fact, we don't need to clear them.
            // we can convert 5 string values (4 bounds + 1 enum) to actual values,
            // store them somewhere, then do facet checking at once, instead of
            // going through the following steps. (lots of checking are redundant:
            // for example, ((presentFacet & FACET_XXX) != 0))

            fFacetsDefined = 0;
            fFixedFacet = 0;

            int result = 0 ;

            // step 1: parse present facets
            TypeValidatorHelper typeValidatorHelper = context.TypeValidatorHelper;
            if (typeValidatorHelper == null) {
                // fall back to 1.0 simple types
                typeValidatorHelper = fDefaultTypeValidatorHelper;
            }
            int allowedFacet = typeValidatorHelper.GetAllowedFacets(fValidationDV);

            // length
            if ((presentFacet & FACET_LENGTH) != 0) {
                if ((allowedFacet & FACET_LENGTH) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"length", fTypeName});
                } else {
                    fLength = facets.length;
                    lengthAnnotation = facets.lengthAnnotation;
                    fFacetsDefined |= FACET_LENGTH;
                    if ((fixedFacet & FACET_LENGTH) != 0)
                        fFixedFacet |= FACET_LENGTH;
                }
            }
            // minLength
            if ((presentFacet & FACET_MINLENGTH) != 0) {
                if ((allowedFacet & FACET_MINLENGTH) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"minLength", fTypeName});
                } else {
                    fMinLength = facets.minLength;
                    minLengthAnnotation = facets.minLengthAnnotation;
                    fFacetsDefined |= FACET_MINLENGTH;
                    if ((fixedFacet & FACET_MINLENGTH) != 0)
                        fFixedFacet |= FACET_MINLENGTH;
                }
            }
            // maxLength
            if ((presentFacet & FACET_MAXLENGTH) != 0) {
                if ((allowedFacet & FACET_MAXLENGTH) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"maxLength", fTypeName});
                } else {
                    fMaxLength = facets.maxLength;
                    maxLengthAnnotation = facets.maxLengthAnnotation;
                    fFacetsDefined |= FACET_MAXLENGTH;
                    if ((fixedFacet & FACET_MAXLENGTH) != 0)
                        fFixedFacet |= FACET_MAXLENGTH;
                }
            }
            // pattern
            if ((presentFacet & FACET_PATTERN) != 0) {
                if ((allowedFacet & FACET_PATTERN) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"pattern", fTypeName});
                } else {
                    patternAnnotations = facets.patternAnnotations;
                    RegularExpression regex = null;
                    // In schema 1.1, enable the new behavior for '-' and
                    // unrecognized block names.
                    string options = context.TypeValidatorHelper.IsXMLSchema11 ? "Xbh" : "X";
                    try {
                        regex = new RegularExpression(facets.pattern, options, context.Locale, context.DatatypeXMLVersion);
                    } catch (Exception e) {
                        ReportError("InvalidRegex", new object[]{facets.pattern, e.Message});
                    }
                    if (regex != null) {
                        fPattern = new ArrayList();
                        fPattern.Add(regex);
                        fPatternStr = new ArrayList();
                        fPatternStr.Add(facets.pattern);
                        fFacetsDefined |= FACET_PATTERN;
                        if ((fixedFacet & FACET_PATTERN) != 0)
                            fFixedFacet |= FACET_PATTERN;
                    }
                }
            }

            // whiteSpace
            if ((presentFacet & FACET_WHITESPACE) != 0) {
                if ((allowedFacet & FACET_WHITESPACE) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"whiteSpace", fTypeName});
                } else {
                    fWhiteSpace = facets.whiteSpace;
                    whiteSpaceAnnotation = facets.whiteSpaceAnnotation;
                    fFacetsDefined |= FACET_WHITESPACE;
                    if ((fixedFacet & FACET_WHITESPACE) != 0)
                        fFixedFacet |= FACET_WHITESPACE;
                }
            }
            // enumeration
            if ((presentFacet & FACET_ENUMERATION) != 0) {
                if ((allowedFacet & FACET_ENUMERATION) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"enumeration", fTypeName});
                } else {
                    ArrayList enumVals = facets.enumeration;
                    int size = enumVals.Count;
                    fEnumeration = new ValidatedInfo[size];
                    ArrayList enumNSDecls = facets.enumNSDecls;
                    ValidationContextImpl ctx = new ValidationContextImpl(context);
                    enumerationAnnotations = facets.enumAnnotations;
                    fEnumerationSize = 0;

                    for (int i = 0; i < size; i++) {
                        if (enumNSDecls != null)
                            ctx.SetNSContext((NamespaceContext)enumNSDecls[i]);
                        try {
                            ValidatedInfo info = GetActualEnumValue((string)enumVals[i], ctx, null);
                            // check 4.3.5.c0 must: enumeration values from the value space of base
                            fEnumeration[fEnumerationSize++] = info;
                        } catch (InvalidDatatypeValueException) {
                            ReportError("enumeration-valid-restriction", new object[]{enumVals[i], this.BaseType.Name});
                        }
                    }

                    if (isXsd11) {
                        // added for XML Schema 1.1
                        string enumVal = null;
                        try {
                            bool isTypeDerivedFromList = ((XSSimpleType) this.BaseType).Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST;
                            bool isTypeDerivedFromUnion = ((XSSimpleType) this.BaseType).Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION;
                            IDictionary assertProcessorParams = new Hashtable();
                            assertProcessorParams[Constants.XPATH2_NAMESPACE_CONTEXT] = new NamespaceSupport();
                            XMLAssertXPath2EngineImpl fAssertionProcessor = new XMLAssertXPath2EngineImpl(assertProcessorParams);
                            fAssertionProcessor.InitXPathProcessor();

                            QName elemQname = new QName(null, "enumeration", "enumeration", Constants.NS_XMLSCHEMA);
                            QName attrQname = new QName(null, "value", "value", null);

                            for (int i = 0; i < size; i++) {
                               enumVal = (string)enumVals[i];
                               if (fAssertion != null) {
                                   for (int idx = 0; idx < fAssertion.Count; idx++) {
                                      XSAssertImpl assertImpl = (XSAssertImpl)fAssertion[idx];
                                      bool? isAssertSucceeded = fAssertionProcessor.EvaluateOneAssertionFromSimpleType(elemQname, enumVal, null,
                                                                                               (XSSimpleTypeDefinition)this.BaseType, isTypeDerivedFromList,
                                                                                                isTypeDerivedFromUnion, assertImpl, true, attrQname, true);
                                      if (isAssertSucceeded.Value == false) {
                                         throw new InvalidDatatypeFacetException(null, null);
                                      }
                                   }
                               }

                               if (isTypeDerivedFromList) {
                                   bool? isAssertSucceeded = fAssertionProcessor.EvaluateAssertsFromItemTypeOfSTList(elemQname,
                                                                                      ((XSSimpleTypeDefinition)this.BaseType).ItemType, enumVal, true);
                                   if (isAssertSucceeded.Value == false) {
                                     throw new InvalidDatatypeFacetException(null, null);
                                   }
                               }

                               if (isTypeDerivedFromUnion) {
                                   bool isValidationFailedForUnion = fAssertionProcessor.IsValidationFailedForSTUnion(((XSSimpleTypeDefinition)this.BaseType).MemberTypes, elemQname, enumVal, null, true);
                                   if (isValidationFailedForUnion) {
                                       throw new InvalidDatatypeFacetException(null, null);
                                   }
                               }

                               // handling, assertions when the base simpleType definition, has variety list whose itemType is union
                               if (((XSSimpleTypeDefinition)this.BaseType).Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                                   XSSimpleTypeDefinition xsItemTypeDefn = ((XSSimpleTypeDefinition)this.BaseType).ItemType;
                                   if (xsItemTypeDefn.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                                       XSObjectList memberTypes = xsItemTypeDefn.MemberTypes;
                                       int unionTypeNoOfMembers = memberTypes.Length;
                                       int noOfUnionAtomicTypes = 0;
                                       IList memberTypeList = new ArrayList();
                                       for (int idx = 0; idx < memberTypes.Length; idx++) {
                                          XSSimpleTypeDefinition memberType = (XSSimpleTypeDefinition)memberTypes[idx];
                                          if (memberType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
                                             noOfUnionAtomicTypes++;
                                             XSSimpleTypeDecl xsSimpleTypeDecl = (XSSimpleTypeDecl)memberType;
                                             memberTypeList.Add(xsSimpleTypeDecl);
                                          }
                                       }

                                       if (unionTypeNoOfMembers == noOfUnionAtomicTypes) {
                                           // tokenize the list value by a sequence of white spaces
                                           StringTokenizer listStrTokens = new StringTokenizer(enumVal, " \n\t\r");
                                           while (listStrTokens.HasMoreTokens()) {
                                              string listItemStrValue = listStrTokens.NextToken();
                                              // iterate over all the member types of union
                                              bool isValidationForListItemSuccessful = false;
                                              for (int idx = 0; idx < memberTypeList.Count; idx++) {
                                                  XSSimpleTypeDecl xsSimpleTypeDecl = (XSSimpleTypeDecl)memberTypeList[idx];
                                                  if (XS11TypeHelper.IsStrValueValidForASimpleType(listItemStrValue, xsSimpleTypeDecl, Constants.SCHEMA_VERSION_1_1)) {
                                                      ArrayList assertVector = xsSimpleTypeDecl.Assertions;
                                                      if (assertVector != null) {
                                                         int noOfAsserts = assertVector.Count;
                                                         int noOfAssertSuccesses = 0;
                                                         for (int idx1 = 0; idx1 < assertVector.Count; idx1++) {
                                                             fAssertionProcessor.SetXDMTypedValueOf_valueForSTVarietyAtomic(listItemStrValue, fAssertionProcessor.GetXercesXSDTypeCodeFor_value((XSTypeDefinition)xsSimpleTypeDecl),
                                                                                                                            fAssertionProcessor.DynamicContext);
                                                             AssertionError assertError = fAssertionProcessor.EvaluateOneAssertion(elemQname, (XSAssertImpl)assertVector[idx1], listItemStrValue, false, true);
                                                             if (assertError == null) {
                                                                noOfAssertSuccesses++;
                                                             }
                                                         }
                                                         if (noOfAsserts == noOfAssertSuccesses) {
                                                            isValidationForListItemSuccessful = true;
                                                            break;
                                                         }
                                                      }
                                                      else {
                                                         isValidationForListItemSuccessful = true;
                                                      }
                                                  }

                                                  if (isValidationForListItemSuccessful) {
                                                     break;
                                                  }
                                              }

                                              if (!isValidationForListItemSuccessful) {
                                                 throw new InvalidDatatypeFacetException(null, null);
                                              }
                                           }
                                       }
                                   }
                               }
                            }
                        }
                        catch (InvalidDatatypeFacetException) {
                           ReportError("enumeration-valid-restriction", new object[]{enumVal, this.BaseType.Name});
                        }
                        catch (Exception) {
                           // NO OP
                        }
                    }

                    fFacetsDefined |= FACET_ENUMERATION;
                    if ((fixedFacet & FACET_ENUMERATION) != 0)
                        fFixedFacet |= FACET_ENUMERATION;
                }
            }

            // assertion. added for XML Schema 1.1
            if ((presentFacet & FACET_ASSERT) != 0) {
                fAssertion = new ArrayList();
                ArrayList asserts = facets.assertFacets;
                for (int i = 0; i < asserts.Count; i++) {
                    fAssertion.Add(asserts[i]);
                }
                fFacetsDefined |= FACET_ASSERT;
                if ((fixedFacet & FACET_ASSERT) != 0)
                    fFixedFacet |= FACET_ASSERT;
            }

            //explicitTimezone
            if ((presentFacet & FACET_EXPLICITTIMEZONE) != 0) {
                if ((allowedFacet & FACET_EXPLICITTIMEZONE) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"explicitTimezone", fTypeName});
                } else {
                    fExplicitTimezone = facets.explicitTimezone;
                    explicitTimezoneAnnotation = facets.explicitTimezoneAnnotation;
                    fFacetsDefined |= FACET_EXPLICITTIMEZONE;
                    if ((fixedFacet & FACET_EXPLICITTIMEZONE) != 0)
                        fFixedFacet |= FACET_EXPLICITTIMEZONE;
                }
            }

            // maxInclusive
            if ((presentFacet & FACET_MAXINCLUSIVE) != 0) {
                if ((allowedFacet & FACET_MAXINCLUSIVE) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"maxInclusive", fTypeName});
                } else {
                    maxInclusiveAnnotation = facets.maxInclusiveAnnotation;
                    try {
                        fMaxInclusive = fBase.GetActualValue(facets.maxInclusive, context, tempInfo, true, false);
                        fFacetsDefined |= FACET_MAXINCLUSIVE;
                        if ((fixedFacet & FACET_MAXINCLUSIVE) != 0)
                            fFixedFacet |= FACET_MAXINCLUSIVE;
                    } catch (InvalidDatatypeValueException ide) {
                        ReportError(ide.Key, ide.Args);
                        ReportError("FacetValueFromBase", new object[]{fTypeName, facets.maxInclusive,
                                "maxInclusive", fBase.Name});
                    }

                    // check against fixed value in base
                    if (((fBase.fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                        if ((fBase.fFixedFacet & FACET_MAXINCLUSIVE) != 0) {
                            if (fDVs[fValidationDV].Compare(fMaxInclusive, fBase.fMaxInclusive) != 0)
                                ReportError( "FixedFacetValue", new object[]{"maxInclusive", fMaxInclusive, fBase.fMaxInclusive, fTypeName});
                        }
                    }
                    // maxInclusive from base
                    try {
                        fBase.Validate(context, tempInfo);
                    } catch (InvalidDatatypeValueException ide) {
                        ReportError(ide.Key, ide.Args);
                        ReportError("FacetValueFromBase", new object[]{fTypeName, facets.maxInclusive,
                                "maxInclusive", fBase.Name});
                    }
                }
            }

            // maxExclusive
            bool needCheckBase = true;
            if ((presentFacet & FACET_MAXEXCLUSIVE) != 0) {
                if ((allowedFacet & FACET_MAXEXCLUSIVE) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"maxExclusive", fTypeName});
                } else {
                    maxExclusiveAnnotation = facets.maxExclusiveAnnotation;
                    try {
                        fMaxExclusive = fBase.GetActualValue(facets.maxExclusive, context, tempInfo, true, false);
                        fFacetsDefined |= FACET_MAXEXCLUSIVE;
                        if ((fixedFacet & FACET_MAXEXCLUSIVE) != 0)
                            fFixedFacet |= FACET_MAXEXCLUSIVE;
                    } catch (InvalidDatatypeValueException ide) {
                        ReportError(ide.Key, ide.Args);
                        ReportError("FacetValueFromBase", new object[]{fTypeName, facets.maxExclusive,
                                "maxExclusive", fBase.Name});
                    }

                    // check against fixed value in base
                    if (((fBase.fFacetsDefined & FACET_MAXEXCLUSIVE) != 0)) {
                        result = fDVs[fValidationDV].Compare(fMaxExclusive, fBase.fMaxExclusive);
                        if ((fBase.fFixedFacet & FACET_MAXEXCLUSIVE) != 0 && result != 0) {
                            ReportError( "FixedFacetValue", new object[]{"maxExclusive", facets.maxExclusive, fBase.fMaxExclusive, fTypeName});
                        }
                        if (result == 0) {
                            needCheckBase = false;
                        }
                    }
                    // maxExclusive from base
                    if (needCheckBase) {
                        try {
                            fBase.Validate(context, tempInfo);
                        } catch (InvalidDatatypeValueException ide) {
                            ReportError(ide.Key, ide.Args);
                            ReportError("FacetValueFromBase", new object[]{fTypeName, facets.maxExclusive,
                                    "maxExclusive", fBase.Name});
                        }
                    }
                    // If maxExclusive == base.maxExclusive, then we only need to check
                    // maxExclusive <= base.maxInclusive
                    else if (((fBase.fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                        if (fDVs[fValidationDV].Compare(fMaxExclusive, fBase.fMaxInclusive) > 0) {
                            ReportError( "maxExclusive-valid-restriction.2", new object[]{facets.maxExclusive, fBase.fMaxInclusive});
                        }
                    }
                }
            }
            // minExclusive
            needCheckBase = true;
            if ((presentFacet & FACET_MINEXCLUSIVE) != 0) {
                if ((allowedFacet & FACET_MINEXCLUSIVE) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"minExclusive", fTypeName});
                } else {
                    minExclusiveAnnotation = facets.minExclusiveAnnotation;
                    try {
                        fMinExclusive = fBase.GetActualValue(facets.minExclusive, context, tempInfo, true, false);
                        fFacetsDefined |= FACET_MINEXCLUSIVE;
                        if ((fixedFacet & FACET_MINEXCLUSIVE) != 0)
                            fFixedFacet |= FACET_MINEXCLUSIVE;
                    } catch (InvalidDatatypeValueException ide) {
                        ReportError(ide.Key, ide.Args);
                        ReportError("FacetValueFromBase", new object[]{fTypeName, facets.minExclusive,
                                "minExclusive", fBase.Name});
                    }

                    // check against fixed value in base
                    if (((fBase.fFacetsDefined & FACET_MINEXCLUSIVE) != 0)) {
                        result = fDVs[fValidationDV].Compare(fMinExclusive, fBase.fMinExclusive);
                        if ((fBase.fFixedFacet & FACET_MINEXCLUSIVE) != 0 && result != 0) {
                            ReportError( "FixedFacetValue", new object[]{"minExclusive", facets.minExclusive, fBase.fMinExclusive, fTypeName});
                        }
                        if (result == 0) {
                            needCheckBase = false;
                        }
                    }
                    // minExclusive from base
                    if (needCheckBase) {
                        try {
                            fBase.Validate(context, tempInfo);
                        } catch (InvalidDatatypeValueException ide) {
                            ReportError(ide.Key, ide.Args);
                            ReportError("FacetValueFromBase", new object[]{fTypeName, facets.minExclusive,
                                    "minExclusive", fBase.Name});
                        }
                    }
                    // If minExclusive == base.minExclusive, then we only need to check
                    // minExclusive >= base.minInclusive
                    else if (((fBase.fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                        if (fDVs[fValidationDV].Compare(fMinExclusive, fBase.fMinInclusive) < 0) {
                            ReportError( "minExclusive-valid-restriction.3", new object[]{facets.minExclusive, fBase.fMinInclusive});
                        }
                    }
                }
            }
            // minInclusive
            if ((presentFacet & FACET_MININCLUSIVE) != 0) {
                if ((allowedFacet & FACET_MININCLUSIVE) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"minInclusive", fTypeName});
                } else {
                    minInclusiveAnnotation = facets.minInclusiveAnnotation;
                    try {
                        fMinInclusive = fBase.GetActualValue(facets.minInclusive, context, tempInfo, true, false);
                        fFacetsDefined |= FACET_MININCLUSIVE;
                        if ((fixedFacet & FACET_MININCLUSIVE) != 0)
                            fFixedFacet |= FACET_MININCLUSIVE;
                    } catch (InvalidDatatypeValueException ide) {
                        ReportError(ide.Key, ide.Args);
                        ReportError("FacetValueFromBase", new object[]{fTypeName, facets.minInclusive,
                                "minInclusive", fBase.Name});
                    }

                    // check against fixed value in base
                    if (((fBase.fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                        if ((fBase.fFixedFacet & FACET_MININCLUSIVE) != 0) {
                            if (fDVs[fValidationDV].Compare(fMinInclusive, fBase.fMinInclusive) != 0)
                                ReportError( "FixedFacetValue", new object[]{"minInclusive", facets.minInclusive, fBase.fMinInclusive, fTypeName});
                        }
                    }
                    // minInclusive from base
                    try {
                        fBase.Validate(context, tempInfo);
                    } catch (InvalidDatatypeValueException ide) {
                        ReportError(ide.Key, ide.Args);
                        ReportError("FacetValueFromBase", new object[]{fTypeName, facets.minInclusive,
                                "minInclusive", fBase.Name});
                    }
                }
            }

            // totalDigits
            if ((presentFacet & FACET_TOTALDIGITS) != 0) {
                if ((allowedFacet & FACET_TOTALDIGITS) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"totalDigits", fTypeName});
                } else {
                    totalDigitsAnnotation = facets.totalDigitsAnnotation;
                    fTotalDigits = facets.totalDigits;
                    fFacetsDefined |= FACET_TOTALDIGITS;
                    if ((fixedFacet & FACET_TOTALDIGITS) != 0)
                        fFixedFacet |= FACET_TOTALDIGITS;
                }
            }
            // fractionDigits
            if ((presentFacet & FACET_FRACTIONDIGITS) != 0) {
                if ((allowedFacet & FACET_FRACTIONDIGITS) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"fractionDigits", fTypeName});
                } else {
                    fFractionDigits = facets.fractionDigits;
                    fractionDigitsAnnotation = facets.fractionDigitsAnnotation;
                    fFacetsDefined |= FACET_FRACTIONDIGITS;
                    if ((fixedFacet & FACET_FRACTIONDIGITS) != 0)
                        fFixedFacet |= FACET_FRACTIONDIGITS;
                }
            }

            //maxScale
            if ((presentFacet & FACET_MAXSCALE) !=0 ){
                if ((allowedFacet & FACET_MAXSCALE) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"maxScale", fTypeName});
                }else {
                    maxScaleAnnotation = facets.maxScaleAnnotation;
                    fMaxScale = facets.maxScale;
                    fFacetsDefined |= FACET_MAXSCALE;
                    if ((fixedFacet & FACET_MAXSCALE) != 0)
                        fFixedFacet |= FACET_MAXSCALE;
                    }
            }
            //minScale
            if ((presentFacet & FACET_MINSCALE) !=0 ){
                if ((allowedFacet & FACET_MINSCALE) == 0) {
                    ReportError("cos-applicable-facets", new object[]{"minScale", fTypeName});
                }else {
                    minScaleAnnotation = facets.minScaleAnnotation;
                    fMinScale = facets.minScale;
                    fFacetsDefined |= FACET_MINSCALE;
                    if ((fixedFacet & FACET_MINSCALE) != 0)
                        fFixedFacet |= FACET_MINSCALE;
                }
            }

            // token type: internal use, so do less checking
            if (patternType != SPECIAL_PATTERN_NONE) {
                fPatternType = patternType;
            }

            // step 2: check facets against each other: length, bounds
            if(fFacetsDefined != 0) {

                // check 4.3.2.c1 must: minLength <= maxLength
                if(((fFacetsDefined & FACET_MINLENGTH ) != 0 ) && ((fFacetsDefined & FACET_MAXLENGTH) != 0))
                {
                    if(fMinLength > fMaxLength)
                        ReportError("minLength-less-than-equal-to-maxLength", new object[]{JavaInteger.ToString(fMinLength), JavaInteger.ToString(fMaxLength), fTypeName});
                }

                // check 4.3.8.c1 error: maxInclusive + maxExclusive
                if (((fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) && ((fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                    ReportError( "maxInclusive-maxExclusive", new object[]{fMaxInclusive, fMaxExclusive, fTypeName});
                }

                // check 4.3.9.c1 error: minInclusive + minExclusive
                if (((fFacetsDefined & FACET_MINEXCLUSIVE) != 0) && ((fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                    ReportError("minInclusive-minExclusive", new object[]{fMinInclusive, fMinExclusive, fTypeName});
                }

                // check 4.3.7.c1 must: minInclusive <= maxInclusive
                if (((fFacetsDefined &  FACET_MAXINCLUSIVE) != 0) && ((fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                    result = fDVs[fValidationDV].Compare(fMinInclusive, fMaxInclusive);
                    if (result != -1 && result != 0)
                        ReportError("minInclusive-less-than-equal-to-maxInclusive", new object[]{fMinInclusive, fMaxInclusive, fTypeName});
                }

                // check 4.3.8.c2 must: minExclusive <= maxExclusive ??? minExclusive < maxExclusive
                if (((fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) && ((fFacetsDefined & FACET_MINEXCLUSIVE) != 0)) {
                    result = fDVs[fValidationDV].Compare(fMinExclusive, fMaxExclusive);
                    if (result != -1 && result != 0)
                        ReportError( "minExclusive-less-than-equal-to-maxExclusive", new object[]{fMinExclusive, fMaxExclusive, fTypeName});
                }

                // check 4.3.9.c2 must: minExclusive < maxInclusive
                if (((fFacetsDefined & FACET_MAXINCLUSIVE) != 0) && ((fFacetsDefined & FACET_MINEXCLUSIVE) != 0)) {
                    if (fDVs[fValidationDV].Compare(fMinExclusive, fMaxInclusive) != -1)
                        ReportError( "minExclusive-less-than-maxInclusive", new object[]{fMinExclusive, fMaxInclusive, fTypeName});
                }

                // check 4.3.10.c1 must: minInclusive < maxExclusive
                if (((fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) && ((fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                    if (fDVs[fValidationDV].Compare(fMinInclusive, fMaxExclusive) != -1)
                        ReportError( "minInclusive-less-than-maxExclusive", new object[]{fMinInclusive, fMaxExclusive, fTypeName});
                }

                // check 4.3.12.c1 must: fractionDigits <= totalDigits
                if (((fFacetsDefined & FACET_FRACTIONDIGITS) != 0) &&
                        ((fFacetsDefined & FACET_TOTALDIGITS) != 0)) {
                    if (fFractionDigits > fTotalDigits)
                        ReportError( "fractionDigits-totalDigits", new object[]{JavaInteger.ToString(fFractionDigits), JavaInteger.ToString(fTotalDigits), fTypeName});
                }

                // check 4.3.14.4 must: minScale <= maxScale
                if (((fFacetsDefined & FACET_MAXSCALE) != 0 ) && ((fFacetsDefined & FACET_MINSCALE) != 0)) {
                    if (fMinScale > fMaxScale)
                        ReportError("minScale-totalDigits", new object[]{JavaInteger.ToString(fMinScale), JavaInteger.ToString(fMaxScale), fTypeName});
                }

                // step 3: check facets against base
                // check 4.3.1.c1 error: length & (fBase.maxLength | fBase.minLength)
                if((fFacetsDefined & FACET_LENGTH) != 0 ){
                    if ((fBase.fFacetsDefined & FACET_MINLENGTH) != 0 &&
                            fLength < fBase.fMinLength) {
                        // length, fBase.minLength and fBase.maxLength defined
                        ReportError("length-minLength-maxLength.1.1", new object[]{fTypeName, JavaInteger.ToString(fLength), JavaInteger.ToString(fBase.fMinLength)});
                    }
                    if ((fBase.fFacetsDefined & FACET_MAXLENGTH) != 0 &&
                            fLength > fBase.fMaxLength) {
                        // length and fBase.maxLength defined
                        ReportError("length-minLength-maxLength.2.1", new object[]{fTypeName, JavaInteger.ToString(fLength), JavaInteger.ToString(fBase.fMaxLength)});
                    }
                    if ( (fBase.fFacetsDefined & FACET_LENGTH) != 0 ) {
                        // check 4.3.1.c2 error: length != fBase.length
                        if ( fLength != fBase.fLength )
                            ReportError( "length-valid-restriction", new object[]{JavaInteger.ToString(fLength), JavaInteger.ToString(fBase.fLength), fTypeName});
                    }
                }

                // check 4.3.1.c1 error: fBase.length & (maxLength | minLength)
                if((fBase.fFacetsDefined & FACET_LENGTH) != 0 || (fFacetsDefined & FACET_LENGTH) != 0){
                    if ((fFacetsDefined & FACET_MINLENGTH) != 0){
                        if ((fBase.fFacetsDefined & FACET_LENGTH) != 0 && fBase.fLength < fMinLength) {
                            ReportError("length-minLength-maxLength.1.1", new object[]{fTypeName, JavaInteger.ToString(fBase.fLength), JavaInteger.ToString(fMinLength)});
                        }
                        if ((fFacetsDefined & FACET_LENGTH) != 0 && fLength < fMinLength) {
                            ReportError("length-minLength-maxLength.1.1", new object[]{fTypeName, JavaInteger.ToString(fLength), JavaInteger.ToString(fMinLength)});
                        }
                        if ((fBase.fFacetsDefined & FACET_MINLENGTH) == 0){
                            ReportError("length-minLength-maxLength.1.2.a", new object[]{fTypeName});
                        }
                        if (fMinLength != fBase.fMinLength){
                            ReportError("length-minLength-maxLength.1.2.b", new object[]{fTypeName, JavaInteger.ToString(fMinLength), JavaInteger.ToString(fBase.fMinLength)});
                        }
                    }
                    if ((fFacetsDefined & FACET_MAXLENGTH) != 0){
                        if ((fBase.fFacetsDefined & FACET_LENGTH) != 0 && fBase.fLength > fMaxLength) {
                            ReportError("length-minLength-maxLength.2.1", new object[]{fTypeName, JavaInteger.ToString(fBase.fLength), JavaInteger.ToString(fMaxLength)});
                        }
                        if ((fFacetsDefined & FACET_LENGTH) != 0 && fLength > fMaxLength) {
                            ReportError("length-minLength-maxLength.2.1", new object[]{fTypeName, JavaInteger.ToString(fLength), JavaInteger.ToString(fMaxLength)});
                        }
                        if ((fBase.fFacetsDefined & FACET_MAXLENGTH) == 0){
                            ReportError("length-minLength-maxLength.2.2.a", new object[]{fTypeName});
                        }
                        if (fMaxLength != fBase.fMaxLength){
                            ReportError("length-minLength-maxLength.2.2.b", new object[]{fTypeName, JavaInteger.ToString(fMaxLength), JavaInteger.ToString(fBase.fBase.fMaxLength)});
                        }
                    }
                }

                // check 4.3.2.c1 must: minLength <= fBase.maxLength
                if ( ((fFacetsDefined & FACET_MINLENGTH ) != 0 ) ) {
                    if ( (fBase.fFacetsDefined & FACET_MAXLENGTH ) != 0 ) {
                        if ( fMinLength > fBase.fMaxLength ) {
                            ReportError("minLength-less-than-equal-to-maxLength", new object[]{JavaInteger.ToString(fMinLength), JavaInteger.ToString(fBase.fMaxLength), fTypeName});
                        }
                    }
                    else if ( (fBase.fFacetsDefined & FACET_MINLENGTH) != 0 ) {
                        if ( (fBase.fFixedFacet & FACET_MINLENGTH) != 0 && fMinLength != fBase.fMinLength ) {
                            ReportError( "FixedFacetValue", new object[]{"minLength", JavaInteger.ToString(fMinLength), JavaInteger.ToString(fBase.fMinLength), fTypeName});
                        }

                        // check 4.3.2.c2 error: minLength < fBase.minLength
                        if ( fMinLength < fBase.fMinLength ) {
                            ReportError( "minLength-valid-restriction", new object[]{JavaInteger.ToString(fMinLength), JavaInteger.ToString(fBase.fMinLength), fTypeName});
                        }
                    }
                }


                // check 4.3.2.c1 must: maxLength < fBase.minLength
                if ( ((fFacetsDefined & FACET_MAXLENGTH ) != 0 ) && ((fBase.fFacetsDefined & FACET_MINLENGTH ) != 0 )) {
                    if ( fMaxLength < fBase.fMinLength) {
                        ReportError("minLength-less-than-equal-to-maxLength", new object[]{JavaInteger.ToString(fBase.fMinLength), JavaInteger.ToString(fMaxLength)});
                    }
                }

                // check 4.3.3.c1 error: maxLength > fBase.maxLength
                if ( (fFacetsDefined & FACET_MAXLENGTH) != 0 ) {
                    if ( (fBase.fFacetsDefined & FACET_MAXLENGTH) != 0 ){
                        if(( (fBase.fFixedFacet & FACET_MAXLENGTH) != 0 )&& fMaxLength != fBase.fMaxLength ) {
                            ReportError( "FixedFacetValue", new object[]{"maxLength", JavaInteger.ToString(fMaxLength), JavaInteger.ToString(fBase.fMaxLength), fTypeName});
                        }
                        if ( fMaxLength > fBase.fMaxLength ) {
                            ReportError( "maxLength-valid-restriction", new object[]{JavaInteger.ToString(fMaxLength), JavaInteger.ToString(fBase.fMaxLength), fTypeName});
                        }
                    }
                }

                /*          // check 4.3.7.c2 error:
                 // maxInclusive > fBase.maxInclusive
                  // maxInclusive >= fBase.maxExclusive
                   // maxInclusive < fBase.minInclusive
                    // maxInclusive <= fBase.minExclusive

                     if (((fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                     if (((fBase.fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                     result = fDVs[fValidationDV].compare(fMaxInclusive, fBase.fMaxInclusive);
                     if ((fBase.fFixedFacet & FACET_MAXINCLUSIVE) != 0 && result != 0) {
                     reportError( "FixedFacetValue", new Object[]{"maxInclusive", fMaxInclusive, fBase.fMaxInclusive, fTypeName});
                     }
                     if (result != -1 && result != 0) {
                     reportError( "maxInclusive-valid-restriction.1", new Object[]{fMaxInclusive, fBase.fMaxInclusive, fTypeName});
                     }
                     }
                     if (((fBase.fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) &&
                     fDVs[fValidationDV].compare(fMaxInclusive, fBase.fMaxExclusive) != -1){
                     reportError( "maxInclusive-valid-restriction.1", new Object[]{fMaxInclusive, fBase.fMaxExclusive, fTypeName});
                     }

                     if ((( fBase.fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                     result = fDVs[fValidationDV].compare(fMaxInclusive, fBase.fMinInclusive);
                     if (result != 1 && result != 0) {
                     reportError( "maxInclusive-valid-restriction.1", new Object[]{fMaxInclusive, fBase.fMinInclusive, fTypeName});
                     }
                     }

                     if ((( fBase.fFacetsDefined & FACET_MINEXCLUSIVE) != 0) &&
                     fDVs[fValidationDV].compare(fMaxInclusive, fBase.fMinExclusive ) != 1)
                     reportError( "maxInclusive-valid-restriction.1", new Object[]{fMaxInclusive, fBase.fMinExclusive, fTypeName});
                     }

                     // check 4.3.8.c3 error:
                      // maxExclusive > fBase.maxExclusive
                       // maxExclusive > fBase.maxInclusive
                        // maxExclusive <= fBase.minInclusive
                         // maxExclusive <= fBase.minExclusive
                          if (((fFacetsDefined & FACET_MAXEXCLUSIVE) != 0)) {
                          if ((( fBase.fFacetsDefined & FACET_MAXEXCLUSIVE) != 0)) {
                          result= fDVs[fValidationDV].compare(fMaxExclusive, fBase.fMaxExclusive);
                          if ((fBase.fFixedFacet & FACET_MAXEXCLUSIVE) != 0 &&  result != 0) {
                          reportError( "FixedFacetValue", new Object[]{"maxExclusive", fMaxExclusive, fBase.fMaxExclusive, fTypeName});
                          }
                          if (result != -1 && result != 0) {
                          reportError( "maxExclusive-valid-restriction.1", new Object[]{fMaxExclusive, fBase.fMaxExclusive, fTypeName});
                          }
                          }

                          if ((( fBase.fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                          result= fDVs[fValidationDV].compare(fMaxExclusive, fBase.fMaxInclusive);
                          if (result != -1 && result != 0) {
                          reportError( "maxExclusive-valid-restriction.2", new Object[]{fMaxExclusive, fBase.fMaxInclusive, fTypeName});
                          }
                          }

                          if ((( fBase.fFacetsDefined & FACET_MINEXCLUSIVE) != 0) &&
                          fDVs[fValidationDV].compare(fMaxExclusive, fBase.fMinExclusive ) != 1)
                          reportError( "maxExclusive-valid-restriction.3", new Object[]{fMaxExclusive, fBase.fMinExclusive, fTypeName});

                          if ((( fBase.fFacetsDefined & FACET_MININCLUSIVE) != 0) &&
                          fDVs[fValidationDV].compare(fMaxExclusive, fBase.fMinInclusive) != 1)
                          reportError( "maxExclusive-valid-restriction.4", new Object[]{fMaxExclusive, fBase.fMinInclusive, fTypeName});
                          }

                          // check 4.3.9.c3 error:
                           // minExclusive < fBase.minExclusive
                            // minExclusive > fBase.maxInclusive
                             // minExclusive < fBase.minInclusive
                              // minExclusive >= fBase.maxExclusive
                               if (((fFacetsDefined & FACET_MINEXCLUSIVE) != 0)) {
                               if ((( fBase.fFacetsDefined & FACET_MINEXCLUSIVE) != 0)) {
                               result= fDVs[fValidationDV].compare(fMinExclusive, fBase.fMinExclusive);
                               if ((fBase.fFixedFacet & FACET_MINEXCLUSIVE) != 0 && result != 0) {
                               reportError( "FixedFacetValue", new Object[]{"minExclusive", fMinExclusive, fBase.fMinExclusive, fTypeName});
                               }
                               if (result != 1 && result != 0) {
                               reportError( "minExclusive-valid-restriction.1", new Object[]{fMinExclusive, fBase.fMinExclusive, fTypeName});
                               }
                               }

                               if ((( fBase.fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                               result=fDVs[fValidationDV].compare(fMinExclusive, fBase.fMaxInclusive);

                               if (result != -1 && result != 0) {
                               reportError( "minExclusive-valid-restriction.2", new Object[]{fMinExclusive, fBase.fMaxInclusive, fTypeName});
                               }
                               }

                               if ((( fBase.fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                               result = fDVs[fValidationDV].compare(fMinExclusive, fBase.fMinInclusive);

                               if (result != 1 && result != 0) {
                               reportError( "minExclusive-valid-restriction.3", new Object[]{fMinExclusive, fBase.fMinInclusive, fTypeName});
                               }
                               }

                               if ((( fBase.fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) &&
                               fDVs[fValidationDV].compare(fMinExclusive, fBase.fMaxExclusive) != -1)
                               reportError( "minExclusive-valid-restriction.4", new Object[]{fMinExclusive, fBase.fMaxExclusive, fTypeName});
                               }

                               // check 4.3.10.c2 error:
                                // minInclusive < fBase.minInclusive
                                 // minInclusive > fBase.maxInclusive
                                  // minInclusive <= fBase.minExclusive
                                   // minInclusive >= fBase.maxExclusive
                                    if (((fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                                    if (((fBase.fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                                    result = fDVs[fValidationDV].compare(fMinInclusive, fBase.fMinInclusive);

                                    if ((fBase.fFixedFacet & FACET_MININCLUSIVE) != 0 && result != 0) {
                                    reportError( "FixedFacetValue", new Object[]{"minInclusive", fMinInclusive, fBase.fMinInclusive, fTypeName});
                                    }
                                    if (result != 1 && result != 0) {
                                    reportError( "minInclusive-valid-restriction.1", new Object[]{fMinInclusive, fBase.fMinInclusive, fTypeName});
                                    }
                                    }
                                    if ((( fBase.fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                                    result=fDVs[fValidationDV].compare(fMinInclusive, fBase.fMaxInclusive);
                                    if (result != -1 && result != 0) {
                                    reportError( "minInclusive-valid-restriction.2", new Object[]{fMinInclusive, fBase.fMaxInclusive, fTypeName});
                                    }
                                    }
                                    if ((( fBase.fFacetsDefined & FACET_MINEXCLUSIVE) != 0) &&
                                    fDVs[fValidationDV].compare(fMinInclusive, fBase.fMinExclusive ) != 1)
                                    reportError( "minInclusive-valid-restriction.3", new Object[]{fMinInclusive, fBase.fMinExclusive, fTypeName});
                                    if ((( fBase.fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) &&
                                    fDVs[fValidationDV].compare(fMinInclusive, fBase.fMaxExclusive) != -1)
                                    reportError( "minInclusive-valid-restriction.4", new Object[]{fMinInclusive, fBase.fMaxExclusive, fTypeName});
                                    }
                 */
                // check 4.3.11.c1 error: totalDigits > fBase.totalDigits
                if (((fFacetsDefined & FACET_TOTALDIGITS) != 0)) {
                    if ((( fBase.fFacetsDefined & FACET_TOTALDIGITS) != 0)) {
                        if ((fBase.fFixedFacet & FACET_TOTALDIGITS) != 0 && fTotalDigits != fBase.fTotalDigits) {
                            ReportError("FixedFacetValue", new object[]{"totalDigits", JavaInteger.ToString(fTotalDigits), JavaInteger.ToString(fBase.fTotalDigits), fTypeName});
                        }
                        if (fTotalDigits > fBase.fTotalDigits) {
                            ReportError( "totalDigits-valid-restriction", new object[]{JavaInteger.ToString(fTotalDigits), JavaInteger.ToString(fBase.fTotalDigits), fTypeName});
                        }
                    }
                }

                //check maxScale > fBase.maxScale
                if ( (fFacetsDefined & FACET_MAXSCALE) != 0 ) {
                    if ( (fBase.fFacetsDefined & FACET_MAXSCALE) != 0 ){
                        if(( (fBase.fFixedFacet & FACET_MAXSCALE) != 0 )&& fMaxScale != fBase.fMaxScale ) {
                            ReportError( "FixedFacetValue", new object[]{"maxScale", JavaInteger.ToString(fMaxScale), JavaInteger.ToString(fBase.fMaxScale), fTypeName});
                        }
                        if ( fMaxScale > fBase.fMaxScale) {
                            ReportError( "maxScale-valid-restriction", new object[]{JavaInteger.ToString(fMaxScale), JavaInteger.ToString(fBase.fMaxScale), fTypeName});
                        }
                    }
                }
                //check minScale < fBase.minScale
                if ( (fFacetsDefined & FACET_MINSCALE) != 0 ) {
                    if ( (fBase.fFacetsDefined & FACET_MINSCALE) != 0 ){
                        if(( (fBase.fFixedFacet & FACET_MINSCALE) != 0 )&& fMinScale != fBase.fMinScale ) {
                            ReportError( "FixedFacetValue", new object[]{"minScale", JavaInteger.ToString(fMinScale), JavaInteger.ToString(fBase.fMinScale), fTypeName});
                        }
                        if (fMinScale < fBase.fMinScale) {
                            ReportError( "minScale-valid-restriction", new object[]{JavaInteger.ToString(fMinScale), JavaInteger.ToString(fBase.fMinScale), fTypeName});
                        }
                    }
                }
                //check must maxScale >= fBase.minScale
                if ( ((fFacetsDefined & FACET_MAXSCALE ) != 0 ) && ((fBase.fFacetsDefined & FACET_MINSCALE ) != 0 )) {
                    if ( fMaxScale < fBase.fMinScale) {
                        ReportError("minScale-totalDigits", new object[]{JavaInteger.ToString(fBase.fMinScale), JavaInteger.ToString(fMaxScale), fTypeName});
                    }
                }

                //check must minScale <= fBase.maxScale
                if ( ((fFacetsDefined & FACET_MINSCALE ) != 0 ) && ((fBase.fFacetsDefined & FACET_MAXSCALE ) != 0 )) {
                    if ( fMinScale > fBase.fMaxScale) {
                        ReportError("minScale-totalDigits", new object[]{JavaInteger.ToString(fMinScale), JavaInteger.ToString(fBase.fMaxScale), fTypeName});
                    }
                }

                // check 4.3.12.c1 must: fractionDigits <= base.totalDigits
                if ((fFacetsDefined & FACET_FRACTIONDIGITS) != 0) {
                    if ((fBase.fFacetsDefined & FACET_TOTALDIGITS) != 0) {
                        if (fFractionDigits > fBase.fTotalDigits)
                            ReportError( "fractionDigits-totalDigits", new object[]{JavaInteger.ToString(fFractionDigits), JavaInteger.ToString(fTotalDigits), fTypeName});
                    }
                }

                // check 4.3.12.c2 error: fractionDigits > fBase.fractionDigits
                // check fixed value for fractionDigits
                if (((fFacetsDefined & FACET_FRACTIONDIGITS) != 0)) {
                    if ((( fBase.fFacetsDefined & FACET_FRACTIONDIGITS) != 0)) {
                        if (((fBase.fFixedFacet & FACET_FRACTIONDIGITS) != 0 && fFractionDigits != fBase.fFractionDigits) ||
                                (fValidationDV == DV_INTEGER && fFractionDigits != 0)) {
                            ReportError("FixedFacetValue", new object[]{"fractionDigits", JavaInteger.ToString(fFractionDigits), JavaInteger.ToString(fBase.fFractionDigits), fTypeName});
                        }
                        if (fFractionDigits > fBase.fFractionDigits) {
                            ReportError( "fractionDigits-valid-restriction", new object[]{JavaInteger.ToString(fFractionDigits), JavaInteger.ToString(fBase.fFractionDigits), fTypeName});
                        }
                    }
                    else if (fValidationDV == DV_INTEGER && fFractionDigits != 0) {
                        ReportError("FixedFacetValue", new object[]{"fractionDigits", JavaInteger.ToString(fFractionDigits), "0", fTypeName});
                    }
                }

                // check 4.3.6.c1 error:
                // (whiteSpace = preserve || whiteSpace = replace) && fBase.whiteSpace = collapese or
                // whiteSpace = preserve && fBase.whiteSpace = replace

                if ( (fFacetsDefined & FACET_WHITESPACE) != 0 && (fBase.fFacetsDefined & FACET_WHITESPACE) != 0 ){
                    if ( (fBase.fFixedFacet & FACET_WHITESPACE) != 0 &&  fWhiteSpace != fBase.fWhiteSpace ) {
                        ReportError( "FixedFacetValue", new object[]{"whiteSpace", WhiteSpaceValue(fWhiteSpace), WhiteSpaceValue(fBase.fWhiteSpace), fTypeName});
                    }

                    if ( fWhiteSpace == WS_PRESERVE &&  fBase.fWhiteSpace == WS_COLLAPSE ){
                        ReportError( "whiteSpace-valid-restriction.1", new object[]{fTypeName, "preserve"});
                    }
                    if ( fWhiteSpace == WS_REPLACE &&  fBase.fWhiteSpace == WS_COLLAPSE ){
                        ReportError( "whiteSpace-valid-restriction.1", new object[]{fTypeName, "replace"});
                    }
                    if ( fWhiteSpace == WS_PRESERVE &&  fBase.fWhiteSpace == WS_REPLACE ){
                        ReportError( "whiteSpace-valid-restriction.2", new object[]{fTypeName});
                    }
                }

                if ((fFacetsDefined & FACET_EXPLICITTIMEZONE) != 0) {
                    if ((fBase.fFacetsDefined & FACET_EXPLICITTIMEZONE ) != 0 && fExplicitTimezone != fBase.fExplicitTimezone){
                        string explicitTZStr = ExplicitTimezoneValue(fExplicitTimezone);
                        string baseExplicitTZStr = ExplicitTimezoneValue(fBase.fExplicitTimezone);
                        if ((fBase.fFixedFacet & FACET_EXPLICITTIMEZONE) != 0) {
                            ReportError( "FixedFacetValue", new object[]{"explicitTimezone", explicitTZStr, baseExplicitTZStr, fTypeName});
                        }
                        //check 4.3.16.4 error:
                        //(explicitTimezone != prohibited && fBase.explicitTimezone = prohibited)
                        //or (explicitTimezone != required && fBase.explicitTimezone = required)
                        if (fBase.fExplicitTimezone != ET_OPTIONAL) {
                            ReportError("timezone-valid-restriction", new object[]{fTypeName, explicitTZStr, baseExplicitTZStr});
                        }
                    }
                    if ( (fValidationDV == DV_DATETIMESTAMP) && fExplicitTimezone != XSSimpleTypeConstants.ET_REQUIRED){
                        ReportError( "FixedFacetValue", new object[]{"explicitTimezone", ExplicitTimezoneValue(fExplicitTimezone), ExplicitTimezoneValue(ET_REQUIRED), fTypeName});
                    }
                }

            }//fFacetsDefined != null

            // step 4: inherit other facets from base (including fTokeyType)

            // inherit length
            if ( (fFacetsDefined & FACET_LENGTH) == 0  && (fBase.fFacetsDefined & FACET_LENGTH) != 0 ) {
                fFacetsDefined |= FACET_LENGTH;
                fLength = fBase.fLength;
                lengthAnnotation = fBase.lengthAnnotation;
            }
            // inherit minLength
            if ( (fFacetsDefined & FACET_MINLENGTH) == 0 && (fBase.fFacetsDefined & FACET_MINLENGTH) != 0 ) {
                fFacetsDefined |= FACET_MINLENGTH;
                fMinLength = fBase.fMinLength;
                minLengthAnnotation = fBase.minLengthAnnotation;
            }
            // inherit maxLength
            if ((fFacetsDefined & FACET_MAXLENGTH) == 0 &&  (fBase.fFacetsDefined & FACET_MAXLENGTH) != 0 ) {
                fFacetsDefined |= FACET_MAXLENGTH;
                fMaxLength = fBase.fMaxLength;
                maxLengthAnnotation = fBase.maxLengthAnnotation;
            }
            // inherit pattern
            if ( (fBase.fFacetsDefined & FACET_PATTERN) != 0 ) {
                if ((fFacetsDefined & FACET_PATTERN) == 0) {
                    fFacetsDefined |= FACET_PATTERN;
                    fPattern = fBase.fPattern;
                    fPatternStr = fBase.fPatternStr;
                    patternAnnotations = fBase.patternAnnotations;
                }
                else {
                    for (int i = fBase.fPattern.Count-1; i >= 0; --i) {
                        fPattern.Add(fBase.fPattern[i]);
                        fPatternStr.Add(fBase.fPatternStr[i]);
                    }
                    if (fBase.patternAnnotations != null) {
                        if (patternAnnotations != null) {
                            for (int i = fBase.patternAnnotations.Length-1; i >= 0; --i) {
                                patternAnnotations.AddXSObject(fBase.patternAnnotations.Item(i));
                            }
                        }
                        else {
                            patternAnnotations = fBase.patternAnnotations;
                        }
                    }
                }
            }
            // inherit whiteSpace
            if ( (fFacetsDefined & FACET_WHITESPACE) == 0 &&  (fBase.fFacetsDefined & FACET_WHITESPACE) != 0 ) {
                fFacetsDefined |= FACET_WHITESPACE;
                fWhiteSpace = fBase.fWhiteSpace;
                whiteSpaceAnnotation = fBase.whiteSpaceAnnotation;
            }

            //inherit explicitTimezone
            if ( (fFacetsDefined & FACET_EXPLICITTIMEZONE) == 0 &&  (fBase.fFacetsDefined & FACET_EXPLICITTIMEZONE) != 0 ) {
                fFacetsDefined |= FACET_EXPLICITTIMEZONE;
                fExplicitTimezone = fBase.fExplicitTimezone;
                explicitTimezoneAnnotation = fBase.explicitTimezoneAnnotation;
            }

            // inherit enumeration
            if ((fFacetsDefined & FACET_ENUMERATION) == 0 && (fBase.fFacetsDefined & FACET_ENUMERATION) != 0) {
                fFacetsDefined |= FACET_ENUMERATION;
                fEnumeration = fBase.fEnumeration;
                fEnumerationSize = fBase.fEnumerationSize;
                enumerationAnnotations = fBase.enumerationAnnotations;
            }
            // inherit maxExclusive
            if ((( fBase.fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) &&
                    !((fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) && !((fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                fFacetsDefined |= FACET_MAXEXCLUSIVE;
                fMaxExclusive = fBase.fMaxExclusive;
                maxExclusiveAnnotation = fBase.maxExclusiveAnnotation;
            }
            // inherit maxInclusive
            if ((( fBase.fFacetsDefined & FACET_MAXINCLUSIVE) != 0) &&
                    !((fFacetsDefined & FACET_MAXEXCLUSIVE) != 0) && !((fFacetsDefined & FACET_MAXINCLUSIVE) != 0)) {
                fFacetsDefined |= FACET_MAXINCLUSIVE;
                fMaxInclusive = fBase.fMaxInclusive;
                maxInclusiveAnnotation = fBase.maxInclusiveAnnotation;
            }
            // inherit minExclusive
            if ((( fBase.fFacetsDefined & FACET_MINEXCLUSIVE) != 0) &&
                    !((fFacetsDefined & FACET_MINEXCLUSIVE) != 0) && !((fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                fFacetsDefined |= FACET_MINEXCLUSIVE;
                fMinExclusive = fBase.fMinExclusive;
                minExclusiveAnnotation = fBase.minExclusiveAnnotation;
            }
            // inherit minExclusive
            if ((( fBase.fFacetsDefined & FACET_MININCLUSIVE) != 0) &&
                    !((fFacetsDefined & FACET_MINEXCLUSIVE) != 0) && !((fFacetsDefined & FACET_MININCLUSIVE) != 0)) {
                fFacetsDefined |= FACET_MININCLUSIVE;
                fMinInclusive = fBase.fMinInclusive;
                minInclusiveAnnotation = fBase.minInclusiveAnnotation;
            }

            //inherit maxScale
            if ((( fBase.fFacetsDefined & FACET_MAXSCALE) != 0) &&
                    !((fFacetsDefined & FACET_MAXSCALE) != 0)) {
                fFacetsDefined |= FACET_MAXSCALE;
                fMaxScale = fBase.fMaxScale;
                maxScaleAnnotation = fBase.maxScaleAnnotation;
            }
            //inherit minScale
            if ((( fBase.fFacetsDefined & FACET_MINSCALE) != 0) &&
                    !((fFacetsDefined & FACET_MINSCALE) != 0)) {
                fFacetsDefined |= FACET_MINSCALE;
                fMinScale = fBase.fMinScale;
                minScaleAnnotation = fBase.minScaleAnnotation;
            }

            // inherit totalDigits
            if ((( fBase.fFacetsDefined & FACET_TOTALDIGITS) != 0) &&
                    !((fFacetsDefined & FACET_TOTALDIGITS) != 0)) {
                fFacetsDefined |= FACET_TOTALDIGITS;
                fTotalDigits = fBase.fTotalDigits;
                totalDigitsAnnotation = fBase.totalDigitsAnnotation;
            }
            // inherit fractionDigits
            if ((( fBase.fFacetsDefined & FACET_FRACTIONDIGITS) != 0)
                    && !((fFacetsDefined & FACET_FRACTIONDIGITS) != 0)) {
                fFacetsDefined |= FACET_FRACTIONDIGITS;
                fFractionDigits = fBase.fFractionDigits;
                fractionDigitsAnnotation = fBase.fractionDigitsAnnotation;
            }

            // inherit assertion. added for XML Schema 1.1
            if (((fBase.fFacetsDefined & FACET_ASSERT) != 0)
                    && !((fFacetsDefined & FACET_ASSERT) != 0)) {
                fFacetsDefined |= FACET_ASSERT;
                fAssertion = fBase.fAssertion;
            }

            //inherit tokeytype
            if ((fPatternType == SPECIAL_PATTERN_NONE ) && (fBase.fPatternType != SPECIAL_PATTERN_NONE)) {
                fPatternType = fBase.fPatternType ;
            }

            // step 5: mark fixed values
            fFixedFacet |= fBase.fFixedFacet;

            //step 6: setting fundamental facets
            CalcFundamentalFacets();
        }

        //applyFacets()
        public virtual object Validate(string content, ValidationContext context, ValidatedInfo validatedInfo)
        {

            if (context == null)
                context = fEmptyContext;

            if (validatedInfo == null)
                validatedInfo = new ValidatedInfo();
            else
                validatedInfo.memberType = null;

            // first normalize string value, and convert it to actual value
            bool needNormalize = context==null||context.NeedToNormalize();
            object ob = GetActualValue(content, context, validatedInfo, needNormalize, false);

            Validate(context, validatedInfo);

            return ob;
        }

        protected internal virtual ValidatedInfo GetActualEnumValue(string lexical, ValidationContext ctx, ValidatedInfo info)
        {
            return fBase.ValidateWithInfo(lexical, ctx, info, true);
        }

        /// <summary>Validate a value, and return the compiled form.</summary>
        /// <param name="content">the value to be validated</param>
        /// <param name="context">the validation context, if null is passed in the validation context of this instance will be used</param>
        /// <param name="validatedInfo">if null is passed in a new instance will be created</param>
        /// <returns>a validated value</returns>
        public virtual ValidatedInfo ValidateWithInfo(string content, ValidationContext context, ValidatedInfo validatedInfo)
        {
            return ValidateWithInfo(content, context, validatedInfo, false);
        }

        private ValidatedInfo ValidateWithInfo(string content, ValidationContext context, ValidatedInfo validatedInfo, bool enumerationValidation)
        {

            if (context == null)
                context = fEmptyContext;

            if (validatedInfo == null)
                validatedInfo = new ValidatedInfo();
            else
                validatedInfo.memberType = null;

            // first normalize string value, and convert it to actual value
            bool needNormalize = context==null||context.NeedToNormalize();
            GetActualValue(content, context, validatedInfo, needNormalize, enumerationValidation);

            Validate(context, validatedInfo);

            return validatedInfo;
        }

        public virtual object Validate(object content, ValidationContext context, ValidatedInfo validatedInfo)
        {

            if (context == null)
                context = fEmptyContext;

            if (validatedInfo == null)
                validatedInfo = new ValidatedInfo();
            else
                validatedInfo.memberType = null;

            // first normalize string value, and convert it to actual value
            bool needNormalize = context==null||context.NeedToNormalize();
            object ob = GetActualValue(content, context, validatedInfo, needNormalize, false);

            Validate(context, validatedInfo);

            return ob;
        }

        /// <summary>validate an actual value against this DV</summary>
        /// <param name="context">the validation context</param>
        /// <param name="validatedInfo">used to provide the actual value and member types</param>
        public virtual void Validate(ValidationContext context, ValidatedInfo validatedInfo)
        {

            if (context == null)
                context = fEmptyContext;

            // then validate the actual value against the facets
            if (context.NeedFacetChecking() &&
                    (fFacetsDefined != 0 && fFacetsDefined != FACET_WHITESPACE)) {
                CheckFacets(validatedInfo, context);
            }

            // now check extra rules: for ID/IDREF/ENTITY
            if (context.NeedExtraChecking()) {
                CheckExtraRules(context, validatedInfo);
            }
        }

        private void CheckFacets(ValidatedInfo validatedInfo, ValidationContext context)
        {

            object ob = validatedInfo.actualValue;
            string content = validatedInfo.normalizedValue;
            short schemaVersion = (context.TypeValidatorHelper.IsXMLSchema11) ? Constants.SCHEMA_VERSION_1_1 : Constants.SCHEMA_VERSION_1_0;

            // For QName and NOTATION types, we don't check length facets
            if (fValidationDV != DV_QNAME && fValidationDV != DV_NOTATION) {
                int length = fDVs[fValidationDV].GetDataLength(ob);

                // maxLength
                if ( (fFacetsDefined & FACET_MAXLENGTH) != 0 ) {
                    if ( length > fMaxLength ) {
                        throw new InvalidDatatypeValueException("cvc-maxLength-valid",
                                new object[]{content, JavaInteger.ToString(length), JavaInteger.ToString(fMaxLength), fTypeName});
                    }
                }

                //minLength
                if ( (fFacetsDefined & FACET_MINLENGTH) != 0 ) {
                    if ( length < fMinLength ) {
                        throw new InvalidDatatypeValueException("cvc-minLength-valid",
                                new object[]{content, JavaInteger.ToString(length), JavaInteger.ToString(fMinLength), fTypeName});
                    }
                }

                //length
                if ( (fFacetsDefined & FACET_LENGTH) != 0 ) {
                    if ( length != fLength ) {
                        throw new InvalidDatatypeValueException("cvc-length-valid",
                                new object[]{content, JavaInteger.ToString(length), JavaInteger.ToString(fLength), fTypeName});
                    }
                }
            }

            //enumeration
            if ( ((fFacetsDefined & FACET_ENUMERATION) != 0 ) ) {
                bool present = false;
                int enumSize = fEnumerationSize;
                for (int i = 0; i < enumSize; i++) {
                    if (EqualityHelper.IsEqual(validatedInfo, fEnumeration[i], schemaVersion)) {
                        present = true;
                        break;
                    }
                }

                if(!present){
                    StringBuilder sb = new StringBuilder();
                    AppendEnumString(sb);
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                            new object [] {content, sb.ToString()});
                }
            }

            //fractionDigits
            if ((fFacetsDefined & FACET_FRACTIONDIGITS) != 0) {
                int fracDigits = fDVs[fValidationDV].GetFractionDigits(ob);
                if (fracDigits > fFractionDigits) {
                    throw new InvalidDatatypeValueException("cvc-fractionDigits-valid",
                            new object[] {content, JavaInteger.ToString(fracDigits), JavaInteger.ToString(fFractionDigits)});
                }
            }

            //totalDigits
            if ((fFacetsDefined & FACET_TOTALDIGITS)!=0) {
                int totalDigits = fDVs[fValidationDV].GetTotalDigits(ob);
                if (totalDigits > fTotalDigits) {
                    throw new InvalidDatatypeValueException("cvc-totalDigits-valid",
                            new object[] {content, JavaInteger.ToString(totalDigits), JavaInteger.ToString(fTotalDigits)});
                }
            }

            //maxScale
            if ((fFacetsDefined & FACET_MAXSCALE) != 0) {
                if (fDVs[fValidationDV].HasPrecision(ob)) {
                    int precision = fDVs[fValidationDV].GetPrecision(ob);
                    if (precision > fMaxScale){
                        throw new InvalidDatatypeValueException("cvc-maxScale-valid",
                                new object[] {content, JavaInteger.ToString(fMaxScale), fTypeName, JavaInteger.ToString(precision)});
                    }
                }
            }

            //minScale
            if ((fFacetsDefined & FACET_MINSCALE) != 0) {
                if (fDVs[fValidationDV].HasPrecision(ob)) {
                    int precision = fDVs[fValidationDV].GetPrecision(ob);
                    if (precision < fMinScale){
                        throw new InvalidDatatypeValueException("cvc-minScale-valid",
                                new object[] {content, JavaInteger.ToString(fMinScale), fTypeName, JavaInteger.ToString(precision)} );
                    }
                }
            }

            //explicitTimezone
            if ( ( fFacetsDefined & FACET_EXPLICITTIMEZONE) !=0 ) {
                bool hasTimezone = fDVs[fValidationDV].HasTimeZone(ob);
                if (hasTimezone) {
                    if (fExplicitTimezone == ET_PROHIBITED ) {
                        throw new InvalidDatatypeValueException("cvc-explicitTimezone-valid",
                            new object[] {content, "prohibited", fTypeName});
                    }
                }
                else if (fExplicitTimezone == ET_REQUIRED) {
                    throw new InvalidDatatypeValueException("cvc-explicitTimezone-valid",
                            new object[] {content, "required", fTypeName});
                }
            }

            int compare;

            //maxinclusive
            if ( (fFacetsDefined & FACET_MAXINCLUSIVE) != 0 ) {
                compare = fDVs[fValidationDV].Compare(ob, fMaxInclusive);
                if (compare != -1 && compare != 0) {
                    throw new InvalidDatatypeValueException("cvc-maxInclusive-valid",
                            new object[] {content, fMaxInclusive, fTypeName});
                }
            }

            //maxExclusive
            if ( (fFacetsDefined & FACET_MAXEXCLUSIVE) != 0 ) {
                compare = fDVs[fValidationDV].Compare(ob, fMaxExclusive );
                if (compare != -1) {
                    throw new InvalidDatatypeValueException("cvc-maxExclusive-valid",
                            new object[] {content, fMaxExclusive, fTypeName});
                }
            }

            //minInclusive
            if ( (fFacetsDefined & FACET_MININCLUSIVE) != 0 ) {
                compare = fDVs[fValidationDV].Compare(ob, fMinInclusive);
                if (compare != 1 && compare != 0) {
                    throw new InvalidDatatypeValueException("cvc-minInclusive-valid",
                            new object[] {content, fMinInclusive, fTypeName});
                }
            }

            //minExclusive
            if ( (fFacetsDefined & FACET_MINEXCLUSIVE) != 0 ) {
                compare = fDVs[fValidationDV].Compare(ob, fMinExclusive);
                if (compare != 1) {
                    throw new InvalidDatatypeValueException("cvc-minExclusive-valid",
                            new object[] {content, fMinExclusive, fTypeName});
                }
            }
        }

        private void CheckExtraRules(ValidationContext context, ValidatedInfo validatedInfo)
        {

            object ob = validatedInfo.actualValue;

            if (fVariety == VARIETY_ATOMIC) {

                fDVs[fValidationDV].CheckExtraRules(ob, context);

            } else if (fVariety == VARIETY_LIST) {

                ListDV.ListData values = (ListDV.ListData)ob;
                XSSimpleType memberType = validatedInfo.memberType;
                int len = values.Length;
                try {
                    if (fItemType.fVariety == VARIETY_UNION) {
                        XSSimpleTypeDecl[] memberTypes = (XSSimpleTypeDecl[])validatedInfo.memberTypes;
                        for (int i = len-1; i >= 0; i--) {
                            validatedInfo.actualValue = values.Item(i);
                            validatedInfo.memberType = memberTypes[i];
                            fItemType.CheckExtraRules(context, validatedInfo);
                        }
                    } else { // (fVariety == VARIETY_ATOMIC)
                        for (int i = len-1; i >= 0; i--) {
                            validatedInfo.actualValue = values.Item(i);
                            fItemType.CheckExtraRules(context, validatedInfo);
                        }
                    }
                }
                finally {
                    validatedInfo.actualValue = values;
                    validatedInfo.memberType = memberType;
                }

            } else { // (fVariety == VARIETY_UNION)

                ((XSSimpleTypeDecl)validatedInfo.memberType).CheckExtraRules(context, validatedInfo);

            }
        }

        // checkExtraRules()
        
        //we can still return object for internal use.
        private object GetActualValue(object content, ValidationContext context, ValidatedInfo validatedInfo, bool needNormalize, bool enumerationValidation)
        {
            string nvalue;
            if (needNormalize) {
                nvalue = Normalize(content, fWhiteSpace);
            } else {
                nvalue = content.ToString();
            }
            if ( (fFacetsDefined & FACET_PATTERN ) != 0 ) {
                RegularExpression regex;
                for (int idx = fPattern.Count-1; idx >= 0; idx--) {
                    regex = (RegularExpression)fPattern[idx];
                    if (!regex.Matches(nvalue)){
                        throw new InvalidDatatypeValueException("cvc-pattern-valid",
                                new object[]{content,
                                fPatternStr[idx],

                                fTypeName});
                    }
                }
            }

            if (fVariety == VARIETY_ATOMIC) {

                // validate special kinds of token, in place of old pattern matching
                if (fPatternType != SPECIAL_PATTERN_NONE) {

                    bool seenErr = false;
                    bool isXML11 = context.DatatypeXMLVersion == Constants.XML_VERSION_1_1;
                    // if using XSD 1.1, use the XML 1.1 rules of validating the NMTOKEN, Name and NCName else use the XML 1.0 rules
                    if (fPatternType == SPECIAL_PATTERN_NMTOKEN) {
                        // PATTERN "\\c+"
                        seenErr = (isXML11) ? !XML11Char.IsXML11ValidNmtoken(nvalue) : !XMLChar.IsValidNmtoken(nvalue);
                    }
                    else if (fPatternType == SPECIAL_PATTERN_NAME) {
                        // PATTERN "\\i\\c*"
                        seenErr = (isXML11) ? !XML11Char.IsXML11ValidName(nvalue) : !XMLChar.IsValidName(nvalue);
                    }
                    else if (fPatternType == SPECIAL_PATTERN_NCNAME) {
                        // PATTERN "[\\i-[:]][\\c-[:]]*"
                        seenErr = (isXML11) ? !XML11Char.IsXML11ValidNCName(nvalue) : !XMLChar.IsValidNCName(nvalue);
                    }
                    if (seenErr) {
                        throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1",
                                new object[]{nvalue, SPECIAL_PATTERN_STRING[fPatternType]});
                    }
                }

                validatedInfo.normalizedValue = nvalue;

                // XML Schema 1.1
                // xs:Notation cannot be used directly to validate values
                // without enumeration facet - exception is enumeration values
                if (context.TypeValidatorHelper.IsXMLSchema11) {
                    if (fValidationDV == DV_NOTATION &&
                        (DefinedFacets & XSSimpleTypeDefinitionConstants.FACET_ENUMERATION) == 0 &&
                        !enumerationValidation) {
                        throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.4",
                                new object[]{fTypeName, content});
                    }
                }
                object avalue = fDVs[fValidationDV].GetActualValue(nvalue, context);
                validatedInfo.actualValue = avalue;
                validatedInfo.actualValueType = fBuiltInKind;
                validatedInfo.actualType = this;

                return avalue;

            } else if (fVariety == VARIETY_LIST) {

                StringTokenizer parsedList = new StringTokenizer(nvalue, " ");
                int countOfTokens = parsedList.CountTokens() ;
                object[] avalue = new object[countOfTokens];
                bool isUnion = fItemType.Variety == VARIETY_UNION;
                short[] itemTypes = new short[isUnion ? countOfTokens : 1];
                if (!isUnion)
                    itemTypes[0] = fItemType.fBuiltInKind;
                XSSimpleTypeDecl[] memberTypes = new XSSimpleTypeDecl[countOfTokens];
                for(int i = 0 ; i < countOfTokens ; i ++){
                    // we can't call fItemType.validate(), otherwise checkExtraRules()
                    // will be called twice: once in fItemType.validate, once in
                    // validate method of this type.
                    // so we take two steps to get the actual value:
                    // 1. fItemType.getActualValue()
                    // 2. fItemType.chekcFacets()
                    avalue[i] = fItemType.GetActualValue(parsedList.NextToken(), context, validatedInfo, false, enumerationValidation);
                    if (context.NeedFacetChecking() &&
                            (fItemType.fFacetsDefined != 0 && fItemType.fFacetsDefined != FACET_WHITESPACE)) {
                        fItemType.CheckFacets(validatedInfo, context);
                    }
                    memberTypes[i] = (XSSimpleTypeDecl)validatedInfo.memberType;
                    if (isUnion)
                        itemTypes[i] = memberTypes[i].fBuiltInKind;
                }

                ListDV.ListData v = new ListDV.ListData(avalue);
                validatedInfo.actualValue = v;
                validatedInfo.actualValueType = isUnion ? XSConstants.LISTOFUNION_DT : XSConstants.LIST_DT;
                validatedInfo.memberType = null;
                validatedInfo.memberTypes = memberTypes;
                validatedInfo.itemValueTypes = new ShortListImpl(itemTypes, itemTypes.Length);
                validatedInfo.normalizedValue = nvalue;
                // Need to set it here or it will become the item type
                validatedInfo.actualType = this;

                return v;

            } else { // (fVariety == VARIETY_UNION)
                object _content = (fMemberTypes.Length > 1 && content != null) ? content.ToString() : content;
                for (int i = 0; i < fMemberTypes.Length; i++) {
                    try {
                        // we can't call fMemberType[i].validate(), otherwise checkExtraRules()
                        // will be called twice: once in fMemberType[i].validate, once in
                        // validate method of this type.
                        // so we take two steps to get the actual value:
                        // 1. fMemberType[i].getActualValue()
                        // 2. fMemberType[i].chekcFacets()
                        object aValue = fMemberTypes[i].GetActualValue(_content, context, validatedInfo, true, enumerationValidation);
                        if (context.NeedFacetChecking() &&
                                (fMemberTypes[i].fFacetsDefined != 0 && fMemberTypes[i].fFacetsDefined != FACET_WHITESPACE)) {
                            fMemberTypes[i].CheckFacets(validatedInfo, context);
                        }

                        if (fMemberTypes[i].fVariety != VARIETY_UNION) {
                            validatedInfo.memberType = fMemberTypes[i];
                        }

                        // Need to set it here or it will become the member type
                        validatedInfo.actualType = this;
                        return aValue;
                    } catch (InvalidDatatypeValueException) {
                    }
                }
                StringBuilder typesBuffer = new StringBuilder();
                XSSimpleTypeDecl decl;
                for(int i = 0;i < fMemberTypes.Length; i++) {
                    if(i != 0)
                        typesBuffer.Append(" | ");
                    decl = fMemberTypes[i];
                    if(decl.fTargetNamespace != null) {
                        typesBuffer.Append('{');
                        typesBuffer.Append(decl.fTargetNamespace);
                        typesBuffer.Append('}');
                    }
                    typesBuffer.Append(decl.fTypeName);
                    if(decl.fEnumeration != null) {
                        typesBuffer.Append(" : ");
                        decl.AppendEnumString(typesBuffer);
                    }
                }
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3",
                        new object[]{content, fTypeName, typesBuffer.ToString()});
            }
        }

        //getActualValue()
        public virtual bool IsEqual(object value1, object value2)
        {
            if (value1 == null) {
                return false;
            }
            return value1.Equals(value2);
        }

        //isEqual()
        
        // determine whether the two values are identical
        public virtual bool IsIdentical(object value1, object value2)
        {
            if (value1 == null) {
                return false;
            }
            return fDVs[fValidationDV].IsIdentical(value1, value2);
        }

        //isIdentical()
        
        // normalize the string according to the whiteSpace facet
        public static string Normalize(string content, short ws)
        {
            int len = content == null ? 0 : content.Length;
            if (len == 0 || ws == WS_PRESERVE)
                return content;

            StringBuilder sb = new StringBuilder();
            if (ws == WS_REPLACE) {
                char ch;
                // when it's replace, just replace #x9, #xa, #xd by #x20
                for (int i = 0; i < len; i++) {
                    ch = content[i];
                    if (ch != 0x9 && ch != 0xa && ch != 0xd)
                        sb.Append(ch);
                    else
                        sb.Append((char)0x20);
                }
            } else {
                char ch;
                int i;
                bool isLeading = true;
                // when it's collapse
                for (i = 0; i < len; i++) {
                    ch = content[i];
                    // append real characters, so we passed leading ws
                    if (ch != 0x9 && ch != 0xa && ch != 0xd && ch != 0x20) {
                        sb.Append(ch);
                        isLeading = false;
                    }
                    else {
                        // for whitespaces, we skip all following ws
                        for (; i < len-1; i++) {
                            ch = content[i+1];
                            if (ch != 0x9 && ch != 0xa && ch != 0xd && ch != 0x20)
                                break;
                        }
                        // if it's not a leading or tailing ws, then append a space
                        if (i < len - 1 && !isLeading)
                            sb.Append((char)0x20);
                    }
                }
            }

            return sb.ToString();
        }

        // normalize the string according to the whiteSpace facet
        protected internal virtual string Normalize(object content, short ws)
        {
            if (content == null)
                return null;

            // If pattern is not defined, we can skip some of the normalization.
            // Otherwise we have to normalize the data for correct result of
            // pattern validation.
            if ( (fFacetsDefined & FACET_PATTERN ) == 0 ) {
                short norm_type = fDVNormalizeType[fValidationDV];
                if (norm_type == NORMALIZE_NONE) {
                    return content.ToString();
                }
                else if (norm_type == NORMALIZE_TRIM) {
                    return XMLChar.Trim(content.ToString());
                }
            }

            if (!(content is StringBuilder)) {
                string strContent = content.ToString();
                return Normalize(strContent, ws);
            }

            StringBuilder sb = (StringBuilder)content;
            int len = sb.Length;
            if (len == 0)
                return "";
            if (ws == WS_PRESERVE)
                return sb.ToString();

            if (ws == WS_REPLACE) {
                char ch;
                // when it's replace, just replace #x9, #xa, #xd by #x20
                for (int i = 0; i < len; i++) {
                    ch = sb[i];
                    if (ch == 0x9 || ch == 0xa || ch == 0xd)
                        sb.SetCharAt(i, (char)0x20);
                }
            } else {
                char ch;
                int i, j = 0;
                bool isLeading = true;
                // when it's collapse
                for (i = 0; i < len; i++) {
                    ch = sb[i];
                    // append real characters, so we passed leading ws
                    if (ch != 0x9 && ch != 0xa && ch != 0xd && ch != 0x20) {
                        sb.SetCharAt(j++, ch);
                        isLeading = false;
                    }
                    else {
                        // for whitespaces, we skip all following ws
                        for (; i < len-1; i++) {
                            ch = sb[i+1];
                            if (ch != 0x9 && ch != 0xa && ch != 0xd && ch != 0x20)
                                break;
                        }
                        // if it's not a leading or tailing ws, then append a space
                        if (i < len - 1 && !isLeading)
                            sb.SetCharAt(j++, (char)0x20);
                    }
                }
                sb.Length = j;
            }

            return sb.ToString();
        }

        internal virtual void ReportError(string key, object[] args)
        {
            throw new InvalidDatatypeFacetException(key, args);
        }

        private string WhiteSpaceValue(short ws)
        {
            return WS_FACET_STRING[ws];
        }

        private string ExplicitTimezoneValue(short et)
        {
            return ET_FACET_STRING[et];
        }

        /// <summary>Fundamental Facet: ordered.</summary>
        public virtual short Ordered
        {
            get
            {
                return fOrdered;
            }
        }

        /// <summary>Fundamental Facet: bounded.</summary>
        public virtual bool Bounded
        {
            get
            {
                return fBounded;
            }
        }

        /// <summary>Fundamental Facet: cardinality.</summary>
        public virtual bool Finite
        {
            get
            {
                return fFinite;
            }
        }

        /// <summary>Fundamental Facet: numeric.</summary>
        public virtual bool Numeric
        {
            get
            {
                return fNumeric;
            }
        }

        /// <summary>
        /// Convenience method. [Facets]: check whether a facet is defined on this
        /// type.
        /// </summary>
        /// <param name="facetName">The name of the facet.</param>
        /// <returns>True if the facet is defined, false otherwise.</returns>
        public virtual bool IsDefinedFacet(short facetName)
        {
            if (fValidationDV == DV_ANYSIMPLETYPE ||
                fValidationDV == DV_ANYATOMICTYPE) {
                return false;
            }
            if ((fFacetsDefined & facetName) != 0) {
                return true;
            }
            if (fPatternType != SPECIAL_PATTERN_NONE) {
                return facetName == FACET_PATTERN;
            }
            if (fValidationDV == DV_INTEGER) {
                return facetName == FACET_PATTERN || facetName == FACET_FRACTIONDIGITS;
            }
            return false;
        }

        /// <summary>
        /// [facets]: all facets defined on this type. The value is a bit
        /// combination of FACET_XXX constants of all defined facets.
        /// </summary>
        public virtual short DefinedFacets
        {
            get
            {
                if (fValidationDV == DV_ANYSIMPLETYPE ||
                    fValidationDV == DV_ANYATOMICTYPE) {
                    return FACET_NONE;
                }
                if (fPatternType != SPECIAL_PATTERN_NONE) {
                    return (short)(fFacetsDefined | FACET_PATTERN);
                }
                if (fValidationDV == DV_INTEGER) {
                    return (short)(fFacetsDefined | FACET_PATTERN | FACET_FRACTIONDIGITS);
                }
                return fFacetsDefined;
            }
        }

        /// <summary>
        /// Convenience method. [Facets]: check whether a facet is defined and
        /// fixed on this type.
        /// </summary>
        /// <param name="facetName">The name of the facet.</param>
        /// <returns>True if the facet is fixed, false otherwise.</returns>
        public virtual bool IsFixedFacet(short facetName)
        {
            if ((fFixedFacet & facetName) != 0)
                return true;
            if (fValidationDV == DV_INTEGER)
                return facetName == FACET_FRACTIONDIGITS;
            return false;
        }

        /// <summary>[facets]: all defined facets for this type which are fixed.</summary>
        public virtual short FixedFacets
        {
            get
            {
                if (fValidationDV == DV_INTEGER)
                    return (short)(fFixedFacet | FACET_FRACTIONDIGITS);
                return fFixedFacet;
            }
        }

        /// <summary>
        /// Convenience method. Returns a value of a single constraining facet for
        /// this simple type definition. This method must not be used to retrieve
        /// values for <c>enumeration</c> and <c>pattern</c> facets.
        /// </summary>
        /// <param name="facetName">
        /// The name of the facet, i.e.
        ///   <c>FACET_LENGTH, FACET_TOTALDIGITS </c> (see
        ///   <c>XSConstants</c>). To retrieve the value for a pattern or
        ///   an enumeration, see <c>enumeration</c> and
        ///   <c>pattern</c>.
        /// </param>
        /// <returns>
        /// A value of the facet specified in <c>facetName</c> for
        ///   this simple type definition or <c>null</c>.
        /// </returns>
        public virtual string GetLexicalFacetValue(short facetName)
        {
            switch (facetName) {
                case FACET_LENGTH:
                    return (fLength == -1)?null:JavaInteger.ToString(fLength);
                case FACET_MINLENGTH:
                    return (fMinLength == -1)?null:JavaInteger.ToString(fMinLength);
                case FACET_MAXLENGTH:
                    return (fMaxLength == -1)?null:JavaInteger.ToString(fMaxLength);
                case FACET_WHITESPACE:
                    if (fValidationDV == DV_ANYSIMPLETYPE ||
                        fValidationDV == DV_ANYATOMICTYPE) {
                        return null;
                    }
                    return WS_FACET_STRING[fWhiteSpace];
                case FACET_MAXINCLUSIVE:
                    return (fMaxInclusive == null)?null:fMaxInclusive.ToString();
                case FACET_MAXEXCLUSIVE:
                    return (fMaxExclusive == null)?null:fMaxExclusive.ToString();
                case FACET_MINEXCLUSIVE:
                    return (fMinExclusive == null)?null:fMinExclusive.ToString();
                case FACET_MININCLUSIVE:
                    return (fMinInclusive == null)?null:fMinInclusive.ToString();
                case FACET_TOTALDIGITS:
                    return (fTotalDigits == -1)?null:JavaInteger.ToString(fTotalDigits);
                case FACET_MAXSCALE:
                    return ((fFacetsDefined & FACET_MAXSCALE) == 0)?null:JavaInteger.ToString(fMaxScale);
                case FACET_MINSCALE:
                    return ((fFacetsDefined & FACET_MINSCALE) == 0)?null:JavaInteger.ToString(fMinScale);
                case FACET_EXPLICITTIMEZONE:
                    return ET_FACET_STRING[fExplicitTimezone];
                case FACET_FRACTIONDIGITS:
                    if (fValidationDV == DV_INTEGER) {
                        return "0";
                    }
                    return (fFractionDigits == -1)?null:JavaInteger.ToString(fFractionDigits);
            }
            return null;
        }

        /// <summary>
        /// A list of enumeration values if it exists, otherwise an empty
        /// <c>StringList</c>.
        /// </summary>
        public virtual StringList LexicalEnumeration
        {
            get
            {
                if (fLexicalEnumeration == null){
                    if (fEnumeration == null)
                        return StringListImpl.EMPTY_LIST;
                    int size = fEnumerationSize;
                    string[] strs = new string[size];
                    for (int i = 0; i < size; i++)
                        strs[i] = fEnumeration[i].normalizedValue;
                    fLexicalEnumeration = new StringListImpl(strs, size);
                }
                return fLexicalEnumeration;
            }
        }

        /// <summary>
        /// A list of actual enumeration values if it exists, otherwise an empty
        /// <c>ObjectList</c>.
        /// </summary>
        public virtual ObjectList ActualEnumeration
        {
            get
            {
                if (fActualEnumeration == null) {
                    fActualEnumeration = new ActualEnumerationList(this);
                }
                return fActualEnumeration;
            }
        }

        /// <summary>
        /// A list of enumeration type values (as a list of ShortList objects) if it exists, otherwise returns
        /// null
        /// </summary>
        public virtual ObjectList EnumerationItemTypeList
        {
            get
            {
                if (fEnumerationItemTypeList == null) {
                    if (fEnumeration == null) {
                        return null;
                    }
                    fEnumerationItemTypeList = new EnumerationItemTypeListView(this);
                }
                return fEnumerationItemTypeList;
            }
        }

        public virtual ShortList EnumerationTypeList
        {
            get
            {
                if (fEnumerationTypeList == null) {
                    if (fEnumeration == null) {
                        return ShortListImpl.EMPTY_LIST;
                    }
                    short[] list = new short[fEnumerationSize];
                    for (int i = 0; i < fEnumerationSize; i++) {
                        list[i] = fEnumeration[i].actualValueType;
                    }
                    fEnumerationTypeList = new ShortListImpl(list, fEnumerationSize);
                }
                return fEnumerationTypeList;
            }
        }

        /// <summary>
        /// A list of pattern values if it exists, otherwise an empty
        /// <c>StringList</c>.
        /// </summary>
        public virtual StringList LexicalPattern
        {
            get
            {
                if (fPatternType == SPECIAL_PATTERN_NONE && fValidationDV != DV_INTEGER && fPatternStr == null)
                    return StringListImpl.EMPTY_LIST;
                if (fLexicalPattern == null){
                    int size = fPatternStr == null ? 0 : fPatternStr.Count;
                    string[] strs;
                    if (fPatternType == SPECIAL_PATTERN_NMTOKEN) {
                        strs = new string[size+1];
                        strs[size] = "\\c+";
                    }
                    else if (fPatternType == SPECIAL_PATTERN_NAME) {
                        strs = new string[size+1];
                        strs[size] = "\\i\\c*";
                    }
                    else if (fPatternType == SPECIAL_PATTERN_NCNAME) {
                        strs = new string[size+2];
                        strs[size] = "\\i\\c*";
                        strs[size+1] = "[\\i-[:]][\\c-[:]]*";
                    }
                    else if (fValidationDV == DV_INTEGER) {
                        strs = new string[size+1];
                        strs[size] = "[\\-+]?[0-9]+";
                    }
                    else {
                        strs = new string[size];
                    }
                    for (int i = 0; i < size; i++)
                        strs[i] = (string)fPatternStr[i];
                    fLexicalPattern = new StringListImpl(strs, strs.Length);
                }
                return fLexicalPattern;
            }
        }

        /// <summary>
        /// [annotations]: a set of annotations for this simple type component if
        /// it exists, otherwise an empty <c>XSObjectList</c>.
        /// </summary>
        public virtual XSObjectList Annotations
        {
            get
            {
                return (fAnnotations != null) ? fAnnotations : XSObjectListImpl.EMPTY_LIST;
            }
        }

        private void CalcFundamentalFacets()
        {
            SetOrdered();
            SetNumeric();
            SetBounded();
            SetCardinality();
        }

        private void SetOrdered()
        {

            // When {variety} is atomic, {value} is inherited from {value} of {base type definition}. For all "primitive" types {value} is as specified in the table in Fundamental Facets (C.1).
            if(fVariety == VARIETY_ATOMIC){
                this.fOrdered = fBase.fOrdered;
            }

            // When {variety} is list, {value} is false.
            else if(fVariety == VARIETY_LIST){
                this.fOrdered = ORDERED_FALSE;
            }

            // When {variety} is union, the {value} is partial unless one of the following:
            // 1. If every member of {member type definitions} is derived from a common ancestor other than the simple ur-type, then {value} is the same as that ancestor's ordered facet.
            // 2. If every member of {member type definitions} has a {value} of false for the ordered facet, then {value} is false.
            else if(fVariety == VARIETY_UNION){
                int length = fMemberTypes.Length;
                // REVISIT: is the length possible to be 0?
                if (length == 0) {
                    this.fOrdered = ORDERED_PARTIAL;
                    return;
                }

                short firstMemberOrderVal = fMemberTypes[0].fOrdered;
                // if any one of the memberTypes have partial order, set the order of this union to partial
                if (firstMemberOrderVal==ORDERED_PARTIAL) {
                    this.fOrdered = ORDERED_PARTIAL;
                    return;
                }

                // if any of the memberTypes are of different order, set the order of this union to partial
                short ancestorId = GetPrimitiveDV(GetFirstExpandedSimpleTypeValidationDV(fMemberTypes[0]));
                bool commonAnc = true;
                for (int i=1; i<fMemberTypes.Length; i++) {
                    if (fMemberTypes[i].fOrdered != firstMemberOrderVal) {
                        this.fOrdered = ORDERED_PARTIAL;
                        return;
                    }
                    if (commonAnc) {
                        commonAnc = (GetPrimitiveDV(GetFirstExpandedSimpleTypeValidationDV(fMemberTypes[i])) == ancestorId);
                    }
                }

                // if all the memberTypes are false order, set the order of this union to false
                if (firstMemberOrderVal == ORDERED_FALSE) {
                    this.fOrdered = ORDERED_FALSE;
                    return;
                }

                // all the memberTypes are total order
                // if they're from the same primitive type, set the order of this union to total, otherwise partial
                this.fOrdered = commonAnc ? ORDERED_TOTAL : ORDERED_PARTIAL;
            }
        }

        //setOrdered
        private void SetNumeric()
        {
            if(fVariety == VARIETY_ATOMIC){
                this.fNumeric = fBase.fNumeric;
            }
            else if(fVariety == VARIETY_LIST){
                this.fNumeric = false;
            }
            else if(fVariety == VARIETY_UNION){
                XSSimpleType[] memberTypes = fMemberTypes;
                for(int i = 0 ; i < memberTypes.Length ; i++){
                    if(!memberTypes[i].Numeric ){
                        this.fNumeric = false;
                        return;
                    }
                }
                this.fNumeric = true;
            }
        }

        //setNumeric
        private void SetBounded()
        {
            if(fVariety == VARIETY_ATOMIC){
                if( (((this.fFacetsDefined & FACET_MININCLUSIVE) != 0)  || ((this.fFacetsDefined & FACET_MINEXCLUSIVE) != 0))
                        &&  (((this.fFacetsDefined & FACET_MAXINCLUSIVE) != 0)  || ((this.fFacetsDefined & FACET_MAXEXCLUSIVE) != 0)) ){
                    this.fBounded = true;
                }
                else{
                    this.fBounded = false;
                }
            }
            else if(fVariety == VARIETY_LIST){
                if( ((this.fFacetsDefined & FACET_LENGTH) != 0 ) || ( ((this.fFacetsDefined & FACET_MINLENGTH) != 0 )
                        &&  ((this.fFacetsDefined & FACET_MAXLENGTH) != 0 )) ){
                    this.fBounded = true;
                }
                else{
                    this.fBounded = false;
                }

            }
            else if(fVariety == VARIETY_UNION){

                XSSimpleTypeDecl [] memberTypes = this.fMemberTypes;
                short ancestorId = 0 ;

                if(memberTypes.Length > 0){
                    ancestorId = GetPrimitiveDV(GetFirstExpandedSimpleTypeValidationDV(memberTypes[0]));
                }

                for(int i = 0 ; i < memberTypes.Length ; i++){
                    if(!memberTypes[i].Bounded || (ancestorId != GetPrimitiveDV(GetFirstExpandedSimpleTypeValidationDV(memberTypes[i]))) ){
                        this.fBounded = false;
                        return;
                    }
                }
                this.fBounded = true;
            }
        }

        //setBounded
        
        // returns the validation DV of the first simple type not a union
        private short GetFirstExpandedSimpleTypeValidationDV(XSSimpleTypeDecl simpleType)
        {
            if (simpleType.fVariety == VARIETY_UNION) {
                for (int i=0; i<simpleType.fMemberTypes.Length; i++) {
                    short validationDV = GetFirstExpandedSimpleTypeValidationDV(simpleType.fMemberTypes[i]);
                    if (validationDV != -1) {
                        return validationDV;
                    }
                }
                return -1;
            }
            return simpleType.fValidationDV;
        }

        // getFirstPrimitiveValidationDV()
        private bool SpecialCardinalityCheck()
        {
            if( (fBase.fValidationDV == XSSimpleTypeDecl.DV_DATE) || (fBase.fValidationDV == XSSimpleTypeDecl.DV_GYEARMONTH)
                    || (fBase.fValidationDV == XSSimpleTypeDecl.DV_GYEAR) || (fBase.fValidationDV == XSSimpleTypeDecl.DV_GMONTHDAY)
                    || (fBase.fValidationDV == XSSimpleTypeDecl.DV_GDAY) || (fBase.fValidationDV == XSSimpleTypeDecl.DV_GMONTH) ){
                return true;
            }
            return false;
        }

        //specialCardinalityCheck()
        private void SetCardinality()
        {
            if(fVariety == VARIETY_ATOMIC){
                if(fBase.fFinite){
                    this.fFinite = true;
                }
                else {// (!fBase.fFinite)
                    if ( ((this.fFacetsDefined & FACET_LENGTH) != 0 ) || ((this.fFacetsDefined & FACET_MAXLENGTH) != 0 )
                            || ((this.fFacetsDefined & FACET_TOTALDIGITS) != 0 ) ){
                        this.fFinite = true;
                    }
                    else if( (((this.fFacetsDefined & FACET_MININCLUSIVE) != 0 ) || ((this.fFacetsDefined & FACET_MINEXCLUSIVE) != 0 ))
                            && (((this.fFacetsDefined & FACET_MAXINCLUSIVE) != 0 ) || ((this.fFacetsDefined & FACET_MAXEXCLUSIVE) != 0 )) ){
                        if( ((this.fFacetsDefined & FACET_FRACTIONDIGITS) != 0 ) || SpecialCardinalityCheck()){
                            this.fFinite = true;
                        }
                        else{
                            this.fFinite = false;
                        }
                    }
                    else{
                        this.fFinite = false;
                    }
                }
            }
            else if(fVariety == VARIETY_LIST){
                if( ((this.fFacetsDefined & FACET_LENGTH) != 0 ) || ( ((this.fFacetsDefined & FACET_MINLENGTH) != 0 )
                        && ((this.fFacetsDefined & FACET_MAXLENGTH) != 0 )) ){
                    this.fFinite = true;
                }
                else{
                    this.fFinite = false;
                }

            }
            else if(fVariety == VARIETY_UNION){
                XSSimpleType [] memberTypes = fMemberTypes;
                for(int i = 0 ; i < memberTypes.Length ; i++){
                    if(!(memberTypes[i].Finite) ){
                        this.fFinite = false;
                        return;
                    }
                }
                this.fFinite = true;
            }
        }

        //setCardinality
        private short GetPrimitiveDV(short validationDV)
        {

            if (validationDV == DV_ID || validationDV == DV_IDREF || validationDV == DV_ENTITY){
                return DV_STRING;
            }
            else if (validationDV == DV_INTEGER) {
                return DV_DECIMAL;
            }
            else if (Constants.SCHEMA_1_1_SUPPORT && (validationDV == DV_YEARMONTHDURATION || validationDV == DV_DAYTIMEDURATION)) {
                return DV_DURATION;
            }
            else {
                return validationDV;
            }
        }

        //getPrimitiveDV()
        public virtual bool DerivedFromType(XSTypeDefinition ancestor, short derivation)
        {
            // REVISIT: implement according to derivation

            // ancestor is null, return false
            if (ancestor == null) {
                return false;
            }
            // extract the actual XSTypeDefinition if the given ancestor is a delegate.
            while (ancestor is XSSimpleTypeDelegate) {
                ancestor = ((XSSimpleTypeDelegate) ancestor).type;
            }
            // ancestor is anyType, return true
            // anyType is the only type whose base type is itself
            if (ancestor.BaseType == ancestor) {
                return true;
            }
            // recursively get base, and compare it with ancestor
            XSTypeDefinition type = this;
            while (type != ancestor &&                      // compare with ancestor
                    type != fAnySimpleType) {  // reached anySimpleType
                type = type.BaseType;
            }
            return type == ancestor;
        }

        public virtual bool DerivedFrom(string ancestorNS, string ancestorName, short derivation)
        {
            // REVISIT: implement according to derivation

            // ancestor is null, retur false
            if (ancestorName == null)
                return false;
            // ancestor is anyType, return true
            if (URI_SCHEMAFORSCHEMA.Equals(ancestorNS, StringComparison.Ordinal) &&
                    ANY_TYPE.Equals(ancestorName, StringComparison.Ordinal)) {
                return true;
            }

            // recursively get base, and compare it with ancestor
            XSTypeDefinition type = this;
            while (!(ancestorName.Equals(type.Name, StringComparison.Ordinal) &&
                    ((ancestorNS == null && type.Namespace == null) ||
                            (ancestorNS != null && ancestorNS.Equals(type.Namespace, StringComparison.Ordinal)))) &&   // compare with ancestor
                            type != fAnySimpleType) {  // reached anySimpleType
                type = type.BaseType;
            }

            return type != fAnySimpleType;
        }

        /// <summary>
        /// Checks if a type is derived from another by restriction, given the name
        /// and namespace. See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="derivationMethod">The derivation method</param>
        /// <returns>boolean True if the ancestor type is derived from the reference type by the specifiied derivation method.</returns>
        public virtual bool IsDOMDerivedFrom(string ancestorNS, string ancestorName, int derivationMethod)
        {

            // ancestor is null, return false
            if (ancestorName == null)
                return false;

            // ancestor is anyType, return true
            if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(ancestorNS, StringComparison.Ordinal)
                    && SchemaSymbols.ATTVAL_ANYTYPE.Equals(ancestorName, StringComparison.Ordinal)
                    && (((derivationMethod  & DERIVATION_RESTRICTION) != 0)
                            || (derivationMethod  == DERIVATION_ANY))) {
                return true;
            }

            // restriction
            if ((derivationMethod & DERIVATION_RESTRICTION) != 0) {
                if (IsDerivedByRestriction(ancestorNS, ancestorName, this)) {
                    return true;
                }
            }

            // list
            if ((derivationMethod & DERIVATION_LIST) != 0) {
                if (IsDerivedByList(ancestorNS, ancestorName, this)) {
                    return true;
                }
            }

            // union
            if ((derivationMethod & DERIVATION_UNION) != 0) {
                if (IsDerivedByUnion(ancestorNS, ancestorName, this)) {
                    return true;
                }
            }

            // extension
            if (((derivationMethod & DERIVATION_EXTENSION) != 0)
                    && (((derivationMethod & DERIVATION_RESTRICTION) == 0)
                            && ((derivationMethod & DERIVATION_LIST) == 0)
                            && ((derivationMethod & DERIVATION_UNION) == 0))) {
                return false;
            }

            // If the value of the parameter is 0 i.e. no bit (corresponding to
            // restriction, list, extension or union) is set to 1 for the
            // derivationMethod parameter.
            if (((derivationMethod & DERIVATION_EXTENSION) == 0)
                    && (((derivationMethod & DERIVATION_RESTRICTION) == 0)
                            && ((derivationMethod & DERIVATION_LIST) == 0)
                            && ((derivationMethod & DERIVATION_UNION) == 0))) {
                return IsDerivedByAny(ancestorNS, ancestorName, this);
            }

            return false;
        }

        /// <summary>
        /// Checks if a type is derived from another by any combination of restriction, list ir union. See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="type">The reference type definition</param>
        /// <returns>boolean True if the type is derived by restriction for the reference type</returns>
        private bool IsDerivedByAny(string ancestorNS, string ancestorName, XSTypeDefinition type)
        {

            bool derivedFrom = false;
            XSTypeDefinition oldType = null;
            // for each base, item or member type
            while (type != null && type != oldType)  {

                // If the ancestor type is reached or is the same as this type.
                if ((ancestorName.Equals(type.Name, StringComparison.Ordinal))
                        && ((ancestorNS == null && type.Namespace == null)
                                || (ancestorNS != null && ancestorNS.Equals(type.Namespace, StringComparison.Ordinal)))) {
                    derivedFrom = true;
                    break;
                }

                // check if derived by restriction or list or union
                if (IsDerivedByRestriction(ancestorNS, ancestorName, type)) {
                    return true;
                } else if (IsDerivedByList(ancestorNS, ancestorName, type)) {
                    return true;
                } else  if (IsDerivedByUnion(ancestorNS, ancestorName, type)) {
                    return true;
                }
                oldType = type;
                // get the base, item or member type depending on the variety
                if (((XSSimpleTypeDecl) type).Variety == VARIETY_ABSENT
                        || ((XSSimpleTypeDecl) type).Variety == VARIETY_ATOMIC) {
                    type = type.BaseType;
                } else if (((XSSimpleTypeDecl) type).Variety == VARIETY_UNION) {
                    #pragma warning disable CS0162 // PORT: unreachable in the Java source too
                    for (int i = 0; i < ((XSSimpleTypeDecl) type).MemberTypes.Length; i++) {
                    #pragma warning restore CS0162
                        return IsDerivedByAny(ancestorNS, ancestorName,
                                (XSTypeDefinition) ((XSSimpleTypeDecl) type)
                                .MemberTypes.Item(i));
                    }
                } else if (((XSSimpleTypeDecl) type).Variety == VARIETY_LIST) {
                    type = ((XSSimpleTypeDecl) type).ItemType;
                }
            }

            return derivedFrom;
        }

        /// <summary>
        /// DOM Level 3
        /// Checks if a type is derived from another by restriction. See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="type">The reference type definition</param>
        /// <returns>
        /// boolean True if the type is derived by restriction for the
        ///         reference type
        /// </returns>
        private bool IsDerivedByRestriction(string ancestorNS, string ancestorName, XSTypeDefinition type)
        {
            XSTypeDefinition oldType = null;
            while (type != null && type != oldType) {
                if ((ancestorName.Equals(type.Name, StringComparison.Ordinal))
                        && ((ancestorNS != null && ancestorNS.Equals(type.Namespace, StringComparison.Ordinal))
                                || (type.Namespace == null && ancestorNS == null))) {

                    return true;
                }
                oldType = type;
                type = type.BaseType;
            }

            return false;
        }

        /// <summary>
        /// Checks if a type is derived from another by list. See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="type">The reference type definition</param>
        /// <returns>boolean True if the type is derived by list for the reference type</returns>
        private bool IsDerivedByList(string ancestorNS, string ancestorName, XSTypeDefinition type)
        {
            // If the variety is union
            if (type !=null && ((XSSimpleTypeDefinition)type).Variety == VARIETY_LIST) {

                // get the {item type}
                XSTypeDefinition itemType = ((XSSimpleTypeDefinition)type).ItemType;

                // T2 is the {item type definition}
                if (itemType != null) {

                    // T2 is derived from the other type definition by DERIVATION_RESTRICTION
                    if (IsDerivedByRestriction(ancestorNS, ancestorName, itemType)) {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Checks if a type is derived from another by union.  See:
        /// http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="ancestorNS">The namespace of the ancestor type declaration</param>
        /// <param name="ancestorName">The name of the ancestor type declaration</param>
        /// <param name="type">The reference type definition</param>
        /// <returns>boolean True if the type is derived by union for the reference type</returns>
        private bool IsDerivedByUnion(string ancestorNS, string ancestorName, XSTypeDefinition type)
        {

            // If the variety is union
            if (type !=null && ((XSSimpleTypeDefinition)type).Variety == VARIETY_UNION) {

                // get member types
                XSObjectList memberTypes = ((XSSimpleTypeDefinition)type).MemberTypes;

                for (int i = 0; i < memberTypes.Length; i++) {
                    // One of the {member type definitions} is T2.
                    if (memberTypes.Item(i) != null) {
                        // T2 is derived from the other type definition by DERIVATION_RESTRICTION
                        if (IsDerivedByRestriction(ancestorNS, ancestorName,(XSSimpleTypeDefinition)memberTypes.Item(i))) {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        internal static readonly XSSimpleTypeDecl fAnySimpleType = new XSSimpleTypeDecl(null, "anySimpleType", DV_ANYSIMPLETYPE, ORDERED_FALSE, false, true, false, true, XSConstants.ANYSIMPLETYPE_DT);

        internal static readonly XSSimpleTypeDecl fAnyAtomicType = new XSSimpleTypeDecl(fAnySimpleType, "anyAtomicType", DV_ANYATOMICTYPE, ORDERED_FALSE, false, true, false, true, XSSimpleTypeDecl.ANYATOMICTYPE_DT);

        internal static readonly XSSimpleTypeDecl fError = new XSSimpleTypeDecl(fAnySimpleType, "error", DV_ERROR, ORDERED_FALSE, false, true, false, true, XSSimpleTypeDecl.ERROR_DT);

        /// <summary>Validation context used to validate facet values.</summary>
        internal static readonly ValidationContext fDummyContext = new DummyValidationContext();

        /// <summary>PORT: Java anonymous ValidationContext.</summary>
        private sealed class DummyValidationContext : ValidationContext
        {
                    public bool NeedFacetChecking() {
                        return true;
                    }

                    public bool NeedExtraChecking() {
                        return false;
                    }
                    public bool NeedToNormalize() {
                        return false;
                    }
                    public bool UseNamespaces() {
                        return true;
                    }

                    public bool IsEntityDeclared(string name) {
                        return false;
                    }

                    public bool IsEntityUnparsed(string name) {
                        return false;
                    }

                    public bool IsIdDeclared(string name) {
                        return false;
                    }

                    public void AddId(string name) {
                    }

                    public void AddIdRef(string name) {
                    }

                    public string GetSymbol(string symbol) {
                        return symbol.Intern();
                    }

                    public string GetURI(string prefix) {
                        return null;
                    }

                    public CultureInfo Locale
            {
                get { return CultureInfo.CurrentCulture; }
            }

                    public TypeValidatorHelper TypeValidatorHelper
            {
                get { return TypeValidatorHelper.GetInstance(Constants.SCHEMA_VERSION_1_0); }
            }

                    public short DatatypeXMLVersion
            {
                get { return Constants.XML_VERSION_1_0; }
            }

        }

        private bool fAnonymous = false;

        /// <summary>
        /// A wrapper of ValidationContext, to provide a way of switching to a
        /// different Namespace declaration context.
        /// </summary>
        internal sealed class ValidationContextImpl : ValidationContext
        {
            internal readonly ValidationContext fExternal;

            internal ValidationContextImpl(ValidationContext external)
            {
                fExternal = external;
            }

            internal NamespaceContext fNSContext;

            internal void SetNSContext(NamespaceContext nsContext)
            {
                fNSContext = nsContext;
            }

            public bool NeedFacetChecking()
            {
                return fExternal.NeedFacetChecking();
            }

            public bool NeedExtraChecking()
            {
                return fExternal.NeedExtraChecking();
            }

            public bool NeedToNormalize()
            {
                return fExternal.NeedToNormalize();
            }

            // schema validation is predicated upon namespaces
            public bool UseNamespaces()
            {
                return true;
            }

            public bool IsEntityDeclared(string name)
            {
                return fExternal.IsEntityDeclared(name);
            }

            public bool IsEntityUnparsed(string name)
            {
                return fExternal.IsEntityUnparsed(name);
            }

            public bool IsIdDeclared(string name)
            {
                return fExternal.IsIdDeclared(name);
            }

            public void AddId(string name)
            {
                fExternal.AddId(name);
            }

            public void AddIdRef(string name)
            {
                fExternal.AddIdRef(name);
            }

            public string GetSymbol(string symbol)
            {
                return fExternal.GetSymbol(symbol);
            }

            public string GetURI(string prefix)
            {
                if (fNSContext == null) {
                    return fExternal.GetURI(prefix);
                }
                else {
                    return fNSContext.GetURI(prefix);
                }
            }

            public CultureInfo Locale
            {
                get
                {
                    return fExternal.Locale;
                }
            }

            public TypeValidatorHelper TypeValidatorHelper
            {
                get
                {
                    return fExternal.TypeValidatorHelper;
                }
            }

            public short DatatypeXMLVersion
            {
                get
                {
                    return fExternal.DatatypeXMLVersion;
                }
            }
        }

        public virtual void Reset()
        {

            // if it's immutable, can't be reset:
            if (fIsImmutable) return;
            fItemType = null;
            fMemberTypes = null;

            fTypeName = null;
            fTargetNamespace = null;
            fFinalSet = 0;
            fBase = null;
            fVariety = -1;
            fValidationDV = -1;

            fFacetsDefined = 0;
            fFixedFacet = 0;

            //for constraining facets
            fWhiteSpace = 0;
            fExplicitTimezone = ET_OPTIONAL;
            fLength = -1;
            fMinLength = -1;
            fMaxLength = -1;
            fTotalDigits = -1;
            fFractionDigits = -1;
            fPattern = null;
            fPatternStr = null;
            fEnumeration = null;
            fLexicalPattern = null;
            fLexicalEnumeration = null;
            fActualEnumeration = null;
            fEnumerationTypeList = null;
            fEnumerationItemTypeList = null;
            fMaxInclusive = null;
            fMaxExclusive = null;
            fMinExclusive = null;
            fMinInclusive = null;
            fMaxScale = 0;
            fMinScale = 0;
            lengthAnnotation = null;
            minLengthAnnotation = null;
            maxLengthAnnotation = null;
            whiteSpaceAnnotation = null;
            totalDigitsAnnotation = null;
            fractionDigitsAnnotation = null;
            patternAnnotations = null;
            enumerationAnnotations = null;
            maxInclusiveAnnotation = null;
            maxExclusiveAnnotation = null;
            minInclusiveAnnotation = null;
            minExclusiveAnnotation = null;
            maxScaleAnnotation = null;
            minScaleAnnotation = null;
            explicitTimezoneAnnotation = null;

            fPatternType = SPECIAL_PATTERN_NONE;
            fAnnotations = null;
            fFacets = null;

            fContext = null;

            // REVISIT: reset for fundamental facets
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.NamespaceItem"/>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return fNamespaceItem;
            }
            set
            {
                fNamespaceItem = value;
            }
        }

        public virtual XSObject Context
        {
            get
            {
                return fContext;
            }
            set
            {
                fContext = value;
            }
        }

        /// <seealso cref="object.ToString"/>
        public override string ToString()
        {
            return this.fTargetNamespace+"," +this.fTypeName;
        }

        /// <summary>
        /// A list of constraining facets if it exists, otherwise an empty
        /// <c>XSObjectList</c>. Note: This method must not be used to
        /// retrieve values for <c>enumeration</c> and <c>pattern</c>
        /// facets.
        /// </summary>
        public virtual XSObjectList Facets
        {
            get
            {
                if (fFacets == null &&
                        (fFacetsDefined != 0 || fValidationDV == DV_INTEGER)) {

                    XSFacetImpl[] facets = new XSFacetImpl[13];
                    int count = 0;
                    if ((fFacetsDefined & FACET_WHITESPACE) != 0 &&
                        fValidationDV != DV_ANYSIMPLETYPE &&
                        fValidationDV != DV_ANYATOMICTYPE) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_WHITESPACE,
                                    WS_FACET_STRING[fWhiteSpace],
                                    0,
                                    null,
                                    (fFixedFacet & FACET_WHITESPACE) != 0,
                                    whiteSpaceAnnotation);
                        count++;
                    }
                    if (fLength != -1) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_LENGTH,
                                    JavaInteger.ToString(fLength),
                                    fLength,
                                    null,
                                    (fFixedFacet & FACET_LENGTH) != 0,
                                    lengthAnnotation);
                        count++;
                    }
                    if (fMinLength != -1) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_MINLENGTH,
                                    JavaInteger.ToString(fMinLength),
                                    fMinLength,
                                    null,
                                    (fFixedFacet & FACET_MINLENGTH) != 0,
                                    minLengthAnnotation);
                        count++;
                    }
                    if (fMaxLength != -1) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_MAXLENGTH,
                                    JavaInteger.ToString(fMaxLength),
                                    fMaxLength,
                                    null,
                                    (fFixedFacet & FACET_MAXLENGTH) != 0,
                                    maxLengthAnnotation);
                        count++;
                    }
                    if (fTotalDigits != -1) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_TOTALDIGITS,
                                    JavaInteger.ToString(fTotalDigits),
                                    fTotalDigits,
                                    null,
                                    (fFixedFacet & FACET_TOTALDIGITS) != 0,
                                    totalDigitsAnnotation);
                        count++;
                    }
                    if (fValidationDV == DV_INTEGER) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_FRACTIONDIGITS,
                                    "0",
                                    0,
                                    null,
                                    true,
                                    fractionDigitsAnnotation);
                        count++;
                    }
                    else if (fFractionDigits != -1) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_FRACTIONDIGITS,
                                    JavaInteger.ToString(fFractionDigits),
                                    fFractionDigits,
                                    null,
                                    (fFixedFacet & FACET_FRACTIONDIGITS) != 0,
                                    fractionDigitsAnnotation);
                        count++;
                    }
                    if (fMaxInclusive != null) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_MAXINCLUSIVE,
                                    fMaxInclusive.ToString(),
                                    0,
                                    fMaxInclusive,
                                    (fFixedFacet & FACET_MAXINCLUSIVE) != 0,
                                    maxInclusiveAnnotation);
                        count++;
                    }
                    if (fMaxExclusive != null) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_MAXEXCLUSIVE,
                                    fMaxExclusive.ToString(),
                                    0,
                                    fMaxExclusive,
                                    (fFixedFacet & FACET_MAXEXCLUSIVE) != 0,
                                    maxExclusiveAnnotation);
                        count++;
                    }
                    if (fMinExclusive != null) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_MINEXCLUSIVE,
                                    fMinExclusive.ToString(),
                                    0,
                                    fMinExclusive,
                                    (fFixedFacet & FACET_MINEXCLUSIVE) != 0,
                                    minExclusiveAnnotation);
                        count++;
                    }
                    if (fMinInclusive != null) {
                        facets[count] =
                            new XSFacetImpl(
                                    FACET_MININCLUSIVE,
                                    fMinInclusive.ToString(),
                                    0,
                                    fMinInclusive,
                                    (fFixedFacet & FACET_MININCLUSIVE) != 0,
                                    minInclusiveAnnotation);
                        count++;
                    }
                    if ((fFacetsDefined & FACET_EXPLICITTIMEZONE) != 0) {
                        facets[count] =
                            new XSFacetImpl (
                                    FACET_EXPLICITTIMEZONE,
                                    ET_FACET_STRING[fExplicitTimezone],
                                    0,
                                    null,
                                    (fFixedFacet & FACET_EXPLICITTIMEZONE) != 0,
                                    explicitTimezoneAnnotation);
                        count++;
                    }
                    if ((fFacetsDefined & FACET_MAXSCALE) != 0) {
                        facets[count] =
                            new XSFacetImpl (
                                    FACET_MAXSCALE,
                                    JavaInteger.ToString(fMaxScale),
                                    fMaxScale,
                                    null,
                                    (fFixedFacet & FACET_MAXSCALE) != 0,
                                    maxScaleAnnotation);
                        count++;
                    }
                    if ((fFacetsDefined & FACET_MINSCALE) != 0) {
                        facets[count] =
                            new XSFacetImpl (
                                    FACET_MINSCALE,
                                    JavaInteger.ToString(fMinScale),
                                    fMinScale,
                                    null,
                                    (fFixedFacet & FACET_MINSCALE) != 0,
                                    minScaleAnnotation);
                        count++;
                    }
                    fFacets = (count > 0) ? new XSObjectListImpl(facets, count) : XSObjectListImpl.EMPTY_LIST;
                }
                return (fFacets != null) ? fFacets : XSObjectListImpl.EMPTY_LIST;
            }
        }

        public virtual XSObject GetFacet(int facetType)
        {
            if (facetType == FACET_ENUMERATION || facetType == FACET_PATTERN) {
                XSObjectList list = MultiValueFacets;
                for (int i = 0; i < list.Length; i++) {
                    XSMultiValueFacet f = (XSMultiValueFacet)list.Item(i);
                    if (f.FacetKind == facetType) {
                        return f;
                    }
                }
            }
            else {
                XSObjectList list = Facets;
                for (int i = 0; i < list.Length; i++) {
                    XSFacet f = (XSFacet)list.Item(i);
                    if (f.FacetKind == facetType) {
                        return f;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// A list of enumeration and pattern constraining facets if it exists,
        /// otherwise an empty <c>XSObjectList</c>.
        /// </summary>
        public virtual XSObjectList MultiValueFacets
        {
            get
            {
                if (fMultiValueFacets == null &&
                        ((fFacetsDefined & FACET_ENUMERATION) != 0 ||
                                (fFacetsDefined & FACET_ASSERT) != 0 ||
                                (fFacetsDefined & FACET_PATTERN) != 0 ||
                                fPatternType != SPECIAL_PATTERN_NONE ||
                                fValidationDV == DV_INTEGER)) {

                    XSMVFacetImpl[] facets = new XSMVFacetImpl[3];
                    int count = 0;
                    if ((fFacetsDefined & FACET_PATTERN) != 0 ||
                            fPatternType != SPECIAL_PATTERN_NONE ||
                            fValidationDV == DV_INTEGER) {
                        facets[count] =
                            new XSMVFacetImpl(
                                    FACET_PATTERN,
                                    this.LexicalPattern,
                                    null,
                                    patternAnnotations);
                        count++;
                    }
                    if (fEnumeration != null) {
                        facets[count] =
                            new XSMVFacetImpl(
                                    FACET_ENUMERATION,
                                    this.LexicalEnumeration,
                                    new ObjectListImpl(fEnumeration, fEnumerationSize),
                                    enumerationAnnotations);
                        count++;
                    }
                    if (fAssertion != null) {
                        facets[count] = new XSMVFacetImpl(FACET_ASSERT, fAssertion);
                        count++;
                    }
                    fMultiValueFacets = new XSObjectListImpl(facets, count);
                }
                return (fMultiValueFacets != null) ?
                        fMultiValueFacets : XSObjectListImpl.EMPTY_LIST;
            }
        }

        public virtual object MinInclusiveValue
        {
            get
            {
                return fMinInclusive;
            }
        }

        public virtual object MinExclusiveValue
        {
            get
            {
                return fMinExclusive;
            }
        }

        public virtual object MaxInclusiveValue
        {
            get
            {
                return fMaxInclusive;
            }
        }

        public virtual object MaxExclusiveValue
        {
            get
            {
                return fMaxExclusive;
            }
        }

        private sealed class XSFacetImpl : XSFacet
        {
            internal readonly short kind;

            internal readonly string svalue;

            internal readonly int ivalue;

            internal object avalue;

            internal readonly bool @fixed;

            internal readonly XSObjectList annotations;

            public XSFacetImpl(short kind, string svalue, int ivalue, object avalue, bool @fixed, XSAnnotation annotation)
            {
                this.kind = kind;
                this.svalue = svalue;
                this.ivalue = ivalue;
                this.avalue = avalue;
                this.@fixed = @fixed;

                if (annotation != null) {
                    this.annotations = new XSObjectListImpl();
                    ((XSObjectListImpl)this.annotations).AddXSObject(annotation);
                }
                else {
                    this.annotations =  XSObjectListImpl.EMPTY_LIST;
                }
            }

            /*
            * (non-Javadoc)
            *
            * @see org.apache.xerces.xs.XSFacet#getAnnotation()
            */
            /// <summary>Optional. Annotation.</summary>
            public XSAnnotation Annotation
            {
                get
                {
                    return (XSAnnotation) annotations.Item(0);
                }
            }

            /*
            * (non-Javadoc)
            *
            * @see org.apache.xerces.xs.XSFacet#getAnnotations()
            */
            /// <summary>Optional. Annotations.</summary>
            public XSObjectList Annotations
            {
                get
                {
                    return annotations;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSFacet#getFacetKind()
            */
            public short FacetKind
            {
                get
                {
                    return kind;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSFacet#getLexicalFacetValue()
            */
            public string LexicalFacetValue
            {
                get
                {
                    return svalue;
                }
            }

            public object ActualFacetValue
            {
                get
                {
                    if (avalue == null) {
                        if (kind == FACET_WHITESPACE || kind == FACET_EXPLICITTIMEZONE) {
                            avalue = svalue;
                        }
                        else {
                            // Must a facet with an integer value. Use BigInteger.
                            avalue = new BigInteger(ivalue);
                        }
                    }
                    return avalue;
                }
            }

            public int IntFacetValue
            {
                get
                {
                    return ivalue;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSFacet#isFixed()
            */
            public bool Fixed
            {
                get
                {
                    return @fixed;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSObject#getName()
            */
            public string Name
            {
                get
                {
                    return null;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSObject#getNamespace()
            */
            public string Namespace
            {
                get
                {
                    return null;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSObject#getNamespaceItem()
            */
            public XSNamespaceItem NamespaceItem
            {
                get
                {
                    // REVISIT: implement
                    return null;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSObject#getType()
            */
            public short Type
            {
                get
                {
                    return XSConstants.FACET;
                }
            }
        }

        private sealed class XSMVFacetImpl : XSMultiValueFacet
        {
            internal readonly short kind;

            internal readonly XSObjectList annotations;

            internal readonly StringList svalues;

            internal readonly ObjectList avalues;

            internal readonly ArrayList asserts;

            public XSMVFacetImpl(short kind, StringList svalues, ObjectList avalues, XSObjectList annotations)
            {
                this.kind = kind;
                this.svalues = svalues;
                this.avalues = avalues;
                this.annotations = (annotations != null) ? annotations : XSObjectListImpl.EMPTY_LIST;
                this.asserts = null;
            }

            /*
            * overloaded constructor. added to support assertions.
            */
            public XSMVFacetImpl(short kind, ArrayList asserts)
            {
                this.kind = kind;
                this.asserts = asserts;
                this.svalues = null;
                this.avalues = null;
                this.annotations = null;
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSFacet#getFacetKind()
            */
            public short FacetKind
            {
                get
                {
                    return kind;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSMultiValueFacet#getAnnotations()
            */
            public XSObjectList Annotations
            {
                get
                {
                    return annotations;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSMultiValueFacet#getLexicalFacetValues()
            */
            public StringList LexicalFacetValues
            {
                get
                {
                    return svalues;
                }
            }

            public ObjectList EnumerationValues
            {
                get
                {
                    return avalues;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSObject#getName()
            */
            public string Name
            {
                get
                {
                    return null;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSObject#getNamespace()
            */
            public string Namespace
            {
                get
                {
                    return null;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSObject#getNamespaceItem()
            */
            public XSNamespaceItem NamespaceItem
            {
                get
                {
                    // REVISIT: implement
                    return null;
                }
            }

            /* (non-Javadoc)
            * @see org.apache.xerces.xs.XSObject#getType()
            */
            public short Type
            {
                get
                {
                    return XSConstants.MULTIVALUE_FACET;
                }
            }

            public ArrayList Asserts
            {
                get
                {
                    return asserts;
                }
            }
        }

        /// <summary>PORT: Java anonymous AbstractObjectList of getActualEnumeration().</summary>
        private sealed class ActualEnumerationList : AbstractObjectList
        {
            private readonly XSSimpleTypeDecl outer;

            internal ActualEnumerationList(XSSimpleTypeDecl outer)
            {
                this.outer = outer;
            }

            public override int Length
            {
                get { return (outer.fEnumeration != null) ? outer.fEnumerationSize : 0; }
            }

            public override bool Contains(object item)
            {
                if (outer.fEnumeration == null) {
                    return false;
                }
                for (int i = 0; i < outer.fEnumerationSize; i++) {
                    if (outer.fEnumeration[i].ActualValue.Equals(item)) {
                        return true;
                    }
                }
                return false;
            }

            public override object Item(int index)
            {
                if (index < 0 || index >= Length) {
                    return null;
                }
                return outer.fEnumeration[index].ActualValue;
            }
        }

        /// <summary>PORT: Java anonymous AbstractObjectList of getEnumerationItemTypeList().</summary>
        private sealed class EnumerationItemTypeListView : AbstractObjectList
        {
            private readonly XSSimpleTypeDecl outer;

            internal EnumerationItemTypeListView(XSSimpleTypeDecl outer)
            {
                this.outer = outer;
            }

            public override int Length
            {
                get { return (outer.fEnumeration != null) ? outer.fEnumerationSize : 0; }
            }

            public override bool Contains(object item)
            {
                if (outer.fEnumeration == null || !(item is ShortList))
                    return false;
                for (int i = 0;i < outer.fEnumerationSize; i++)
                    if (outer.fEnumeration[i].itemValueTypes == item)
                        return true;
                return false;
            }

            public override object Item(int index)
            {
                if (index < 0 || index >= Length) {
                    return null;
                }
                return outer.fEnumeration[index].itemValueTypes;
            }
        }

        private abstract class AbstractObjectList : AbstractList, ObjectList
        {
            public override object Get(int index)
            {
                if (index >= 0 && index < Length) {
                    return Item(index);
                }
                throw new ArgumentOutOfRangeException("Index: " + index);
            }

            public override int Size()
            {
                return Length;
            }

            // PORT: ObjectList member implemented by subclasses (Java leaves it undeclared).
            public abstract int Length { get; }

            // PORT: ObjectList member implemented by subclasses (Java leaves it undeclared).
            public abstract object Item(int index);
        }

        public virtual string TypeNamespace
        {
            get
            {
                return Namespace;
            }
        }

        public virtual bool IsDerivedFrom(string typeNamespaceArg, string typeNameArg, int derivationMethod)
        {
            return IsDOMDerivedFrom(typeNamespaceArg, typeNameArg, derivationMethod);
        }

        private void AppendEnumString(StringBuilder sb)
        {
            sb.Append('[');
            for (int i = 0; i < fEnumerationSize; i++) {
                if (i != 0) {
                    sb.Append(", ");
                }
                sb.Append(JavaString.ValueOf(fEnumeration[i].actualValue));
            }
            sb.Append(']');
        }

        public virtual ArrayList Assertions
        {
            get
            {
                return fAssertion;
            }
        }
    }
}
