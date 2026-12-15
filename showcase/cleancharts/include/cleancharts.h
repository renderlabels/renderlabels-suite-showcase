/* CleanCharts 1.0 Stable C ABI Header — Zero External Dependencies */
#ifndef CLEANCHARTS_H
#define CLEANCHARTS_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

const char* cleancharts_abi_version(void);
char* cleancharts_render_svg(const char* spec_json);
char* cleancharts_render_html(const char* spec_json);
char* cleancharts_render_csv_svg(
    const char* csv_text,
    const char* chart_type,
    const char* title,
    const char* theme,
    const char* agg
);
char* cleancharts_analyze_csv_json(const char* csv_text);
char* cleancharts_audit_json(const char* spec_json);
char* cleancharts_autofix_json(const char* spec_json);
int cleancharts_set_license_key(const char* key);
char* cleancharts_license_status_json(void);
int cleancharts_render_binary(
    const char* spec_json,
    const char* format,
    uint8_t* out_buf,
    size_t out_cap
);
void cleancharts_free_string(char* ptr);

#ifdef __cplusplus
}
#endif
#endif
