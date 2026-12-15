/* CleanPDF Commercial C-ABI Header (ISO 32000-2:2020 Core Engine)
 * Target libraries: cleanpdf_ffi.dll (Windows) | libcleanpdf_ffi.so (Linux) | libcleanpdf_ffi.dylib (macOS)
 * Thread-safe, panic-safe (catch_unwind), zero external dependencies, zero AGPL/GPL.
 */

#ifndef CLEANPDF_H
#define CLEANPDF_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

typedef struct CleanPdfDoc CleanPdfDoc;
typedef struct CleanPdfBuilder CleanPdfBuilder;

typedef struct CleanPdfBuffer {
    uint8_t *data;
    size_t len;
} CleanPdfBuffer;

/* --- Version, Errors, Memory & Offline Licensing --- */
const char *cleanpdf_version(void);
const char *cleanpdf_last_error(void);
int32_t cleanpdf_set_license_key(const char *key_utf8);
CleanPdfBuffer cleanpdf_license_status_json(void);
void cleanpdf_free_buffer(CleanPdfBuffer buf);

/* --- Native Event IDs & Callback --- */
#define CPDF_EVT_PAGE_ADDING       1u
#define CPDF_EVT_PAGE_ADDED        2u
#define CPDF_EVT_PROPERTY_CHANGED  3u
#define CPDF_EVT_FIELD_ADDED       4u
#define CPDF_EVT_ATTACHMENT_ADDED  5u
#define CPDF_EVT_BEFORE_BUILD      6u
#define CPDF_EVT_AFTER_BUILD       7u

typedef int32_t (*CleanPdfEventCallback)(uint32_t event_type, const char *payload_json, void *user_data);

/* --- PDF 2.0 Generation Builder API --- */
CleanPdfBuilder *cleanpdf_builder_new(void);
void cleanpdf_builder_free(CleanPdfBuilder *builder);
int32_t cleanpdf_builder_set_event_callback(CleanPdfBuilder *builder, CleanPdfEventCallback cb, void *user_data);
int32_t cleanpdf_builder_set_property(CleanPdfBuilder *builder, const char *key_utf8, const char *value_utf8);
CleanPdfBuffer cleanpdf_builder_get_property(const CleanPdfBuilder *builder, const char *key_utf8);
int32_t cleanpdf_builder_page_count(const CleanPdfBuilder *builder);
int32_t cleanpdf_builder_set_metadata(CleanPdfBuilder *builder, const char *title_utf8, const char *author_utf8, const char *producer_utf8);
int32_t cleanpdf_builder_add_page(CleanPdfBuilder *builder, double width_pt, double height_pt);
int32_t cleanpdf_builder_fill_rect(CleanPdfBuilder *builder, int32_t page_index, double x, double y, double w, double h, double r, double g, double bl);
int32_t cleanpdf_builder_stroke_line(CleanPdfBuilder *builder, int32_t page_index, double x1, double y1, double x2, double y2, double line_width, double r, double g, double bl);
int32_t cleanpdf_builder_draw_text(CleanPdfBuilder *builder, int32_t page_index, const char *font_name_utf8, double font_size, double x, double y, double r, double g, double bl, const char *text_utf8);
int32_t cleanpdf_builder_add_outline(CleanPdfBuilder *builder, int32_t page_index, const char *title_utf8);
int32_t cleanpdf_builder_attach_file(CleanPdfBuilder *builder, const char *filename_utf8, const char *mime_type_utf8, const char *relationship_utf8, const uint8_t *data, size_t len);
int32_t cleanpdf_builder_draw_jpeg(CleanPdfBuilder *builder, int32_t page_index, const uint8_t *jpeg_data, size_t jpeg_len, double x, double y, double w, double h);
int32_t cleanpdf_builder_draw_png(CleanPdfBuilder *builder, int32_t page_index, const uint8_t *png_data, size_t png_len, double x, double y, double w, double h);
int32_t cleanpdf_builder_attach_zugferd_xml(CleanPdfBuilder *builder, const uint8_t *xml_data, size_t xml_len, const char *conformance_level_utf8);
int32_t cleanpdf_builder_embed_ttf(CleanPdfBuilder *builder, const uint8_t *ttf_data, size_t ttf_len);
int32_t cleanpdf_builder_draw_unicode_text(CleanPdfBuilder *builder, int32_t page_index, int32_t ttf_font_id, double font_size, double x, double y, double r, double g, double bl, const char *text_utf8);
int32_t cleanpdf_builder_add_text_field(CleanPdfBuilder *builder, int32_t page_index, const char *name_utf8, double x0, double y0, double x1, double y1, const char *value_utf8, double font_size);
int32_t cleanpdf_builder_add_checkbox(CleanPdfBuilder *builder, int32_t page_index, const char *name_utf8, double x0, double y0, double x1, double y1, int32_t checked);
int32_t cleanpdf_builder_set_encrypt_r6(CleanPdfBuilder *builder, const char *user_password_utf8, const char *owner_password_utf8);
CleanPdfBuffer cleanpdf_builder_build(const CleanPdfBuilder *builder, int32_t compressed_xref);

/* --- Parse, Merge, Split, Validate, Extract, Forms & Forensic Redaction --- */
CleanPdfDoc *cleanpdf_open(const uint8_t *data, size_t len, const char *password);
void cleanpdf_doc_free(CleanPdfDoc *doc);
int32_t cleanpdf_page_count(const CleanPdfDoc *doc);
CleanPdfBuffer cleanpdf_merge_two(const uint8_t *pdf1, size_t len1, const uint8_t *pdf2, size_t len2);
CleanPdfBuffer cleanpdf_extract_page(const CleanPdfDoc *doc, int32_t page_index);
CleanPdfBuffer cleanpdf_save(const CleanPdfDoc *doc, int32_t compressed_xref);
CleanPdfBuffer cleanpdf_validate_json(const CleanPdfDoc *doc);
CleanPdfBuffer cleanpdf_extract_text_json(const CleanPdfDoc *doc);
CleanPdfBuffer cleanpdf_extract_tables_json(const CleanPdfDoc *doc);
CleanPdfBuffer cleanpdf_form_list_json(const CleanPdfDoc *doc);
int32_t cleanpdf_form_fill_json(CleanPdfDoc *doc, const char *values_json);
int32_t cleanpdf_form_flatten(CleanPdfDoc *doc);
CleanPdfBuffer cleanpdf_redact_and_save(CleanPdfDoc *doc, const char *terms_utf8);

#ifdef __cplusplus
}
#endif

#endif /* CLEANPDF_H */
