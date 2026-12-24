# MasonLab.AspNetCore.AppLinks documentation

How the package works, from first install to every file it serves. The project
[README](https://github.com/masonlab-one/app-links#readme) has the short pitch.

## Reading order

New to the package? Read [Getting started](getting-started.md) first. Every page ends with links to the previous and
next page in this order.

| Step | Page | What it covers |
| --- | --- | --- |
| 1 | [Getting started](getting-started.md) | Install, settings, mapping, and checking it works. |
| 2 | [Android App Links](flows/android-app-links.md) | `assetlinks.json`: package names, fingerprints, relations. |
| 3 | [Apple universal links](flows/apple-universal-links.md) | `apple-app-site-association`: app ids, paths, exclusions. |
| 4 | [Share sign-ins and passkeys](flows/share-credentials.md) | Credential sharing on Android and Apple. |
| 5 | [API reference](reference.md) | Every public type and setting. |
| 6 | [Troubleshooting and FAQ](troubleshooting.md) | Why an app doesn't open links, and other common questions. |

## Terms

- **Association file:** a JSON file on your site that names the apps allowed to act for it.
- **Fingerprint:** the SHA-256 hash of an Android app's signing certificate, as 32 colon-separated hex pairs.
- **App id:** an Apple app's team id and bundle id, joined by a dot (`ABCDE12345.com.example.app`).
