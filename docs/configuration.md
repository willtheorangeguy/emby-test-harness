# Configuration

The baseline needs no environment file. Use shell variables for source overrides and keep credentials out of version control.

## Precedence

The Python launcher reads its process environment. Compose interpolates shell values ahead of its local `.env` defaults. Python-only settings such as `TEST_HOOK` must be exported. An explicit artifact skips the reference build.

## Options

| Variable | Default | Effect |
| --- | --- | --- |
| `UI_PORT` | `8096` | Change the development or release UI port on loopback. |
| `SERVER_IMAGE` | Pinned Emby image | Replace the entire reference for a compatibility run. |
| `HARNESS_PROJECT` | `dev` or a random test suffix | Select a project using lowercase letters and digits. Reserve `dev` for interactive use and avoid `build`. |
| `KEEP_ON_FAILURE` | Unset | Set to `1` to keep a failed source test. |
| `TEST_HOOK` | Built-in assertions | Path to a self-contained Python file copied to the runner. |
| `PLUGIN_ARTIFACT` | Reference build | DLL or clean payload directory. |
| `PLUGIN_SOURCE` | Unset | Working directory for the optional build command. |
| `BUILD_HOOK` | Unset | Trusted local shell command to build before staging the artifact. |

## Examples

Start a sandbox on an alternate port in PowerShell.

```powershell
$env:UI_PORT = "18090"
python harness.py up
python harness.py down
Remove-Item Env:UI_PORT
```

For a controlled version check, start from this known pin and change the entire value to the candidate tag and digest.

```bash
SERVER_IMAGE='emby/embyserver:4.10.2.0@sha256:7082c63b10a2fcb3805a7eaebba407d5723bc57c085c9f0b29b7d0a702765cc1' python harness.py test
```

See [extension development](development.md) for artifact and test settings and [troubleshooting](troubleshooting.md) for failed projects.

## Credentials

The runner authenticates the disposable orbit administrator. Treat the generated access token as a secret. Never use production credentials. Do not upload `runtime/` or unsanitized server logs.
