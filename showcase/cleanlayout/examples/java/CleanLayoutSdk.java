public final class CleanLayoutSdk implements AutoCloseable {
    static { System.loadLibrary("cleanlayout_jni"); }
    private static native String nativeSelfTest();
    @Override public void close() {}
    public static void main(String[] args) {
        String res = nativeSelfTest();
        if (!res.startsWith("JAVA_OK")) throw new RuntimeException("Failed: " + res);
        System.out.println("CleanLayout Java JNI OO PASS (" + res + ")");
    }
}
