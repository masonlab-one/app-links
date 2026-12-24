# Android App Links

_Step 2 of 6 in the [reading order](../README.md#reading-order)._

Android opens a link in your app only when `/.well-known/assetlinks.json` on the link's host lists the app's package
name and a fingerprint of a certificate that signed it.

## Example

```json
{
  "AppLinks": {
    "Android": [
      {
        "PackageName": "com.example.app",
        "Sha256CertFingerprints": [
          "14:6D:E9:83:C5:73:06:50:D8:EE:B9:95:2F:34:FC:64:16:A0:83:42:E6:1D:BE:A8:8A:04:96:B2:3F:CF:44:E5"
        ]
      }
    ]
  }
}
```

serves:

```json
[
  {
    "relation": [ "delegate_permission/common.handle_all_urls" ],
    "target": {
      "namespace": "android_app",
      "package_name": "com.example.app",
      "sha256_cert_fingerprints": [ "14:6D:E9:83:C5:73:06:50:D8:EE:B9:95:2F:34:FC:64:16:A0:83:42:E6:1D:BE:A8:8A:04:96:B2:3F:CF:44:E5" ]
    }
  }
]
```

## Which fingerprints to list

- **Released app:** the **app signing key** from Play Console (Setup, App signing). Google re-signs your upload, so the
  upload key alone is not enough.
- **Local and test builds:** add the upload or debug key's fingerprint as well, so links work before release
  (`keytool -list -v -keystore debug.keystore`).

Fingerprints are compared upper case; lower case in settings is accepted and served upper case.

## Relations

Empty `Relations` means `AndroidRelations.HandleAllUrls`. To share sign-ins as well, list both; see
[Share sign-ins and passkeys](share-credentials.md).

## The app side

The app's manifest needs an intent filter with `android:autoVerify="true"` for your host. Android checks the file when
the app is installed or updated, not on every link.

---

<!-- nav -->
- Previous: [Getting started](../getting-started.md)
- [Documentation home](../README.md)
- Next: [Apple universal links](apple-universal-links.md)
