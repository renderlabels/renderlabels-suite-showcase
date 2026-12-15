#include <stdio.h>
#include "cleansheet.h"

int main(void) {
    uint64_t wb = cleansheet_wb_new();
    cleansheet_wb_set_cell(wb, 0, "A1", "Quarter");
    cleansheet_wb_set_cell(wb, 0, "B1", "Revenue");
    cleansheet_wb_set_cell(wb, 0, "B2", "420000");
    cleansheet_wb_set_cell(wb, 0, "B3", "485000");
    cleansheet_wb_set_cell(wb, 0, "B4", "=SUM(B2:B3)");
    cleansheet_wb_recalc(wb);

    char* total = cleansheet_wb_get_cell(wb, 0, "B4");
    if (total) { printf("Evaluated =SUM(B2:B3): %s\n", total); cleansheet_free_str(total); }

    CsBytes xlsx = {NULL, 0};
    if (cleansheet_wb_save(wb, "xlsx", &xlsx) == CLEANSHEET_OK) {
        printf("Saved XLSX workbook: %zu bytes\n", xlsx.len);
        cleansheet_free_bytes(xlsx);
    }
    cleansheet_wb_close(wb);
    return 0;
}
