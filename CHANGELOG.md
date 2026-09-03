# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [3.0.0] - 
### Added
- Added a full multi-step Setup Wizard for first-time setup and later access (protected by parental PIN)
- Wizard steps:
	- Welcome screen
	- Shortcut selection – supports 12 slots, with file browsing.
	- Parental PIN – users can set a custom password, verified by confirmation.
	- Bakground image upload – user can upload and apply a custom launcher background.
	- Startup option – allows toggling auto-launch with Windows
- Removed shortcuts.ini and replaced it with settings.json
- Presitant data is stored in settings.json
	- Shortcuts
	- Background
	- Parental pin

---

## [2.1.0] - 2025-07-25
### Added
- Changed the way the hiding of startmenu and explorer is delt with

### Fixed
- Fixed issue causing windows store apps to not load.

---

## [2.0.0] - Unreleased
### Added
- Removed the need to modify the windows shell
- Added a static button for parent shortcut (code protected)
- Added static exit button (code protected)

---

## [1.4.0] - Unreleased
### Added
- Added a parent folder shortcut (includes quick launch applications like control pannel and is protexcted by parent code)

---

## [1.3.0] - 2023-07-30
### Added
- Add parental code protection to specific shortcuts (default code: 9678)

---

## [1.2.0] - 2023-07-24
### Added
- enabled it to be installed to any folder

---

## [1.1.0] - 2023-07-16
### Added
- Custom background support (Background.jpg)

---

## [1.0.0] - 2023-07-10
### Added
- Initial release of SimpleLauncher
- Windows shell replacment
- Customizable shortcuts using shortcut.ini
- Simple child friendly interface

---

## [Unreleased]
### Planned
- Setup wizard for initial configuration and parental password setup
- Background image customization
- Drag-and-drop shortcut management in the UI
- Logging
