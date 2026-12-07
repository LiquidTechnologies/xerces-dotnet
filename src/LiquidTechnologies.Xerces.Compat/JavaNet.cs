/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Net;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.net.URL</c> methods on <see cref="Uri"/> (Java <c>URL</c> maps to <see cref="Uri"/>).
    /// </summary>
    public static class JavaUrl
    {
        /// <summary>
        /// Java <c>new URL(spec)</c>: an absolute URI. A string .NET cannot parse as one (a relative
        /// reference, no scheme) throws <see cref="MalformedURLException"/>, an <see cref="IOException"/>
        /// as in Java, rather than <see cref="UriFormatException"/>.
        /// </summary>
        /// <exception cref="MalformedURLException">if <paramref name="spec"/> is not an absolute URI.</exception>
        public static Uri NewUrl(string spec)
        {
            if (spec == null)
            {
                throw new MalformedURLException("null");
            }
            try
            {
                return new Uri(spec, UriKind.Absolute);
            }
            catch (UriFormatException e)
            {
                throw new MalformedURLException("no protocol: " + spec, e);
            }
        }

        /// <summary>Java <c>URL.openConnection()</c>: an <see cref="HttpURLConnection"/> for http(s), otherwise a <see cref="URLConnection"/>.</summary>
        public static URLConnection OpenConnection(this Uri url)
        {
            if (url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps)
            {
                return new HttpURLConnection(url);
            }
            return new URLConnection(url);
        }

        /// <summary>Java <c>URL.openStream()</c>: <c>openConnection().getInputStream()</c>.</summary>
        /// <exception cref="IOException">if the resource cannot be opened.</exception>
        public static Stream OpenStream(this Uri url)
        {
            return OpenConnection(url).InputStream;
        }

        /// <summary>Java <c>URL.getProtocol()</c>: the scheme.</summary>
        public static string GetProtocol(this Uri url)
        {
            return url.Scheme;
        }

        /// <summary>Java <c>URL.getPath()</c>: the path, still escaped.</summary>
        public static string GetPath(this Uri url)
        {
            return url.AbsolutePath;
        }

        /// <summary>Java <c>URL.getFile()</c>: the path and the query, still escaped.</summary>
        public static string GetFile(this Uri url)
        {
            return url.PathAndQuery;
        }
    }

    /// <summary>
    /// Java <c>java.net.URLConnection</c>, on <see cref="WebRequest"/>. The request is made when
    /// <see cref="InputStream"/> or <see cref="OutputStream"/> is first read.
    /// </summary>
    public class URLConnection
    {
        private Uri url;
        private WebRequest? request;
        private Stream? input;
        private string? contentType;

        /// <summary>A connection to the given URL (Java <c>URL.openConnection()</c>).</summary>
        public URLConnection(Uri url)
        {
            this.url = url ?? throw new ArgumentNullException(nameof(url));
        }

        /// <summary>Java <c>getURL()</c>: the URL, which after reading the input is the one a redirect led to.</summary>
        public virtual Uri URL
        {
            get { return url; }
        }

        /// <summary>Java <c>setDoInput</c>: kept for the API; input is always allowed.</summary>
        public virtual void SetDoInput(bool doinput)
        {
        }

        /// <summary>Java <c>setDoOutput</c>: kept for the API; output is allowed when <see cref="OutputStream"/> is read.</summary>
        public virtual void SetDoOutput(bool dooutput)
        {
        }

        /// <summary>Java <c>setUseCaches</c>.</summary>
        public virtual void SetUseCaches(bool usecaches)
        {
            if (!usecaches)
            {
                Request.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.BypassCache);
            }
        }

        /// <summary>The underlying request, created on first use.</summary>
        protected WebRequest Request
        {
            get
            {
                if (request == null)
                {
                    try
                    {
                        request = WebRequest.Create(url);
                    }
                    catch (NotSupportedException e)
                    {
                        // Java: new URL(...) throws MalformedURLException (an IOException)
                        throw new IOException("unknown protocol: " + url.Scheme, e);
                    }
                }
                return request;
            }
        }

        /// <summary>
        /// Java <c>getInputStream()</c>: opens a <c>file:</c> URL as a file, otherwise makes the request
        /// and returns the response body.
        /// </summary>
        /// <exception cref="IOException">if the file cannot be opened or the request fails
        /// (<see cref="FileNotFoundException"/> for a missing file, as in Java).</exception>
        public virtual Stream InputStream
        {
            get
            {
                if (input == null && url.IsFile)
                {
                    string path = url.LocalPath;
                    if (Directory.Exists(path))
                    {
                        // Java FileURLConnection: a directory reads as its sorted file names, one per line
                        var names = new System.Collections.Generic.List<string>();
                        foreach (string entry in Directory.GetFileSystemEntries(path))
                        {
                            names.Add(Path.GetFileName(entry));
                        }
                        names.Sort(StringComparer.Ordinal);
                        var listing = new System.Text.StringBuilder();
                        foreach (string name in names)
                        {
                            listing.Append(name).Append('\n');
                        }
                        input = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(listing.ToString()));
                    }
                    else
                    {
                        try
                        {
                            // Java FileURLConnection: a missing file is a FileNotFoundException
                            input = new FileStream(path, FileMode.Open, FileAccess.Read);
                        }
                        catch (UnauthorizedAccessException e)
                        {
                            // Java: FileNotFoundException "(Access is denied)", an IOException
                            throw new FileNotFoundException(path + " (Access is denied)", path, e);
                        }
                    }
                }
                if (input == null)
                {
                    WebResponse response;
                    try
                    {
                        response = Request.GetResponse();
                    }
                    catch (WebException e)
                    {
                        throw new IOException(e.Message, e);
                    }
                    url = response.ResponseUri ?? url;
                    contentType = response.ContentType;
                    input = response.GetResponseStream();
                }
                return input;
            }
        }

        /// <summary>
        /// Java <c>getContentType()</c>. For a <c>file:</c> URL it is guessed from the file name, as
        /// Java's file connection does (<c>application/xml</c> for .xml, <c>text/plain</c> for .txt,
        /// <c>content/unknown</c> when not known); otherwise it is the response's Content-Type header
        /// (the request is made if it has not been), or null.
        /// </summary>
        public virtual string? ContentType
        {
            get
            {
                if (url.IsFile)
                {
                    return GuessContentTypeFromName(url.LocalPath);
                }
                if (input == null)
                {
                    try
                    {
                        _ = InputStream;
                    }
                    catch (IOException)
                    {
                        return null;
                    }
                }
                return string.IsNullOrEmpty(contentType) ? null : contentType;
            }
        }

        /// <summary>
        /// The content type for a file name, from the extension (a subset of the JDK's
        /// <c>content-types.properties</c>); <c>content/unknown</c> when not known.
        /// </summary>
        public static string GuessContentTypeFromName(string fname)
        {
            if (Directory.Exists(fname))
            {
                return "text/plain"; // Java lists a directory as text
            }
            string ext = Path.GetExtension(fname ?? string.Empty).TrimStart('.').ToLowerInvariant();
            switch (ext)
            {
                case "xml": return "application/xml";
                case "txt": case "text": case "java": case "c": case "cc": case "c++": case "h": case "pl": return "text/plain";
                case "htm": case "html": return "text/html";
                case "css": return "text/css";
                case "js": return "text/javascript";
                case "json": return "application/json";
                case "gif": return "image/gif";
                case "jpg": case "jpeg": case "jpe": return "image/jpeg";
                case "png": return "image/png";
                case "pdf": return "application/pdf";
                case "zip": return "application/zip";
                default: return "content/unknown";
            }
        }

        /// <summary>
        /// Java <c>getOutputStream()</c>: the request body. The request is sent when the stream is closed.
        /// </summary>
        /// <exception cref="IOException">if the request fails.</exception>
        public virtual Stream OutputStream
        {
            get
            {
                try
                {
                    return new RequestStream(Request);
                }
                catch (WebException e)
                {
                    throw new IOException(e.Message, e);
                }
            }
        }

        /// <summary>The request body; closing it completes the request (Java sends it on close too).</summary>
        private sealed class RequestStream : Stream
        {
            private readonly WebRequest request;
            private readonly Stream body;
            private bool closed;

            internal RequestStream(WebRequest request)
            {
                this.request = request;
                body = request.GetRequestStream();
            }

            public override bool CanRead => false;

            public override bool CanSeek => false;

            public override bool CanWrite => true;

            public override long Length => throw new NotSupportedException();

            public override long Position
            {
                get => throw new NotSupportedException();
                set => throw new NotSupportedException();
            }

            public override void Flush()
            {
                body.Flush();
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                throw new NotSupportedException();
            }

            public override long Seek(long offset, SeekOrigin origin)
            {
                throw new NotSupportedException();
            }

            public override void SetLength(long value)
            {
                throw new NotSupportedException();
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                body.Write(buffer, offset, count);
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing && !closed)
                {
                    closed = true;
                    body.Dispose();
                    try
                    {
                        request.GetResponse().Dispose();
                    }
                    catch (WebException e)
                    {
                        throw new IOException(e.Message, e);
                    }
                }
                base.Dispose(disposing);
            }
        }
    }

    /// <summary>Java <c>java.net.HttpURLConnection</c>, on <see cref="HttpWebRequest"/>.</summary>
    public class HttpURLConnection : URLConnection
    {
        /// <summary>A connection to the given http(s) URL.</summary>
        public HttpURLConnection(Uri url)
            : base(url)
        {
        }

        private HttpWebRequest HttpRequest
        {
            get { return (HttpWebRequest)Request; }
        }

        /// <summary>Java <c>setRequestProperty</c>: sets a request header.</summary>
        public virtual void SetRequestProperty(string key, string value)
        {
            HttpRequest.Headers[key] = value;
        }

        /// <summary>Java <c>setInstanceFollowRedirects</c>.</summary>
        public virtual void SetInstanceFollowRedirects(bool followRedirects)
        {
            HttpRequest.AllowAutoRedirect = followRedirects;
        }

        /// <summary>Java <c>setRequestMethod</c>.</summary>
        public virtual void SetRequestMethod(string method)
        {
            HttpRequest.Method = method;
        }
    }
}
