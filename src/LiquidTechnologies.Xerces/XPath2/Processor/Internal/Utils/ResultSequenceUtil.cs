/*******************************************************************************
 * Copyright (c) 2011 Jesper Steen Moller, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Steen Moller - initial API and implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/utils/ResultSequenceUtil.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Utils
{
    public class ResultSequenceUtil
    {
        public static ResultSequence ResultSequenceFromCollection(ICollection coll)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            ListIterator outIterator = rs.Iterator();
            for (Iterator sortedIt = coll.ToIterator(); sortedIt.HasNext(); ) {
                outIterator.Add(sortedIt.Next());
            }
            return rs;
        }

        public static void CopyToCollection(ListIterator it, ICollection destination)
        {
            for (; it.HasNext();) {
                destination.Add(it.Next());
            }
        }
    }
}
