/*
 * Copyright (c) 1998 World Wide Web Consortium, (Massachusetts Institute of
 * Technology, Institut National de Recherche en Informatique et en
 * Automatique, Keio University).
 * All Rights Reserved. http://www.w3.org/Consortium/Legal/
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/html/HTMLDocument.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Html
{
    /// <summary>
    /// An <c>HTMLDocument</c> is the root of the HTML hierarchy andholds the
    /// entire content. Beside providing access to the hierarchy, italso provides
    /// some convenience methods for accessing certain sets ofinformation from the
    /// document.
    /// The following properties have been deprecated in favor of the
    /// corresponding ones for the BODY element:alinkColorbackgroundbgColorfgColor
    /// linkColorvlinkColor
    /// </summary>
    public interface HTMLDocument : Document
    {
        /// <summary>
        /// The title of a document as specified by the <c>TITLE</c>element in
        /// the head of the document.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Returns the URI of the page that linked to this page. The value isan
        /// empty string if the user navigated to the page directly (notthrough a
        /// link, but, for example, via a bookmark).
        /// </summary>
        string? Referrer { get; }

        /// <summary>
        /// The domain name of the server that served the document, or a nullstring
        /// if the server cannot be identified by a domain name.
        /// </summary>
        string? Domain { get; }

        /// <summary>The complete URI of the document.</summary>
        string? URL { get; }

        /// <summary>
        /// The element that contains the content for the document. In documentswith
        /// <c>BODY</c> contents, returns the <c>BODY</c>element, and in
        /// frameset documents, this returns the outermost<c>FRAMESET</c>
        /// element.
        /// </summary>
        HTMLElement? Body { get; set; }

        /// <summary>
        /// A collection of all the <c>IMG</c> elements in a document.The
        /// behavior is limited to <c>IMG</c> elements forbackwards
        /// compatibility.
        /// </summary>
        HTMLCollection Images { get; }

        /// <summary>
        /// A collection of all the <c>OBJECT</c> elements that includeapplets
        /// and <c>APPLET</c> (deprecated) elements ina document.
        /// </summary>
        HTMLCollection Applets { get; }

        /// <summary>
        /// A collection of all <c>AREA</c> elements andanchor (<c>A</c>)
        /// elements in a documentwith a value for the <c>href</c> attribute.
        /// </summary>
        HTMLCollection Links { get; }

        /// <summary>A collection of all the forms of a document.</summary>
        HTMLCollection Forms { get; }

        /// <summary>
        /// A collection of all the anchor (<c>A</c>) elements in a document
        /// with a value for the <c>name</c> attribute.Note. For reasons of
        /// backwardscompatibility, the returned set of anchors only contains those
        /// anchors created with the <c>name</c> attribute, not those created
        /// with the <c>id</c> attribute.
        /// </summary>
        HTMLCollection Anchors { get; }

        /// <summary>
        /// The cookies associated with this document. If there are none, thevalue is
        /// an empty string. Otherwise, the value is a string: asemicolon-delimited
        /// list of "name, value" pairs for all the cookiesassociated with the page.
        /// For example, <c>name=value;expires=date</c>.
        /// </summary>
        string? Cookie { get; set; }

        /// <summary>
        /// Note.This method and the ones following allow a user to add to or replace
        /// the structuremodel of a document using strings of unparsed HTML. At the
        /// time of writing alternate methods for providing similar functionality
        /// for both HTML and XML documents were being considered. The following
        /// methodsmay be deprecated at some point in the future in favor of a more
        /// general-purpose mechanism.
        /// <br>Open a document stream for writing. If a document exists in the
        /// target, this method clears it.
        /// </summary>
        void Open();

        /// <summary>
        /// Closes a document stream opened by <c>open()</c>and forces
        /// rendering.
        /// </summary>
        void Close();

        /// <summary>
        /// Write a string of text to a document stream opened by<c>open()</c>.
        /// The text is parsed into the document's structuremodel.
        /// </summary>
        /// <param name="text">
        /// The string to be parsed into some structure in the document
        ///   structuremodel.
        /// </param>
        void Write(string text);

        /// <summary>
        /// Write a string of text followed by a newline character to a document
        /// stream opened by <c>open()</c>. The text is parsed into the
        /// document's structure model.
        /// </summary>
        /// <param name="text">
        /// The string to be parsed into some structure in the document
        ///   structuremodel.
        /// </param>
        void Writeln(string text);

        /// <summary>
        /// Returns the Element whose <c>id</c> is given by elementId. If no
        /// such element exists, returns <c>null</c>. Behavior is not defined
        /// if more than one element has this <c>id</c>.
        /// </summary>
        /// <param name="elementId">The unique <c>id</c> value for an element.</param>
        /// <returns>The matching element.</returns>
        new Element? GetElementById(string elementId);

        /// <summary>
        /// Returns the (possibly empty) collection of elements whose<c>name</c>
        ///  value is given by <c>elementName</c>.
        /// </summary>
        /// <param name="elementName">The <c>name</c> attribute value for an element.</param>
        /// <returns>The matching elements.</returns>
        NodeList GetElementsByName(string elementName);
    }
}
