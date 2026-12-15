#include <iostream>
#include <string>
#include "cleanedi.h"

int main() {
    std::string edi = "UNA:+.? 'UNB+UNOC:3+4012345000009:14+4098765000001:14+261215:1030+00000001'UNH+1+INVOIC:D:96A:UN'BGM+380+INV-001+9'UNT+3+1'UNZ+1+00000001'";
    char* inv = cleanedi_to_cleaninvoice_json(reinterpret_cast<const uint8_t*>(edi.data()), edi.size());
    if (inv) { std::cout << "CleanInvoice JSON: " << inv << "\n"; cleanedi_free_string(inv); }
    return 0;
}
