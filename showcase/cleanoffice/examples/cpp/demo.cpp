#include <iostream>
#include "cleanoffice.h"

int main() {
    CoBytes docx = cleanoffice_create_demo_docx();
    CoBytes pdfua = cleanoffice_render_pdf(docx.ptr, docx.len, 2);
    std::cout << "CleanOffice C++ Tagged PDF/UA-1: " << pdfua.len << " bytes\n";
    cleanoffice_free_bytes(pdfua);
    cleanoffice_free_bytes(docx);
    return 0;
}
