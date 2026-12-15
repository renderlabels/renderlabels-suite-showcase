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
#define CC_EVT_SERIES_ADDING   1u
#define CC_EVT_SERIES_ADDED    2u
#define CC_EVT_POINT_APPENDED  3u
#define CC_EVT_PROPERTY_CHANGED 4u
#define CC_EVT_BEFORE_RENDER   5u
#define CC_EVT_AFTER_RENDER    6u
#define CC_EVT_AUDIT_COMPLETED 7u

typedef int (*CleanChartsEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

uint64_t cleancharts_chart_new(void);
int cleancharts_chart_close(uint64_t handle);
int cleancharts_chart_set_event_callback(uint64_t handle, CleanChartsEventCallback cb, void* user_data);
int cleancharts_chart_set_property(uint64_t handle, const char* key, const char* value);
char* cleancharts_chart_get_property(uint64_t handle, const char* key);
int cleancharts_chart_add_series(uint64_t handle, const char* name, const char* values_csv);
char* cleancharts_chart_render_svg(uint64_t handle);
char* cleancharts_chart_audit_json(uint64_t handle);

void cleancharts_free_string(char* ptr);

#ifdef __cplusplus
}
#endif
#endif
