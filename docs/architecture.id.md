# Indonesian Beauty — Arsitektur Teknis & Panduan Optimasi

> **Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios**  
> [Read English version](architecture.md) · [Kembali ke README.id.md](../README.id.md)

---

## 1. Arsitektur Solusi Berlapis

Indonesian Beauty memisahkan logika domain, engine rendering/audio 2D real-time, dan antarmuka desktop ke dalam tiga proyek `.NET 10` yang terstruktur serta satu proyek unit test otomatis:

```mermaid
flowchart LR
    App["IndonesianBeauty.App\n(Avalonia UI 11.3 + Tema Couture)"]
    Engine["IndonesianBeauty.Engine\n(Blitz.Net 1.0 2D Renderer, VFX & Audio OpenAL)"]
    Core["IndonesianBeauty.Core\n(Model, Katalog, AI Stylist, Skor, Simpan JSON)"]
    Tests["IndonesianBeauty.Tests\n(Pengujian xUnit)"]

    App --> Engine
    App --> Core
    Engine --> Core
    Tests --> Engine
    Tests --> Core
```

### Tanggung Jawab Proyek
- **`IndonesianBeauty.Core`**: Model domain C# murni tanpa ketergantungan UI (`CharacterProfile`, `EquippedLook`, `MakeupState`, `PlayerProfile`), `NusantaraCatalog` (12 model Nusantara, 8 warna kulit, 60+ busana berlapis, 19 wilayah, 10 bab cerita, 6 kontes, 9 fasilitas butik), `AiFashionStylist` (analisis harmoni warna HSV offline), `ContestScoringService` (penilaian berbobot 6 kriteria), `LocalizationService` (ID/EN), serta `PlayerSaveService` atomik + Gerbang Orang Tua.
- **`IndonesianBeauty.Engine`**: Lapisan game 2D real-time berbasis **Blitz.Net**:
  - `IndonesianBeautyGame`: Kelas `Blitz.Net.Game` multi-panggung (`840×700`) untuk 9 mode panggung live, input lukis kuas/canting, sorotan runway, kilatan kamera, ekspor PNG, dan pita kredit berjalan.
  - `FashionDollRenderer`: Rasterizer boneka fashion anime 2D anti-aliased dengan motif wastra Nusantara prosedural (Batik Parang, Kawung, Mega Mendung, Songket, Ulos, Tenun Ikat, Dayak, Sasirangan, Papua, hingga Batik kustom pemain) yang di-cache ke `Texture2D 360×540`.
  - `MakeupCanvasBuffer`: Buffer `Texture2D 256×256` untuk lukis makeup langsung dengan kuas lembut, simetri cermin, glitter, permata wajah, penghapus, dan riwayat Undo terbatas.
  - `BatikCanvasBuffer`: Kanvas canting `256×256` dengan 5 mode simetri dan 4 stempel motif Nusantara yang langsung membungkus pakaian model secara live.
  - `NailArtCanvasBuffer`: Kanvas interaktif salon 5 kuku.
  - `VfxParticlePool`: Pool partikel pra-alokasi (`struct Particle[280]`) bebas alokasi GC per frame untuk kelopak Melati, Sakura, kunang-kunang emas, bintang kilau, hati pastel, gelembung spa, dan konfeti.
  - `NusantaraAudioEngine`: Synthesizer prosedural musik latar gamelan Pelog pentatonis dan efek suara kawaii memakai `Blitz.Net.Audio` + `OpenALAudioOutput`.
- **`IndonesianBeauty.App`**: Aplikasi desktop Avalonia UI dengan sistem desain `CoutureTheme` (tipografi *Plus Jakarta Sans* & *Playfair Display*, kartu *Double-Bezel*, tombol *Button-in-Button*, navigasi *Fluid Island* 2-baris, `SideScrollingCreditsBar`, modal Gerbang Orang Tua, dan mode `--capture-screenshots`).

---

## 2. Best Practice Performa & Efisiensi Memori

1. **Zero-GC Render Loop (`VfxParticlePool`)**: Seluruh 280 partikel menggunakan array value-type `struct Particle[]` yang didaur ulang tanpa membuat objek heap baru per frame sehingga berjalan mulus di 60 FPS.
2. **Cache Komposit Berbasis Signature (`FashionDollRenderer`)**: Motif kain prosedural dan geometri SDF model hanya dirender ulang saat konfigurasi busana/karakter atau versi `BatikCanvasBuffer` berubah; setiap frame berikutnya hanya melakukan blit tekstur cepat dengan animasi bernapas dan kedipan mata alami.
3. **Manipulasi Pixel `uint` Langsung (`ColorUtil`)**: Penulisan pixel pada buffer Makeup, Batik, dan Model mengakses `Texture2D.Pixels` secara langsung dengan inline helper—hemat memori dan sangat responsif.
4. **Ukuran Aset Teroptimasi (`AssetCache`)**: Ilustrasi Rodin dioptimalkan ke `960×640` (latar) dan `320×480` per frame strip `sprite-gen`, dimuat secara lazy dengan `PngCodec.Decode` bawaan Blitz.Net dan di-cache satu kali.
5. **Batas Riwayat Undo Terukur**: `MakeupCanvasBuffer` membatasi snapshot Undo maksimal 10 langkah (`~2,5 MB`) agar memori selalu aman walau anak-anak melukis dalam waktu lama.
6. **Penyimpanan JSON Atomik**: `PlayerSaveService` menulis ke berkas `.tmp` sebelum mengganti `player-profile.json` agar progres pemain aman dari kerusakan berkas.
7. **Pembersihan Sumber Daya Terjamin**: `MainWindow.OnClosed` menyimpan progres terakhir serta melepas `NusantaraAudioEngine` (OpenAL) dan `IndonesianBeautyGame` secara bersih.

---

## 3. Pipeline Seni 2D & Animasi `sprite-gen`

1. **Generasi Aset 2D (Rodin MCP — `GenerateImageWithGptImageFlare`)**:
   - Menghasilkan karakter pameran anime Nusantara transparan (`doll-ayu-java.png`, `doll-kirana-bali.png`, `doll-zahra-aceh.png`), emblem aplikasi (`app-emblem.png`), serta 6 latar budaya Indonesia (`hero-boutique.png`, `bg-borobudur.png`, `bg-ubud-palace.png`, `bg-runway-palace.png`, `bg-raja-ampat.png`, `bg-monas-jakarta.png`).
2. **Animasi Bernapas Halus (`sprite-gen`)**:
   - Setiap karakter dijalankan melalui:
     ```bash
     sprite-gen breathe --mode smooth --depth 0.016 --depth-x 0.030 --breaths 1 <in-dir> <out-dir>
     ```
   - Hasil 8 frame animasi bernapas yang mulus dikemas ke strip horizontal `2560×480` (`ayu-idle-strip.png`, `kirana-idle-strip.png`, `zahra-idle-strip.png`) dan diputar langsung oleh Blitz.Net.
