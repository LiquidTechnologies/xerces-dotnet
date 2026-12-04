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
// (org/apache/xerces/impl/dv/xs/FullDVFactory.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>the factory to create/return built-in schema DVs and create user-defined DVs</summary>
    public class FullDVFactory : BaseDVFactory
    {
        internal new static readonly string URI_SCHEMAFORSCHEMA = "http://www.w3.org/2001/XMLSchema";

        // there are 45 types. 89 is the closest prime number to 45*2=90.
        internal static SymbolHash fFullTypes = new SymbolHash(89);

        static FullDVFactory()
        {
            CreateBuiltInTypes(fFullTypes);
        }

        /// <summary>
        /// Get a built-in simple type of the given name
        /// REVISIT: its still not decided within the Schema WG how to define the
        ///          ur-types and if all simple types should be derived from a
        ///          complex type, so as of now we ignore the fact that anySimpleType
        ///          is derived from anyType, and pass 'null' as the base of
        ///          anySimpleType. It needs to be changed as per the decision taken.
        /// </summary>
        /// <param name="name">the name of the datatype</param>
        /// <returns>the datatype validator of the given name</returns>
        public override XSSimpleType GetBuiltInType(string name)
        {
            return (XSSimpleType)fFullTypes.Get(name);
        }

        /// <summary>
        /// get all built-in simple types, which are stored in a hashtable keyed by
        /// the name
        /// </summary>
        /// <returns>a hashtable which contains all built-in simple types</returns>
        public override SymbolHash BuiltInTypes
        {
            get
            {
                return (SymbolHash)fFullTypes.MakeClone();
            }
        }

        // create all built-in types
        internal new static void CreateBuiltInTypes(SymbolHash types)
        {
            // create base types first
            BaseDVFactory.CreateBuiltInTypes(types);

            // full schema simple type names
            string DOUBLE            = "double";
            string DURATION          = "duration";
            string ENTITY            = "ENTITY";
            string ENTITIES          = "ENTITIES";
            string FLOAT             = "float";
            string HEXBINARY         = "hexBinary";
            string ID                = "ID";
            string IDREF             = "IDREF";
            string IDREFS            = "IDREFS";
            string NAME              = "Name";
            string NCNAME            = "NCName";
            string NMTOKEN           = "NMTOKEN";
            string NMTOKENS          = "NMTOKENS";
            string LANGUAGE          = "language";
            string NORMALIZEDSTRING  = "normalizedString";
            string NOTATION          = "NOTATION";
            string QNAME             = "QName";
            string STRING            = "string";
            string TOKEN             = "token";

            XSFacets facets = new XSFacets();

            XSSimpleTypeDecl anySimpleType = XSSimpleTypeDecl.fAnySimpleType;
            XSSimpleTypeDecl stringDV = (XSSimpleTypeDecl)types.Get(STRING);

            types.Put(FLOAT, new XSSimpleTypeDecl(anySimpleType, FLOAT, XSSimpleTypeDecl.DV_FLOAT, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, true, true, true, true, XSConstants.FLOAT_DT));
            types.Put(DOUBLE, new XSSimpleTypeDecl(anySimpleType, DOUBLE, XSSimpleTypeDecl.DV_DOUBLE, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, true, true, true, true, XSConstants.DOUBLE_DT));
            types.Put(DURATION, new XSSimpleTypeDecl(anySimpleType, DURATION, XSSimpleTypeDecl.DV_DURATION, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSConstants.DURATION_DT));
            types.Put(HEXBINARY, new XSSimpleTypeDecl(anySimpleType, HEXBINARY, XSSimpleTypeDecl.DV_HEXBINARY, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.HEXBINARY_DT));
            types.Put(QNAME, new XSSimpleTypeDecl(anySimpleType, QNAME, XSSimpleTypeDecl.DV_QNAME, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.QNAME_DT));
            types.Put(NOTATION, new XSSimpleTypeDecl(anySimpleType, NOTATION, XSSimpleTypeDecl.DV_NOTATION, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.NOTATION_DT));

            facets.whiteSpace =  XSSimpleTypeConstants.WS_REPLACE;
            XSSimpleTypeDecl normalizedDV = new XSSimpleTypeDecl(stringDV, NORMALIZEDSTRING , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NORMALIZEDSTRING_DT);
            normalizedDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0 );
            types.Put(NORMALIZEDSTRING, normalizedDV);

            facets.whiteSpace = XSSimpleTypeConstants.WS_COLLAPSE;
            XSSimpleTypeDecl tokenDV = new XSSimpleTypeDecl(normalizedDV, TOKEN , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.TOKEN_DT);
            tokenDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0 );
            types.Put(TOKEN, tokenDV);

            facets.whiteSpace = XSSimpleTypeConstants.WS_COLLAPSE;
            facets.pattern  = "([a-zA-Z]{1,8})(-[a-zA-Z0-9]{1,8})*";
            XSSimpleTypeDecl languageDV = new XSSimpleTypeDecl(tokenDV, LANGUAGE , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.LANGUAGE_DT);
            languageDV.ApplyFacets1(facets, (short)(XSSimpleTypeDefinitionConstants.FACET_WHITESPACE | XSSimpleTypeDefinitionConstants.FACET_PATTERN) ,(short)0);
            types.Put(LANGUAGE, languageDV);

            facets.whiteSpace =  XSSimpleTypeConstants.WS_COLLAPSE;
            XSSimpleTypeDecl nameDV = new XSSimpleTypeDecl(tokenDV, NAME , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NAME_DT);
            nameDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0, XSSimpleTypeDecl.SPECIAL_PATTERN_NAME);
            types.Put(NAME, nameDV);

            facets.whiteSpace = XSSimpleTypeConstants.WS_COLLAPSE;
            XSSimpleTypeDecl ncnameDV = new XSSimpleTypeDecl(nameDV, NCNAME , URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NCNAME_DT) ;
            ncnameDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0, XSSimpleTypeDecl.SPECIAL_PATTERN_NCNAME);
            types.Put(NCNAME, ncnameDV);

            types.Put(ID, new XSSimpleTypeDecl(ncnameDV,  ID, XSSimpleTypeDecl.DV_ID, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false , true, XSConstants.ID_DT));
            XSSimpleTypeDecl idrefDV = new XSSimpleTypeDecl(ncnameDV,  IDREF , XSSimpleTypeDecl.DV_IDREF, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.IDREF_DT);
            types.Put(IDREF, idrefDV);

            facets.minLength = 1;
            XSSimpleTypeDecl tempDV = new XSSimpleTypeDecl(null, URI_SCHEMAFORSCHEMA, (short)0, idrefDV, true, null);
            XSSimpleTypeDecl idrefsDV = new XSSimpleTypeDecl(tempDV, IDREFS, URI_SCHEMAFORSCHEMA, (short)0, false, null);
            idrefsDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MINLENGTH, (short)0);
            types.Put(IDREFS, idrefsDV);

            XSSimpleTypeDecl entityDV = new XSSimpleTypeDecl(ncnameDV, ENTITY , XSSimpleTypeDecl.DV_ENTITY, XSSimpleTypeDefinitionConstants.ORDERED_FALSE, false, false, false, true, XSConstants.ENTITY_DT);
            types.Put(ENTITY, entityDV);

            facets.minLength = 1;
            tempDV = new XSSimpleTypeDecl(null, URI_SCHEMAFORSCHEMA, (short)0, entityDV, true, null);
            XSSimpleTypeDecl entitiesDV = new XSSimpleTypeDecl(tempDV, ENTITIES, URI_SCHEMAFORSCHEMA, (short)0, false, null);
            entitiesDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MINLENGTH, (short)0);
            types.Put(ENTITIES, entitiesDV);


            facets.whiteSpace  = XSSimpleTypeConstants.WS_COLLAPSE;
            XSSimpleTypeDecl nmtokenDV = new XSSimpleTypeDecl(tokenDV, NMTOKEN, URI_SCHEMAFORSCHEMA, (short)0, false, null, XSConstants.NMTOKEN_DT);
            nmtokenDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_WHITESPACE, (short)0, XSSimpleTypeDecl.SPECIAL_PATTERN_NMTOKEN);
            types.Put(NMTOKEN, nmtokenDV);

            facets.minLength = 1;
            tempDV = new XSSimpleTypeDecl(null, URI_SCHEMAFORSCHEMA, (short)0, nmtokenDV, true, null);
            XSSimpleTypeDecl nmtokensDV = new XSSimpleTypeDecl(tempDV, NMTOKENS, URI_SCHEMAFORSCHEMA, (short)0, false, null);
            nmtokensDV.ApplyFacets1(facets, XSSimpleTypeDefinitionConstants.FACET_MINLENGTH, (short)0);
            types.Put(NMTOKENS, nmtokensDV);
        }

        //createBuiltInTypes(SymbolHash)
    }
}
