# AddisEats Delivery API (Day 14 - Secure File Uploads)

RESTful food delivery API implementing secure buffered multipart file uploads, signature validation, safe disk storage, and caching policies.

## Upload Flows

1. **Menu Item Photograph (Public Read):**
   - Upload: `POST /api/v1/menu-items/{id}/photo` (Restricted to `VerifiedRestaurant`).
   - Read: `GET /api/v1/menu-items/{id}/photo` (Public, `Cache-Control: public, max-age=604800`).
2. **Order Delivery Confirmation Photograph (Private Read):**
   - Upload: `POST /api/v1/orders/{id}/confirmation-photo` (Restricted to `Courier` or `Restaurant`).
   - Read: `GET /api/v1/orders/{id}/confirmation-photo` (Resource-authorized: customer, restaurant, or courier; `Cache-Control: private, no-store`).

## File Storage & Security Rules

- **Storage Location:** Stored in dedicated `uploads/` directory completely outside `wwwroot` and excluded from git via `.gitignore`.
- **Random GUID Filenames:** Files are stored as `${Guid.NewGuid():N}{ext}`. Client-supplied filenames are never used on the filesystem, eliminating path traversal (`../`) attacks by design.
- **Magic Byte Verification:** Inspects the first 8 bytes of each file for valid JPEG (`FF D8 FF`), PNG (`89 50 4E 47`), and WebP (`RIFF`) magic signatures. A renamed executable (`.exe` renamed to `.jpg`) is detected and rejected.
- **Stream Rewind:** After reading header magic bytes, the stream position is rewound (`stream.Position = 0`) before saving to disk.
- **Replacement Cleanup:** When an updated photograph is uploaded, the existing file is deleted from disk to prevent unreferenced orphan files.

## Error Codes

| Code | Status | Meaning |
|---|---|---|
| `FILE_EMPTY` | 400 | Zero-byte file received |
| `FILE_TOO_LARGE` | 400 | File exceeds 5 MB limit |
| `FILE_TYPE_NOT_ALLOWED` | 400 | Extension not in allow-list (.jpg, .jpeg, .png, .webp) |
| `INVALID_SIGNATURE` | 400 | Magic bytes mismatch declared file format |
| `FILE_REQUIRED` | 400 | No file part provided in multipart request |
| `PHOTO_NOT_FOUND` | 404 | Resource does not have an attached photo |
