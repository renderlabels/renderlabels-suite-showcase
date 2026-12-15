import java.nio.file.Files;
import java.nio.file.Path;

/**
 * CleanOffice — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class CleanofficeDemo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "cleanoffice_ffi");
        System.out.println("CleanOffice Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: cleanoffice_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
