import java.nio.file.Files;
import java.nio.file.Path;

/**
 * RenderLabels ZPL 2.0 — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class RenderlabelsZpl20Demo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "ZPL-Render");
        System.out.println("RenderLabels ZPL 2.0 Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: rl_zpl_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
