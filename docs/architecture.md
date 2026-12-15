# Indonesian Beauty — Technical Architecture & Optimization Guide

> **Created by Ariana Mischa Fadhila from Syubadubin Studios**  
> [Baca versi Bahasa Indonesia](architecture.id.md) · [Back to README](../README.md)

---

## 1. Layered Solution Architecture

Indonesian Beauty separates domain logic, real-time 2D rendering/audio, and desktop UI into three focused `.NET 10` assemblies plus an automated test project:

```mermaid
flowchart LR
    App["IndonesianBeauty.App\n(Avalonia UI 11.3 + Couture Theme)"]
    Engine["IndonesianBeauty.Engine\n(Blitz.Net 1.0 2D Renderer, VFX & OpenAL Audio)"]
    Core["IndonesianBeauty.Core\n(Models, Catalogs, AI Stylist, Scorer, JSON Save)"]
    Tests["IndonesianBeauty.Tests\n(xUnit Verification Suite)"]

    App --> Engine
    App --> Core
    Engine --> Core
    Tests --> Engine
    Tests --> Core
```

### Project Responsibilities
- **`IndonesianBeauty.Core`**: Zero-UI, pure C# domain models (`CharacterProfile`, `EquippedLook`, `MakeupState`, `PlayerProfile`), `NusantaraCatalog` (12 characters, 8 skin tones, 60+ layered garments, 19 regions, 10 story chapters, 6 contests, 9 facilities), `AiFashionStylist` (offline HSV color-harmony & rule-based stylist), `ContestScoringService` (exact 6-criteria weighted evaluator), `LocalizationService` (EN/ID), and atomic `PlayerSaveService` + math `ParentalGateChallenge`.
- **`IndonesianBeauty.Engine`**: Real-time 2D engine powered by **Blitz.Net**:
  - `IndonesianBeautyGame`: Multi-stage `Blitz.Net.Game` (`840×700` framebuffer) handling 9 live stages, mouse/touch painting, runway spotlights, camera flash, magazine rendering, PNG export, and side-scrolling credits.
  - `FashionDollRenderer`: Anti-aliased SDF + procedural Nusantara fabric pattern rasterizer caching the layered `360×540` composite doll `Texture2D` and blink-aware eye textures.
  - `MakeupCanvasBuffer`: Dedicated `256×256` premultiplied `Texture2D` supporting soft radial brushes, mirror symmetry, glitter scatter, face gems, eraser, and bounded 10-step Undo snapshots.
  - `BatikCanvasBuffer`: Dedicated `256×256` interactive Canting wax/dye canvas with 5 symmetry modes and 4 heritage pattern stamps that sample directly onto the doll's garments in real time.
  - `NailArtCanvasBuffer`: Interactive 5-nail salon renderer with click hit-testing.
  - `VfxParticlePool`: Pre-allocated fixed-size struct array (`Particle[280]`) for zero-GC-per-frame Melati petals, Sakura blossoms, golden fireflies, sparkles, hearts, soap bubbles, and celebration confetti.
  - `NusantaraAudioEngine`: Procedural Pelog gamelan pentatonic loop and studio SFX synthesized at startup into `Blitz.Net.Audio.AudioClip` buffers and played via `AudioMixer` + `OpenALAudioOutput.CreateOrFallback`.
- **`IndonesianBeauty.App`**: Avalonia UI desktop shell featuring `CoutureTheme`, 2-tier Fluid Island Navigation, `BlitzView` high-quality compositor hosting, 12 studio views, `SideScrollingCreditsBar`, Parental Gate overlay modal, and headless `--capture-screenshots` automation.

---

## 2. Performance & Memory Optimization Best Practices

1. **Zero-Allocation Hot Render Loop (`VfxParticlePool`)**: All 280 VFX particles live in a contiguous value-type `struct Particle[]` array recycled in place, eliminating per-frame heap allocations and GC pauses at 60 FPS.
2. **Dirty-Signature Composite Caching (`FashionDollRenderer`)**: Procedural Batik/Songket/Ulos/Tenun fabric shading and SDF doll geometry are rasterized once into a cached `360×540` `Texture2D` whenever customization parameters or the `BatikCanvasBuffer.Version` change. Every subsequent 60 FPS frame draws via a single fast premultiplied `SpriteBatch.Draw` blit plus breathing/blink interpolation.
3. **Direct Packed `uint` Pixel Access (`ColorUtil`)**: Pixel writes on `MakeupCanvasBuffer`, `BatikCanvasBuffer`, and `FashionDollRenderer` operate directly on `Texture2D.Pixels` (`uint[]` premultiplied RGBA) with `[MethodImpl(MethodImplOptions.AggressiveInlining)]` helpers—zero intermediate `System.Drawing` or managed bitmap copies.
4. **Runtime-Optimized Asset Sizes (`AssetCache`)**: Raw `1536×1024` Rodin artwork is downscaled cleanly during asset preparation to `960×640` backdrops and `320×480` 8-frame `sprite-gen` strips, decoded lazily via Blitz.Net's dependency-free `PngCodec.Decode` and cached once in memory.
5. **Bounded Undo Stack**: `MakeupCanvasBuffer` caps its undo history at 10 snapshots (`~2.5 MB` max), guaranteeing predictable memory bounds during extended kid painting sessions.
6. **Atomic Save Persistence**: `PlayerSaveService` writes JSON to a `.tmp` sibling file before atomically replacing `player-profile.json`, preventing save corruption if the app exits unexpectedly.
7. **Deterministic Disposal**: `MainWindow.OnClosed` saves player progress and explicitly disposes `NusantaraAudioEngine` (releasing OpenAL devices) and `IndonesianBeautyGame`.

---

## 3. 2D Art & `sprite-gen` Animation Pipeline

1. **Concept & Art Generation (Rodin MCP — `GenerateImageWithGptImageFlare`)**:
   - Generated transparent-background pastel anime Nusantara showcase characters (`doll-ayu-java.png`, `doll-kirana-bali.png`, `doll-zahra-aceh.png`), the glossy heart-lotus app emblem (`app-emblem.png`), and 6 wide Indonesian cultural backdrops (`hero-boutique.png`, `bg-borobudur.png`, `bg-ubud-palace.png`, `bg-runway-palace.png`, `bg-raja-ampat.png`, `bg-monas-jakarta.png`).
2. **Smooth Breathing Sprite Animation (`sprite-gen`)**:
   - Each character portrait is resized to `320×480`, expanded into an 8-frame loop, and animated via:
     ```bash
     sprite-gen breathe --mode smooth --depth 0.016 --depth-x 0.030 --breaths 1 <in-dir> <out-dir>
     ```
   - `sprite-gen` measures each character's head/torso anatomy and outputs smooth breathing frames plus `breathe.json` metadata, which are packed into a single `2560×480` horizontal sprite strip (`ayu-idle-strip.png`, `kirana-idle-strip.png`, `zahra-idle-strip.png`) played smoothly by Blitz.Net `TextureRegion` slicing.
