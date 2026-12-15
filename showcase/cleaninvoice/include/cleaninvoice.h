/* SPDX-License-Identifier: LicenseRef-RenderLabels-Commercial
 * CleanInvoice 1.0 — Stable Panic-Safe C99 ABI Header
 * Zero-dependency EN 16931 / XRechnung 3.0 / ZUGFeRD 2.x / Factur-X CII & UBL 2.1 SDK
 */
#ifndef CLEANINVOICE_H
#define CLEANINVOICE_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

typedef struct CleanInvoiceBuffer {
    uint8_t* data;
    size_t   len;
} CleanInvoiceBuffer;

const char*        cleaninvoice_version(void);
const char*        cleaninvoice_last_error(void);
void               cleaninvoice_free_buffer(CleanInvoiceBuffer buf);

int32_t            cleaninvoice_set_license_key(const char* key_utf8);
CleanInvoiceBuffer cleaninvoice_license_status_json(void);

CleanInvoiceBuffer cleaninvoice_preset_json(const char* name_utf8);
CleanInvoiceBuffer cleaninvoice_parse_to_json(const uint8_t* data, size_t len);
CleanInvoiceBuffer cleaninvoice_validate_json(const uint8_t* data, size_t len);
CleanInvoiceBuffer cleaninvoice_convert(const uint8_t* data, size_t len, const char* target_format_utf8);
CleanInvoiceBuffer cleaninvoice_generate_zugferd_pdf(const uint8_t* data, size_t len, const char* lang_utf8);
CleanInvoiceBuffer cleaninvoice_extract_xml_from_pdf(const uint8_t* pdf_data, size_t pdf_len);
CleanInvoiceBuffer cleaninvoice_render_html(const uint8_t* data, size_t len, const char* lang_utf8);
CleanInvoiceBuffer cleaninvoice_export_datev_csv(const uint8_t* data, size_t len);

int32_t            cleaninvoice_validate_iban(const char* iban_utf8);
int32_t            cleaninvoice_validate_leitweg_id(const char* id_utf8);

/* --- Stateful Invoice Builder, Properties & 6 Native Events --- */
#define CI_EVT_LINE_ADDING         1u
#define CI_EVT_LINE_ADDED          2u
#define CI_EVT_PROPERTY_CHANGED    3u
#define CI_EVT_TOTALS_RECALCULATED 4u
#define CI_EVT_BEFORE_EXPORT       5u
#define CI_EVT_AFTER_EXPORT        6u

typedef int32_t (*CleanInvoiceEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

uint64_t           cleaninvoice_builder_new(void);
int32_t            cleaninvoice_builder_close(uint64_t handle);
int32_t            cleaninvoice_builder_set_event_callback(uint64_t handle, CleanInvoiceEventCallback cb, void* user_data);
int32_t            cleaninvoice_builder_set_property(uint64_t handle, const char* key, const char* value);
int32_t            cleaninvoice_builder_add_line(uint64_t handle, const char* description, double qty, double unit_price, double vat_percent);
CleanInvoiceBuffer cleaninvoice_builder_export_json(uint64_t handle);

#ifdef __cplusplus
}
#endif

#endif /* CLEANINVOICE_H */
