# Getting started

Run the published Emby example without building a plugin or mounting your media.

## Prerequisites

Use Linux amd64 containers and Docker Compose with the `wait` command. Check the engine and plugin before downloading the stack.

```bash
docker version
docker compose version
docker compose wait --help
```

## Install

Run this in an empty folder. The download creates a single file named `docker-compose.yml`.

```bash
curl -fL https://github.com/willtheorangeguy/emby-test-harness/releases/download/v1.0.0/docker-compose.yml -o docker-compose.yml
```

## First run

1. Start the project. The `init` container generates media and exits successfully before the server starts.

    ```bash
    docker compose up -d
    ```

2. Wait for indexing. The seed service must exit with code zero. Check `docker compose logs seed` if it fails.

    ```bash
    docker compose wait seed
    ```

3. Query the authenticated Orbit route. The check exits zero when the discovered plugin version and items match.

    ```bash
    docker compose run --rm --no-deps check
    ```

## What just happened

Orbit calls ILibraryManager and uses the movie's numeric InternalId as the JSON key. Converting a GUID to text would produce a different key from the one returned by the Emby user items endpoint. IDs can change between runs.

## Next steps

[Inspect or remove the sandbox](deployment.md) or [run the full baseline](testing.md) to see the negative control.
