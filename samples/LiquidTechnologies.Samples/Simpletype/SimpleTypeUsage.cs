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
// (simpletype/SimpleTypeUsage.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Samples.Simpletype
{
    /// <summary>
    /// It demonstrates how to use the interfaces defined in 'org.apache.xerces.impl.dv'
    ///  package for the purpose of
    /// 1. how to query property information of Simple Type Definition Schema Component.
    /// 2. how to get instance of SchemaDVFactory implementation.
    /// 3. how to get built-in type/s and create new types as derived by restriction, list
    ///      or union, using factory methods of SchemaDVFactory.
    /// 4. how to use those simple type (built-in/created) to validate the values.
    ///    This class is  useful for any application which wants to use the simple type
    /// implementation directly as separate module.
    /// </summary>
    public class SimpleTypeUsage
    {
        internal static SchemaDVFactory factory = null;

        internal XSFacets facets = new XSFacets();

        #pragma warning disable CS0649 // PORT: never assigned, kept from Java
        internal short fPresentFacets;
        #pragma warning restore CS0649

        #pragma warning disable CS0649 // PORT: never assigned, kept from Java
        internal short fFixedFacets;
        #pragma warning restore CS0649

        #pragma warning disable CS0649 // PORT: never assigned, kept from Java
        internal short fFinalSet;
        #pragma warning restore CS0649

        public SimpleTypeUsage()
        {

            //Any application willing to switch to different implementation should
            //call SchemaDVFactory#setFactoryClass() as the first step before calling
            //SchemaDVFactory#getInstance().
            //Suppose application wants to use class 'MySchemaDVFactoryImpl' as SchemaDVFactory
            // implementation which resides in say 'myApp.simpleType' package.

            //SchemaDVFactory.setFactoryClass("myApp.simpleType.MySchemaDVFactoryImpl.class");

            //this will give the instance of default implementation (SchemaDVFactoryImpl)
            // in 'org.apache.xerces.impl.dv.xs_new' package.
            factory = SchemaDVFactory.GetInstance();
        }

        //SimpleTypeUsage()
        /// <summary>
        /// Get proper validation context, it provides the information required for the validation of datatypes id, idref,
        /// entity, notation, qname , we need to get appropriate validation context for validating the content or creating
        /// simple type (applyFacets).
        /// </summary>
        /// <returns>ValidationContext</returns>
        private ValidationContext GetValidationContext()
        {

                ValidationState validationState = null;

            // create an instance of 'ValidationState' providing the information required for the
            // validation of datatypes id, idref, entity, notation, qname.
            //  application can also provide its own implementation of ValidationContext if required,
            // an implementation of 'ValidationContext' is in 'org.apache.xerces.impl.validation' package.
            validationState = new ValidationState();

                // application need to pass validation context while validating string, object or creating simple type (applyFacets)
                // derived by restriction, should set the following information accordingly

            //application should provide the namespace support by calling
            //validationState.setNamespaceSupport(...);

            //application can also provide 'SymbolTable' (org.apache.xerces.util.SymbolTable) like
            //validationState.setSymbolTable(....);

                //set proper value (true/false) for the given validation context
                //validationState.setFacetChecking(true);

                //set proper value (true/false) for the given validation context
                //validationState.setExtraChecking(false);

                return validationState;
        }

        /// <summary>this method shows how to validate the content against the given simple type.</summary>
        /// <param name="String">content to validate</param>
        /// <param name="XSSimpleType">SimpleType Definition schema component against which to validate the content.</param>
        /// <returns>ValidatedInfo validatedInfo object.</returns>
        public virtual ValidatedInfo ValidateString(string content, XSSimpleType simpleType)
        {

            //create an instance of 'ValidatedInfo' to get back information (like actual value,
            //normalizedValue etc..)after content is validated.
            ValidatedInfo validatedInfo = new ValidatedInfo();

                //get proper validation context , this is very important we need to get appropriate validation context while validating content
                //validation context passed is generally different while validating content and  creating simple type (applyFacets)
                ValidationContext validationState = GetValidationContext();

            try{
                simpleType.Validate(content, validationState, validatedInfo);
            }catch(InvalidDatatypeValueException ex){
                Console.Error.WriteLine(ex.Message);
            }

            //now 'validatedInfo' object contains information

            // for number types (decimal, double, float, and types derived from them),
            // Object return is BigDecimal, Double, Float respectively.
            // for some types (string and derived), they just return the string itself
            object value = validatedInfo.actualValue;
            //so returned Object can be casted to actual java object like..
            //Boolean booleanDT = (Boolean)value;

            //The normalized value of a string value
            string normalizedValue = validatedInfo.normalizedValue ;

            //If the type is a union type, then the member type which
            //actually validated the string value.
            XSSimpleType memberType = validatedInfo.memberType ;

            return validatedInfo;
        }

        //validateString()
        /// <summary>
        /// this method shows how to query information about the different properties of 'Simple Type'
        /// definiton schema component. It prints the values of properties of 'SimpleType Definition
        /// Schema Component'.
        /// </summary>
        /// <param name="simpleType">object of XSSimpleType</param>
        public virtual void QuerySimpleType(XSSimpleType simpleType)
        {

            //getting information about the different properties of 'Simple Type' definition schema component.
            Console.Error.WriteLine();
            Console.Error.WriteLine( "Properties information of 'Simple Type' definiton schema component" );
            Console.Error.WriteLine();
            // 'name' property
            if( simpleType.Anonymous )
                Console.Error.WriteLine( "Anonymous Simple Type" );
            else{
                Console.Error.WriteLine("'name' \t\t\t\t: " + simpleType.Name  );
            }

            //'target namespace' property
            string targetNameSpace = simpleType.Namespace ;
            Console.Error.WriteLine("'target namespace' \t\t: " + JavaString.ValueOf(targetNameSpace)  ); // PORT: Java prints null as "null"

            // 'variety' property
            short variety = simpleType.Variety;
            PrintVariety(variety);

            //'base type definition' property
            XSTypeDefinition baseType = (XSTypeDefinition)simpleType.BaseType ;
            Console.Error.WriteLine("'base type definition' name \t: " + ( baseType != null ? JavaString.ValueOf(baseType.Name) : "null" ) /* PORT: Java prints null as "null" */   );
            Console.Error.WriteLine("'base type definition' target namespace : " + ( baseType != null ? JavaString.ValueOf(baseType.Namespace) : "null" ) /* PORT: Java prints null as "null" */   );

            //check if base type is simple or complex
            if(baseType != null && (baseType.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) ){
                //now we can get all the details of base type
                XSSimpleType simpleTypeDecl = (XSSimpleType)baseType;
            }

            // 'facets' property
            // gives bit combination of the constants defined in XSSimpleType interface.
            short facets = simpleType.DefinedFacets ;
            PrintFacets(facets);

            //'final' property
            //the explicit values of this property extension, restriction, list and union prevent further
            //derivations by extension (to yield a complex type) and restriction (to yield a simple type)
            //and use in constructing lists and unions respectively.
            short finalSet = simpleType.Final ;
            PrintFinal(finalSet);

            //if variety is 'list'
            if( variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST ){
                // 'Item Type definition' property of List Simple Type Definition Schema Component.
                XSSimpleType listDecl = (XSSimpleType)simpleType.ItemType;
            }else if(variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION ){
                // 'Member Type definitions' property of Union Simple Type Definition Schema Component.
                XSObjectList memberTypes = simpleType.MemberTypes;
            }

            //fundamental facet information

            //ordered schema component
            short ordered = simpleType.Ordered;
            PrintOrdered(ordered);

            //bounded schema component
            bool bounded = simpleType.Bounded;
            if(bounded){
                Console.Error.WriteLine("'bounded' \t\t\t\t: true"  );
            }
            else{
                Console.Error.WriteLine("'bounded' \t\t\t\t: false"  );
            }

            //cardinality schema component
            bool isFinite = simpleType.Finite;
            PrintCardinality(isFinite);

            //numeric schema component
            bool numeric = simpleType.Numeric;
            if(numeric){
                Console.Error.WriteLine("'numeric' \t\t\t\t: true"  );
            }
            else{
                Console.Error.WriteLine("'numeric' \t\t\t\t: false"  );
            }
        }

        //getInformation()
        internal virtual void PrintOrdered(short ordered)
        {

            switch(ordered){

                case XSSimpleTypeDefinitionConstants.ORDERED_FALSE:
                    Console.Error.WriteLine("'ordered' \t\t\t\t: false"  );
                    break;

                case XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL:
                    Console.Error.WriteLine("'ordered' \t\t\t\t: partial"  );
                    break;

                case XSSimpleTypeDefinitionConstants.ORDERED_TOTAL:
                    Console.Error.WriteLine("'ordered' \t\t\t\t: total"  );
                    break;

            }
        }

        //printOrdered()
        internal virtual void PrintCardinality(bool isFinite)
        {

            if(!isFinite)
                Console.Error.WriteLine("'cardinality' \t\t\t\t: countably infinite"  );
            else
                Console.Error.WriteLine("'cardinality' \t\t\t\t: finite"  );
        }

        //printCardinality()
        internal virtual void PrintFacets(short facets)
        {

            Console.Error.WriteLine("'facets' present \t\t: " );

            if(( facets & XSSimpleTypeDefinitionConstants.FACET_ENUMERATION) != 0){
                Console.Error.WriteLine("\t\t\t\t ENUMERATION");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_LENGTH) != 0){
                Console.Error.WriteLine("\t\t\t\t LENGTH");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_MINLENGTH) != 0){
                Console.Error.WriteLine("\t\t\t\t MINLENGTH");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH) != 0){
                Console.Error.WriteLine("\t\t\t\t MAXLENGTH");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_PATTERN) != 0){
                Console.Error.WriteLine("\t\t\t\t PATTERN");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_WHITESPACE) != 0){
                Console.Error.WriteLine("\t\t\t\t WHITESPACE");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE) != 0){
                Console.Error.WriteLine("\t\t\t\t MAXINCLUSIVE");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE) != 0){
                Console.Error.WriteLine("\t\t\t\t MAXEXCLUSIVE");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE) != 0){
                Console.Error.WriteLine("\t\t\t\t MININCLUSIVE");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE) != 0){
                Console.Error.WriteLine("\t\t\t\t MINEXCLUSIVE");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS) != 0){
                Console.Error.WriteLine("\t\t\t\t TOTALDIGITS");
            }
            if((facets & XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS) != 0){
                Console.Error.WriteLine("\t\t\t\t FRACTIONDIGITS");
            }
        }

        //printFacets()
        internal virtual void PrintFinal(short finalSet)
        {

            Console.Error.WriteLine("'final' values \t\t\t: " );

            if ((finalSet & XSConstants.DERIVATION_EXTENSION ) != 0) {
                Console.Error.WriteLine("\t\t\t\t Extension");
            }
            if ((finalSet & XSConstants.DERIVATION_RESTRICTION) != 0) {
                Console.Error.WriteLine("\t\t\t\t Restriction");
            }
            if ((finalSet & XSConstants.DERIVATION_LIST ) != 0) {
                Console.Error.WriteLine("\t\t\t\t List");
            }
            if ((finalSet & XSConstants.DERIVATION_UNION ) != 0) {
                Console.Error.WriteLine("\t\t\t\t Union");
            }
            if (finalSet == XSConstants.DERIVATION_NONE) {
                Console.Error.WriteLine("\t\t\t\t EMPTY");
            }
        }

        internal virtual void PrintVariety(short variety)
        {

            switch(variety){

            case XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC:
                Console.Error.WriteLine("'variety' \t\t\t: ATOMIC");
                break;

            case XSSimpleTypeDefinitionConstants.VARIETY_LIST:
                Console.Error.WriteLine("'variety' \t\t\t: LIST");
                break;

            case XSSimpleTypeDefinitionConstants.VARIETY_UNION:
                Console.Error.WriteLine("'variety' \t\t\t: UNION");
                break;

            default:
                Console.Error.WriteLine("Invalid value of 'Variety' property , it should be one of atomic, list or union.");
                break;
            }
        }

        //printVariety()
        public static void Main(string[] args)
        {

            SimpleTypeUsage usage = new SimpleTypeUsage();

            if(args.Length == 1 ){
                XSSimpleType builtInType = factory.GetBuiltInType(args[0]);
                if(builtInType == null){
                    Console.Error.WriteLine("Invalid built-in Simple datatype given as argument.");
                    PrintUsage();
                }
                else {
                    usage.QuerySimpleType(builtInType);
                }

            }else{
                PrintUsage();
            }
        }

        //main()
        internal static void PrintUsage()
        {
            Console.Error.WriteLine("USAGE: java simpletype.SimpleTypeUsage  'Built-InDatatypeName' ");
            Console.Error.WriteLine();

            Console.Error.WriteLine("  Built-InDatatypeName  \t\tBuilt-In Datatype name as defined by W3C Schema Spec, \n\t\t\t\t\t \"http://www.w3.org/TR/xmlschema-2/#built-in-datatypes\" .");
            Console.Error.WriteLine();
        }
    }
}
