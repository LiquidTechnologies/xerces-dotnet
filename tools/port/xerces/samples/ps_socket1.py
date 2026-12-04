"""socket samples hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep

# Java byte[] buffers (the converter maps byte to sbyte); .NET streams write byte[]
edit(S + r'Socket\Io\WrappedOutputStream.cs', [
    ('protected internal sbyte[] fBuffer;', 'protected internal byte[] fBuffer;'),
    ('fBuffer = new sbyte[bufferSize];', 'fBuffer = new byte[bufferSize];'),
    ('fBuffer[fPosition++] = (sbyte)b;', 'fBuffer[fPosition++] = (byte)b;'),
    ('public override void Write(sbyte[] b, int offset, int length)',
     'public override void Write(byte[] b, int offset, int length)'),
])

# bulk read: .NET returns 0 at the end of input (Java: -1); a zero-length request also returns 0
EOF_CHECK = ('            if (count == -1) {\n                // NOTE: This condition',
             '            if (count == 0 && length != 0) { // PORT: .NET read returns 0 at end of input (Java: -1)\n                // NOTE: This condition')
edit(S + r'Socket\Io\WrappedInputStream.cs', [EOF_CHECK])

edit(S + r'Socket\KeepSocketOpen.cs', [
    # Java threads running Runnables
    ('new JavaThread(server).Start();', 'new System.Threading.Thread(server.Run).Start(); // PORT: Java new Thread(server).start()'),
    ('new JavaThread(client).Start();', 'new System.Threading.Thread(client.Run).Start(); // PORT: Java new Thread(client).start()'),
    ('private sbyte[] fBuffer;', 'private byte[] fBuffer;', 'all'),
    ('fBuffer = new sbyte[4096<<2];', 'fBuffer = new byte[4096<<2];'),
    ('fBuffer = new sbyte[1024];', 'fBuffer = new byte[1024];'),
    # System.Random takes an int seed
    ('Random random = new Random(JavaSystem.CurrentTimeMillis());',
     'Random random = new Random(unchecked((int)JavaSystem.CurrentTimeMillis())); // PORT: Java long seed'),
    ('FileInputStream fileIn = new FileInputStream(filename);',
     'FileStream fileIn = new FileStream(filename, FileMode.Open, FileAccess.Read); // PORT: Java FileInputStream'),
    ('''                            int count = fileIn.Read(fBuffer, 0, length);
                            if (count == -1) {''',
     '''                            int count = fileIn.Read(fBuffer, 0, length);
                            if (count == 0) { // PORT: .NET read returns 0 at end of input (Java: -1)'''),
    ('''                    int count = base.@in.Read(b, offset, length);
                    if (count == -1) {''',
     '''                    int count = base.@in.Read(b, offset, length);
                    if (count == 0 && length != 0) { // PORT: .NET read returns 0 at end of input (Java: -1)'''),
])

edit(S + r'Socket\DelayedInput.cs', [
    ('private Random fRandom = new Random(JavaSystem.CurrentTimeMillis());',
     'private Random fRandom = new Random(unchecked((int)JavaSystem.CurrentTimeMillis())); // PORT: Java long seed'),
    ('JavaThread.Sleep(Math.Abs(fRandom.Next()) % 2000);',
     'System.Threading.Thread.Sleep(Math.Abs(fRandom.Next()) % 2000);'),
    ('private void PrintBuffer(sbyte[] buffer, int offset, int length)',
     'private void PrintBuffer(byte[] buffer, int offset, int length)'),
    ('Stream stream = new DelayedInputStream(new FileInputStream(arg));',
     'Stream stream = new DelayedInputStream(new FileStream(arg, FileMode.Open, FileAccess.Read)); // PORT: Java FileInputStream'),
])
