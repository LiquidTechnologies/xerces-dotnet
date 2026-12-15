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
// (socket/KeepSocketOpen.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Samples.Socket.Io;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Parsers;

namespace LiquidTechnologies.Samples.Socket
{
    /// <summary>
    /// This sample provides a solution to the problem of 1) sending multiple
    /// XML documents over a single socket connection or 2) sending other types
    /// of data after the XML document without closing the socket connection.
    ///
    /// The first situation is a problem because the XML specification does
    /// not allow a document to contain multiple root elements. Therefore a
    /// document stream must end (or at least appear to end) for the XML
    /// parser to accept it as the end of the document.
    ///
    /// The second situation is a problem because the XML parser buffers the
    /// input stream in specified block sizes for performance reasons. This
    /// could cause the parser to accidentally read additional bytes of data
    /// beyond the end of the document. This actually relates to the first
    /// problem if the documents are encoding in two different international
    /// encodings.
    ///
    /// The solution that this sample introduces wraps both the input and
    /// output stream on both ends of the socket. The stream wrappers
    /// introduce a protocol that allows arbitrary length data to be sent
    /// as separate, localized input streams. While the socket stream
    /// remains open, a separate input stream is created to "wrap" an
    /// incoming document and make it appear as if it were a standalone
    /// input stream.
    ///
    /// To use this sample, enter any number of filenames of XML documents
    /// as parameters to the program. For example:
    /// <pre>
    /// java socket.KeepSocketOpen doc1.xml doc2.xml doc3.xml
    /// </pre>
    ///
    /// This program will create a server and client thread that communicate
    /// on a specified port number on the "localhost" address. When the client
    /// connects to the server, the server sends each XML document specified
    /// on the command line to the client in sequence, wrapping each document
    /// in a WrappedOutputStream. The client uses a WrappedInputStream to
    /// read the data and pass it to the parser.
    ///
    /// <strong>Note:</strong> Do not send any XML documents with associated
    /// grammars to the client. In other words, don't send any documents
    /// that contain a DOCTYPE line that references an external DTD because
    /// the client will not be able to resolve the location of the DTD and
    /// an error will be issued by the client.
    /// </summary>
    /// <seealso cref="socket.io.WrappedInputStream"/>
    /// <seealso cref="socket.io.WrappedOutputStream"/>
    public class KeepSocketOpen
    {
        //
        // MAIN
        //
        /// <summary>Main program entry.</summary>
        public static void Main(string[] argv)
        {

            // constants
            int port = 6789;

            // check args
            if (argv.Length == 0) {
                Console.Out.WriteLine("usage: java socket.KeepSocketOpen file(s)");
                Environment.Exit(1);
            }

            // create server and client
            Server server = new Server(port, argv);
            Client client = new Client("localhost", port);

            // start it running
            new System.Threading.Thread(server.Run).Start(); // PORT: Java new Thread(server).start()
            new System.Threading.Thread(client.Run).Start(); // PORT: Java new Thread(client).start()
        }

        // main(String[])
        
        //
        // Classes
        //
        /// <summary>Server.</summary>
        public sealed class Server : JavaServerSocket, JavaRunnable
        {
            //
            // Data
            //
            /// <summary>Files to send.</summary>
            private string[] fFilenames;

            /// <summary>Verbose mode.</summary>
            private bool fVerbose;

            /// <summary>Buffer.</summary>
            private byte[] fBuffer;

            //
            // Constructors
            //
            /// <summary>
            /// Constructs a server on the specified port and with the given
            /// file list in terse mode.
            /// </summary>
            public Server(int port, string[] filenames) : this(port, filenames, false)
            {
            }

            /// <summary>
            /// Constructs a server on the specified port and with the given
            /// file list and verbosity.
            /// </summary>
            public Server(int port, string[] filenames, bool verbose) : base(port)
            {

                Console.Out.WriteLine("Server: Created.");
                fFilenames = filenames;
                fVerbose = verbose;
                //fBuffer = new byte[1024];
                fBuffer = new byte[4096<<2];
            }

            // <init>(int,String[])
            
