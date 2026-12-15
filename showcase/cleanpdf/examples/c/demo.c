#include <stdio.h>
#include <string.h>
#include "cleanpdf.h"

int main(void) {
    printf("CleanPDF Engine v%s\n", cleanpdf_version());
    CleanPdfBuilder* b = cleanpdf_builder_new();
    cleanpdf_builder_set_metadata(b, "Archival Dossier 2026", "RenderLabels Demo", "CleanPDF 1.0");
    cleanpdf_builder_add_page(b, 595.28, 841.89); /* A4 */
    cleanpdf_builder_fill_rect(b, 0, 40, 760, 515, 42, 0.06, 0.46, 0.43);
    cleanpdf_builder_draw_text(b, 0, "Helvetica-Bold", 18.0, 56, 775, 1.0, 1.0, 1.0, "ISO 32000-2 PDF 2.0 ARCHIVE");
    cleanpdf_builder_draw_text(b, 0, "Helvetica", 11.0, 56, 720, 0.1, 0.1, 0.1, "Encrypted with BSI TR-02102-1 AES-256 R6.");
    cleanpdf_builder_set_encrypt_r6(b, "demo-user-2026", "demo-owner-2026");

    CleanPdfBuffer pdf = cleanpdf_builder_build(b, 1);
    printf("Built encrypted PDF 2.0: %zu bytes\n", pdf.len);
    cleanpdf_free_buffer(pdf);
    cleanpdf_builder_free(b);
    return 0;
}
