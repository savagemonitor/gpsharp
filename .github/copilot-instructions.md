# Copilot Instructions for GpSharp

## Build, Test, and Lint
- **Build the main project:** `dotnet build src\GpSharp\GpSharp.csproj`
- **Run all tests:** `dotnet test src\GpSharp.Tests\GpSharp.Tests.csproj`
- **Run a specific test:** `dotnet test src\GpSharp.Tests\GpSharp.Tests.csproj --filter Name~"ClassName"`
- **Linting/Analysis:** Analysis is integrated into the build process via .NET Analyzers and StyleCop.

## High-Level Architecture
The SDK follows a layered architecture inspired by the OpenGoPro Kotlin Multiplatform SDK:
- **Entry Point (`OgpSdk`):** Handles initialization, device discovery (malleable for HTTP/BLE), and connection management.
- **Device Interface (`GoPro`):** The primary interface representing the camera hardware.
- **Containerized Features:** Instead of a flat API, capabilities are grouped into specialized containers to maintain modularity:
    - `Commands`: Action-oriented HTTP operations (e.g., `SetShutterAsync`).
    - `Settings`: Configuration management (e.g., `VideoResolution`).
    - `Statuses`: Real-time telemetry/state (e.g., `IsEncoding`).
    - `Features`: Advanced, protocol-specific capabilities (e.g., `Livestream`).
- **Network Layer:** Decoupled transport implementation (currently HTTP via `HttpConnection`, with BLE planned).

## Key Conventions
- **Result Pattern:** Use `Result<T>` for domain-level errors and expected failures (e.s., device not found, command rejected). Do not use exceptions for recoverable logic errors.
- **Async-First:** All I/O and network operations must be asynchronous using `Task` or `IAsyncEnumerable`.
- **Single Class per File:** Adhere to the C# convention of having one primary class or interface per file.
- **TDD Pattern:** Follow a Test-Driven Development approach. Write the xstring xUnit test in the `GpSharp.Tests` project before implementing the corresponding logic in `GpSharp`. Verify that tests fail first, then implement the minimum code to pass the test, and finally refactor as needed while keeping tests green.  
- **Interface-Driven Design:** Always implement features against their respective interfaces (`ICommandsContainer`, etc.) to support multi-transport (HTTP/BLE) and easier mocking with Moq.
- **Nullability:** Nullable reference types are enabled. Pay close attention to nullability annotations to ensure API safety.
- **Protocol metadata:** Before implementing or exposing camera settings, statuses, enum/options, or other numeric/protocol values, map known IDs and values using the authoritative [Open GoPro documentation](https://gopro.github.io/OpenGoPro) first, then cross-reference the Kotlin SDK where the docs do not fully specify them. Expose canonical names, documented descriptions and option metadata with source traceability; preserve raw IDs and values for round-tripping and forward compatibility. Mark a value as uncatalogued only when the authoritative sources do not document it, and keep unknown enum values explicitly unmapped rather than inventing labels.
- **Setting enums:** Expose each documented setting enumeration as a public C# enum in its own file with explicit protocol integer values. Provide strongly typed setting reads and writes that transmit those integers, reject unknown values, and retain raw access for forward compatibility. Static enum options are not a guarantee of camera or current-mode support.

## Security and Vulnerability Handling
- When a CVE or other vulnerability is discovered in a dependency or in project code, promptly assess whether it applies and address it with a supported fix or mitigation.
- If a fix is blocked, report the concrete blocker, affected versions or paths, and a safe interim mitigation. Do not silently ignore or defer known vulnerabilities.
- Never commit or expose secrets, credentials, or tokens. Sanitize sensitive user, device, and account data from logs, tests, issues, and reports.
