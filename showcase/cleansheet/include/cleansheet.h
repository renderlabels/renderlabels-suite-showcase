#ifndef CLEANSHEET_H
#define CLEANSHEET_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

#define CLEANSHEET_OK 0
#define CLEANSHEET_ERR_INVALID_ARG 1
#define CLEANSHEET_ERR_PARSE 2
#define CLEANSHEET_ERR_HANDLE 3
#define CLEANSHEET_ERR_CANCELLED 4
#define CLEANSHEET_ERR_VALIDATION 5
#define CLEANSHEET_ERR_PANIC -1

/* Native Event Type IDs */
#define CS_EVT_CELL_CHANGING      1u
#define CS_EVT_CELL_CHANGED       2u
#define CS_EVT_STYLE_CHANGED      3u
#define CS_EVT_SHEET_ADDED        4u
#define CS_EVT_SHEET_RENAMED      5u
#define CS_EVT_SHEET_DELETED      6u
#define CS_EVT_BEFORE_RECALC      7u
#define CS_EVT_AFTER_RECALC       8u
#define CS_EVT_BEFORE_SAVE        9u
#define CS_EVT_AFTER_SAVE         10u
#define CS_EVT_PROPERTY_CHANGED   11u
#define CS_EVT_VALIDATION_FAILED  12u
#define CS_EVT_ROW_COL_CHANGED    13u
#define CS_EVT_UNDO_REDO          14u
#define CS_EVT_WARNING            15u

typedef struct CsBytes {
    uint8_t* ptr;
    size_t len;
} CsBytes;

/**
 * Native event callback.
 * Return 0 to continue; return non-zero to cancel/veto cancelable events
 * (CS_EVT_CELL_CHANGING, CS_EVT_BEFORE_RECALC, CS_EVT_BEFORE_SAVE, CS_EVT_VALIDATION_FAILED).
 */
