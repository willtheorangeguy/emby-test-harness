# API

Orbit adds an authenticated inventory endpoint to the server. Use the runner's generated token to invoke it. Run the [packaged check](getting-started.md) to exercise the interface.

## Server requests

The internal base URL is `http://server:8096`. The runner sends the X-Emby-Token header.

| Operation | Example from the baseline |
| --- | --- |
| `GET /System/Info/Public` | Read server status and version. |
| `POST /Users/AuthenticateByName` | Authenticate the generated orbit administrator. |
| `GET /Library/VirtualFolders` | Check for existing libraries before creating missing ones. |
| `POST /Library/Refresh` | Request a scan. |
| `GET /Users/{id}/Items` | Match movie paths against the manifest. |
| `GET /Plugins` | Check Orbit 1.0.0.0 and its plugin ID. |
| `GET /Orbit/Inventory` | Return the Orbit-1 marker and Items map. |

## Expected result

Orbit calls ILibraryManager and uses the movie's numeric InternalId as the JSON key. Converting a GUID to text would produce a different key from the one returned by the Emby user items endpoint. This example uses the IDs from the checked-in validation record.

```json
{
  "Marker": "Orbit-1",
  "Items": {
    "6": "Amber Orbit"
  }
}
```

Use the current [runner input](development.md) when writing an assertion. A successful HTTP response alone does not establish that the reference extension ran.
