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
#define CLEANSHEET_ERR_PANIC -1

typedef struct CsBytes {
    uint8_t* ptr;
    size_t len;
} CsBytes;

char* cleansheet_version(void);
void cleansheet_free_str(char* ptr);
void cleansheet_free_bytes(CsBytes buf);

int cleansheet_set_license_key(const char* key);
char* cleansheet_license_status_json(void);

char* cleansheet_inspect_json(const uint8_t* data, size_t len);
char* cleansheet_validate_json(const uint8_t* data, size_t len);
int cleansheet_convert(const uint8_t* data, size_t len, const char* target_format, int recalc_first, CsBytes* out);
char* cleansheet_render_svg(const uint8_t* data, size_t len, uint32_t sheet_idx);
int cleansheet_render_pdf(const uint8_t* data, size_t len, CsBytes* out);
int cleansheet_render_png(const uint8_t* data, size_t len, uint32_t sheet_idx, uint32_t width, uint32_t height, CsBytes* out);

uint64_t cleansheet_wb_new(void);
uint64_t cleansheet_wb_open(const uint8_t* data, size_t len);
int cleansheet_wb_close(uint64_t handle);
int cleansheet_wb_set_cell(uint64_t handle, uint32_t sheet_idx, const char* a1, const char* val_or_formula);
int cleansheet_wb_recalc(uint64_t handle);
char* cleansheet_wb_get_cell(uint64_t handle, uint32_t sheet_idx, const char* a1);
int cleansheet_wb_save(uint64_t handle, const char* format_name, CsBytes* out);

#ifdef __cplusplus
}
#endif

#endif /* CLEANSHEET_H */
