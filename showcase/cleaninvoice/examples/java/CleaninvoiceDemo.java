import java.nio.file.Files;
import java.nio.file.Path;

/**
 * CleanInvoice — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class CleaninvoiceDemo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "cleaninvoice_ffi");
        System.out.println("CleanInvoice Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: cleaninvoice_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
