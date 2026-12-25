# Troubleshooting and FAQ

_Step 6 of 6 in the [reading order](README.md#reading-order)._

## The app starts, but links still open in the browser

- **Redirects.** Both platforms refuse a file reached through a redirect. If your site redirects `example.com` to
  `www.example.com`, the file must answer on the host in the link, and each host needs its own entitlement or intent
  filter.
- **Wrong Android fingerprint.** A Play release is signed with the Play app signing key, not your upload key. Copy the
  SHA-256 from Play Console.
- **Apple's CDN.** Apple caches the file. Reinstall the app, or use the `?mode=developer` associated domain while
  testing.
- **A proxy or CDN in front.** Check that it doesn't rewrite `Content-Type`, cache a 404, or block `/.well-known/`.

## The app refuses to start with `OptionsValidationException`

The message names each bad setting by the key it was bound from, under the section you passed to `AddAppLinks`, for
example `Mobile:Links:Android:0:Sha256CertFingerprints`, and the app by its package name or app id when that is valid:
`(Android app com.example.app)`. Options set in code are named by list position instead, such as `Android[0]`. Fix
those entries; the rules are in the [API reference](reference.md).

## An app isn't ready yet

The package name is often known long before the release signing key's fingerprint, and a staging site may have only one
platform. Set `SkipIncompleteApps` to `true` to leave such an app out instead of refusing to start:

```json
{
  "AppLinks": {
    "SkipIncompleteApps": true,
    "Android": [ { "PackageName": "com.example.app" } ]
  }
}
```

The app is logged as a warning at startup and left out of the served file. A malformed value still stops the app.

## The file answers 404

No app is configured for that platform, or the section wasn't passed to `AddAppLinks`. Check that the section name
matches your settings (`AppLinks` by default).

## The file answers 401 or 403

Another middleware runs first, such as a custom authentication middleware or a firewall rule. The endpoints themselves
allow anonymous callers.

## Can I change the files without a restart?

No. The files are built once from the settings. Association changes are rare and the platforms cache them anyway.

---

<!-- nav -->
- Previous: [API reference](reference.md)
- [Documentation home](README.md)
