"""Phase 3 hand fixes: java.io.File / URL / InputStreamReader code in XMLEntityManager, and narrowing spots."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

edit(R + r'Impl\XMLEntityManager.cs', [
    # (File.separatorChar: mapped by the converter since Phase 5, patch_calls5.py)
    # createOutputStream: java.io.File / FileOutputStream
    ('''                FileInfo file = new FileInfo(GetPathWithoutEscapes(url.Path));
                if (!file.Exists()) {
                    FileInfo parent = file.GetParentFile();
                    if (parent != null && !parent.Exists()) {
                        parent.Mkdirs();
                    }
                }
                @out = new FileOutputStream(file);''',
     '''                FileInfo file = new FileInfo(GetPathWithoutEscapes(url.GetPath()));
                if (!file.Exists) {
                    // PORT: Java File.getParentFile()/mkdirs()
                    DirectoryInfo parent = file.Directory;
                    if (parent != null && !parent.Exists) {
                        parent.Create();
                    }
                }
                // PORT: Java FileOutputStream (creates or truncates)
                @out = new FileStream(file.FullName, FileMode.Create, FileAccess.Write);'''),
    # createReader: InputStreamReader on a Java charset name; .NET knows the IANA name
    ('''            return new InputStreamReader(inputStream, javaEncoding);''',
     '''            // PORT: Java InputStreamReader(inputStream, javaEncoding); .NET encodings are looked up by IANA name
            return JavaCharset.NewInputStreamReader(inputStream, ENCODING);'''),
    # RewindableInputStream.skip(long): fOffset is an int, n <= bytesLeft
    ('''                 if (n <= bytesLeft) {
                     fOffset += n;''',
     '''                 if (n <= bytesLeft) {
                     fOffset += (int) n;'''),
])

# CMStateSet.setBit: Java compound assignment narrows to byte implicitly
edit(R + r'Impl\Dtd\Models\CMStateSet.cs', [
    ('''                fByteArray[ofs] &= ~mask;
                fByteArray[ofs] |= mask;''',
     '''                fByteArray[ofs] = (sbyte) (fByteArray[ofs] & ~mask);
                fByteArray[ofs] = (sbyte) (fByteArray[ofs] | mask);'''),
])

# DTDGrammar.endDTD: Java passes ArrayList<String> to setPossibleRoots(ArrayList)
edit(R + r'Impl\Dtd\DTDGrammar.cs', [
    ('''                List<string> elements = new(size);''',
     '''                ArrayList elements = new ArrayList(size); // PORT: Java ArrayList<String>; setPossibleRoots takes the raw list'''),
])
