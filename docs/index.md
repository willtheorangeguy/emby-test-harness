# Emby Test Harness

Verify an authenticated Emby plugin against an indexed movie. Use the packaged check to inspect a working example or run the source suite before changing your own plugin.

## Key features

- Check the movie ID returned by a native Emby service.
- Generate a playable H.264 movie with FFmpeg.
- Replace the native payload and its assertions from a source checkout.
- Run two disposable projects concurrently with `python harness.py verify`.

## Quick start

From a [prepared source checkout](installation.md), run the baseline.

```bash
python harness.py test
```

Orbit calls ILibraryManager and uses the movie's numeric InternalId as the JSON key. Converting a GUID to text would produce a different key from the one returned by the Emby user items endpoint.

## Where to next

<div class="wt-grid" markdown>

[:material-rocket-launch: **Getting started**<br>Run the published example](getting-started.md){ .wt-card }

[:material-tune: **Configuration**<br>Choose a port, build or project](configuration.md){ .wt-card }

[:material-code-tags: **Extension development**<br>Substitute your own code](development.md){ .wt-card }

[:material-test-tube: **Testing**<br>Interpret a failed control](testing.md){ .wt-card }

</div>

## Support

Check [troubleshooting](troubleshooting.md) before [opening an issue](https://github.com/willtheorangeguy/emby-test-harness/issues). Remove credentials and private URLs from evidence.
