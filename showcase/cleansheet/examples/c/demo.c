#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "../../include/cleansheet.h"

static int g_event_count = 0;

static int on_event(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data) {
    (void)handle;
    (void)user_data;
    g_event_count++;
    if (event_type == CS_EVT_CELL_CHANGING && payload_json && strstr(payload_json, "\"a1\":\"Z99\"")) {
        return 1; /* Veto write to Z99 */
    }
    return 0;
}

int main(void) {
    char* ver = cleansheet_version();
    printf("CleanSheet C version: %s\n", ver ? ver : "null");
    if (!ver || strcmp(ver, "1.0.0") != 0) return 1;
    cleansheet_free_str(ver);

    uint64_t h = cleansheet_wb_new();
    if (!h) return 2;
    cleansheet_wb_set_event_callback(h, on_event, NULL);

    cleansheet_wb_set_property(h, "title", "C SDK Report");
    cleansheet_wb_set_property(h, "custom:Owner", "C99");
    char* title = cleansheet_wb_get_property(h, "title");
    if (!title || strcmp(title, "C SDK Report") != 0) return 10;
    cleansheet_free_str(title);

    cleansheet_wb_set_cell(h, 0, "A1", "10");
    cleansheet_wb_set_cell(h, 0, "A2", "32");
    cleansheet_wb_set_cell(h, 0, "A3", "=SUM(A1:A2)");
    cleansheet_wb_set_cell_style_json(h, 0, "A3", "{\"bold\":true,\"number_format\":\"#,##0.00\"}");

    /* Vetoed cell write */
    if (cleansheet_wb_set_cell(h, 0, "Z99", "NOPE") != CLEANSHEET_ERR_CANCELLED) return 11;

    if (cleansheet_wb_recalc(h) != CLEANSHEET_OK) return 3;

    char* val = cleansheet_wb_get_cell(h, 0, "A3");
    printf("C A3 = %s (events=%d)\n", val ? val : "null", g_event_count);
    if (!val || strcmp(val, "42") != 0) return 4;
    cleansheet_free_str(val);

    CsBytes xlsx = {0};
    if (cleansheet_wb_save(h, "xlsx", &xlsx) != CLEANSHEET_OK || xlsx.len < 100) return 5;
    char* rep = cleansheet_validate_json(xlsx.ptr, xlsx.len);
    if (!rep || strstr(rep, "\"valid\":true") == NULL) return 6;
    cleansheet_free_str(rep);

    CsBytes pdf = {0};
    if (cleansheet_wb_render_pdf(h, &pdf) != CLEANSHEET_OK || pdf.len < 100) return 7;
    if (memcmp(pdf.ptr, "%PDF-", 5) != 0) return 8;
    cleansheet_free_bytes(pdf);
    cleansheet_free_bytes(xlsx);
    cleansheet_wb_close(h);
    if (g_event_count < 6) return 12;
    printf("C binding PASS (events=%d)\n", g_event_count);
    return 0;
}
