# Day 14 Exercises: Secure File Uploads

## Exercise 1: Storage Layer & Git Ignore
- Implemented `IFileStorage` with `SaveAsync`, `OpenAsync`, and `DeleteAsync`.
- `LocalFileStorage` persists files to an `uploads/` directory outside the web application root.
- Registered as scoped in `Program.cs`.
- Added `uploads/` to repository `.gitignore` so uploaded binary files are never committed.

## Exercise 2 & 3: Upload Endpoint & Validation Allow-List
- Created `POST /api/v1/menu-items/{id}/photo` decorated with `[RequestSizeLimit(5 * 1024 * 1024)]` (5 MB limit).
- Validates:
  - Empty files -> `400 FILE_EMPTY`
  - Oversized files (> 5 MB) -> `400 FILE_TOO_LARGE`
  - Disallowed extensions -> `400 FILE_TYPE_NOT_ALLOWED` (accepts only `.jpg`, `.jpeg`, `.png`, `.webp` using case-insensitive check).

## Exercise 4: Magic Byte Signature Check
- Read the first 8 bytes of the file stream to verify actual content matches format headers:
  - JPEG: `0xFF, 0xD8, 0xFF`
  - PNG: `0x89, 0x50, 0x4E, 0x47`
  - WebP: `0x52, 0x49, 0x46, 0x46` (RIFF)
- **Test:** Renamed a plain-text file to `sample.jpg` and uploaded it.
- **Result:** Rejected with `400 Bad Request` and error code `INVALID_SIGNATURE`.

## Exercise 5: Stream Rewind
- **Finding:** Reading the magic bytes consumes the first 8 bytes of the stream.
- Omitting `stream.Position = 0;` causes the file to be written to disk missing its header signature, corrupting the image file. Rewinding before copying ensures complete file integrity.

## Exercise 6: GUID Filename Generation
- Files are saved as `${Guid.NewGuid():N}{ext}`.
- Original client-provided filename (`file.FileName`) is saved separately for display purposes.
- Returns `201 Created` with a `Location` header pointing to `GET /api/v1/menu-items/{id}/photo`.

## Exercise 7: Serving Files & Cache Policies
- `GET /api/v1/menu-items/{id}/photo`:
  - Publicly accessible menu dish image.
  - Returns `Cache-Control: public, max-age=604800` (cachable by browser/CDN for 7 days).
- `GET /api/v1/orders/{id}/confirmation-photo`:
  - Private delivery confirmation photograph containing customer premises.
  - Requires resource authorization (owner, restaurant, or courier).
  - Returns `Cache-Control: private, no-store` to prevent caching on intermediate proxies.

## Exercise 8: Orphan Replacement Cleanup
- When a new photo is uploaded for a menu item or order, the previous file (`PhotoStoredName`) is deleted via `_fileStorage.DeleteAsync(...)`.
- Uploading three successive photos leaves only the latest file on disk.
