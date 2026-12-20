# Scope and limitations

## Compatibility

The pinned server identifies itself as Emby 4.10.2.0. The reference interface is `net8.0 with Emby 4.10.2.0 assemblies`. The registry advertises Linux targets `amd64 arm64 arm/v7`. The recorded run used x86_64 and the release workflow builds for Linux amd64. Other targets have no recorded validation here.

## Project isolation

Interactive source checkouts of this repository share the default Compose project on the same Docker engine. Their local credentials can differ. Running reset from one checkout can remove the other's volumes. Use automatic test names for parallel tests and [explicit release project names](deployment.md) for side-by-side inspection.

## Coverage boundary

The example targets the .NET 8 server assemblies supplied by Emby 4.10.2.0. Premiere and remote metadata providers are outside the scenario. Review [configuration](configuration.md) before testing another release.
