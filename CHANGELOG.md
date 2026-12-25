# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the public API (tracked
in `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

## [0.2.0] - 2026-12-25

### Added

- `AppLinksOptions.SkipIncompleteApps` (off by default) leaves out, with a warning at startup, an Android app with no
  package name or no fingerprint, or an Apple app with no app id, instead of refusing to start. Malformed values are
  still refused.

### Fixed

- Validation messages name the section the options were bound from (for example `Mobile:Links:Android:0`) instead of
  always `AppLinks`, name options set in code by list position (`Android[0]`), and name each app by its package name or
  app id.

## [0.1.0] - 2026-12-24

### Added

- First release of `MasonLab.AspNetCore.AppLinks`, targeting .NET 10 and 11.
