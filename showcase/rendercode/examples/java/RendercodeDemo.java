import java.nio.file.Files;
import java.nio.file.Path;

/**
 * RenderCode — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class RendercodeDemo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "rendercode");
        System.out.println("RenderCode Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: rendercode_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
