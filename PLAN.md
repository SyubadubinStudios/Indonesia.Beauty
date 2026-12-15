# Indonesian Beauty — Master Development Roadmap (`PLAN.md`)

> **Tagline:** *Dress Your Dreams, Shine Your Style! — Cantik dengan Gayamu, Bersinar dengan Kreativitasmu!*  
> **Created by:** Ariana Mischa Fadhila — **Syubadubin Studios**  
> **Tech Stack:** .NET 10 · Avalonia UI · Blitz.Net (`Blitz.Net`, `Blitz.Net.Avalonia`, `Blitz.Net.Audio`, `Blitz.Net.Audio.OpenAL`) · Rodin MCP (GPT Image Flare) · `sprite-gen`

---

## 1. Product Vision & Creative Pillars

**Indonesian Beauty** is a joyful, child-friendly (ages 6–15), pastel Nusantara 2D fashion & beauty simulation game. Players become stylists, makeup artists, Batik & couture designers, salon owners, and magazine photographers celebrating Indonesia's rich cultural diversity from Aceh to Papua.

### Core Design Principles
- **Creativity Over Appearance Standards:** Contest scoring evaluates theme alignment (30%), color harmony (20%), creativity (20%), makeup & hair (15%), accessories (10%), and Nusantara heritage bonus (5%) — never skin tone or facial structure.
- **Child-Safe by Design:** Offline-first single-player experience, zero free-text chat, zero pay-to-win or loot boxes, zero intrusive ads, and a friendly math-based **Parental Gate** before PNG exports/sharing.
- **Tactile Couture UI/UX:** Editorial pastel luxury palette (warm ivory `#FFF9F5`, sakura rose `#E05A86`, Nusantara gold `#D4A359`, deep plum ink `#2C1E2F`), Double-Bezel nested cards, Fluid Island navigation, smooth spring transitions, live Blitz.Net 60 FPS particle VFX, animated `sprite-gen` breathing characters, and bilingual **English / Bahasa Indonesia** switching.
- **Signature Attribution:** Built-in smooth **side-scrolling credits ticker** and dedicated Credits Showcase crediting *"Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios"*.

---

## 2. Solution Architecture

```text
Indonesian.Beauty.slnx
├── src/
│   ├── IndonesianBeauty.Core/          # Zero-UI domain models, catalogs, AI Stylist, contest scorer,
│   │                                   # progression (Lv 1-100), story chapters, 19 Nusantara regions,
│   │                                   # boutique simulation, localization (EN/ID), JSON save service
│   ├── IndonesianBeauty.Engine/        # Blitz.Net 2D engine layer: layered FashionDollRenderer,
│   │                                   # interactive pixel MakeupBrushCanvas, live Canting BatikCanvas,
│   │                                   # NailArtCanvas, ParticleVfxEngine (petals, sparkles, confetti),
│   │                                   # RunwayStageScene, SideScrollingCreditsScene, ProceduralAudioEngine
│   └── IndonesianBeauty.App/           # .NET 10 + Avalonia UI desktop application:
│                                       # Custom Couture theme, Fluid Island navigation, BlitzView host,
│                                       # 12 interactive screens, Parental Gate, PNG Magazine Exporter,
│                                       # Automated --capture-screenshots pipeline
├── tests/
│   └── IndonesianBeauty.Tests/         # xUnit tests for scoring, AI stylist, progression, Batik/Makeup
│                                       # pixel buffers, localization parity, save/load round-trip
├── assets-src/                         # Raw Rodin MCP 2D art + sprite-gen animation workspaces
└── docs/                               # Bilingual EN/ID docs + live-captured screenshots
```

---

## 3. Phased Development Roadmap

### Phase 1 — Foundation, Asset Pipeline & Solution Architecture
- [x] Analyze `Indonesian-Beauty.txt` and `solution-design.md`.
- [x] Generate bespoke 2D art assets via Rodin MCP (`GenerateImageWithGptImageFlare`): Hero Key Art, Ayu Nusantara Doll, Kirana Stylist Mentor, Zahra Aceh Doll, App Emblem, and 5 Indonesian Cultural Backdrops (Borobudur, Ubud, Runway Palace, Raja Ampat, Monas).
- [x] Run `sprite-gen breathe --mode smooth` on character art to produce smooth multi-frame animated idle sprite loops.
- [x] Create `.NET 10` solution (`Indonesian.Beauty.slnx`) with `Core`, `Engine`, `App`, and `Tests` projects referencing `Blitz.Net`, `Blitz.Net.Avalonia`, `Blitz.Net.Audio`, and `Blitz.Net.Audio.OpenAL`.

