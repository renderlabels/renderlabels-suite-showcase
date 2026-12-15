#include <stdio.h>
#include "cleaninvoice.h"

int main(void) {
    printf("CleanInvoice Engine v%s\n", cleaninvoice_version());
    printf("IBAN DE89370400440532013000 valid=%d | Leitweg-ID 991-12345-67 valid=%d\n",
           cleaninvoice_validate_iban("DE89370400440532013000"),
           cleaninvoice_validate_leitweg_id("991-12345-67"));

    CleanInvoiceBuffer preset = cleaninvoice_preset_json("xrechnung_b2g");
    if (preset.data && preset.len > 0) {
        CleanInvoiceBuffer val = cleaninvoice_validate_json(preset.data, preset.len);
        printf("EN 16931 / XRechnung 3.0 Validation: %.*s\n", (int)val.len, (const char*)val.data);
        CleanInvoiceBuffer pdf = cleaninvoice_generate_zugferd_pdf(preset.data, preset.len, "de");
        printf("Generated ZUGFeRD 2.x PDF/A-3b: %zu bytes\n", pdf.len);
        CleanInvoiceBuffer datev = cleaninvoice_export_datev_csv(preset.data, preset.len);
        printf("DATEV CSV bytes: %zu\n", datev.len);
        cleaninvoice_free_buffer(datev);
        cleaninvoice_free_buffer(pdf);
        cleaninvoice_free_buffer(val);
        cleaninvoice_free_buffer(preset);
    }
    return 0;
}
