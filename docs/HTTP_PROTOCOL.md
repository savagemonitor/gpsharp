# HTTP Protocol

GpSharp Phase 1 uses the Open GoPro camera HTTP API. The camera base URL is constructed from the
discovered address and port, for example `http://10.5.5.9:8080/` for the camera's Wi-Fi access
point.

## Supported Phase 1 operations

| SDK operation | HTTP request |
|---|---|
| `SetShutterAsync(true)` | `GET /gopro/camera/shutter/start` |
| `SetShutterAsync(false)` | `GET /gopro/camera/shutter/stop` |
| `GetMediaListAsync()` | `GET /gopro/media/list` |
| `ISetting.GetValueAsync<T>()` | `GET /gopro/camera/setting?setting=<id>` |
| `ISetting.SetValueAsync(value)` | `GET /gopro/camera/setting?setting=<id>&option=<value>` |
| `IStatusesContainer.GetCameraStateAsync()` / `IStatus.GetValueAsync<T>()` | `GET /gopro/camera/state` |

These endpoints follow the corresponding HTTP operations in the OpenGoPro Kotlin SDK.
`HttpConnection` retries transport failures without a status and HTTP 5xx responses up to five
total attempts only for the exact known read-only state, media-list, and setting-read paths above.
All other requests, including shutter and setting writes (which also use GET), POST, and PUT, are
sent once. A failed mutation may already have taken effect; callers must reconcile camera state
instead of blindly repeating it. Failures are not converted to successful empty values.

## Media list response

The media-list JSON contains a `media` array. Each entry uses `d` for the directory and `fs` for
its files; file entries use `n` for name, `cre`/`mod` for timestamps, and `s` for size. The
size may be a JSON number or a numeric string. GpSharp
deserializes these fields into `MediaList`, `MediaDirectory`, and `MediaFile`. Unrecognized
properties are retained in each model's `AdditionalProperties`.

## Settings and status values

Setting and status identifiers are non-negative integer protocol IDs. The named settings map to
video resolution ID `2` and video frame rate ID `3`; named statuses map to encoding ID `10` and
internal battery percentage ID `70`. `GetSetting(int)` and `GetStatus(int)` expose other IDs.
Setting reads deserialize the response's integer `option` into the caller's requested type;
writes accept non-negative integer option values, including enums. The camera is authoritative and
may reject an option.

The state endpoint returns `settings` and `status` objects keyed by numeric protocol IDs. Values
are retained as `JsonElement` in `CameraState`, allowing callers to interpret camera/model-specific
fields without lossy conversion. `GetCameraStateAsync` reads this snapshot once; `GetStatus` reads
a fresh snapshot for each `GetValueAsync` call. Missing IDs, malformed JSON, unsupported requested
types, and HTTP failures are `Result<T>` failures. Cancellation propagates as
`OperationCanceledException`.

`OpenGoProProtocolCatalog` separately maps documented setting/status IDs to canonical names,
descriptions, value kinds, source URLs and static enum options. `GetSetting(id)` and `GetStatus(id)`
return `null` when the ID is not in the public catalog; `FindOption(JsonElement)` resolves a raw
numeric value to its documented enum name, returning `null` for nonnumeric or unknown values.
Neither lookup mutates the raw state. Static options are not a promise of per-camera availability
and are not used to validate setting writes.

The catalog is sourced primarily from the current [Open GoPro settings
table](https://gopro.github.io/OpenGoPro/docs/ble/settings) and [statuses
table](https://gopro.github.io/OpenGoPro/docs/ble/statuses), cross-referenced to the pinned
[Kotlin settings enum](https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt)
and [status ID enum](https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Statuses.kt).
Status type decoding follows the generated [Open GoPro status parser](https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/python/sdk_wireless_camera_control/open_gopro/api/ble_statuses.py);
the complete ID-to-type-to-CLR mapping is maintained in [STATUS_TYPES.md](STATUS_TYPES.md).
`CameraProtocolValueMetadata.TryGetTypedValue` yields the documented scalar CLR value or a
`CameraProtocolOption` for known enum codes. `IStatus.GetValueAsync<T>()` can independently
deserialize scalar, array, object, or `JsonElement` values from HTTP state; this does not reinterpret
or discard the raw snapshot value. For documented Boolean statuses, typed bool reads normalize
JSON `true`/`false` and numeric `1`/`0` to actual `bool` values. The `CameraState` snapshot retains
the original JSON token/value. `GetSettingDisplayName` and `GetStatusDisplayName` return `null` for
uncataloged IDs so clients can omit them from display without losing them from raw state.
The docs include newer setting IDs 239, 256, 257, and 273 and status ID 123 that the Kotlin
`UByte` identifier enums do not yet include. The sanitized snapshot's IDs absent from those
sources remain explicitly uncatalogued: settings `6, 13, 41, 42, 47, 54, 62, 64, 84, 86, 103,
105, 111, 112, 115, 116, 117, 118, 126, 129-132, 139, 145-147, 153, 154, 159, 198, 199, 203,
205, 206, 208-214, 218, 221, 222, 226, 258-272, 274, 275`; statuses `3, 4, 14, 61, 90, 91,
109, 119`. "Uncatalogued" means no authoritative mapping was found in the cited sources; it
does not claim the camera rejects the ID.

When a setting write is rejected with HTTP 403, GpSharp preserves the response as a
`SettingRejectedException` if it contains the Open GoPro error, setting ID, option ID, and
`supported_options` metadata. This is reactive rejection metadata, not proactive capability
discovery.

The Kotlin SDK's generic setting/status API, capability discovery, and update streams are
BLE-backed. These HTTP operations implement the corresponding Open GoPro HTTP subset; they do not
provide Kotlin BLE parity, automatic updates, or BLE connectivity state. Physical writes alter
camera configuration, so the automated suite uses mocked HTTP responses only. Media download,
credential-backed HTTPS, and other HTTP operations remain outside Phase 1.
