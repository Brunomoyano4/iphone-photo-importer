<p align="center">
  <img src="docs/icon.png" width="96" alt="">
</p>

<h1 align="center">iPhone Photo Importer</h1>

<p align="center">
  <b>Copy photos and videos from your iPhone (or Android phone) to a Windows PC. See them, pick what you want, done.</b><br>
  <a href="README.es.md">Leer en español</a>
</p>

![iPhone Photo Importer](docs/screenshot-en.png)

Getting photos off an iPhone on Windows is a pain: File Explorer doesn't show every folder, and the Photos app takes forever to load. **iPhone Photo Importer** is a small, free app that shows everything on your iPhone as thumbnails, grouped by month, and copies only what you choose.

## Features

- **See everything**: every photo and video as a thumbnail, grouped by month (newest first), with a month list to jump around.
- **Pick what you want**: click, Shift+click for a range, or "Select new" for a whole month. Double-click to view it full size first. Shortcuts: **Ctrl+A** selects all new, **Esc** clears the selection and **F5** reloads the iPhone.
- **Only copies what's new**: it remembers what you already imported and marks it "✓ On PC".
- **Works with Android too**: connect it, unlock it and choose *File transfer* in the USB notification. It reads the photos and videos in `DCIM` (camera, screenshots…) and `Pictures`, on internal storage and the SD card, and groups them by month using each photo's date.
- **One folder per phone, organized by month**: `Pictures\iPhone\Bruno's iPhone\2026-11\IMG_1234.HEIC`, keeping the date each photo was taken. The first time you connect a phone it asks for its folder name. Each phone is recognized by its serial number, so two phones with the same name (or with photos that have the same file names) don't get mixed up. If you imported with an earlier version (no per-phone folder), the app offers to move those photos into the phone's folder so they aren't copied again.
- **Live Photos shown once**, with their short video copied alongside (optional).
- **Safe**: every file is checked to arrive complete, nothing on your iPhone is deleted or changed unless you ask for it, and nothing leaves your PC.
- **Free up space (optional)**: "Delete from the iPhone what's already on this PC…" deletes from the iPhone only the files that are in the destination folder with the same name and size (checked again right before each one). A Live Photo is only deleted if its short video is on the PC too. It always asks first; if you use iCloud Photos, they're also deleted from iCloud and your other devices.
- **Handles a locked iPhone**: the copy pauses and resumes when you unlock it. If a file fails while the iPhone is unlocked, it moves on and shows you the list of failed files at the end (they stay selected so you can retry).
- **Made for long copies**: the PC doesn't go to sleep while copying, progress shows on the taskbar, and the button flashes when it's done.
- **Warns you when the iPhone hides its newest photos** and explains how to fix it.
- **English and Spanish.**
- **Tiny**: one ~100 KB file, no installer, no internet, no Apple account.

## Download

1. Go to [**Releases**](https://github.com/Brunomoyano4/iphone-photo-importer/releases/latest) and download `iPhonePhotoImporter.exe`.
2. Run it. Windows SmartScreen may warn you because the app isn't code-signed: click **More info → Run anyway**. (Or [build it yourself](#build-from-source).)

Requires Windows 10 or 11 (it uses .NET Framework 4.8, which is already part of Windows).

## How to use

1. Connect your iPhone with a USB cable and unlock it. Tap **Trust** if it asks.
2. Open the app. Months start appearing right away; the first read after plugging in can take a few minutes on large libraries.
3. Click the photos and videos you want, then **Copy to PC**.

**With Android:** connect it, unlock it and in the USB notification choose **File transfer** (on some phones, *MTP* or *Transfer files*). In "Charging only" mode the PC can't see the photos.

> **Tip:** for big copies, set Auto-Lock to *Never* (Settings → Display & Brightness) so the iPhone doesn't lock mid-copy. If it does, the app waits and continues when you unlock it.

## Troubleshooting

**The iPhone doesn't show up.** Unlock it and tap *Trust*. If it doesn't appear under *This PC* in File Explorer either, install **Apple Devices** (or iTunes) from the Microsoft Store to get Apple's USB driver.

**The Android phone doesn't show up.** Unlock it and, in the USB notification, choose *File transfer*. If you don't see the notification, unplug and replug the cable. Some cables only charge: try another one.

**My newest photos are missing** (iPhone). Sometimes the iPhone keeps an outdated list of what it shares over USB. The app shows a warning when this seems to be happening. It has to be fixed on the iPhone:

1. Restart the iPhone, reconnect it and click **Reload**.
2. If that's not enough: *Settings → General → Transfer or Reset iPhone → Reset → Reset Location & Privacy*. It doesn't delete photos or data; apps will ask for permissions again and you'll need to tap *Trust* again.

**iCloud Photos with "Optimize iPhone Storage".** Originals that only live in iCloud aren't on the phone, so they can't be copied over USB. Download them from [icloud.com/photos](https://www.icloud.com/photos) or with iCloud for Windows.

**I can't open .HEIC photos or iPhone videos.** Install the free *HEIF Image Extensions* from the Microsoft Store (some videos also need *HEVC Video Extensions*). Or set the iPhone to *Settings → Photos → Transfer to Mac or PC → Automatic* to get JPGs (slower to copy).

## Build from source

No Visual Studio needed: run **`build.bat`**. It uses the C# compiler that ships with Windows and creates `iPhonePhotoImporter.exe`.

How it works: it talks to the phone through the Windows Shell (`IShellItem`, `IShellItemImageFactory`, `IFileOperation`) over the Windows Portable Devices connection (the same for iPhone and Android), the same path File Explorer uses, but reading only what's needed. Which folder belongs to which phone is stored in a hidden `.dispositivos.txt` inside the destination folder. Code comments are in Spanish.

`iPhonePhotoImporter.exe --demo` opens the app with sample pictures (that's how the screenshots were made).

## License

[MIT](LICENSE) © Andros Blandon

Not affiliated with Apple. iPhone is a trademark of Apple Inc.

If this saved you a headache, a ⭐ helps other people find it.
