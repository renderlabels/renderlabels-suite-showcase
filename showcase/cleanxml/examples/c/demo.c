#include <stdio.h>
#include <string.h>
#include "cleanxml.h"

int main(void) {
    const char* xml = "<order id=\"ORD-2026\"><item sku=\"SDK-01\" price=\"990.00\"/></order>";
    const char* expr = "//item/@price";
    char* xp = cleanxml_xpath_json((const uint8_t*)xml, strlen(xml), (const uint8_t*)expr, strlen(expr), 31);
    char* c14n = cleanxml_c14n_json((const uint8_t*)xml, strlen(xml), CLEANXML_EXC_C14N_10, "");
    if (xp) { printf("XPath 3.1: %s\n", xp); cleanxml_free_string(xp); }
    if (c14n) { printf("Exclusive C14N: %s\n", c14n); cleanxml_free_string(c14n); }
    return 0;
}
