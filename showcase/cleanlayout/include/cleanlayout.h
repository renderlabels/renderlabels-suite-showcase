#ifndef CLEANLAYOUT_H
#define CLEANLAYOUT_H

#ifdef __cplusplus
extern "C" {
#endif

/** Returns static null-terminated CleanLayout C-ABI version string (e.g. "1.0.0"). Do NOT free. */
const char* cl_api_version(void);

/** Computes a validated graph layout from JSON input and returns JSON result. Free with cl_free_string(). */
char* cl_layout_json(const char* graph_json);

/** Computes a validated graph layout from JSON input and returns air-gapped SVG. Free with cl_free_string(). */
char* cl_layout_svg(const char* graph_json);

/** Routes edges only (preserving fixed node positions) and returns JSON result. Free with cl_free_string(). */
char* cl_route_only_json(const char* graph_json);

/** Runs independent release-blocking validation (VAL-001..VAL-012) and returns JSON report. Free with cl_free_string(). */
char* cl_validate_json(const char* graph_json);

/** Returns algorithm selection & metrics explanation as JSON. Free with cl_free_string(). */
char* cl_explain_json(const char* graph_json);

/** Activates an offline Ed25519 commercial or trial license key (CLEANLAYOUT1.0-1...). Returns 0 on success. */
int cl_set_license_key(const char* key);

/** Returns current license status as JSON. Free with cl_free_string(). */
char* cl_license_status_json(void);

/** Releases a heap string returned by any cl_* function. Safe to call with NULL. */
void cl_free_string(char* ptr);

#ifdef __cplusplus
}
#endif

#endif /* CLEANLAYOUT_H */
