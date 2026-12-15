#ifndef CLEANOFFICE_H
#define CLEANOFFICE_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

typedef struct CoBytes {
    uint8_t* ptr;
    size_t   len;
    size_t   cap;
    int      status;
} CoBytes;

/* Engine & License */
char*   cleanoffice_version(void);
char*   cleanoffice_capabilities(void);
int     cleanoffice_set_license_key(const char* key);
char*   cleanoffice_license_status(void);

/* Memory Free */
void    cleanoffice_free_string(char* ptr);
void    cleanoffice_free_bytes(CoBytes buf);

/* Document Operations */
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

#ifdef __cplusplus
}
#endif

#endif /* CLEANOFFICE_H */
