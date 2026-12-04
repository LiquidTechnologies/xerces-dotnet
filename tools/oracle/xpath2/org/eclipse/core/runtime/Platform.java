/*
 * Stand-in for the Eclipse Platform, so the xpath20 tests run outside Eclipse (tools/oracle/xpath2).
 * getBundle(name) returns a Bundle over the folder named by the system property
 * "xpath2.bundle.<name>", or null when the property is not set (as when the bundle is missing).
 */
package org.eclipse.core.runtime;

import java.io.File;

import org.osgi.framework.Bundle;

public final class Platform {
    private Platform() {
    }

    public static Bundle getBundle(String name) {
        String dir = System.getProperty("xpath2.bundle." + name);
        return dir == null ? null : new Bundle(new File(dir));
    }
}
