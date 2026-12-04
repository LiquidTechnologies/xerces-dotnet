/*
 * Stand-in for the OSGi Bundle, so the xpath20 tests run outside Eclipse (tools/oracle/xpath2).
 * Only getEntry is used by the tests: it resolves a bundle path under a folder on disk and, like
 * OSGi, returns null when there is no such entry.
 */
package org.osgi.framework;

import java.io.File;
import java.net.MalformedURLException;
import java.net.URL;

public class Bundle {
    private final File root;

    public Bundle(File root) {
        this.root = root;
    }

    public URL getEntry(String path) {
        File f = new File(root, path.startsWith("/") ? path.substring(1) : path);
        if (!f.exists()) {
            return null;
        }
        try {
            return f.toURI().toURL();
        } catch (MalformedURLException e) {
            throw new RuntimeException(e);
        }
    }
}
