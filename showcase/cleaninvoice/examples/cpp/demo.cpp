#include <iostream>
#include <fstream>
#include "cleaninvoice.h"

int main() {
    auto preset = cleaninvoice_preset_json("xrechnung_b2g");
    auto pdf = cleaninvoice_generate_zugferd_pdf(preset.data, preset.len, "de");
    std::ofstream("zugferd_invoice.pdf", std::ios::binary).write(reinterpret_cast<const char*>(pdf.data), static_cast<std::streamsize>(pdf.len));
    std::cout << "CleanInvoice C++ wrote zugferd_invoice.pdf (" << pdf.len << " bytes)\n";
    cleaninvoice_free_buffer(pdf);
    cleaninvoice_free_buffer(preset);
    return 0;
}
