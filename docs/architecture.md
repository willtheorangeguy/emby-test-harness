# Architecture

## Overview

The launcher generates fixtures before scanning. It resolves live IDs from Emby so a clean database can assign new keys on every run.

```mermaid
flowchart LR
    F[FFmpeg] --> V[(Media volume)]
    V -->|read only| S[Emby]
    B[Bootstrap] -->|scan| S
    S -->|indexed IDs| C[Client state]
    S --> P[Orbit plugin]
    P -->|authenticated response| T[Assertion]
    C --> T
```

## Components

### Fixture generator

The pinned FFmpeg 9.0.2-1 image supplies the tools. The generator writes synthetic media and checks it with ffprobe. The manifest names these files.

- `Movies/Amber Orbit (2021)/Amber Orbit (2021).mp4`

### Server and bootstrap

The server mounts media read-only. Bootstrap checks readiness, provisions missing state and polls for the fixtures. No Emby Premiere features are used. Install the .NET 8 SDK for source builds. The builder reads references from /system in the official image.

### Reference extension

Orbit calls ILibraryManager and uses the movie's numeric InternalId as the JSON key. Converting a GUID to text would produce a different key from the one returned by the Emby user items endpoint.

## Data flow

The source launcher builds before starting the server. Bootstrap writes the expected data and test credential under `/client`. The [reference check](api.md) uses the internal URL `http://server:8096`. Compose resolves server by service name on the internal network. The development UI uses a separate relay bound to loopback.

## Directory layout

```text
bootstrap/      Readiness, setup and discovery
fixtures/       Manifest, generator and image definition
reference/      Plugin sources and build script
release/        Standalone image and Compose template
runtime/        Ignored per-project state
reports/        Local test evidence
```

Compare [configuration](configuration.md) before changing an image or mount.
