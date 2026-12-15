#ifndef CLEANSLIDES_H
#define CLEANSLIDES_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

#define CLEANSLIDES_OK             0
#define CLEANSLIDES_ERR_INVALID   -1
#define CLEANSLIDES_ERR_HANDLE    -3
#define CLEANSLIDES_ERR_CANCELLED -5
#define CLEANSLIDES_ERR_PANIC    -99

#define CSL_EVT_SLIDE_ADDING     1u
#define CSL_EVT_SLIDE_ADDED      2u
#define CSL_EVT_SLIDE_DELETED    3u
#define CSL_EVT_SLIDE_MOVED      4u
#define CSL_EVT_SHAPE_ADDING     5u
#define CSL_EVT_SHAPE_ADDED      6u
#define CSL_EVT_PROPERTY_CHANGED 7u
#define CSL_EVT_BEFORE_SAVE      8u
#define CSL_EVT_AFTER_SAVE       9u
#define CSL_EVT_BEFORE_RENDER    10u
#define CSL_EVT_AFTER_RENDER     11u
#define CSL_EVT_TEMPLATE_MERGED  12u

typedef struct CsBytes {
    uint8_t* ptr;
    size_t len;
    char* err;
} CsBytes;

typedef int (*CslEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

char* cleanslides_version(void);
void cleanslides_free_str(char* ptr);
void cleanslides_free_bytes(CsBytes bytes);

int32_t cleanslides_set_license_key(const char* key);
char* cleanslides_license_status_json(void);

CsBytes cleanslides_create_demo_pptx(void);
char* cleanslides_inspect(const uint8_t* ptr, size_t len);
char* cleanslides_validate(const uint8_t* ptr, size_t len);
CsBytes cleanslides_convert(const uint8_t* ptr, size_t len, const char* target_format);
CsBytes cleanslides_render_pdf(const uint8_t* ptr, size_t len, int32_t profile_code, int32_t mode_code);
char* cleanslides_render_slide_svg(const uint8_t* ptr, size_t len, size_t slide_index);
CsBytes cleanslides_render_slide_png(const uint8_t* ptr, size_t len, size_t slide_index, uint32_t width_px);
CsBytes cleanslides_merge_json(const uint8_t* ptr, size_t len, const char* json_data);
CsBytes cleanslides_redact_pptx(const uint8_t* ptr, size_t len);
char* cleanslides_diff_json(const uint8_t* old_ptr, size_t old_len, const uint8_t* new_ptr, size_t new_len);

/* Stateful Presentation Handle, Properties & 12 Native Events */
uint64_t cleanslides_pres_new(void);
uint64_t cleanslides_pres_open(const uint8_t* ptr, size_t len);
int      cleanslides_pres_close(uint64_t handle);
int      cleanslides_pres_set_event_callback(uint64_t handle, CslEventCallback cb, void* user_data);
int      cleanslides_pres_clear_event_callback(uint64_t handle);
char*    cleanslides_pres_get_property(uint64_t handle, const char* key);
int      cleanslides_pres_set_property(uint64_t handle, const char* key, const char* value);
int      cleanslides_pres_slide_count(uint64_t handle);
int      cleanslides_pres_add_slide(uint64_t handle, const char* title, const char* layout);
int      cleanslides_pres_delete_slide(uint64_t handle, uint32_t slide_idx);
int      cleanslides_pres_move_slide(uint64_t handle, uint32_t from_idx, uint32_t to_idx);
char*    cleanslides_pres_get_slide_property(uint64_t handle, uint32_t slide_idx, const char* key);
int      cleanslides_pres_set_slide_property(uint64_t handle, uint32_t slide_idx, const char* key, const char* value);
int      cleanslides_pres_add_textbox(uint64_t handle, uint32_t slide_idx, const char* text, double x, double y, double w, double h, double font_size_pt, int bold);
int      cleanslides_pres_add_table_tsv(uint64_t handle, uint32_t slide_idx, const char* tsv_rows, double x, double y, double w, double h, int has_header);
int      cleanslides_pres_merge_json(uint64_t handle, const char* json_data);
CsBytes  cleanslides_pres_save(uint64_t handle, const char* format_name);
CsBytes  cleanslides_pres_render_pdf(uint64_t handle, int32_t profile_code, int32_t mode_code);
char*    cleanslides_pres_render_slide_svg(uint64_t handle, size_t slide_idx);
CsBytes  cleanslides_pres_render_slide_png(uint64_t handle, size_t slide_idx, uint32_t width_px);

#ifdef __cplusplus
}
#endif

#endif /* CLEANSLIDES_H */
