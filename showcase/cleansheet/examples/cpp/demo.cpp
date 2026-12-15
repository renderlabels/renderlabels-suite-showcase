#include <iostream>
#include "cleansheet.h"

int main() {
    uint64_t wb = cleansheet_wb_new();
    cleansheet_wb_set_cell(wb, 0, "A1", "100");
    cleansheet_wb_set_cell(wb, 0, "A2", "250");
    cleansheet_wb_set_cell(wb, 0, "A3", "=AVERAGE(A1:A2)");
    cleansheet_wb_recalc(wb);
    if (char* v = cleansheet_wb_get_cell(wb, 0, "A3")) {
        std::cout << "CleanSheet C++ =AVERAGE(A1:A2) => " << v << "\n";
        cleansheet_free_str(v);
    }
    cleansheet_wb_close(wb);
    return 0;
}
