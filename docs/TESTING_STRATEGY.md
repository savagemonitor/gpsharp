# Testing Strategy

The GpSharp SDK follows a **Test-Driven Development (TDD)** approach to ensure high reliability and prevent regressions during the implementation of new features.

## Testing Layers

### 1. Unit Tests
These tests focus on individual components in isolation, using mocks for all external dependencies (like network I/O).
- **Location**: `src/GpSharp.Tests/Core/`, `src/GpSharp.Tests/Network/`, etc.
- **Tooling**: xUnit, Moq, FluentAssertions.
- **Goal**: Verify logic correctness of types like `GoProId`, `Result`, and container parsing logic.

### 2. Integration Tests
These tests verify the interaction between different layers of the SDK (e.g., `OgpSdk` interacting with `IDiscoveryService`).
- **Location**: `src/GpSharp.Tests/Integration/`.
- **Goal**: Ensure that the orchestration of components works as expected, particularly during device discovery and connection flows.

## Testing Principles

- **Isolation**: Always mock network interfaces (`IHttpConnection`, `IDiscoveryService`) to ensure tests are fast and deterministic.
- **Coverage**: Aim for >80% code coverage on all production code.
- **Automation**: All tests are part of the build process and should be run before every commit/PR.

## How to Run Tests

Simply execute the following command from the repository root:

```bash
dotnet test src\GpSharp.Tests\GpSharp.Tests.csproj
```

The default suite uses mock HTTP handlers and does not start mDNS browsing. The read-only live
camera test is skipped unless `GPSHARP_LIVE_CAMERA=1` and all of
`GPSHARP_LIVE_CAMERA_HOST`, `GPSHARP_LIVE_CAMERA_ADDRESS` (an IP address), and
`GPSHARP_LIVE_CAMERA_PORT` identify the explicitly selected camera. Enable it only with permission
to discover the target and read its media-list metadata. A discovery timeout fails the opted-in
test; it does not count as a successful camera check. It never writes settings or captures media.
