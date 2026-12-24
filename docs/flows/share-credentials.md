# Share sign-ins and passkeys

_Step 4 of 6 in the [reading order](../README.md#reading-order)._

Passwords and passkeys saved for your site can be offered in your app too. Both platforms use the same association
files for this.

## Android

Add `AndroidRelations.GetLoginCredentials` to the app's relations. Keep `HandleAllUrls` if the app also opens links.

```json
{
  "PackageName": "com.example.app",
  "Sha256CertFingerprints": [ "14:6D:E9:83:C5:73:06:50:D8:EE:B9:95:2F:34:FC:64:16:A0:83:42:E6:1D:BE:A8:8A:04:96:B2:3F:CF:44:E5" ],
  "Relations": [ "delegate_permission/common.handle_all_urls", "delegate_permission/common.get_login_creds" ]
}
```

## Apple

Set `WebCredentials` to `true`. The app id is then listed under `webcredentials`.

```json
{ "AppId": "ABCDE12345.com.example.app", "WebCredentials": true }
```

An app that only shares sign-ins and opens no links sets `UniversalLinks` to `false`. An entry with both off is refused
at startup, because it would serve nothing.

The app needs the Associated Domains entitlement with `webcredentials:example.com`.

---

<!-- nav -->
- Previous: [Apple universal links](apple-universal-links.md)
- [Documentation home](../README.md)
- Next: [API reference](../reference.md)
