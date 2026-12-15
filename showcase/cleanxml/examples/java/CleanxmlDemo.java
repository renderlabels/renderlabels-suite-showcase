import java.nio.file.Files;
import java.nio.file.Path;

/**
 * CleanXML — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class CleanxmlDemo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "cleanxml_ffi");
        System.out.println("CleanXML Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: cleanxml_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
