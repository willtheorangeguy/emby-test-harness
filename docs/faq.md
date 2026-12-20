# FAQ

## What does Emby require for this test?

No Emby Premiere features are used. Install the .NET 8 SDK for source builds. The builder reads references from /system in the official image.

## Why can the same test return different IDs?

The server creates its own database on a fresh volume. The fixture paths stay constant. The [API example](api.md) shows one run, while the hook receives IDs discovered from the current scan.

## Does the release check prove the negative control?

The packaged check exercises the positive path. Run `python harness.py test` in a checkout for the full [negative control](testing.md).

## Can I use a personal library?

Keep the generated volume. The test expects exactly the synthetic collection and can delete its disposable state. A production configuration or credential must never enter the project.