            //
            // Runnable methods
            //
            /// <summary>Runs the server.</summary>
            public void Run()
            {

                Console.Out.WriteLine("Server: Running.");
                Random random = new Random(unchecked((int)JavaSystem.CurrentTimeMillis())); // PORT: Java long seed
                try {

                    // accept connection
                    if (fVerbose) Console.Out.WriteLine("Server: Waiting for Client connection...");
                    JavaSocket clientSocket = Accept();
                    Stream clientStream = clientSocket.OutputStream;
                    Console.Out.WriteLine("Server: Client connected.");

                    // send files, one at a time
                    for (int i = 0; i < fFilenames.Length; i++) {

                        // open file
                        string filename = fFilenames[i];
                        Console.Out.WriteLine("Server: Opening file \""+filename+'"');
                        FileStream fileIn = new FileStream(filename, FileMode.Open, FileAccess.Read); // PORT: Java FileInputStream

                        // wrap stream
                        if (fVerbose) Console.Out.WriteLine("Server: Wrapping output stream.");
                        WrappedOutputStream wrappedOut = new WrappedOutputStream(clientStream);

                        // read file, writing to output
                        int total = 0;
                        while (true) {

                            // read random amount
                            //int length = (Math.abs(random.nextInt()) % fBuffer.length) + 1;
                            int length = fBuffer.Length;
                            if (fVerbose) Console.Out.WriteLine("Server: Attempting to read "+length+" byte(s).");
                            int count = fileIn.Read(fBuffer, 0, length);
                            if (count == 0) { // PORT: .NET read returns 0 at end of input (Java: -1)
                                if (fVerbose) Console.Out.WriteLine("Server: EOF.");
                                break;
                            }
                            if (fVerbose) Console.Out.WriteLine("Server: Writing "+count+" byte(s) to wrapped output stream.");
                            wrappedOut.Write(fBuffer, 0, count);
                            total += count;
                        }
                        Console.Out.WriteLine("Server: Wrote "+total+" byte(s) total.");

                        // close stream
                        if (fVerbose) Console.Out.WriteLine("Server: Closing output stream.");
                        wrappedOut.Close();

                        // close file
                        if (fVerbose) Console.Out.WriteLine("Server: Closing file.");
                        fileIn.Close();
                    }

                    // close connection to client
                    if (fVerbose) Console.Out.WriteLine("Server: Closing socket.");
                    clientSocket.Close();

                }
                catch (IOException e) {
                    Console.Out.WriteLine("Server ERROR: "+e.Message);
                }
                Console.Out.WriteLine("Server: Exiting.");
            }

            // run()
        }

        // class Server
        /// <summary>Client.</summary>
        public sealed class Client : DefaultHandler, JavaRunnable
        {
            //
            // Data
            //
            /// <summary>Socket.</summary>
            private JavaSocket fServerSocket;

            /// <summary>Wrapped input stream.</summary>
            private WrappedInputStream fWrappedInputStream;

            /// <summary>Verbose mode.</summary>
            private bool fVerbose;

            /// <summary>Buffer.</summary>
            private byte[] fBuffer;

            /// <summary>Parser.</summary>
            private SAXParser fParser;

            // parse data
            /// <summary>Number of elements.</summary>
            private int fElementCount;

            /// <summary>Number of attributes.</summary>
            private int fAttributeCount;

            /// <summary>Number of ignorable whitespace.</summary>
            private int fIgnorableWhitespaceCount;

            /// <summary>Number of characters.</summary>
            private int fCharactersCount;

            /// <summary>Time at start of parse.</summary>
            private long fTimeBefore;

            //
            // Constructors
            //
            /// <summary>
            /// Constructs a Client that connects to the given port in terse
            /// output mode.
            /// </summary>
            public Client(string address, int port) : this(address, port, false)
            {

                fParser = new SAXParser();
                fParser.ContentHandler = this;
                fParser.ErrorHandler = this;
            }

            /// <summary>
            /// Constructs a Client that connects to the given address:port and
            /// with the specified verbosity.
            /// </summary>
            public Client(string address, int port, bool verbose)
            {
                Console.Out.WriteLine("Client: Created.");
                fServerSocket = new JavaSocket(address, port);
                fVerbose = verbose;
                fBuffer = new byte[1024];
            }

            // <init>(String,int)
            
            //
            // Runnable methods
            //
            /// <summary>Runs the client.</summary>
            public void Run()
            {

                Console.Out.WriteLine("Client: Running.");
                try {
                    // get input stream
                    Stream serverStream = fServerSocket.InputStream;

                    // read files from server
                    while (!JavaThread.Interrupted()) {
                        // wrap input stream
                        if (fVerbose) Console.Out.WriteLine("Client: Wrapping input stream.");
                        fWrappedInputStream = new WrappedInputStream(serverStream);
                        Stream @in = new InputStreamReporter(this, fWrappedInputStream);

                        // parse file
                        if (fVerbose) Console.Out.WriteLine("Client: Parsing XML document.");
                        InputSource source = new InputSource(@in);
                        fParser.Parse(source);
                        fWrappedInputStream = null;

                        // close stream
                        if (fVerbose) Console.Out.WriteLine("Client: Closing input stream.");
                        @in.Close();

                    }

                    // close socket
                    if (fVerbose) Console.Out.WriteLine("Client: Closing socket.");
                    fServerSocket.Close();

                }
                catch (EndOfStreamException) {
                    // server closed connection; ignore
                }
                catch (Exception e) {
                    Console.Out.WriteLine("Client ERROR: "+e.Message);
                }
                Console.Out.WriteLine("Client: Exiting.");
            }

