/* CleanXML 1.0 — ABI-Stable C/C++ Header (ABI 1.0 = 0x00010000)
 *
 * Copyright (c) 2026 RenderLabels Enterprise SDK Suite. All rights reserved.
 * Every `char*` returned by `cleanxml_*` MUST be released via `cleanxml_free_string`.
 * All input APIs accept explicit `(const uint8_t* ptr, size_t len)` byte buffers.
 */
#ifndef CLEANXML_H
#define CLEANXML_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

#define CLEANXML_ABI_VERSION 0x00010000u

/* C14N algorithm codes */
#define CLEANXML_C14N_10               0
#define CLEANXML_C14N_10_WITH_COMMENTS 1
#define CLEANXML_C14N_11               2
#define CLEANXML_C14N_11_WITH_COMMENTS 3
#define CLEANXML_EXC_C14N_10           4
#define CLEANXML_EXC_C14N_10_COMMENTS  5

uint32_t cleanxml_abi_version(void);
char*    cleanxml_version(void);
char*    cleanxml_capabilities_json(void);
char*    cleanxml_set_license_key(const char* key_utf8);
char*    cleanxml_license_info_json(void);

char*    cleanxml_parse_json(const uint8_t* xml_ptr, size_t xml_len, int pretty, int validate_dtd);
char*    cleanxml_c14n_json(const uint8_t* xml_ptr, size_t xml_len, int alg_code, const char* inclusive_prefixes_csv);
char*    cleanxml_xpath_json(const uint8_t* xml_ptr, size_t xml_len, const uint8_t* expr_ptr, size_t expr_len, int version_code);
char*    cleanxml_validate_xsd_json(const uint8_t* xml_ptr, size_t xml_len, const uint8_t* xsd_ptr, size_t xsd_len, int xsd_version_code);
char*    cleanxml_validate_relaxng_json(const uint8_t* xml_ptr, size_t xml_len, const uint8_t* rng_ptr, size_t rng_len, int is_compact);
char*    cleanxml_xquery_json(const uint8_t* xml_ptr, size_t xml_len, const uint8_t* query_ptr, size_t query_len);
char*    cleanxml_xslt_json(const uint8_t* xml_ptr, size_t xml_len, const uint8_t* xslt_ptr, size_t xslt_len);
char*    cleanxml_validate_schematron_json(const uint8_t* xml_ptr, size_t xml_len, const uint8_t* sch_ptr, size_t sch_len);

void     cleanxml_free_string(char* ptr);

/* Stateful CleanXML Session, Properties & 4 Native Events */
#define CXML_EVT_BEFORE_PARSE         1u
#define CXML_EVT_AFTER_PARSE          2u
#define CXML_EVT_PROPERTY_CHANGED     3u
#define CXML_EVT_VALIDATION_COMPLETED 4u

typedef int (*CleanXmlEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

uint64_t cleanxml_session_new(void);
int      cleanxml_session_close(uint64_t handle);
int      cleanxml_session_set_event_callback(uint64_t handle, CleanXmlEventCallback cb, void* user_data);
int      cleanxml_session_set_property(uint64_t handle, const char* key, const char* value);
char*    cleanxml_session_load(uint64_t handle, const uint8_t* xml_ptr, size_t xml_len);
char*    cleanxml_session_xpath(uint64_t handle, const uint8_t* expr_ptr, size_t expr_len);

#ifdef __cplusplus
}
#endif

#endif /* CLEANXML_H */
