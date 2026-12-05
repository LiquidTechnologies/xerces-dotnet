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
// (org/apache/xerces/impl/scd/SCDResolver.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Scd
{
    /// <summary>
    /// Implements XML Schema: Component Designators (SCD)
    /// Currently, this implementation has following limitations<br>
    /// 1. the Schema Step is not supported<br>
    /// 2. the axis types; Extension axis, Assertions axis, Alternative axis, Context axis<br>
    ///    are not supported<br>
    /// 3. Extension accessors are not supported<br>
    /// 4. the top level Identity Constraint Definitions components are not supported.<br>
    /// 5. all the other Schema 1.1 constructs that are not listed here, are not supported.<br>
    /// 6. the schemaAttribute axis does not work as it is expected in the specification.<br>
    /// 7. in some situations, the SCPs that have been reduced by the elided-componet axis do not<br>
    ///    produce expected results<br>
    /// 8. the fundamental facets are not supported (but the constraining facets are supported).<br>
    /// </summary>
    public class SCDResolver
    {
        private XSModel xsModel;

        private IList result;

        private IList currentComponents;

        private SCDParser parser;

        private const short NO_FILTER = -1;

        /*
        *  Please note that the spec has some flaws regarding some of the facts mentioned in it
        *  and therefore we could not interpret the correct meaning of them.
        *  But we assumed the intended behavior, i.e. the behavior the spec might have expected and
        *  implemented according to it.
        *  By setting the following variable's (i.e.IS_SPEC_COMPLIANT) value to false,
        *  we can test the behavior of the resolver as we assumed it,
        *  but it's not compliant with the spec. By setting its to true,
        *  we can test the resolver's behavior in the spec compliant manner
        *  (but under this behavior, the parser will not produce any output).
        */
        private static readonly bool IS_SPEC_COMPLIANT = false;

        private const short LIST_SIZE = 30;

        /// <summary>Constructor</summary>
        /// <param name="xsModel">the schema description schema component</param>
        public SCDResolver(XSModel xsModel)
        {
            this.xsModel = xsModel;
            result = new ArrayList(LIST_SIZE);
            currentComponents = new ArrayList(LIST_SIZE);
            parser = new SCDParser();
        }

        /// <summary>Resolves a relative SCD against the schema description schema component (i.e. the XSModel).</summary>
        /// <param name="relativeSCD">
        /// the input relative SCD string in the form of,<br>
        /// <c>[5] RelativeSchemaComponentDesignator ::=  XmlnsPointerPart* XscdPointerPart</c><br>
        /// e.g. <c>xmlns(p=http://www.example.com/schema/po)xscd(/type::p:SKU/facet::pattern)</c>
        /// </param>
        /// <returns>
        /// a list of XML schema components that are designated by the SCD, otherwise and empty
        /// <c>XSObjectList</c>
        /// </returns>
        public virtual XSObjectList Resolve(string relativeSCD)
        {
            IList steps = parser.ParseRelativeSCD(relativeSCD, false);
            if (steps.Count == 1
                    && ((Step) steps[0]).AxisType == Axis.NO_AXIS
                    && ((Step) steps[0]).Nametest == null
                    && ((Step) steps[0]).Predicate == 0) {
                // this is the schema step. i.e the SCP '/'
                // return xsModel; this is the ideal case
                // we return an exception instead since XSModel does not implement
                // XSObject interface yet
                throw new SCDException("Error in SCD: Schema step is not supported");
            }
            // apply the first step out from out side
            // TODO: this is strange but this what the spec says and this can be
            // changed in a better way if the spec changes
            result.Clear();
            ApplyFirstStep((Step) steps[0]);
            return Evaluate(steps, 1);
        }

        /// <summary>Resolves an SCP against the schema description schema component (i.e. the XSModel).</summary>
        /// <param name="scp">
        /// the input SCP to designate the components.<br>
        /// e.g. <c>/type::p:SKU/facet::pattern</c>
        /// </param>
        /// <param name="nsContext">namespace context details for the component names used in the SCP string</param>
        /// <returns>
        /// a list of XML schema components that are designated by the SCP, otherwise and empty
        /// <c>XSObjectList</c>
        /// </returns>
        public virtual XSObjectList Resolve(string scp, NamespaceContext nsContext)
        {
            IList steps = parser.ParseSCP(scp, nsContext, false);
            if (steps.Count == 1
                    && ((Step) steps[0]).AxisType == Axis.NO_AXIS
                    && ((Step) steps[0]).Nametest == null
                    && ((Step) steps[0]).Predicate == 0) {
                // this is the schema step. i.e the SCP '/'
                // return xsModel; this is the ideal case.
                // we return an exception instead since XSModel does not implement
                // XSObject interface yet
                throw new SCDException("Error in SCD: Schema step is not supported");
            }
            // apply the first step out from out side
            // TODO: this is strange but this what the spec says and this can be
            // changed in a better way if the spec changes
            result.Clear();
            ApplyFirstStep((Step) steps[0]);
            return Evaluate(steps, 1);
        }

        /// <summary>Resolves an incomplete SCP against a given schema component</summary>
        /// <param name="incompleteSCP">
        /// the incomplete SCP.
        /// To emphasize the incompleteness of such paths, the current component step syntax may be used
        /// (.) for the head step. For example, if the initial source component is a complex type,
        /// the following paths are equivalent and designate the element declaration with the QName
        /// my:section within the sequence model group of that type:<br>
        /// <c>model::sequence/schemaElement::my:section</c><br>
        /// <c>./model::sequence/schemaElement::my:section</c>
        /// </param>
        /// <param name="nsContext">
        /// namespace context details for the component names used in the
        /// incomplete SCP string
        /// </param>
        /// <param name="currentComponent">the initial source component</param>
        /// <returns>
        /// the list of schema components that are designated by the incomplete SCP,
        /// otherwise an empty <c>XSObjectList</c>.
        /// </returns>
        public virtual XSObjectList Resolve(string incompleteSCP, NamespaceContext nsContext, XSObject currentComponent)
        {
            IList steps = parser.ParseSCP(incompleteSCP, nsContext, true);
            result.Clear();
            result.Add(currentComponent);
            return Evaluate(steps, 0);
        }

        /// <summary>Resolves an incomplete SCD against a given schema component</summary>
        /// <param name="incompleteSCD">
        /// the incomplete SCD string. which is in the form of <br>
        /// <c>[5] RelativeSchemaComponentDesignator ::=  XmlnsPointerPart* XscdPointerPart</c><br>
        /// but <c>XscdPointerPart</c> contains an incomplete SCP instead of a complete SCP. <br>
        /// e.g. <c>xmlns(p=http://www.example.com/schema/po)xscd(./type::p:SKU/facet::pattern)</c>
        /// or <c>xmlns(p=http://www.example.com/schema/po)xscd(type::p:SKU/facet::pattern)</c><br>
        /// i.e. an incomplete SCP must not start with a '/'.
        /// </param>
        /// <param name="currentComponent">the initial source component</param>
        /// <returns>
        /// the list of schema components that are designated by the incomplete SCP,
        /// otherwise an empty <c>XSObjectList</c>.
        /// </returns>
        public virtual XSObjectList Resolve(string incompleteSCD, XSObject currentComponent)
        {
            IList steps = parser.ParseRelativeSCD(incompleteSCD, true);
            result.Clear();
            result.Add(currentComponent);
            return Evaluate(steps, 0);
        }

        private XSObjectList Evaluate(IList steps, int startingStep)
        {
            for (int i = startingStep, nSteps = steps.Count; i < nSteps; ++i) {
                currentComponents.Clear();
                Step step = (Step)steps[i];
                short axisType = step.AxisType;
                for (int j = 0, n = result.Count; j < n; ++j) {
                    currentComponents.Add(result[j]);
                }
                if (axisType != Axis.SPECIAL_COMPONENT) {
                    for (int j = 0, n = currentComponents.Count; j < n; ++j) {
                        AddElidedComponents((XSObject)currentComponents[j]);
                    }
                }
                result.Clear();
                ApplyStep(step);
                if (axisType == Axis.SPECIAL_COMPONENT) {
                    step = (Step) steps[++i]; // TODO: is this correct?
                    // copy result => currentComps
                    IList tmp = currentComponents;
                    currentComponents = result;
                    result = tmp;
                    result.Clear();
                    ApplyStep(step);
                }
            }
            XSObjectListImpl resultComps = new XSObjectListImpl();
            for (int i = 0, n = result.Count; i < n; ++i) {
                resultComps.AddXSObject((XSObject)result[i]);
            }
            return resultComps;
        }

        private void AddElidedComponents(XSObject sourceComponent)
        {
            // these are the components returned from the term() accessor whose component-kind() is equal to xscd:model-group
            // currentComponents.size() gets changed in each iteration
            for (int i = currentComponents.Count - 1; i < currentComponents.Count; ++i) {
                Term((XSObject)currentComponents[i], XSConstants.MODEL_GROUP, SCDParser.WILDCARD, currentComponents);
            }

            switch (sourceComponent.Type) {
            case XSConstants.ELEMENT_DECLARATION: {
                XSObject typeDef = ((XSElementDeclaration)sourceComponent).TypeDefinition;
                if (typeDef != null && !currentComponents.Contains(typeDef)) {
                    currentComponents.Add(typeDef);
                }
            }
            break;
            case XSConstants.ATTRIBUTE_DECLARATION: {
                XSObject typeDef = ((XSAttributeDeclaration)sourceComponent).TypeDefinition;
                if (typeDef != null && !currentComponents.Contains(typeDef)) {
                    currentComponents.Add(typeDef);
                }
            }
            break;
            }
            // TODO: we dont have type alternative for now.
        }

        // getElidedComponents()
        
        // apply the first step for the components of result
        private void ApplyFirstStep(Step step)
        {
            XSNamedMap map = null;

            switch (step.AxisType) {
            case Axis.ANNOTATION:
                XSObjectList annotations = xsModel.Annotations;
                for (int i = 0, n = annotations.Count; i < n; ++i) {
                    AddComponent(annotations.Item(i), step.Nametest, result);
                }
                break;
            case Axis.SCHEMA_ELEMENT:
                map = xsModel.GetComponents(XSConstants.ELEMENT_DECLARATION);
                break;
            case Axis.TYPE:
                map = xsModel.GetComponents(XSConstants.TYPE_DEFINITION);
                break;
            case Axis.SCHEMA_ATTRIBUTE:
                map = xsModel.GetComponents(XSConstants.ATTRIBUTE_DECLARATION);
                break;
            case Axis.ATTRIBUTE_GROUP:
                map = xsModel.GetComponents(XSConstants.ATTRIBUTE_GROUP);
                break;
            case Axis.GROUP:
                map = xsModel.GetComponents(XSConstants.MODEL_GROUP_DEFINITION); // TODO: correct?
                break;
            case Axis.NOTATION:
                map = xsModel.GetComponents(XSConstants.NOTATION_DECLARATION);
                break;
            case Axis.COMPONENT:
            case Axis.SPECIAL_COMPONENT: {
                currentComponents.Clear();
                AddTopLevelComponents(step.Nametest);
                int size = currentComponents.Count;
                for (int i = 0; i < currentComponents.Count; ++i) {
                    ComponentChildren((XSObject)currentComponents[i], NO_FILTER, SCDParser.WILDCARD, currentComponents);
                }
                int start = step.AxisType == Axis.SPECIAL_COMPONENT ? 0 : size;
                for (int i = start; i < currentComponents.Count; ++i) {
                    AddComponent((XSObject)currentComponents[i], step.Nametest, result);
                }
            }
            break;
            default:
                throw new SCDException("Error in SCD: Unsupported top level component type "
                        + step.AxisName);
            }
            if (map != null && !map.JavaIsEmpty()) {
                for (int i = 0, n = map.Count; i < n; ++i) {
                    AddComponent(map.Item(i), step.Nametest, result);
                }
            }
            ApplyPredicate(step.Predicate);
        }

        // applyFirstStep()
        
        // apply the step for the components of result.
        // starting from the second step of the step list of a given SCP
        private void ApplyStep(Step step)
        {
            switch (step.AxisType) {
            case Axis.SCHEMA_ELEMENT:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    Term((XSObject)currentComponents[i], XSConstants.ELEMENT_DECLARATION, step.Nametest, result);
                }
                break;
            case Axis.SCHEMA_ATTRIBUTE:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    ComponentLinked((XSObject)currentComponents[i], XSConstants.ATTRIBUTE_DECLARATION, step.Nametest, result);
                }
                break;
            case Axis.TYPE:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    ComponentChildren((XSObject)currentComponents[i], XSConstants.TYPE_DEFINITION, step.Nametest, result);
                }
                break;
            case Axis.CURRENT_COMPONENT:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    result.Add(currentComponents[i]);
                }
                return;
            case Axis.COMPONENT: // TODO: correct?
            case Axis.SPECIAL_COMPONENT: {
                int size = currentComponents.Count;
                for (int i = 0; i < currentComponents.Count; ++i) {
                    ComponentChildren((XSObject)currentComponents[i], NO_FILTER, SCDParser.WILDCARD, currentComponents);
                }
                int start = step.AxisType == Axis.SPECIAL_COMPONENT ? 0 : size;
                for (int i = start; i < currentComponents.Count; ++i) {
                    AddComponent((XSObject)currentComponents[i], step.Nametest, result);
                }
            }
            break;
            case Axis.ATTRIBUTE_GROUP:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    ComponentLinked((XSObject)currentComponents[i], XSConstants.ATTRIBUTE_GROUP, step.Nametest, result);
                }
                break;
            case Axis.GROUP:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    ComponentLinked((XSObject)currentComponents[i], XSConstants.MODEL_GROUP_DEFINITION, step.Nametest, result);
                }
                break;
            case Axis.IDENTITY_CONSTRAINT:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    ComponentLinked((XSObject)currentComponents[i], XSConstants.IDENTITY_CONSTRAINT, step.Nametest, result);
                }
                break;
            case Axis.ASSERTION:
                // TODO: we do not support this yet. Schema 1.1
                throw new SCDException("Error in SCD: Assertion axis is not supported");
                //break;
            case Axis.ALTERNATIVE:
                // TODO: we do not support this yet. is Schema 1.1
                throw new SCDException("Error in SCD: Alternative axis is not supported");
                //break;
            case Axis.NOTATION:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    ComponentLinked((XSObject)currentComponents[i], XSConstants.NOTATION_DECLARATION, step.Nametest, result);
                }
                break;
            case Axis.MODEL:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    Term((XSObject)currentComponents[i], XSConstants.MODEL_GROUP, step.Nametest, result);
                }
                break;
            case Axis.ANY_ATTRIBUTE:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    XSObject comp = ((XSObject)currentComponents[i]);
                    short type = comp.Type;
                    if (type == XSConstants.TYPE_DEFINITION) {
                        type = ((XSTypeDefinition)comp).TypeCategory;
                        if (type == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                            AddComponent(((XSComplexTypeDefinition)comp).AttributeWildcard,
                                    step.Nametest, result);
                        }

                    } else if (type == XSConstants.ATTRIBUTE_GROUP) {
                        AddComponent(((XSAttributeGroupDefinition)comp).AttributeWildcard,
                                step.Nametest, result);
                    }
                }
                break;
            case Axis.ANY:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    Term((XSObject)currentComponents[i], XSConstants.WILDCARD, step.Nametest, result);
                }
                break;
            case Axis.FACET: // we are returning the part of thefacets. a limitation
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    ComponentLinked((XSObject)currentComponents[i], XSConstants.FACET, step.Nametest, result);
                }
                break;
            case Axis.SCOPE:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    ComponentScope((XSObject)currentComponents[i], result);
                }
                break;
            case Axis.CONTEXT:
                // TODO: we do not support this yet. is Schema 1.1
                throw new SCDException("Error in SCD: Context axis is not supported");
                //break;
            case Axis.SUBSTITUTION_GROUP:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    XSObject comp = (XSObject)currentComponents[i];
                    if (comp.Type == XSConstants.ELEMENT_DECLARATION) {
                        AddComponent(((XSElementDeclaration)comp).SubstitutionGroupAffiliation,
                                step.Nametest, result);
                    }
                }
                break;
            case Axis.BASE_TYPE:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    if (((XSObject)currentComponents[i]).Type == XSConstants.TYPE_DEFINITION) {
                        AddComponent((((XSTypeDefinition)currentComponents[i])).BaseType,
                                step.Nametest, result);
                    }
                }
                break;
            case Axis.ITEM_TYPE:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    if (((XSObject)currentComponents[i]).Type == XSConstants.TYPE_DEFINITION) {
                        XSObject comp = (XSObject)currentComponents[i];
                        if (((XSTypeDefinition)comp).TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                            AddComponent(((XSSimpleTypeDefinition)comp).ItemType,
                                    step.Nametest, result);
                        }
                    }
                }
                break;
            case Axis.MEMBER_TYPE:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    if (((XSObject)currentComponents[i]).Type == XSConstants.TYPE_DEFINITION) {
                        XSObject comp = (XSObject)currentComponents[i];
                        if (((XSTypeDefinition)comp).TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                            XSObjectList memberTypes = ((XSSimpleTypeDefinition)comp).MemberTypes;
                            for (int j = 0, nt = memberTypes.Count; j < nt; ++j) {
                                AddComponent((XSObject)memberTypes[j], step.Nametest, result);
                            }
                        }
                    }
                }
                break;
            case Axis.PRIMITIVE_TYPE:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    if (((XSObject)currentComponents[i]).Type == XSConstants.TYPE_DEFINITION) {
                        XSObject comp = (XSObject)currentComponents[i];
                        if (((XSTypeDefinition)comp).TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                            AddComponent(((XSSimpleTypeDefinition)comp).PrimitiveType,
                                    step.Nametest, result);
                        }
                    }
                }
                break;
            case Axis.KEY:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    if (((XSObject)currentComponents[i]).Type == XSConstants.IDENTITY_CONSTRAINT) {
                        AddComponent(((XSIDCDefinition)currentComponents[i]).RefKey,
                                step.Nametest, result);
                    }
                }
                break;
            case Axis.ANNOTATION:
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    Annotations((XSObject)currentComponents[i], result);
                }
                break;
            case Axis.ATTRIBUTE_USE: {
                XSObjectList attribUses = null;
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    XSObject comp = (XSObject)currentComponents[i];
                    if (comp.Type == XSConstants.TYPE_DEFINITION) {
                        if (((XSTypeDefinition)comp).TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                            attribUses = ((XSComplexTypeDefinition)comp).AttributeUses;
                        }
                    } else if (comp.Type == XSConstants.ATTRIBUTE_GROUP) {
                        attribUses = ((XSAttributeGroupDefinition)comp).AttributeUses;
                    }
                    if (attribUses != null) {
                        for (int j = 0, na = attribUses.Count; j < na; ++j) {
                            AddComponent((XSObject)attribUses[j],
                                    step.Nametest, result);
                        }
                    }
                }
            }
            break;
            case Axis.PARTICLE: {
                for (int i = 0, n = currentComponents.Count; i < n; ++i) {
                    XSObject comp = (XSObject)currentComponents[i];
                    if (comp.Type == XSConstants.MODEL_GROUP) {
                        XSObjectList particles = ((XSModelGroup)comp).Particles;
                        for (int j = 0, np = particles.Count; j < np; ++j) {
                            AddComponent((XSObject) particles[j],
                                    step.Nametest, result);
                        }
                    }
                }
            }
            break;
            case Axis.EXTENSION_AXIS:
                throw new SCDException("Error in SCD: Extension axis is not supported");
                //break;
            default:
                throw new SCDException("Error in SCD: Unsupported axis type " + step.AxisName);
            }
            ApplyPredicate(step.Predicate);
        }

        // applyStep()
        private void AddTopLevelComponents(QName nameTest)
        {
            // get the annotations() components
            XSObjectList annotations = xsModel.Annotations;
            for (int i = 0, n = annotations.Count; i < n; ++i) {
                AddComponent(annotations.Item(i), nameTest, result);
            }
            short[] SCHEMA_COMPONENTS = new short[] {
                    XSConstants.ELEMENT_DECLARATION, XSConstants.TYPE_DEFINITION, XSConstants.ATTRIBUTE_DECLARATION,
                    XSConstants.ATTRIBUTE_GROUP, XSConstants.MODEL_GROUP_DEFINITION, XSConstants.NOTATION_DECLARATION,
                    // XSConstants.IDENTITY_CONSTRAINT // TODO: return empty. we don't support IDC at top level
            };
            XSNamedMap map;
            for (int i = 0; i < SCHEMA_COMPONENTS.Length; ++i) {
                map = xsModel.GetComponents(SCHEMA_COMPONENTS[i]);
                if (!map.JavaIsEmpty()) {
                    for (int j = 0, n =map.Count; j < n; ++j) {
                        AddComponent(map.Item(i), nameTest, result);
                    }
                }
            }
        }

        // getTopLevelComponents()
        private void ApplyPredicate(int predicate)
        {
            if (predicate == 0) {
                return;
            } else if (predicate > 0 && predicate <= result.Count) {
                XSObject component = (XSObject)result[predicate - 1];
                result.Clear();
                result.Add(component);
            } else {
                throw new SCDException("Error in SCD: Invalid predicate value ("
                        + predicate + ") detected");
            }
        }

        // processPredicate()
        
        // Described in section 4.5.6; term Accessor
        private void Term(XSObject sourceComponent, short filter, QName nameTest, IList outputComponents)
        {
            switch (sourceComponent.Type) {
            case XSConstants.MODEL_GROUP_DEFINITION:
                if (NO_FILTER == filter || XSConstants.MODEL_GROUP == filter) {
                    AddComponent(((XSModelGroupDefinition) sourceComponent).ModelGroup
                            , nameTest, outputComponents);
                }
                break;
            case XSConstants.TYPE_DEFINITION:
                if (((XSTypeDefinition) sourceComponent).TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    XSParticle particle = ((XSComplexTypeDefinition) sourceComponent).Particle;
                    if (particle != null) {
                        XSTerm term = particle.Term;
                        if (NO_FILTER == filter || (term != null && term.Type == filter)) {
                            AddComponent(term, nameTest, outputComponents);
                        }
                    }
                }
                break;
            case XSConstants.PARTICLE: {
                XSTerm term = ((XSParticle) sourceComponent).Term;
                if (NO_FILTER == filter || (term != null && term.Type == filter)) {
                    AddComponent(term, nameTest, outputComponents);
                }
            }
            break;
            case XSConstants.MODEL_GROUP:
                if (IS_SPEC_COMPLIANT == false) {
                    XSObjectList particles = ((XSModelGroup) sourceComponent).Particles;
                    for (int i = 0, n = particles.Count; i < n; ++i) {
                        XSObject term = ((XSParticle) particles.Item(i)).Term;
                        if (NO_FILTER == filter
                                || (term != null && term.Type == filter)) {
                            AddComponent(term, nameTest, outputComponents); // nameTest
                        }
                    }

                }
                break;
            }
        }

        // term()
        
        // Described in section 4.5.3; component-variety Accessor
        private string ComponentVariety(XSObject component)
        {
            // TODO: we only care about these three types of components
            short type = component.Type;
            if (type == XSConstants.MODEL_GROUP) {
                switch (((XSModelGroup)component).Compositor) {
                case XSModelGroupConstants.COMPOSITOR_SEQUENCE:
                    return "sequence";
                case XSModelGroupConstants.COMPOSITOR_ALL:
                    return "all";
                case XSModelGroupConstants.COMPOSITOR_CHOICE:
                    return "choice";
                }
            } else if (type == XSConstants.FACET
                    || type == XSConstants.MULTIVALUE_FACET) {
                short kind = NO_FILTER;
                if (type == XSConstants.FACET) {
                    kind = ((XSFacet)component).FacetKind;
                } else {
                    kind = ((XSMultiValueFacet)component).FacetKind;
                }
                switch (kind) { // TODO: which ones are the most frequently used ones?
                case XSSimpleTypeDefinitionConstants.FACET_ENUMERATION:
                    return "enumeration";
                case XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS:
                    return "fractionDigits";
                case XSSimpleTypeDefinitionConstants.FACET_LENGTH:
                    return "length";
                case XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE:
                    return "maxExclusive";
                case XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE:
                    return "maxInclusive";
                case XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH:
                    return "maxLength";
                case XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE:
                    return "minExclusive";
                case XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE:
                    return "minInclusive";
                case XSSimpleTypeDefinitionConstants.FACET_MINLENGTH:
                    return "minLength";
                case XSSimpleTypeDefinitionConstants.FACET_PATTERN:
                    return "pattern";
                case XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS:
                    return "totalDigits";
                case XSSimpleTypeDefinitionConstants.FACET_WHITESPACE:
                    return "whiteSpace";
                }
            }
            return null;
        }

        // componentVariety()
        
        // Described in section 4.5.5; component-linked Accessor
        private void ComponentLinked(XSObject sourceComponent, short filter, QName nameTest, IList targetComponents)
        {
            switch (sourceComponent.Type) {
            case XSConstants.ATTRIBUTE_DECLARATION: {
                ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                if (NO_FILTER == filter || XSConstants.TYPE_DEFINITION == filter) { // TODO: correct? check with the caller
                    if (((XSAttributeDeclaration)sourceComponent).Scope == XSConstants.SCOPE_LOCAL) {
                        AddComponent(((XSAttributeDeclaration)sourceComponent).EnclosingCTDefinition,
                                nameTest, targetComponents);
                    }
                }
            }
            break;
            case XSConstants.ELEMENT_DECLARATION: {
                ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                if (NO_FILTER == filter || XSConstants.TYPE_DEFINITION == filter) { // TODO: correct? check again
                    if (((XSElementDeclaration)sourceComponent).Scope == XSConstants.SCOPE_LOCAL) {
                        AddComponent(((XSElementDeclaration)sourceComponent).EnclosingCTDefinition,
                                nameTest, targetComponents);
                    }
                }
                if (NO_FILTER == filter || XSConstants.IDENTITY_CONSTRAINT == filter) {
                    XSNamedMap idcs = ((XSElementDeclaration)sourceComponent).IdentityConstraints;
                    for (int i = 0, n = idcs.Count; i < n; ++i) {
                        AddComponent(idcs.Item(i),
                                nameTest, targetComponents);
                    }
                }
                if (NO_FILTER == filter || XSConstants.ELEMENT_DECLARATION == filter) {
                    AddComponent(((XSElementDeclaration)sourceComponent).SubstitutionGroupAffiliation,
                            nameTest, targetComponents);
                }
            }
            break;
            case XSConstants.TYPE_DEFINITION:
                if (((XSTypeDefinition)sourceComponent).TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                    if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                        Annotations(sourceComponent, targetComponents);
                    }
                    if (NO_FILTER == filter || XSConstants.TYPE_DEFINITION == filter) {
                        AddComponent(((XSSimpleTypeDefinition)sourceComponent).BaseType,
                                nameTest, targetComponents);
                        AddComponent(((XSSimpleTypeDefinition)sourceComponent).PrimitiveType,
                                nameTest, targetComponents);
                        AddComponent(((XSSimpleTypeDefinition)sourceComponent).ItemType,
                                nameTest, targetComponents);
                        XSObjectList list = ((XSSimpleTypeDefinition)sourceComponent).MemberTypes;
                        for (int i = 0, n = list.Count; i < n; ++i) {
                            AddComponent(list.Item(i), nameTest, targetComponents);
                        }
                    }
                    // TODO: {context} not supported since it's defined in Schema 1.1
                } else { // a complex type
                    ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                    if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                        Annotations(sourceComponent, targetComponents);
                    }
                    if (NO_FILTER == filter || XSConstants.TYPE_DEFINITION == filter) {
                        AddComponent(((XSComplexTypeDefinition)sourceComponent).BaseType,
                                nameTest, targetComponents);
                    }
                    if (NO_FILTER == filter || XSConstants.WILDCARD == filter) {
                        AddComponent(((XSComplexTypeDefinition)sourceComponent).AttributeWildcard,
                                nameTest, targetComponents);
                    }
                    // TODO: how to get these other components?
                    // {context} this is Schema 1.1 stuff
                    // {assertions} this is Schema 1.1 stuff
                    // {wildcard} of {open content} of {content type} this is also schema 1.1 stuff
                }
                break;
            case XSConstants.ATTRIBUTE_USE:
                ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                break;
            case XSConstants.ATTRIBUTE_GROUP:
                ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                if (NO_FILTER == filter || XSConstants.WILDCARD == filter) {
                    AddComponent(((XSAttributeGroupDefinition)sourceComponent).AttributeWildcard,
                            nameTest, targetComponents);
                }
                break;
            case XSConstants.MODEL_GROUP_DEFINITION:
                ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                break;
            case XSConstants.MODEL_GROUP:
                ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                break;
            case XSConstants.PARTICLE:
                ComponentChildren(sourceComponent, filter, nameTest, targetComponents);
                break;
            case XSConstants.WILDCARD:
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                break;
            case XSConstants.IDENTITY_CONSTRAINT:
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                if (NO_FILTER == filter || XSConstants.IDENTITY_CONSTRAINT == filter) {
                    AddComponent(((XSIDCDefinition)sourceComponent).RefKey,
                            nameTest, targetComponents);
                }
                break; //
            case XSConstants.NOTATION_DECLARATION:
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                break;
            case XSConstants.FACET:
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                break;
            case XSConstants.MULTIVALUE_FACET:
                if (NO_FILTER == filter || XSConstants.ANNOTATION == filter) {
                    Annotations(sourceComponent, targetComponents);
                }
                break;
            default: // this includes the case XSConstants.ANNOTATION
                // TODO: we have to add support for, type alternative, assertion, schema, constraining facet and fundamental facet
                break;
            }
        }

        // componentLinked()
        
        // Described in section 4.5.4; component-children Accessor
        private void ComponentChildren(XSObject sourceComponent, short filter, QName nameTest, IList targetComponents)
        {
            switch (sourceComponent.Type) {
            case XSConstants.ATTRIBUTE_DECLARATION: {
                if (NO_FILTER == filter || XSConstants.TYPE_DEFINITION == filter) {
                    AddComponent(((XSAttributeDeclaration)sourceComponent).TypeDefinition,
                            nameTest, targetComponents);
                }
            }
            break;
            case XSConstants.ELEMENT_DECLARATION: {
                if (NO_FILTER == filter || XSConstants.TYPE_DEFINITION == filter) {
                    AddComponent(((XSElementDeclaration)sourceComponent).TypeDefinition,
                            nameTest, targetComponents);
                }
            }
            break;
            case XSConstants.TYPE_DEFINITION:
                if (((XSTypeDefinition)sourceComponent).TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    if (NO_FILTER == filter || XSConstants.FACET == filter) {
                        XSObjectList facets = ((XSSimpleTypeDefinition)sourceComponent).Facets;
                        for (int i = 0, n = facets.Count; i < n; ++i) {
                            AddComponent(facets.Item(i), nameTest, targetComponents);
                        }
                        facets = ((XSSimpleTypeDefinition)sourceComponent).MultiValueFacets;
                        for (int i = 0, n = facets.Count; i < n; ++i) {
                            AddComponent(facets.Item(i), nameTest, targetComponents);
                        }
                    }
                } else { // complex type
                    XSComplexTypeDefinition cmplxType = ((XSComplexTypeDefinition)sourceComponent);
                    if (NO_FILTER == filter || XSConstants.ATTRIBUTE_USE == filter) {
                        XSObjectList attributeUses = cmplxType.AttributeUses;
                        for (int i = 0, n = attributeUses.Count; i < n; ++i) {
                            AddComponent(attributeUses.Item(i), nameTest, targetComponents);
                        }
                    }
                    int componentVariety = cmplxType.ContentType;
                    switch (componentVariety) {
                    case XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY:
                        break;
                    case XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE:
                        if (NO_FILTER == filter || XSConstants.TYPE_DEFINITION == filter) {
                            AddComponent(cmplxType.SimpleType, nameTest, targetComponents);
                        }
                        break;
                    default:
                        Term(cmplxType, filter, nameTest, targetComponents);
                    break;
                    }
                }
                break;
            case XSConstants.ATTRIBUTE_USE:
                if (NO_FILTER == filter || XSConstants.ATTRIBUTE_DECLARATION == filter) {
                    AddComponent(((XSAttributeUse)sourceComponent).AttrDeclaration,
                            nameTest, targetComponents);
                }
                break;
            case XSConstants.ATTRIBUTE_GROUP:
                if (NO_FILTER == filter || XSConstants.ATTRIBUTE_DECLARATION == filter) {
                    XSObjectList attrbuses = ((XSAttributeGroupDefinition) sourceComponent).AttributeUses;
                    for (int i = 0, n = attrbuses.Count; i < n; ++i) {
                        AddComponent(((XSAttributeUse) attrbuses.Item(i)).AttrDeclaration,
                                nameTest, targetComponents);
                    }
                }
                break;
            case XSConstants.MODEL_GROUP_DEFINITION:
                if (NO_FILTER == filter || XSConstants.MODEL_GROUP == filter) {
                    AddComponent(((XSModelGroupDefinition)sourceComponent).ModelGroup,
                            nameTest, targetComponents);
                }
                break;
            case XSConstants.MODEL_GROUP: {
                XSObjectList particles = ((XSModelGroup)sourceComponent).Particles;
                for (int i = 0, n = particles.Count; i < n; ++i) {
                    XSTerm term = ((XSParticle)particles.Item(i)).Term;
                    if (NO_FILTER == filter || term.Type == filter) {
                        AddComponent(term, nameTest, targetComponents);
                    }
                }
            }
            break;
            case XSConstants.PARTICLE: {
                XSTerm term = ((XSParticle)sourceComponent).Term;
                if (NO_FILTER == filter || term.Type == filter) {
                    AddComponent(term, nameTest, targetComponents);
                }
            }
            break;
            default:
                break; // TODO: cases Schema and Type Alternative yet to be implemented
            }
        }

        // componentChildren()
        
        // Described in section 4.5.9; annotations Accessor
        private void Annotations(XSObject sourceComponent, IList targetComponents)
        {
            XSObjectList annotations;
            switch (sourceComponent.Type) {
            case XSConstants.ATTRIBUTE_DECLARATION:
                annotations = ((XSAttributeDeclaration)sourceComponent).Annotations;
                break;
            case XSConstants.ELEMENT_DECLARATION:
                annotations = ((XSElementDeclaration)sourceComponent).Annotations;
                break;
            case XSConstants.TYPE_DEFINITION:
                if (((XSTypeDefinition)sourceComponent).TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    annotations = ((XSComplexTypeDefinition)sourceComponent).Annotations;
                } else { // simple type def
                    annotations = ((XSSimpleTypeDefinition)sourceComponent).Annotations;
                }
                break;
            case XSConstants.ATTRIBUTE_USE:
                annotations = ((XSAttributeUse)sourceComponent).Annotations;
                break;
            case XSConstants.ATTRIBUTE_GROUP:
                annotations = ((XSAttributeGroupDefinition)sourceComponent).Annotations;
                break;
            case XSConstants.MODEL_GROUP:
                annotations = ((XSModelGroup)sourceComponent).Annotations;
                break;
            case XSConstants.MODEL_GROUP_DEFINITION:
                annotations = ((XSModelGroupDefinition)sourceComponent).Annotations;
                break;
            case XSConstants.PARTICLE:
                annotations = ((XSParticle)sourceComponent).Annotations;
                break;
            case XSConstants.WILDCARD:
                annotations = ((XSWildcard)sourceComponent).Annotations;
                break;
            case XSConstants.IDENTITY_CONSTRAINT:
                annotations = ((XSIDCDefinition)sourceComponent).Annotations;
                break;
            case XSConstants.NOTATION_DECLARATION:
                annotations = ((XSNotationDeclaration)sourceComponent).Annotations;
                break;
            case XSConstants.FACET:
                annotations = ((XSFacet)sourceComponent).Annotations;
                break;
            case XSConstants.MULTIVALUE_FACET:
                annotations = ((XSMultiValueFacet)sourceComponent).Annotations;
                break;
            default: // TODO: no type alternative, assertion, schema, fundamental facet
                throw new SCDException(
                        "Error in SCD: annotations accessor is not supported for the component type "
                        + sourceComponent.Type);
            }
            if (annotations != null) {
                XSObject annotation;
                for (int i = 0, n = annotations.Count; i < n; ++i) {
                    annotation = annotations.Item(i);
                    if (annotation != null && !targetComponents.Contains(annotation)) {
                        targetComponents.Add(annotation);
                    }
                }
            }
        }

        // annotations()
        
        // Described in section 4.5.7; component-scope Accessor
        private void ComponentScope(XSObject sourceComponent, IList targetComponents)
        {
            switch (sourceComponent.Type) {
            case XSConstants.ATTRIBUTE_DECLARATION:
                if (((XSAttributeDeclaration)sourceComponent).Scope != XSConstants.SCOPE_GLOBAL) {
                    XSObject type = ((XSAttributeDeclaration)sourceComponent).EnclosingCTDefinition;
                    if (type != null && !targetComponents.Contains(type)) {
                        targetComponents.Add(type);
                    }
                }
                break;
            case XSConstants.ELEMENT_DECLARATION:
                if (((XSElementDeclaration)sourceComponent).Scope != XSConstants.SCOPE_GLOBAL) {
                    XSObject type = ((XSElementDeclaration)sourceComponent).EnclosingCTDefinition;
                    if (type != null && !targetComponents.Contains(type)) {
                        targetComponents.Add(type);
                    }
                }
                break;
            }
        }

        // componentScope()
        private void AddComponent(XSObject component, QName nameTest, IList resultComponents)
        {
            if (component == null || resultComponents.Contains(component)) {
                return;
            }
            if (nameTest == SCDParser.ZERO) { // only for type defs without names
                if (component.Type == XSConstants.TYPE_DEFINITION
                        && component.Name == null) {
                    resultComponents.Add(component);
                }
            } else if (nameTest == SCDParser.WILDCARD) {
                resultComponents.Add(component);
            } else {
                string localPart = component.Name;
                string uri = component.Namespace;
                if (uri != null && localPart != null) { // .../schemaElement::p:item
                    if (uri.Equals(nameTest.uri, StringComparison.Ordinal)
                            && localPart.Equals(nameTest.localpart, StringComparison.Ordinal)) {
                        resultComponents.Add(component);
                    }
                } else if (uri == null && localPart != null) { // .../schemaElement::item
                    if (nameTest.uri == null
                            && localPart.Equals(nameTest.localpart, StringComparison.Ordinal)) {
                        resultComponents.Add(component);
                    }
                } else if (uri == null && localPart == null) { // .../model::sequence
                    string variety = null;
                    short type = component.Type;
                    if (type == XSConstants.MODEL_GROUP
                            || type == XSConstants.FACET
                            || type == XSConstants.MULTIVALUE_FACET) {
                        variety = ComponentVariety(component);
                        if (nameTest.uri == null && nameTest.localpart.Equals(variety, StringComparison.Ordinal)) {
                            resultComponents.Add(component);
                        }
                    }
                }
            }
        }

        public override string ToString()
        {
            return "(current components="+currentComponents.ToString()+", result="+result.ToString()+")";
        }
    }
}
