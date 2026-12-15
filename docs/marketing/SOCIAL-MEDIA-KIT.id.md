# Indonesian Beauty — Social Media Marketing Kit (Bahasa Indonesia)

> **Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios**  
> [Read English Social Media Kit](SOCIAL-MEDIA-KIT.md) · [Kembali ke README.id.md](../../README.id.md)

Paket konten marketing siap unggah untuk **Instagram Feed / Carousel (4:5 & 1:1)**, **Instagram Story / TikTok / Reels / YouTube Shorts (9:16)**, serta **YouTube / X / LinkedIn Banner (16:9)** — memadukan ilustrasi key art dari **Rodin MCP (GPT Image Flare)** dan **tangkapan layar in-game nyata berketerangan**.

---

## 1. Galeri Aset Marketing Siap Posting (`docs/marketing/social-cards/`)

### A. Instagram Carousel 6 Slide (1080 × 1350 · Format 4:5)

| Slide 1 — Launch Cover | Slide 2 — In-Game Home & Animasi `sprite-gen` |
|---|---|
| ![Slide 1](social-cards/01-ig-launch-cover-1080x1350.png) | ![Slide 2](social-cards/02-carousel-ingame-home-1080x1350.png) |

| Slide 3 — In-Game Makeup Mirror & AI Stylist | Slide 4 — In-Game Lab Batik & 19 Wilayah |
|---|---|
| ![Slide 3](social-cards/03-carousel-ingame-makeup-dressup-1080x1350.png) | ![Slide 4](social-cards/04-carousel-ingame-batik-nusantara-1080x1350.png) |

| Slide 5 — In-Game Runway 6 Kriteria & Majalah | Slide 6 — In-Game Butik & Mini-Game Nail Art |
|---|---|
| ![Slide 5](social-cards/05-carousel-ingame-runway-magazine-1080x1350.png) | ![Slide 6](social-cards/06-carousel-ingame-boutique-minigames-1080x1350.png) |

### B. Square Feature Spotlight (1080 × 1080), Vertical Story/Reels (1080 × 1920) & Wide Banner (1920 × 1080)

| Square Spotlight (1:1) | Story / TikTok / Reels (9:16) |
|---|---|
| ![Square Spotlight](social-cards/09-ig-square-makeup-batik-art-1080x1080.png) | ![Vertical Story](social-cards/07-story-reels-vertical-1080x1920.png) |

| YouTube / X / LinkedIn Press Banner (16:9) |
|---|
| ![Wide Banner](social-cards/08-youtube-x-banner-1920x1080.png) |

### C. Ilustrasi Key Art Mentah dari Rodin MCP (`docs/marketing/art-raw/`)
- [`keyart-trio-square.png`](art-raw/keyart-trio-square.png) — Trio Model Nusantara (Aceh, Jawa, Bali)
- [`keyart-runway-vertical.png`](art-raw/keyart-runway-vertical.png) — Putri Runway Istana Nusantara (Vertikal)
- [`keyart-banner-wide.png`](art-raw/keyart-banner-wide.png) — Banner Borobudur & Kebaya Sakura (Lebar)
- [`keyart-makeup-batik-square.png`](art-raw/keyart-makeup-batik-square.png) — Meja Makeup & Canting Batik Emas

---

## 2. Rekomendasi Caption & Hashtag Siap Posting

### Post 1 — Instagram Carousel Peluncuran (Slide 01–06)
> **Cantik dengan Gayamu, Bersinar dengan Kreativitasmu!**
>
> Kenalkan **Indonesian Beauty** — game fashion, makeup, desain Batik, dan butik 2D Nusantara yang 100% ramah anak, karya **Ariana Mischa Fadhila dari Syubadubin Studios**!
>
> Geser untuk melihat tampilan nyata di dalam game:
> - **12 Model Nusantara & 8 Warna Kulit** dari Aceh hingga Papua
> - **Cermin Makeup Kuas Live** lengkap dengan Simetri Cermin, glitter & permata wajah
> - **Lab Batik Canting Hidup**: lukis motif Kawung, Parang, & Songket lalu langsung pakai di model!
> - **Kontes Runway 6 Kriteria Ramah Anak**: menilai kreativitas & harmoni warna, bukan standar fisik!
> - **Majalah Indonesian Beauty**: foto di Borobudur, Ubud, Monas, Raja Ampat & simpan PNG aman dengan Gerbang Orang Tua.
>
> Dibangun dengan **.NET 10 + Avalonia UI + Blitz.Net**.
>
> `#IndonesianBeauty #SyubadubinStudios #GameIndonesia #FashionNusantara #BatikIndonesia #GameRamahAnak #IndieGameID #DotNet10 #AvaloniaUI #BlitzNet`

### Post 2 — Instagram Story / TikTok / Reels (`07-story-reels-vertical-1080x1920.png`)
> Rias model Nusantara, lukis kain Batik sendiri, lalu melenggang di runway istana!
> **Indonesian Beauty** — karya **Ariana Mischa Fadhila (Syubadubin Studios)**.
> Cantik dengan gayamu, bersinar dengan kreativitasmu!

### Post 3 — X / Twitter / LinkedIn (`08-youtube-x-banner-1920x1080.png`)
> Memperkenalkan **Indonesian Beauty** oleh **Ariana Mischa Fadhila (Syubadubin Studios)** — game fashion & kecantikan 2D Nusantara yang dibangun dengan **.NET 10, Avalonia UI & Blitz.Net**.
> Dilengkapi 12 model daerah, kuas makeup interaktif, Lab Batik Canting siap pakai, jelajah 19 provinsi, AI Stylist offline, dan audio gamelan Pelog prosedural!

---

## 3. Cara Render Ulang Paket Marketing

```bash
dotnet run --project src/IndonesianBeauty.App/IndonesianBeauty.App.csproj -- --capture-marketing docs/marketing/social-cards
```
