# API reference

_Step 5 of 6 in the [reading order](README.md#reading-order)._

## Registration

| Member | What it does |
| --- | --- |
| `services.AddAppLinks(IConfiguration)` | Binds `AppLinksOptions` from a section (usually `AppLinks`) and checks it at startup. |
| `services.AddAppLinks(Action<AppLinksOptions>)` | The same, set in code. |
| `endpoints.MapAppLinks()` | Maps `GET` and `HEAD` for both files. Throws if `AddAppLinks` wasn't called. Returns a convention builder for both. |
| `AppLinksEndpointRouteBuilderExtensions.AssetLinksPath` | `/.well-known/assetlinks.json` |
| `AppLinksEndpointRouteBuilderExtensions.AppleAppSiteAssociationPath` | `/.well-known/apple-app-site-association` |

## `AppLinksOptions`

| Setting | Default | Meaning |
| --- | --- | --- |
| `Android` | empty | The Android apps. Empty: the Android file answers 404. |
| `Apple` | empty | The Apple apps. Empty: the Apple file answers 404. |
| `CacheDuration` | 1 hour | `Cache-Control: public, max-age`. Zero sends `no-cache`. Negative is refused. |
| `SkipIncompleteApps` | `false` | Leave out, with a startup warning, an Android app with no package name or no fingerprint, and an Apple app with no app id. Off: such an app is refused. Malformed values are refused either way. |
| `SectionName` (constant) | `AppLinks` | The usual configuration section. |

## `AndroidAppLink`

| Setting | Rule |
| --- | --- |
| `PackageName` | Required. Dotted Java package name, such as `com.example.app`. Unique. |
| `Sha256CertFingerprints` | At least one. 32 hex pairs separated by colons. Served upper case. |
| `Relations` | Empty means `HandleAllUrls`. Each must start with `delegate_permission/`. |

`AndroidRelations.HandleAllUrls` and `AndroidRelations.GetLoginCredentials` hold the two common relations.

## `AppleAppLink`

| Setting | Default | Rule |
| --- | --- | --- |
| `AppId` | | Required. Ten upper-case letters or digits, a dot, the bundle id. Unique. |
| `Paths` | every path | Each starts with `/`. |
| `ExcludedPaths` | none | Each starts with `/`. Listed before `Paths`. |
| `UniversalLinks` | `true` | Lists the app under `applinks`. |
| `WebCredentials` | `false` | Lists the app under `webcredentials`. One of the two must be on. |

## Behaviour you can rely on

- Both files are written once, at the first request after startup, and never change while the app runs. Restart to
  pick up new settings.
- Responses never redirect and never need authentication.
- The endpoints are excluded from OpenAPI documents.

---

<!-- nav -->
- Previous: [Share sign-ins and passkeys](flows/share-credentials.md)
- [Documentation home](README.md)
- Next: [Troubleshooting and FAQ](troubleshooting.md)
