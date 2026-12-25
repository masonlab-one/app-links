<p align="center"><img src="https://raw.githubusercontent.com/masonlab-one/app-links/main/assets/logo.png" alt="MasonLab" width="96"></p>

# MasonLab.AspNetCore.AppLinks

[![CI](https://github.com/masonlab-one/app-links/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/masonlab-one/app-links/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/MasonLab.AspNetCore.AppLinks?label=NuGet)](https://www.nuget.org/packages/MasonLab.AspNetCore.AppLinks)
[![NuGet downloads](https://img.shields.io/nuget/dt/MasonLab.AspNetCore.AppLinks?label=downloads)](https://www.nuget.org/packages/MasonLab.AspNetCore.AppLinks)
[![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT OR Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-blue)](https://github.com/masonlab-one/app-links#licence)
[![Docs](https://img.shields.io/badge/docs-docs.masonlab.one-2563EB)](https://docs.masonlab.one/packages/app-links/)

Serve the files that let your Android and iOS apps open your site's links and share its sign-ins, straight from
`appsettings.json`.

Android App Links need `/.well-known/assetlinks.json`. Apple universal links, shared web credentials and passkeys need
`/.well-known/apple-app-site-association`. Both must be served as JSON, without redirects, at exactly those paths, and
both fail silently: a wrong fingerprint or a missing team id just means the app never opens. Most teams copy static
files around and find out in production.

`MasonLab.AspNetCore.AppLinks` writes both files from configuration, checks every entry at startup, and serves them
with the right content type and caching. A platform with no app answers 404.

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
      { "AppId": "ABCDE12345.com.example.app", "Paths": [ "/orders/*" ], "WebCredentials": true }
    ]
  }
}
```

```csharp
builder.Services.AddAppLinks(builder.Configuration.GetSection(AppLinksOptions.SectionName));
var app = builder.Build();
app.MapAppLinks();
```

Depends only on ASP.NET Core. Targets .NET 10 and 11. Trim- and AOT-safe.

## Install

```sh
dotnet add package MasonLab.AspNetCore.AppLinks
```

## What it serves

| Path | For | Built from |
| --- | --- | --- |
| `/.well-known/assetlinks.json` | Android App Links, Credential Manager | `AppLinks:Android` |
| `/.well-known/apple-app-site-association` | Universal links, shared web credentials, passkeys | `AppLinks:Apple` |

- **Several apps per site.** List each app (a customer app and an admin app, or a debug build) as its own entry.
- **Checked at startup.** A malformed package name, fingerprint, app id or path, or an app listed twice, stops the app
  with a message naming the setting by its configuration key and the app by its package name or app id. Set
  `SkipIncompleteApps` to leave out an app that isn't fully set up yet.
- **Served right.** `application/json`, `Cache-Control: public, max-age=3600` (change it with `CacheDuration`),
  `GET` and `HEAD`, anonymous even behind a fallback authorization policy, and left out of OpenAPI documents.
- **404 when empty.** A platform with no app answers 404, so a site without an iOS app doesn't claim one.

## Documentation

The full guide, with a page per platform, is on [docs.masonlab.one](https://docs.masonlab.one/packages/app-links/).
Start with [Getting started](https://github.com/masonlab-one/app-links/blob/main/docs/getting-started.md).

## Licence

Licensed under either of [MIT](https://github.com/masonlab-one/app-links/blob/main/LICENSE-MIT) or
[Apache-2.0](https://github.com/masonlab-one/app-links/blob/main/LICENSE-APACHE), at your option.

## Contributing

See [CONTRIBUTING.md](https://github.com/masonlab-one/app-links/blob/main/CONTRIBUTING.md). Security issues:
[SECURITY.md](https://github.com/masonlab-one/app-links/blob/main/SECURITY.md).