### Phase 2 — Core Domain, Nusantara Catalogs & Intelligence (`IndonesianBeauty.Core`)
- [x] Bilingual Localization Engine (`EN` / `ID`) covering every screen, item, story chapter, and cultural trivia entry.
- [x] **Character Creator Model:** 12 Nusantara regional models (Ayu, Putri, Kirana, Zahra, Tiara, Intan, Citra, Melati, Nabila, Sekar, Naomi, Clara), 8 diverse skin tones, 5 face shapes, 5 eye styles, eyebrows, nose, lips, freckles, dimples, beauty mark, 6 expressions, 3 art style modes (Cute Doll, Fashion Princess, Anime Fashion).
- [x] **Rich Fashion & Beauty Catalogs:** Layered wardrobe across 10+ slots (Hair/Hijab, Top, Bottom, Dress, Outerwear/Selendang, Shoes, Jewelry, Headwear/Suntiang, Handheld, Aura Effects), color palettes, fabric patterns (Batik Parang, Kawung, Mega Mendung, Songket, Ulos, Tenun Ikat, Dayak, Sasirangan, Papua, Glitter Tulle, Custom Batik).
- [x] **19 Nusantara Regions Journey:** Cultural lore, signature unlocks, regional fashion briefs, and trivia quizzes from Aceh to Papua.
- [x] **10-Chapter Story Mode:** *The Journey to Indonesian Fashion Star* with playable chapter objectives and progressive unlocks.
- [x] **Rule-Based AI Fashion Stylist ("Kak Kirana"):** Color harmony engine (Analogous, Complementary, Pastel Triadic, Nusantara Gold), theme matching, and friendly creative styling hints.
- [x] **6-Criteria Fashion Contest Engine:** Weighted scoring + Daily Challenges + Nusantara Fashion Cup + Grand Final.
- [x] **Boutique & Progression System:** Level 1–100 rank titles, Beauty Coins & Fashion Gems economy, 9 upgradeable studio facilities, client styling briefs, and atomic JSON save/load persistence.

### Phase 3 — Blitz.Net 2D Rendering, Live Canvases & Procedural Audio (`IndonesianBeauty.Engine`)
- [x] **Memory-Efficient Layered Fashion Doll Renderer:** Zero-allocation hot draw loop with cached premultiplied `Texture2D` layers, smooth `sprite-gen` breathing animation playback, procedural Nusantara fabric pattern shaders, glitter shimmer pass, and pose interpolation.
- [x] **Interactive Live Makeup Studio Canvas:** Real-time feathered brush stamping onto a dedicated facial `Texture2D` buffer with Skin Prep spa sparkles, Foundation, Eyeshadow, Eyeliner, Blush, Highlighter, Lipstick/Gloss, Glitter, Face Gems, Mirror-Symmetry mode, Eraser, and bounded Undo stack.
- [x] **Living Batik & Fashion Designer Canvas (`Canting` Studio):** Interactive symmetry wax-drawing (Kawung radial, Parang diagonal, Songket grid, Mirror, Freehand), traditional Indonesian natural dyes, and live export into wearable garment textures!
- [x] **Interactive Nail Art Salon Canvas:** 5-nail painting canvas with polish, ombre gradients, mini Nusantara motifs, and rhinestone gems.
- [x] **VFX & Runway Engine:** Pooled particle system (Melati petals, Sakura blossoms, Golden fireflies, Brush sparkles, Runway spotlights, Celebration confetti, Camera flash).
- [x] **Side-Scrolling Credits Canvas:** Smooth 60 FPS horizontal ribbon with glittering trails and `sprite-gen` animated companions showcasing *"Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios"*.
- [x] **Procedural Nusantara Audio Engine:** Synthesized Pelog gamelan pentatonic chimes, kawaii UI pops, brush swooshes, sparkle arpeggios, camera shutter, and victory fanfares via `Blitz.Net.Audio` + `OpenAL`.

### Phase 4 — Couture Avalonia UI, Mini-Games & Photo Magazine (`IndonesianBeauty.App`)
- [x] Custom Avalonia Couture Design System (warm pastel editorial palette, Double-Bezel cards, Button-in-Button CTAs, 2-tier Fluid Island nav bar, smooth transitions, custom vector iconography).
- [x] Complete interactive views (Home Hub, Character Creator, Interactive Makeup Studio, Dress-Up & Hair Salon, Batik Designer Lab, Nusantara Fashion Journey Map, Runway Contest, Story Mode, My Dream Boutique, Creative Mini-Games Hub, Photo Studio Magazine with PNG Export + Parental Gate, Syubadubin Studios Credits & Parental Controls).

### Phase 5 — Quality Assurance, Live Screenshot Capture & Bilingual Documentation
- [x] Unit test suite (`IndonesianBeauty.Tests`) passing 100% (7/7) with zero warnings.
- [x] Memory & performance verification (pooled particles, cached textures, proper `IDisposable` cleanup).
- [x] Run automated `--capture-screenshots` mode to capture 12 authentic PNG screenshots of all major screens.
- [x] Publish complete bilingual documentation: `README.md`, `README.id.md`, `docs/architecture.md`, `docs/architecture.id.md`, `docs/gameplay-guide.md`, `docs/gameplay-guide.id.md`.

### Phase 6 — Future Expansion Horizons (Post-v1.0)
- [ ] Mobile builds (Android / iOS via Avalonia Mobile + `Blitz.Net.Android`/`iOS`) & WebAssembly build (`Blitz.Net.Blazor`).
- [ ] Optional moderated online Fashion Tournaments via ASP.NET Core Web API.
- [ ] Expanded 1,000+ garment asset packs and community Nusantara cultural consultant reviews.
