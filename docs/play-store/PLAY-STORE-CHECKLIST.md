# Google Play Store Publishing Checklist (`com.syubadubinstudios.indonesianbeauty`)

> **Creator:** Ariana Mischa Fadhila — **Syubadubin Studios**

## 1. Ready-to-Upload Artifacts

| Play Console Requirement | Local File / Artifact | Dimensions / Spec | Status |
|---|---|---|---|
| Signed Android App Bundle | `releases/IndonesianBeauty-v1.0.0-android-playstore.aab` (also attached to GitHub Release `v1.0.0`) | Multi-ABI (`arm64-v8a`, `x86_64`), API 24–36 | Ready |
| Direct Test / Sideload APK | `releases/IndonesianBeauty-v1.0.0-android-arm64.apk` (tested live on `HWAGS6-A` Android 10) | `arm64-v8a` signed AOT | Verified Live |
| Hi-Res App Icon | [`graphics/app-icon-512x512.png`](graphics/app-icon-512x512.png) | `512 × 512` PNG | Ready |
| Feature Graphic | [`graphics/feature-graphic-1024x500.png`](graphics/feature-graphic-1024x500.png) | `1024 × 500` PNG | Ready |
| Promo / TV Banner | [`graphics/promo-banner-1280x720.png`](graphics/promo-banner-1280x720.png) | `1280 × 720` PNG | Ready |
| Live Android Tablet Screenshots (10-inch / 7-inch / Landscape Phone) | [`screenshots/`](screenshots/) (`android-tablet-01-home.png` .. `android-tablet-07-credits.png`) | `1920 × 1200` real device captures | Captured Live |
| Store Listing Copy (`en-US`) | [`listing-en-US.md`](listing-en-US.md) | Title, Short & Full Desc, Release Notes | Ready |
| Store Listing Copy (`id-ID`) | [`listing-id-ID.md`](listing-id-ID.md) | Judul, Deskripsi Singkat & Lengkap | Ready |
| Privacy Policy Page | [`privacy-policy.html`](privacy-policy.html) | Bilingual EN/ID (host via GitHub Pages) | Ready |
| Data Safety & Families Form | [`data-safety-and-families.md`](data-safety-and-families.md) | 0 data collected, Ages 6–15, IARC 3+ / E | Ready |

## 2. Quick Upload Steps in Google Play Console

1. Create app **Indonesian Beauty** (Default language: `id-ID` or `en-US`, Type: **Game**, Free).
2. Enable GitHub Pages on `SyubadubinStudios/Indonesia.Beauty` (`main` → `/docs`) so the live Privacy Policy URL is:
   `https://syubadubinstudios.github.io/Indonesia.Beauty/play-store/privacy-policy.html`
3. Complete **App content** (Privacy Policy URL, Data Safety = No data collected, Target Audience = 6–15 Families, Content Rating = Everyone / 3+).
4. Fill **Main store listing** (`en-US` and `id-ID`) using `listing-en-US.md` & `listing-id-ID.md`, upload `app-icon-512x512.png`, `feature-graphic-1024x500.png`, and the live Android captures from `screenshots/`.
5. Upload `IndonesianBeauty-v1.0.0-android-playstore.aab` to **Internal testing** or **Production** track and submit for review!
