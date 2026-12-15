import java.nio.file.Files;
import java.nio.file.Path;

/**
 * CleanSheet — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class CleansheetDemo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "cleansheet_ffi");
        System.out.println("CleanSheet Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: cleansheet_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
