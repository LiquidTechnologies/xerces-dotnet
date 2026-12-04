/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: replaces the engine's org.eclipse.wst.xml.xpath2.processor.regex.MatchResult
// (Oracle JDK code, not ported) with the same public shape.

namespace LiquidTechnologies.XPath2.Processor.Regex
{
    /// <summary>The result of a match (Java's <c>MatchResult</c>).</summary>
    public interface MatchResult
    {
        /// <summary>The start index of the match.</summary>
        int Start();

        /// <summary>The start index of a group's match, or -1 if the group did not take part.</summary>
        int Start(int group);

        /// <summary>The index after the last character of the match.</summary>
        int End();

        /// <summary>The index after a group's match, or -1 if the group did not take part.</summary>
        int End(int group);

        /// <summary>The matched text.</summary>
        string Group();

        /// <summary>A group's matched text, or <c>null</c> if the group did not take part.</summary>
        string Group(int group);

        /// <summary>The number of capturing groups in the pattern.</summary>
        int GroupCount();
    }
}
