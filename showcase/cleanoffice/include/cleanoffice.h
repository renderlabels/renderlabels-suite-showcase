#ifndef CLEANOFFICE_H
#define CLEANOFFICE_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

#define CLEANOFFICE_OK             0
#define CLEANOFFICE_ERR_INVALID   -1
#define CLEANOFFICE_ERR_HANDLE    -3
#define CLEANOFFICE_ERR_CANCELLED -5
#define CLEANOFFICE_ERR_PANIC    -99

/* Native Event Type IDs */
#define CO_EVT_BLOCK_ADDING          1u
#define CO_EVT_BLOCK_ADDED           2u
#define CO_EVT_PARAGRAPH_CHANGING    3u
#define CO_EVT_PARAGRAPH_CHANGED     4u
#define CO_EVT_BLOCK_DELETED         5u
#define CO_EVT_PROPERTY_CHANGED      6u
#define CO_EVT_MERGE_FIELD_RESOLVING 7u
#define CO_EVT_BEFORE_SAVE           8u
#define CO_EVT_AFTER_SAVE            9u
#define CO_EVT_BEFORE_RENDER         10u
#define CO_EVT_AFTER_RENDER          11u
#define CO_EVT_REVISIONS_PROCESSED   12u

typedef struct CoBytes {
    uint8_t* ptr;
    size_t   len;
    size_t   cap;
    int      status;
} CoBytes;

typedef int (*CoEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

/* Engine & License */
char*   cleanoffice_version(void);
char*   cleanoffice_capabilities(void);
int     cleanoffice_set_license_key(const char* key);
char*   cleanoffice_license_status(void);

/* Memory Free */
void    cleanoffice_free_string(char* ptr);
void    cleanoffice_free_bytes(CoBytes buf);

/* Stateless Document Operations */
CoBytes cleanoffice_create_demo_docx(void);
char*   cleanoffice_inspect(const uint8_t* data, size_t len);
char*   cleanoffice_validate(const uint8_t* data, size_t len);
CoBytes cleanoffice_convert(const uint8_t* data, size_t len, const char* target_format, int fail_on_loss);
CoBytes cleanoffice_render_pdf(const uint8_t* data, size_t len, int profile_code); /* 0=PDF2.0, 1=PDF/A-3b, 2=PDF/UA-1 */
char*   cleanoffice_render_svg(const uint8_t* data, size_t len, size_t page_index);
CoBytes cleanoffice_render_png(const uint8_t* data, size_t len, size_t page_index, uint32_t dpi);
CoBytes cleanoffice_mail_merge_json(const uint8_t* tpl_data, size_t tpl_len, const char* values_json, const char* target_format);
CoBytes cleanoffice_diff_redline(const uint8_t* base_data, size_t base_len, const uint8_t* rev_data, size_t rev_len, const char* author);
CoBytes cleanoffice_redact(const uint8_t* data, size_t len);

/* Stateful Document Handle, Properties & Events */
uint64_t cleanoffice_doc_new(void);
uint64_t cleanoffice_doc_open(const uint8_t* data, size_t len);
int      cleanoffice_doc_close(uint64_t handle);
int      cleanoffice_doc_set_event_callback(uint64_t handle, CoEventCallback cb, void* user_data);
int      cleanoffice_doc_clear_event_callback(uint64_t handle);
char*    cleanoffice_doc_get_property(uint64_t handle, const char* key);
int      cleanoffice_doc_set_property(uint64_t handle, const char* key, const char* value);
int      cleanoffice_doc_block_count(uint64_t handle);
int      cleanoffice_doc_add_heading(uint64_t handle, uint8_t level, const char* text);
int      cleanoffice_doc_add_paragraph(uint64_t handle, const char* text);
int      cleanoffice_doc_add_styled_paragraph(uint64_t handle, const char* text, const char* style_json);
char*    cleanoffice_doc_get_paragraph_text(uint64_t handle, uint32_t block_idx);
int      cleanoffice_doc_set_paragraph_text(uint64_t handle, uint32_t block_idx, const char* new_text);
int      cleanoffice_doc_add_table_tsv(uint64_t handle, const char* tsv_rows, int has_header);
int      cleanoffice_doc_add_page_break(uint64_t handle);
int      cleanoffice_doc_add_horizontal_rule(uint64_t handle);
int      cleanoffice_doc_add_toc(uint64_t handle, const char* title, uint8_t max_level);
int      cleanoffice_doc_add_comment(uint64_t handle, const char* author, const char* text, uint32_t para_idx);
int      cleanoffice_doc_add_footnote(uint64_t handle, const char* text);
int      cleanoffice_doc_delete_block(uint64_t handle, uint32_t block_idx);
int      cleanoffice_doc_replace_text(uint64_t handle, const char* find, const char* replace);
int      cleanoffice_doc_mail_merge(uint64_t handle, const char* values_json);
int      cleanoffice_doc_accept_all_revisions(uint64_t handle);
int      cleanoffice_doc_reject_all_revisions(uint64_t handle);
char*    cleanoffice_doc_plain_text(uint64_t handle);
CoBytes  cleanoffice_doc_save(uint64_t handle, const char* format_name);
CoBytes  cleanoffice_doc_render_pdf(uint64_t handle, int profile_code);
char*    cleanoffice_doc_render_svg(uint64_t handle, size_t page_index);
CoBytes  cleanoffice_doc_render_png(uint64_t handle, size_t page_index, uint32_t dpi);

#ifdef __cplusplus
}
#endif

#endif /* CLEANOFFICE_H */
