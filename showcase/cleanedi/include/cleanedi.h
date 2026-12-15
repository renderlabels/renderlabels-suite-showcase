/* SPDX-License-Identifier: LicenseRef-RenderLabels-Proprietary
 * Copyright (c) 2026 Daniel Frede (inetconnector.com). All rights reserved.
 * CleanEDI 1.0 C-ABI Header (Windows x64 / Linux x64, x86, ARM64, ARMhf).
 */
#ifndef CLEANEDI_H
#define CLEANEDI_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

const char *cleanedi_version(void);
const char *cleanedi_last_error(void);
void cleanedi_free_string(char *ptr);

int32_t cleanedi_set_license_key(const char *key);
char *cleanedi_license_status(void);

char *cleanedi_validate(const uint8_t *data, size_t len);
char *cleanedi_parse_edifact(const uint8_t *data, size_t len);
char *cleanedi_validate_bdew(const uint8_t *data, size_t len, const char *effective_date);
char *cleanedi_generate_contrl(const uint8_t *data, size_t len);
char *cleanedi_generate_aperak(const uint8_t *data, size_t len);
char *cleanedi_to_cleaninvoice_json(const uint8_t *data, size_t len);

#ifdef __cplusplus
}
#endif

#endif /* CLEANEDI_H */
