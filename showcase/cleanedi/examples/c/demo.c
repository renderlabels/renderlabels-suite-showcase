#include <stdio.h>
#include <string.h>
#include "cleanedi.h"

int main(void) {
    const char* edi = "UNA:+.? 'UNB+UNOC:3+4012345000009:14+4098765000001:14+261215:1030+00000001'UNH+1+DESADV:D:96A:UN:EAN005'BGM+351+DESADV-2026-001+9'UNT+3+1'UNZ+1+00000001'";
    printf("CleanEDI v%s\n", cleanedi_version());
    char* parsed = cleanedi_parse_edifact((const uint8_t*)edi, strlen(edi));
    char* contrl = cleanedi_generate_contrl((const uint8_t*)edi, strlen(edi));
    if (parsed) { printf("Parsed JSON: %s\n", parsed); cleanedi_free_string(parsed); }
    if (contrl) { printf("CONTRL Ack: %s\n", contrl); cleanedi_free_string(contrl); }
    return 0;
}
