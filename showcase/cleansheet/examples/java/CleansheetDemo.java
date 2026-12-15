public class CleanSheetDemo {
    static {
        System.loadLibrary("cleansheet_jni");
    }

    public static native String engineVersion();
    public static native long wbNew();
    public static native int wbSetProperty(long h, String key, String val);
    public static native String wbGetProperty(long h, String key);
    public static native int wbSetCell(long h, int sheet, String a1, String val);
    public static native int wbSetStyleJson(long h, int sheet, String rangeA1, String styleJson);
    public static native int wbRecalc(long h);
    public static native String wbGetCell(long h, int sheet, String a1);
    public static native int wbClose(long h);

    public static void main(String[] args) {
        String ver = engineVersion();
        if (!"1.0.0".equals(ver)) throw new RuntimeException("bad ver " + ver);
        long h = wbNew();
        wbSetProperty(h, "title", "Java JNI Report");
        String title = wbGetProperty(h, "title");
        if (!"Java JNI Report".equals(title)) throw new RuntimeException("bad title " + title);
        wbSetCell(h, 0, "A1", "11");
        wbSetCell(h, 0, "A2", "=A1*5");
        wbSetStyleJson(h, 0, "A2", "{\"bold\":true,\"number_format\":\"#,##0.00\"}");
        wbRecalc(h);
        String a2 = wbGetCell(h, 0, "A2");
        wbClose(h);
        if (!"55".equals(a2)) throw new RuntimeException("bad A2 " + a2);
        System.out.println("Java JNI OO PASS (version=" + ver + ", title=" + title + ", A2=" + a2 + ")");
    }
}
