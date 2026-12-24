# Getting started

_Step 1 of 6 in the [reading order](README.md#reading-order)._

## 1. Install

```sh
dotnet add package MasonLab.AspNetCore.AppLinks
```

## 2. Add your apps to settings

```json
{
  "AppLinks": {
    "Android": [
      {
        "PackageName": "com.example.app",
        "Sha256CertFingerprints": [ "14:6D:E9:83:C5:73:06:50:D8:EE:B9:95:2F:34:FC:64:16:A0:83:42:E6:1D:BE:A8:8A:04:96:B2:3F:CF:44:E5" ]
      }
    ],
    "Apple": [
      { "AppId": "ABCDE12345.com.example.app" }
    ]
  }
}
```

Leave a platform out, or its list empty, when you have no app for it: its file then answers 404.

## 3. Register and map

```csharp
using MasonLab.AspNetCore.AppLinks;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAppLinks(builder.Configuration.GetSection(AppLinksOptions.SectionName));

var app = builder.Build();
app.MapAppLinks();
app.Run();
```

Prefer code? Use the other overload:

```csharp
builder.Services.AddAppLinks(options =>
{
    var android = new AndroidAppLink { PackageName = "com.example.app" };
    android.Sha256CertFingerprints.Add(fingerprint);
    options.Android.Add(android);
    options.Apple.Add(new AppleAppLink { AppId = "ABCDE12345.com.example.app" });
});
```

## 4. Check it

The settings are checked when the app starts. A bad entry stops it with a message such as:

```text
AppLinks:Apple:0:AppId 'com.example.app' is not a team id and bundle id such as ABCDE12345.com.example.app.
```

Then open both files on the deployed site:

```sh
curl -i https://example.com/.well-known/assetlinks.json
curl -i https://example.com/.well-known/apple-app-site-association
```

Each should answer `200` with `Content-Type: application/json`, straight away and without a redirect.

## How a request is served

```mermaid
sequenceDiagram
    autonumber
    participant OS as Android or iOS
    participant Site as Your site
    participant Docs as Association files (built once)

    Note over Site,Docs: At startup the settings are checked, then both files are written once
    OS->>Site: GET /.well-known/assetlinks.json
    Site->>Docs: Android file
    alt An Android app is configured
        Docs-->>Site: JSON bytes
        Site-->>OS: 200, application/json, Cache-Control
    else No Android app
        Site-->>OS: 404
    end
```

---

<!-- nav -->
- [Documentation home](README.md)
- Next: [Android App Links](flows/android-app-links.md)
