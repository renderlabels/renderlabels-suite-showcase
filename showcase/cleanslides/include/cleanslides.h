#ifndef CLEANSLIDES_H
#define CLEANSLIDES_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

typedef struct CsBytes {
    uint8_t* ptr;
    size_t len;
    char* err;
} CsBytes;

char* cleanslides_version(void);
void cleanslides_free_str(char* ptr);
void cleanslides_free_bytes(CsBytes bytes);

int32_t cleanslides_set_license_key(const char* key);
char* cleanslides_license_status_json(void);

CsBytes cleanslides_create_demo_pptx(void);
char* cleanslides_inspect(const uint8_t* ptr, size_t len);
char* cleanslides_validate(const uint8_t* ptr, size_t len);
CsBytes cleanslides_convert(const uint8_t* ptr, size_t len, const char* target_format);

/* profile_code: 0=PDF 2.0, 1=PDF/A-3b, 2=Tagged PDF/UA-1
 * mode_code:    0=Slides,  1=Notes,    2=Handout 2-up, 3=Handout 4-up, 4=Handout 6-up */
CsBytes cleanslides_render_pdf(const uint8_t* ptr, size_t len, int32_t profile_code, int32_t mode_code);
char* cleanslides_render_slide_svg(const uint8_t* ptr, size_t len, size_t slide_index);
CsBytes cleanslides_render_slide_png(const uint8_t* ptr, size_t len, size_t slide_index, uint32_t width_px);

CsBytes cleanslides_merge_json(const uint8_t* ptr, size_t len, const char* json_data);
CsBytes cleanslides_redact_pptx(const uint8_t* ptr, size_t len);
char* cleanslides_diff_json(const uint8_t* old_ptr, size_t old_len, const uint8_t* new_ptr, size_t new_len);

#ifdef __cplusplus
}
#endif

#endif /* CLEANSLIDES_H */
