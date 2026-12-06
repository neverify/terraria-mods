# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.0.0-alpha.2] - 2026-12-06

### Fixed

- Crash when approaching the world border under specific circumstances.

## [2.0.0-alpha.1] - 2026-11-06

### Added

- Config option for suppressing map lighting updates.

### Changed

- Improved performance by disabling the vanilla lighting engine completely.
- Improved performance by implementing load balancing in the rendering engine.
- Automatically disable light smoothing when "Brightness Override" config option is enabled.
- Automatically lock lighting mode to "Color" when "Brightness Override" config option is enabled.
- Replaced config option "Lighting Area Size Offset" with "Lighting Padding".
- Renamed config option "Map Lighting Override" to "Update Map Lighting".

### Removed

- Ability to have "Brightness Override" config option enabled while retaining normal map lighting.
- Config option "Disable Light Smoothing".

## [1.4.0] - 2026-10-27

### Added

- Config option for offsetting the size of the lighting area.

### Changed

- Slightly improved performance by default.

## [1.3.0] - 2026-10-25

### Added

- Two commands: /map and /clearmap.

### Changed

- Simplified "Brightness" config option description.

## [1.2.0] - 2026-10-15

### Added

- Keybinds to toggle the brightness override and increase and decrease brightness.

## [1.1.4] - 2026-09-18

### Changed

- Updated to TerrariaModder 0.4.1.

## [1.1.3] - 2026-08-26

### Changed

- Updated mod icon.

## [1.1.2] - 2026-08-16

### Fixed

- Disabling the mod in TerrariaModder Vault causing a crash.

## [1.1.1] - 2026-08-15

### Changed

- Improved reliability.

## [1.1.0] - 2026-07-12

### Added

- Overriding the lighting of the map.
- Configuration option for map lighting brightness.

## [1.0.1] - 2026-07-11

### Changed

- Renamed config option "UseLowQualityLightSmoothing" to "DisableLightSmoothing".

## [1.0.0] - 2026-07-11

### Added

- Initial release
