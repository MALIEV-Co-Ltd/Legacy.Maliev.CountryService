# Country image verification for [#101](https://github.com/MALIEV-Co-Ltd/Legacy.Maliev.CountryService/issues/101)

The [protected image job](https://github.com/MALIEV-Co-Ltd/Legacy.Maliev.CountryService/actions/runs/52055585802/job/160956515818) built the API and removed its tag. This separate diagnostic checks the API's original entry point, framework and package files inside a fresh image. Keep the diagnostic out of the Docker context and off main.

## Inputs

| Checkout | Revision | Tracked files |
| --- | --- | ---: |
| Country | `1614ed7bdb131ad4ed788e637c59ecc23f5097a5` | 108 |
| ServiceDefaults | `abfd1a32cd6b4e96cd7657eb662d90f0d3dd9de0` | 194 |
| CompatibilityContracts | `fe17b8cea8ace3eef5434f8b29c9038f5c975613` | 33 |

The separate peer checkouts verify the pins. The original Dockerfile retrieves its own public peer sources. Only the pristine Country checkout is the build context. The caller checks Git trees, stage-zero entries, checkout bytes, Dockerfile, ignore rules and the PowerShell CRLF conversion. It records the actual Dockerfile frontend and resolves the two observed Microsoft image indexes to Linux AMD64 manifests. A change of the floating tags stops the comparison.

## Offline checks

From this directory with Python 3.11 or newer and Git on Linux, run the following commands. These tests require no daemon or network.

```sh
python3 -B -W error -m unittest discover
python3 -B -O -W error -m unittest discover
```

`runtime-packages.json` records each deployed package's version, asset path, NuGet SHA-512 content hash and extracted DLL SHA-256 from the verified Release graph. The probe compares the whole deployed graph and all package DLL bytes. Six project DLL identities are observations for this build. They may differ across build paths.

## Isolated run

The [diagnostic workflow](../../.github/workflows/country-net11-isolated-image-proof.yml) is limited to a draft's opening event on a dedicated branch pair. It requires a disposable Linux AMD64 runner and its local Docker engine. An anonymous build needs public access for the base images, operating system dependencies, Git and NuGet. No registry login, publisher, credentials, service account or deployment is used.

The caller starts the resulting image by ID with the image's original numeric non-root user and command. The container has a read-only root, a small temporary filesystem, no external network, no published ports, no extra capabilities and explicit CPU, process and memory limits. Its read-only fixture uses a one-use public verification key, a disabled cache and an unused loopback database address. No live services, authentication requests or database are required. The sole request is an anonymous loopback GET to `/countries/liveness`. Require HTTP 200 with the exact body `Healthy` and verify both 11.0.1 runtime mappings in the original process.

Compare the three original artifact entries against the run, job, candidate and tree. Check the probe digest in the build receipt and require the same image ID, successful cleanup of the container, fixture and owned tag, and a successful first attempt. Raw logs, settings and image layers are excluded. A partial receipt or cleanup failure cannot pass. This result covers isolated liveness only. Database readiness, authenticated routes, publisher behavior and deployment have separate gates.
