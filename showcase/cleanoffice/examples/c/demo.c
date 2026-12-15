#include <stdio.h>
#include "cleanoffice.h"

int main(void) {
    CoBytes docx = cleanoffice_create_demo_docx();
    if (docx.status == 0 && docx.ptr) {
        CoBytes merged = cleanoffice_mail_merge_json(docx.ptr, docx.len, "{\"customer\":\"Demo GmbH\",\"amount\":\"2,990 EUR\"}", "docx");
        CoBytes pdfua = cleanoffice_render_pdf(merged.ptr, merged.len, 2); /* 2 = Tagged PDF/UA-1 */
        printf("CleanOffice Mail-Merge DOCX (%zu B) -> Tagged PDF/UA-1 (%zu B)\n", merged.len, pdfua.len);
        cleanoffice_free_bytes(pdfua);
        cleanoffice_free_bytes(merged);
        cleanoffice_free_bytes(docx);
    }
    return 0;
}