typedef int (*CsEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

/* Core & Memory */
char* cleansheet_version(void);
void cleansheet_free_str(char* ptr);
void cleansheet_free_bytes(CsBytes buf);

/* Licensing */
int cleansheet_set_license_key(const char* key);
char* cleansheet_license_status_json(void);

/* Stateless Inspect / Validate / Convert / Render */
char* cleansheet_inspect_json(const uint8_t* data, size_t len);
char* cleansheet_validate_json(const uint8_t* data, size_t len);
int cleansheet_convert(const uint8_t* data, size_t len, const char* target_format, int recalc_first, CsBytes* out);
char* cleansheet_render_svg(const uint8_t* data, size_t len, uint32_t sheet_idx);
int cleansheet_render_pdf(const uint8_t* data, size_t len, CsBytes* out);
int cleansheet_render_png(const uint8_t* data, size_t len, uint32_t sheet_idx, uint32_t width, uint32_t height, CsBytes* out);
char* cleansheet_render_chart_svg(const char* spec_json);

/* Workbook Lifecycle & Event Hooks */
uint64_t cleansheet_wb_new(void);
uint64_t cleansheet_wb_open(const uint8_t* data, size_t len);
int cleansheet_wb_close(uint64_t handle);
int cleansheet_wb_set_event_callback(uint64_t handle, CsEventCallback callback, void* user_data);
int cleansheet_wb_clear_event_callback(uint64_t handle);

/* Workbook Properties */
char* cleansheet_wb_get_property(uint64_t handle, const char* key);
int cleansheet_wb_set_property(uint64_t handle, const char* key, const char* value);
char* cleansheet_wb_get_properties_json(uint64_t handle);

/* Worksheet Management & Properties */
int cleansheet_wb_sheet_count(uint64_t handle);
char* cleansheet_wb_sheet_name(uint64_t handle, uint32_t sheet_idx);
int cleansheet_wb_add_sheet(uint64_t handle, const char* name);
int cleansheet_wb_rename_sheet(uint64_t handle, uint32_t sheet_idx, const char* new_name);
int cleansheet_wb_delete_sheet(uint64_t handle, uint32_t sheet_idx);
int cleansheet_wb_clone_sheet(uint64_t handle, uint32_t sheet_idx, const char* new_name);
char* cleansheet_wb_get_sheet_property(uint64_t handle, uint32_t sheet_idx, const char* key);
int cleansheet_wb_set_sheet_property(uint64_t handle, uint32_t sheet_idx, const char* key, const char* value);

/* Row & Column Dimensions & Structure */
int cleansheet_wb_set_row_height(uint64_t handle, uint32_t sheet_idx, uint32_t row_0, double height_pt);
int cleansheet_wb_set_col_width(uint64_t handle, uint32_t sheet_idx, uint32_t col_0, double width_chars);
int cleansheet_wb_set_row_hidden(uint64_t handle, uint32_t sheet_idx, uint32_t row_0, int hidden);
int cleansheet_wb_set_col_hidden(uint64_t handle, uint32_t sheet_idx, uint32_t col_0, int hidden);
int cleansheet_wb_autofit_columns(uint64_t handle, uint32_t sheet_idx);
int cleansheet_wb_insert_rows(uint64_t handle, uint32_t sheet_idx, uint32_t at_row, uint32_t count);
int cleansheet_wb_delete_rows(uint64_t handle, uint32_t sheet_idx, uint32_t at_row, uint32_t count);
int cleansheet_wb_insert_cols(uint64_t handle, uint32_t sheet_idx, uint32_t at_col, uint32_t count);
int cleansheet_wb_delete_cols(uint64_t handle, uint32_t sheet_idx, uint32_t at_col, uint32_t count);

/* Cell Value, Style, Comment, Hyperlink, Merge & Range */
int cleansheet_wb_set_cell(uint64_t handle, uint32_t sheet_idx, const char* a1, const char* val_or_formula);
int cleansheet_wb_set_cell_typed(uint64_t handle, uint32_t sheet_idx, const char* a1, const char* kind, const char* value);
char* cleansheet_wb_get_cell(uint64_t handle, uint32_t sheet_idx, const char* a1);
char* cleansheet_wb_get_cell_json(uint64_t handle, uint32_t sheet_idx, const char* a1);
int cleansheet_wb_set_cell_style_json(uint64_t handle, uint32_t sheet_idx, const char* range_a1, const char* style_json);
int cleansheet_wb_set_cell_comment(uint64_t handle, uint32_t sheet_idx, const char* a1, const char* comment);
int cleansheet_wb_set_cell_hyperlink(uint64_t handle, uint32_t sheet_idx, const char* a1, const char* target, const char* tooltip);
int cleansheet_wb_merge_cells(uint64_t handle, uint32_t sheet_idx, const char* range_a1);
int cleansheet_wb_unmerge_cells(uint64_t handle, uint32_t sheet_idx, const char* range_a1);
int cleansheet_wb_clear_range(uint64_t handle, uint32_t sheet_idx, const char* range_a1);
int cleansheet_wb_copy_range(uint64_t handle, uint32_t src_sheet, const char* src_range_a1, uint32_t dst_sheet, const char* dst_a1);

/* Tables, AutoFilter, Sort, Validation, Conditional Formatting, Named Ranges, Pivot, Goal Seek, Templates */
int cleansheet_wb_add_table(uint64_t handle, uint32_t sheet_idx, const char* name, const char* range_a1, int header_row, int totals_row);
int cleansheet_wb_set_autofilter(uint64_t handle, uint32_t sheet_idx, const char* range_a1);
int cleansheet_wb_apply_autofilter(uint64_t handle, uint32_t sheet_idx, uint32_t col_rel, const char* allowed_csv);
int cleansheet_wb_sort_range(uint64_t handle, uint32_t sheet_idx, const char* range_a1, int has_header, uint32_t col_rel, int ascending);
int cleansheet_wb_add_data_validation(uint64_t handle, uint32_t sheet_idx, const char* range_a1, const char* kind, const char* formula1, const char* formula2, int allow_blank, const char* error_title, const char* error_msg);
int cleansheet_wb_add_conditional_format(uint64_t handle, uint32_t sheet_idx, const char* range_a1, const char* rule_type, const char* formula, const char* fill_rgb, uint32_t priority, int stop_if_true);
int cleansheet_wb_define_name(uint64_t handle, const char* name, const char* expr, int local_sheet_idx);
char* cleansheet_wb_get_defined_names_json(uint64_t handle);
char* cleansheet_wb_refresh_pivot_json(uint64_t handle, const char* spec_json);
int cleansheet_wb_goal_seek(uint64_t handle, uint32_t sheet_idx, const char* target_a1, double target_val, const char* changing_a1, double* out_solution);
int cleansheet_wb_add_chart(uint64_t handle, uint32_t sheet_idx, const char* kind, const char* title, const char* data_range, const char* category_range, const char* anchor_from_a1, const char* anchor_to_a1);
int cleansheet_wb_add_sparkline(uint64_t handle, uint32_t sheet_idx, const char* kind, const char* data_range, const char* location_a1, const char* color_rgb);
typedef int (*cleansheet_udf_cb)(const char* func_name, const char* args_json, char* out_buf, size_t out_cap, void* user_data);
int cleansheet_wb_register_udf(uint64_t handle, const char* func_name, cleansheet_udf_cb cb, void* user_data);
int cleansheet_wb_apply_template_json(uint64_t handle, const char* data_json);

/* Recalculation, Tracing, Undo/Redo, Live Rendering & Save */
int cleansheet_wb_recalc(uint64_t handle);
char* cleansheet_wb_recalc_json(uint64_t handle);
char* cleansheet_wb_trace_precedents_json(uint64_t handle, uint32_t sheet_idx, const char* a1);
char* cleansheet_wb_trace_dependents_json(uint64_t handle, uint32_t sheet_idx, const char* a1);
int cleansheet_wb_undo(uint64_t handle);
int cleansheet_wb_redo(uint64_t handle);
char* cleansheet_wb_render_svg(uint64_t handle, uint32_t sheet_idx);
int cleansheet_wb_render_pdf(uint64_t handle, CsBytes* out);
int cleansheet_wb_render_png(uint64_t handle, uint32_t sheet_idx, uint32_t width, uint32_t height, CsBytes* out);
int cleansheet_wb_save(uint64_t handle, const char* format_name, CsBytes* out);

#ifdef __cplusplus
}
#endif

#endif /* CLEANSHEET_H */
