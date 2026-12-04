/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System.IO;
using System.Net;
using System.Net.Sockets;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>Java <c>java.lang.Runnable</c>: run it on a thread with <c>new Thread(r.Run).Start()</c>.</summary>
    public interface JavaRunnable
    {
        /// <summary>Java <c>run()</c>.</summary>
        void Run();
    }

    /// <summary>The parts of Java <c>java.net.Socket</c> the samples use, over a <see cref="TcpClient"/>.</summary>
    public class JavaSocket
    {
        private readonly TcpClient client;

        /// <summary>Java <c>new Socket(host, port)</c>: connects to the host.</summary>
        public JavaSocket(string host, int port)
        {
            try
            {
                client = new TcpClient(host, port);
            }
            catch (SocketException e)
            {
                throw new IOException(e.Message, e);
            }
        }

        internal JavaSocket(TcpClient client)
        {
            this.client = client;
        }

        /// <summary>Java <c>getInputStream()</c>.</summary>
        public Stream InputStream => client.GetStream();

        /// <summary>Java <c>getOutputStream()</c>.</summary>
        public Stream OutputStream => client.GetStream();

        /// <summary>Java <c>close()</c>.</summary>
        public void Close()
        {
            client.Close();
        }
    }

    /// <summary>
    /// The parts of Java <c>java.net.ServerSocket</c> the samples use, over a <see cref="TcpListener"/>.
    /// As in Java, <c>new ServerSocket(port)</c> listens on every local address.
    /// </summary>
    public class JavaServerSocket
    {
        private readonly TcpListener listener;

        /// <summary>Java <c>new ServerSocket(port)</c>: binds and listens.</summary>
        public JavaServerSocket(int port)
        {
            listener = new TcpListener(IPAddress.Any, port);
            try
            {
                listener.Start();
            }
            catch (SocketException e)
            {
                throw new IOException(e.Message, e);
            }
        }

        /// <summary>Java <c>accept()</c>: waits for a connection.</summary>
        public JavaSocket Accept()
        {
            return new JavaSocket(listener.AcceptTcpClient());
        }

        /// <summary>Java <c>close()</c>.</summary>
        public void Close()
        {
            listener.Stop();
        }
    }
}