            // run()
            
            //
            // ContentHandler methods
            //
            /// <summary>Start document.</summary>
            public override void StartDocument()
            {
                fElementCount = 0;
                fAttributeCount = 0;
                fIgnorableWhitespaceCount = 0;
                fCharactersCount = 0;
                fTimeBefore = JavaSystem.CurrentTimeMillis();
            }

            // startDocument()
            /// <summary>Start element.</summary>
            public override void StartElement(string uri, string localName, string qName, Attributes atts)
            {
                fElementCount++;
                fAttributeCount += atts != null ? atts.Length : 0;
            }

            // startElement(String,String,String,Attributes)
            /// <summary>Ignorable whitespace.</summary>
            public override void IgnorableWhitespace(char[] ch, int start, int length)
            {
                fIgnorableWhitespaceCount += length;
            }

            // ignorableWhitespace(char[],int,int)
            /// <summary>Characters.</summary>
            public override void Characters(char[] ch, int start, int length)
            {
                fCharactersCount += length;
            }

            // characters(char[],int,int)
            /// <summary>End document.</summary>
            public override void EndDocument()
            {
                long timeAfter = JavaSystem.CurrentTimeMillis();
                Console.Out.Write("Client: ");
                Console.Out.Write(timeAfter - fTimeBefore);
                Console.Out.Write(" ms (");
                Console.Out.Write(fElementCount);
                Console.Out.Write(" elems, ");
                Console.Out.Write(fAttributeCount);
                Console.Out.Write(" attrs, ");
                Console.Out.Write(fIgnorableWhitespaceCount);
                Console.Out.Write(" spaces, ");
                Console.Out.Write(fCharactersCount);
                Console.Out.Write(" chars)");
                Console.Out.WriteLine();
            }

            // endDocument()
            
            //
            // ErrorHandler methods
            //
            /// <summary>Warning.</summary>
            public override void Warning(SAXParseException e)
            {
                Console.Out.WriteLine("Client: [warning] "+e.Message);
            }

            // warning(SAXParseException)
            /// <summary>Error.</summary>
            public override void Error(SAXParseException e)
            {
                Console.Out.WriteLine("Client: [error] "+e.Message);
            }

            // error(SAXParseException)
            /// <summary>Fatal error.</summary>
            public override void FatalError(SAXParseException e)
            {
                Console.Out.WriteLine("Client: [fatal error] "+e.Message);
                // on fatal error, skip to end of stream and end parse
                try {
                    fWrappedInputStream.Close();
                }
                catch (IOException) {
                    // ignore
                }
                throw e;
            }

            // fatalError(SAXParseException)
            
            //
            // Classes
            //
            /// <summary>
            /// This class reports the actual number of bytes read at the
            /// end of "stream".
            /// </summary>
            // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
            internal class InputStreamReporter : JavaFilterInputStream
            {
                private readonly Client outer;

                //
                // Data
                //
                /// <summary>Total bytes read.</summary>
                private long fTotal;

                //
                // Constructors
                //
                /// <summary>Constructs a reporter from the specified input stream.</summary>
                public InputStreamReporter(Client outer, Stream stream) : base(stream)
                {
                    this.outer = outer;
                }

                // <init>(InputStream)
                
                //
                // InputStream methods
                //
                /// <summary>Reads a single byte.</summary>
                public override int ReadByte()
                {
                    int b = base.@in.ReadByte();
                    if (b == -1) {
                        Console.Out.WriteLine("Client: Read "+fTotal+" byte(s) total.");
                        return -1;
                    }
                    fTotal++;
                    return b;
                }

                // read():int
                /// <summary>Reads a block of bytes.</summary>
                public override int Read(byte[] b, int offset, int length)
                {
                    int count = base.@in.Read(b, offset, length);
                    if (count == 0 && length != 0) { // PORT: .NET read returns 0 at end of input (Java: -1)
                        Console.Out.WriteLine("Client: Read "+fTotal+" byte(s) total.");
                        return 0; // PORT: .NET signals end of input with 0 (Java: -1)
                    }
                    fTotal += count;
                    if (outer.fVerbose) Console.Out.WriteLine("Client: Actually read "+count+" byte(s).");
                    return count;
                }

                // read(byte[],int,int):int
            }

            // class InputStreamReporter
        }

        // class Client
    }
}
