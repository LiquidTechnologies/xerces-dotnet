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
// (org/apache/xerces/impl/xs/XSDeclarationPool.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// This class is pool that enables caching of XML Schema declaration objects.
    /// Before a compiled grammar object is garbage collected,
    /// the implementation will add all XML Schema component
    /// declarations to the pool.
    /// Note: The cashing mechanism is not implemented yet.
    /// </summary>
    public sealed class XSDeclarationPool
    {
        /// <summary>Chunk shift (8).</summary>
        private const int CHUNK_SHIFT = 8;

        // 2^8 = 256
        /// <summary>Chunk size (1 << CHUNK_SHIFT).</summary>
        private const int CHUNK_SIZE = 1 << CHUNK_SHIFT;

        /// <summary>Chunk mask (CHUNK_SIZE - 1).</summary>
        private const int CHUNK_MASK = CHUNK_SIZE - 1;

        /// <summary>Initial chunk count ().</summary>
        private const int INITIAL_CHUNK_COUNT = (1 << (10 - CHUNK_SHIFT));

        // 2^10 = 1k
        /// <summary>Element declaration pool</summary>
        private XSElementDecl[][] fElementDecl = new XSElementDecl[INITIAL_CHUNK_COUNT][];

        private int fElementDeclIndex = 0;

        /// <summary>Particle declaration pool</summary>
        private XSParticleDecl[][] fParticleDecl = new XSParticleDecl[INITIAL_CHUNK_COUNT][];

        private int fParticleDeclIndex = 0;

        /// <summary>Particle declaration pool</summary>
        private XSModelGroupImpl[][] fModelGroup = new XSModelGroupImpl[INITIAL_CHUNK_COUNT][];

        private int fModelGroupIndex = 0;

        /// <summary>Attribute declaration pool</summary>
        private XSAttributeDecl[][] fAttrDecl = new XSAttributeDecl[INITIAL_CHUNK_COUNT][];

        private int fAttrDeclIndex = 0;

        /// <summary>ComplexType declaration pool</summary>
        private XSComplexTypeDecl[][] fCTDecl = new XSComplexTypeDecl[INITIAL_CHUNK_COUNT][];

        private int fCTDeclIndex = 0;

        /// <summary>SimpleType declaration pool</summary>
        private XSSimpleTypeDecl[][] fSTDecl = new XSSimpleTypeDecl[INITIAL_CHUNK_COUNT][];

        private int fSTDeclIndex = 0;

        /// <summary>AttributeUse declaration pool</summary>
        private XSAttributeUseImpl[][] fAttributeUse = new XSAttributeUseImpl[INITIAL_CHUNK_COUNT][];

        private int fAttributeUseIndex = 0;

        private BaseSchemaDVFactory dvFactory;

        public void SetDVFactory(BaseSchemaDVFactory dvFactory)
        {
            this.dvFactory = dvFactory;
        }

        public XSElementDecl ElementDecl
        {
            get
            {
                int     chunk       = fElementDeclIndex >> CHUNK_SHIFT;
                int     index       = fElementDeclIndex &  CHUNK_MASK;
                EnsureElementDeclCapacity(chunk);
                if (fElementDecl[chunk][index] == null) {
                    fElementDecl[chunk][index] = new XSElementDecl();
                } else {
                    fElementDecl[chunk][index].Reset();
                }
                fElementDeclIndex++;
                return fElementDecl[chunk][index];
            }
        }

        public XSAttributeDecl AttributeDecl
        {
            get
            {
                int     chunk       = fAttrDeclIndex >> CHUNK_SHIFT;
                int     index       = fAttrDeclIndex &  CHUNK_MASK;
                EnsureAttrDeclCapacity(chunk);
                if (fAttrDecl[chunk][index] == null) {
                    fAttrDecl[chunk][index] = new XSAttributeDecl();
                } else {
                    fAttrDecl[chunk][index].Reset();
                }
                fAttrDeclIndex++;
                return fAttrDecl[chunk][index];
            }
        }

        public XSAttributeUseImpl AttributeUse
        {
            get
            {
                int     chunk       = fAttributeUseIndex >> CHUNK_SHIFT;
                int     index       = fAttributeUseIndex &  CHUNK_MASK;
                EnsureAttributeUseCapacity(chunk);
                if (fAttributeUse[chunk][index] == null) {
                    fAttributeUse[chunk][index] = new XSAttributeUseImpl();
                } else {
                    fAttributeUse[chunk][index].Reset();
                }
                fAttributeUseIndex++;
                return fAttributeUse[chunk][index];
            }
        }

        public XSComplexTypeDecl ComplexTypeDecl
        {
            get
            {
                int     chunk       = fCTDeclIndex >> CHUNK_SHIFT;
                int     index       = fCTDeclIndex &  CHUNK_MASK;
                EnsureCTDeclCapacity(chunk);
                if (fCTDecl[chunk][index] == null) {

                    fCTDecl[chunk][index] = new XSComplexTypeDecl();
                } else {
                    fCTDecl[chunk][index].Reset();
                }
                fCTDeclIndex++;
                return fCTDecl[chunk][index];
            }
        }

        public XSSimpleTypeDecl SimpleTypeDecl
        {
            get
            {
                int     chunk       = fSTDeclIndex >> CHUNK_SHIFT;
                int     index       = fSTDeclIndex &  CHUNK_MASK;
                EnsureSTDeclCapacity(chunk);
                if (fSTDecl[chunk][index] == null) {
                    fSTDecl[chunk][index] = dvFactory.NewXSSimpleTypeDecl();
                } else {
                    fSTDecl[chunk][index].Reset();
                }
                fSTDeclIndex++;
                return fSTDecl[chunk][index];
            }
        }

        public XSParticleDecl ParticleDecl
        {
            get
            {
                int     chunk       = fParticleDeclIndex >> CHUNK_SHIFT;
                int     index       = fParticleDeclIndex &  CHUNK_MASK;
                EnsureParticleDeclCapacity(chunk);
                if (fParticleDecl[chunk][index] == null) {
                    fParticleDecl[chunk][index] = new XSParticleDecl();
                } else {
                    fParticleDecl[chunk][index].Reset();
                }
                fParticleDeclIndex++;
                return fParticleDecl[chunk][index];
            }
        }

        public XSModelGroupImpl ModelGroup
        {
            get
            {
                int     chunk       = fModelGroupIndex >> CHUNK_SHIFT;
                int     index       = fModelGroupIndex &  CHUNK_MASK;
                EnsureModelGroupCapacity(chunk);
                if (fModelGroup[chunk][index] == null) {
                    fModelGroup[chunk][index] = new XSModelGroupImpl();
                } else {
                    fModelGroup[chunk][index].Reset();
                }
                fModelGroupIndex++;
                return fModelGroup[chunk][index];
            }
        }

        // REVISIT: do we need decl pool for group declarations, attribute group,
        //          notations?
        //          it seems like each schema would use a small number of those
        //          components, so it probably is not worth keeping those components
        //          in the pool.
        private bool EnsureElementDeclCapacity(int chunk)
        {
            if (chunk >= fElementDecl.Length) {
                fElementDecl = Resize(fElementDecl, fElementDecl.Length * 2);
            } else if (fElementDecl[chunk] != null) {
                return false;
            }

            fElementDecl[chunk] = new XSElementDecl[CHUNK_SIZE];
            return true;
        }

        private static XSElementDecl[][] Resize(XSElementDecl[][] array, int newsize)
        {
            XSElementDecl[][] newarray= new XSElementDecl[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private bool EnsureParticleDeclCapacity(int chunk)
        {
            if (chunk >= fParticleDecl.Length) {
                fParticleDecl = Resize(fParticleDecl, fParticleDecl.Length * 2);
            } else if (fParticleDecl[chunk] != null) {
                return false;
            }

            fParticleDecl[chunk] = new XSParticleDecl[CHUNK_SIZE];
            return true;
        }

        private bool EnsureModelGroupCapacity(int chunk)
        {
            if (chunk >= fModelGroup.Length) {
                fModelGroup = Resize(fModelGroup, fModelGroup.Length * 2);
            } else if (fModelGroup[chunk] != null) {
                return false;
            }

            fModelGroup[chunk] = new XSModelGroupImpl[CHUNK_SIZE];
            return true;
        }

        private static XSParticleDecl[][] Resize(XSParticleDecl[][] array, int newsize)
        {
            XSParticleDecl[][] newarray= new XSParticleDecl[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static XSModelGroupImpl[][] Resize(XSModelGroupImpl[][] array, int newsize)
        {
            XSModelGroupImpl[][] newarray= new XSModelGroupImpl[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private bool EnsureAttrDeclCapacity(int chunk)
        {
            if (chunk >= fAttrDecl.Length) {
                fAttrDecl = Resize(fAttrDecl, fAttrDecl.Length * 2);
            } else if (fAttrDecl[chunk] != null) {
                return false;
            }

            fAttrDecl[chunk] = new XSAttributeDecl[CHUNK_SIZE];
            return true;
        }

        private static XSAttributeDecl[][] Resize(XSAttributeDecl[][] array, int newsize)
        {
            XSAttributeDecl[][] newarray= new XSAttributeDecl[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private bool EnsureAttributeUseCapacity(int chunk)
        {
            if (chunk >= fAttributeUse.Length) {
                fAttributeUse = Resize(fAttributeUse, fAttributeUse.Length * 2);
            } else if (fAttributeUse[chunk] != null) {
                return false;
            }

            fAttributeUse[chunk] = new XSAttributeUseImpl[CHUNK_SIZE];
            return true;
        }

        private static XSAttributeUseImpl[][] Resize(XSAttributeUseImpl[][] array, int newsize)
        {
            XSAttributeUseImpl[][] newarray= new XSAttributeUseImpl[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private bool EnsureSTDeclCapacity(int chunk)
        {
            if (chunk >= fSTDecl.Length) {
                fSTDecl = Resize(fSTDecl, fSTDecl.Length * 2);
            } else if (fSTDecl[chunk] != null) {
                return false;
            }

            fSTDecl[chunk] = new XSSimpleTypeDecl[CHUNK_SIZE];
            return true;
        }

        private static XSSimpleTypeDecl[][] Resize(XSSimpleTypeDecl[][] array, int newsize)
        {
            XSSimpleTypeDecl[][] newarray= new XSSimpleTypeDecl[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private bool EnsureCTDeclCapacity(int chunk)
        {

            if (chunk >= fCTDecl.Length) {
                fCTDecl = Resize(fCTDecl, fCTDecl.Length * 2);
            } else if (fCTDecl[chunk] != null){
                return false;
            }

            fCTDecl[chunk] = new XSComplexTypeDecl[CHUNK_SIZE];
            return true;
        }

        private static XSComplexTypeDecl[][] Resize(XSComplexTypeDecl[][] array, int newsize)
        {
            XSComplexTypeDecl[][] newarray= new XSComplexTypeDecl[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        public void Reset()
        {
            fElementDeclIndex = 0;
            fParticleDeclIndex = 0;
            fModelGroupIndex = 0;
            fSTDeclIndex = 0;
            fCTDeclIndex = 0;
            fAttrDeclIndex = 0;
            fAttributeUseIndex = 0;
        }
    }
}
