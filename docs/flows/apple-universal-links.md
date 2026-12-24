# Apple universal links

_Step 3 of 6 in the [reading order](../README.md#reading-order)._

iOS, iPadOS and macOS open a link in your app only when `/.well-known/apple-app-site-association` lists the app's id
and a path that matches the link.

## Example

```json
{
  "AppLinks": {
    "Apple": [
      {
        "AppId": "ABCDE12345.com.example.app",
        "Paths": [ "/orders/*", "/invite/*" ],
        "ExcludedPaths": [ "/orders/export/*" ]
      }
    ]
  }
}
```

serves:

```json
{
  "applinks": {
    "details": [
      {
        "appIDs": [ "ABCDE12345.com.example.app" ],
        "components": [
          { "/": "/orders/export/*", "exclude": true },
          { "/": "/orders/*" },
          { "/": "/invite/*" }
        ]
      }
    ]
  }
}
```

## Paths

- Empty `Paths` means every path (`*`).
- A path starts with `/` and may use `*` (any characters) and `?` (one character).
- `ExcludedPaths` come first, because Apple uses the first component that matches. Use them for pages the app can't
  show, such as file downloads.

The file uses the `components` format that iOS 13 and later read.

## The app side

The app needs the Associated Domains entitlement with `applinks:example.com`. Apple fetches the file through its own
CDN when the app is installed, so a change can take a while to reach devices.

---

<!-- nav -->
- Previous: [Android App Links](android-app-links.md)
- [Documentation home](../README.md)
- Next: [Share sign-ins and passkeys](share-credentials.md)
