import java.nio.file.Files;
import java.nio.file.Path;

/**
 * CleanLayout — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class CleanlayoutDemo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "cleanlayout_ffi");
        System.out.println("CleanLayout Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: cl_api_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
