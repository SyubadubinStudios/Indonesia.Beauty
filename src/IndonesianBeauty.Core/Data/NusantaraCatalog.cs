using IndonesianBeauty.Core.Models;

namespace IndonesianBeauty.Core.Data;

public static class NusantaraCatalog
{
    public static IReadOnlyList<SkinTonePreset> SkinTones { get; } =
    [
        new("porcelain-ivory", "Ivory Pearl", "Putih Gading", 0xFCE5D4u, 0xE6C2ACu, 0xFFF3EAu),
        new("fair-peach", "Warm Ivory", "Kuning Langsat Cerah", 0xF7D7BEu, 0xDDB294u, 0xFFE9D8u),
        new("langsat-gold", "Golden Langsat", "Kuning Langsat", 0xEEC4A2u, 0xCE9C76u, 0xFBDAC0u),
        new("warm-sawo", "Honey Sawo", "Sawo Matang Cerah", 0xDFA882u, 0xBC8058u, 0xF0C3A2u),
        new("classic-sawo", "Classic Sawo", "Sawo Matang", 0xC98D67u, 0xA26844u, 0xDDA684u),
        new("caramel-bronze", "Nusantara Caramel", "Karamel Nusantara", 0xB27550u, 0x8A5233u, 0xC98F6Bu),
        new("deep-cocoa", "Warm Espresso", "Cokelat Hangat", 0x8F593Cu, 0x6B3D24u, 0xAA7355u),
        new("ebony-velvet", "Eastern Velvet", "Eksotis Papua", 0x6D412Bu, 0x4E2B1Au, 0x885942u)
    ];

    public static IReadOnlyList<CharacterPreset> Characters { get; } =
    [
        new("ayu", "Ayu", "Central Java", "Jawa Tengah",
            "Pastel kebaya, royal Parang batik & jasmine sanggul", "Kebaya pastel, batik Parang & sanggul melati",
            "warm-sawo", FaceShape.Oval, EyeShape.AnimeSparkle, 0x4E2C1Cu,
            "hair-sanggul-melati", 0x2B1B17u, "top-kebaya-sakura", "bottom-batik-parang", "head-melati-crown", "ayu"),
        new("putri", "Putri", "West Java (Sunda)", "Jawa Barat (Sunda)",
            "Graceful Sundanese kebaya & blooming pastel embroidery", "Kebaya Sunda anggun & bordir pastel",
            "langsat-gold", FaceShape.Heart, EyeShape.Round, 0x5A3522u,
            "hair-wavy-princess", 0x33201Au, "top-kebaya-sunda", "bottom-batik-megamendung", "head-siger-sunda", null),
        new("kirana", "Kirana", "Bali", "Bali",
            "Luminous Balinese lace kebaya, songket & frangipani", "Kebaya brokat Bali, kamen songket & bunga kamboja",
            "warm-sawo", FaceShape.Oval, EyeShape.Almond, 0x6E421Bu,
            "hair-bali-waves", 0x3A2419u, "top-kebaya-bali", "bottom-kamen-songket", "head-kamboja-pin", "kirana"),
        new("zahra", "Zahra", "Aceh", "Aceh",
            "Chic pastel silk hijab & golden Aceh embroidered kurung", "Hijab sutra pastel & baju kurung sulam emas Aceh",
            "langsat-gold", FaceShape.Round, EyeShape.AnimeSparkle, 0x46281Cu,
            "hair-hijab-silk", 0xC6DECBu, "top-kurung-aceh", "bottom-songket-gold", "head-hijab-brooch", "zahra"),
        new("tiara", "Tiara", "Minangkabau", "Minangkabau",
            "Sumatran golden songket & shimmering royal Suntiang", "Songket emas Minang & mahkota Suntiang berkilau",
            "classic-sawo", FaceShape.Oval, EyeShape.CatEyes, 0x44241Cu,
            "hair-sleek-bun", 0x231614u, "top-kurung-minang", "bottom-songket-minang", "head-suntiang-gold", null),
        new("intan", "Intan", "Kalimantan", "Kalimantan",
            "Dayak geometric beadwork & luminous river-stone jewels", "Motif manik-manik Dayak & perhiasan berkilau",
            "caramel-bronze", FaceShape.Heart, EyeShape.Almond, 0x3D231Au,
            "hair-twin-braids", 0x241715u, "top-dayak-vest", "bottom-sasirangan-skirt", "head-dayak-feathers", null),
        new("citra", "Citra", "Papua", "Papua",
            "Vibrant Papua heritage motifs & Cenderawasih golden accents", "Motif tradisional Papua & aksen emas Cenderawasih",
            "ebony-velvet", FaceShape.Round, EyeShape.Round, 0x3A2016u,
            "hair-curly-crown", 0x1E1412u, "top-papua-festive", "bottom-papua-weave", "head-cenderawasih-tiara", null),
        new("melati", "Melati", "Betawi (Jakarta)", "Betawi (Jakarta)",
            "Cheerful pastel Kebaya Encim with floral lace", "Kebaya Encim Betawi ceria dengan renda bunga",
            "fair-peach", FaceShape.Oval, EyeShape.AnimeSparkle, 0x4A2E20u,
            "hair-bob-ribbon", 0x2F1E1Au, "top-kebaya-encim", "bottom-batik-betawi", "head-ribbon-bow", null),
        new("nabila", "Nabila", "Makassar", "Makassar",
            "Airy sheer Baju Bodo pastel & South Sulawesi silk", "Baju Bodo sutra pastel cerah khas Sulawesi Selatan",
            "classic-sawo", FaceShape.Heart, EyeShape.Almond, 0x4B2B1Eu,
            "hair-high-ponytail", 0x271916u, "top-baju-bodo", "bottom-sarung-bugis", "head-bando-emas", null),
        new("sekar", "Sekar", "Yogyakarta", "Yogyakarta",
            "Classic royal Yogya Kawung batik & serene gold brooch", "Batik Kawung klasik Yogyakarta & bros emas anggun",
            "warm-sawo", FaceShape.Long, EyeShape.Almond, 0x492B1Du,
            "hair-sanggul-melati", 0x261815u, "top-kebaya-kartini", "bottom-batik-kawung", "head-melati-crown", null),
        new("naomi", "Naomi", "East Nusa Tenggara (NTT)", "Nusa Tenggara Timur",
            "Handwoven Tenun Ikat artistry & sunrise coral jewelry", "Tenun Ikat tangan NTT & perhiasan koral senja",
            "deep-cocoa", FaceShape.Square, EyeShape.CatEyes, 0x442519u,
            "hair-wavy-princess", 0x241714u, "top-tenun-cape", "bottom-tenun-ikat", "head-ntt-crescent", null),
        new("clara", "Clara", "Manado", "Manado",
            "Breezy tropical resort elegance & pastel floral couture", "Gaya tropis elegan Manado & bunga pastel ceria",
            "porcelain-ivory", FaceShape.Oval, EyeShape.Round, 0x553A2Au,
            "hair-twin-tails", 0x4D3022u, "top-tropical-blouse", "bottom-floral-pleats", "head-hibiscus-clip", null)
    ];

    public static IReadOnlyList<WardrobeItem> Wardrobe { get; } =
    [
        // --- HAIR STYLES (12) ---
        new("hair-sanggul-melati", "Javanese Melati Sanggul", "Sanggul Melati Jawa", GarmentSlot.Hair, "sanggul",
            FashionStyleTag.Traditional | FashionStyleTag.Formal | FashionStyleTag.Royal, 0x2B1B17u, 0xFFFDF8u, FabricPatternType.Solid, "jateng", 0, true, 4),
        new("hair-bali-waves", "Ubud Flowing Waves", "Rambut Gelombang Ubud", GarmentSlot.Hair, "long-wavy",
            FashionStyleTag.ModernEthnic | FashionStyleTag.Princess | FashionStyleTag.Tropical, 0x3A2419u, 0x7A5038u, FabricPatternType.Solid, "bali", 0, true, 4),
        new("hair-hijab-silk", "Pastel Silk Hijab", "Hijab Sutra Pastel", GarmentSlot.Hair, "hijab-draped",
            FashionStyleTag.Hijab | FashionStyleTag.ModernEthnic | FashionStyleTag.Formal, 0xC6DECBu, 0xE6C37Au, FabricPatternType.Solid, "aceh", 0, true, 5),
        new("hair-hijab-rose", "Sakura Organza Hijab", "Hijab Organza Sakura", GarmentSlot.Hair, "hijab-layered",
            FashionStyleTag.Hijab | FashionStyleTag.Princess | FashionStyleTag.Party, 0xF7C6D8u, 0xF4D48Au, FabricPatternType.GlitterTulle, "aceh", 180, true, 5),
        new("hair-wavy-princess", "Starlight Princess Waves", "Gelombang Putri Bintang", GarmentSlot.Hair, "princess-long",
            FashionStyleTag.Princess | FashionStyleTag.Party | FashionStyleTag.Wedding, 0x4C2D24u, 0xD98FB5u, FabricPatternType.Solid, null, 0, true, 4),
        new("hair-twin-tails", "Kawaii Sakura Twin-Tails", "Kuncir Dua Kawaii", GarmentSlot.Hair, "twin-tails",
            FashionStyleTag.Kawaii | FashionStyleTag.Cute | FashionStyleTag.Casual, 0x5A362Du, 0xF49BBBu, FabricPatternType.Solid, null, 0, true, 3),
        new("hair-high-ponytail", "Runway High Ponytail", "Kuncir Tinggi Runway", GarmentSlot.Hair, "ponytail",
            FashionStyleTag.Streetwear | FashionStyleTag.Casual | FashionStyleTag.School, 0x2A1A18u, 0x9C6854u, FabricPatternType.Solid, null, 0, true, 3),
        new("hair-twin-braids", "Kalimantan Pearl Braids", "Kepang Mutiara Dayak", GarmentSlot.Hair, "twin-braids",
            FashionStyleTag.Cute | FashionStyleTag.Traditional | FashionStyleTag.Festival, 0x261816u, 0xE5B567u, FabricPatternType.Solid, "kalbar", 150, true, 4),
        new("hair-bob-ribbon", "Betawi Chic Bob", "Bob Chic Betawi", GarmentSlot.Hair, "bob",
            FashionStyleTag.Cute | FashionStyleTag.ModernEthnic | FashionStyleTag.School, 0x2E1D1Au, 0xF29BB8u, FabricPatternType.Solid, "jakarta", 0, true, 3),
        new("hair-sleek-bun", "Royal Songket Bun", "Sanggul Klasik Istana", GarmentSlot.Hair, "royal-bun",
            FashionStyleTag.Royal | FashionStyleTag.Formal | FashionStyleTag.Traditional, 0x221514u, 0xD9A94Eu, FabricPatternType.Solid, "sumbar", 160, true, 4),
        new("hair-curly-crown", "Radiant Curly Halo", "Rambut Keriting Berkilau", GarmentSlot.Hair, "curly-halo",
            FashionStyleTag.Festival | FashionStyleTag.Cute | FashionStyleTag.Tropical, 0x211513u, 0x7A4F3Au, FabricPatternType.Solid, "papua", 0, true, 5),
        new("hair-fantasy-ombre", "Aurora Pastel Fantasy Hair", "Rambut Fantasi Aurora", GarmentSlot.Hair, "fantasy-long",
            FashionStyleTag.Princess | FashionStyleTag.Kawaii | FashionStyleTag.Party, 0xD6B4F7u, 0xF7A8C8u, FabricPatternType.GlitterTulle, null, 320, false, 5),

        // --- TOPS (12) ---
        new("top-kebaya-sakura", "Sakura Brocade Kebaya", "Kebaya Brokat Sakura", GarmentSlot.Top, "kebaya-modern",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Princess, 0xF5AFC6u, 0xDFB164u, FabricPatternType.LaceBrocade, "jateng", 0, true, 5),
        new("top-kebaya-sunda", "Pastel Sunda Kebaya", "Kebaya Sunda Pastel", GarmentSlot.Top, "kebaya-sunda",
            FashionStyleTag.Traditional | FashionStyleTag.Formal | FashionStyleTag.Wedding, 0xE7D4F5u, 0xE4BE74u, FabricPatternType.LaceBrocade, "jabar", 0, true, 4),
        new("top-kebaya-bali", "Ubud Lace Kebaya", "Kebaya Brokat Ubud", GarmentSlot.Top, "kebaya-bali",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Festival, 0xFDEAE0u, 0xE6B15Cu, FabricPatternType.LaceBrocade, "bali", 0, true, 5),
        new("top-kebaya-encim", "Betawi Floral Kebaya Encim", "Kebaya Encim Betawi", GarmentSlot.Top, "kebaya-encim",
            FashionStyleTag.Traditional | FashionStyleTag.Cute | FashionStyleTag.ModernEthnic, 0xFFE3ECu, 0xE76F97u, FabricPatternType.LaceBrocade, "jakarta", 0, true, 4),
        new("top-kebaya-kartini", "Royal Kartini Kebaya", "Kebaya Kartini Klasik", GarmentSlot.Top, "kebaya-modern",
            FashionStyleTag.Traditional | FashionStyleTag.Royal | FashionStyleTag.Formal, 0xFFF3E2u, 0xD4A14Eu, FabricPatternType.Solid, "yogya", 140, true, 4),
        new("top-kurung-aceh", "Aceh Embroidered Kurung", "Baju Kurung Sulam Aceh", GarmentSlot.Top, "baju-kurung",
            FashionStyleTag.Traditional | FashionStyleTag.Hijab | FashionStyleTag.Royal, 0xFAF2E1u, 0xD8A84Eu, FabricPatternType.SongketGold, "aceh", 0, true, 5),
        new("top-kurung-minang", "Minang Royal Tunic", "Baju Kurung Songket Minang", GarmentSlot.Top, "baju-kurung",
            FashionStyleTag.Traditional | FashionStyleTag.Royal | FashionStyleTag.Formal, 0xD86C8Au, 0xE5B85Bu, FabricPatternType.SongketGold, "sumbar", 200, true, 5),
        new("top-baju-bodo", "Makassar Silk Baju Bodo", "Baju Bodo Sutra Makassar", GarmentSlot.Top, "baju-bodo",
            FashionStyleTag.Traditional | FashionStyleTag.Party | FashionStyleTag.Festival, 0xF9B8A0u, 0xE7BA62u, FabricPatternType.GlitterTulle, "sulsel", 0, true, 5),
        new("top-dayak-vest", "Dayak Beaded Couture Top", "Atasan Manik Dayak", GarmentSlot.Top, "ethnic-vest",
            FashionStyleTag.Traditional | FashionStyleTag.Festival | FashionStyleTag.ModernEthnic, 0xE67E66u, 0xF3D478u, FabricPatternType.DayakBeads, "kalbar", 180, true, 4),
        new("top-papua-festive", "Papua Cenderawasih Top", "Atasan Motif Papua", GarmentSlot.Top, "ethnic-vest",
            FashionStyleTag.Traditional | FashionStyleTag.Festival | FashionStyleTag.Tropical, 0xD88C54u, 0xF3C969u, FabricPatternType.PapuaMotif, "papua", 180, true, 5),
        new("top-tenun-cape", "NTT Tenun Ikat Cape", "Atasan Cape Tenun NTT", GarmentSlot.Top, "cape-blouse",
            FashionStyleTag.ModernEthnic | FashionStyleTag.Streetwear | FashionStyleTag.Formal, 0xE29D87u, 0x5C8DA3u, FabricPatternType.TenunIkat, "ntt", 160, true, 4),
        new("top-tropical-blouse", "Bandung Pastel Street Jacket", "Jaket Pastel Kreatif Bandung", GarmentSlot.Top, "pastel-jacket",
            FashionStyleTag.Streetwear | FashionStyleTag.Casual | FashionStyleTag.Kawaii | FashionStyleTag.School, 0xF7C6D9u, 0xB8E0D2u, FabricPatternType.Solid, "jabar", 0, true, 3),

        // --- BOTTOMS (10) ---
        new("bottom-batik-parang", "Solo Gold Parang Batik", "Kain Batik Parang Emas", GarmentSlot.Bottom, "kain-lilit",
            FashionStyleTag.Traditional | FashionStyleTag.Royal | FashionStyleTag.Formal, 0xF3DFBCu, 0xA8763Eu, FabricPatternType.BatikParang, "jateng", 0, true, 5),
        new("bottom-batik-kawung", "Yogyakarta Kawung Batik", "Kain Batik Kawung Yogya", GarmentSlot.Bottom, "kain-lilit",
            FashionStyleTag.Traditional | FashionStyleTag.Formal | FashionStyleTag.ModernEthnic, 0xEAD6B8u, 0x8D5D34u, FabricPatternType.BatikKawung, "yogya", 0, true, 5),
        new("bottom-batik-megamendung", "Cirebon Mega Mendung Skirt", "Rok Batik Mega Mendung", GarmentSlot.Bottom, "flared-midi",
            FashionStyleTag.ModernEthnic | FashionStyleTag.Cute | FashionStyleTag.Traditional, 0xA9C8E8u, 0x5A7FB2u, FabricPatternType.BatikMegaMendung, "jabar", 0, true, 5),
        new("bottom-kamen-songket", "Bali Golden Kamen Songket", "Kamen Songket Emas Bali", GarmentSlot.Bottom, "kain-lilit",
            FashionStyleTag.Traditional | FashionStyleTag.Royal | FashionStyleTag.Festival, 0xFAF0D7u, 0xD9A74Au, FabricPatternType.SongketGold, "bali", 0, true, 5),
        new("bottom-songket-gold", "Palembang Royal Songket", "Songket Emas Palembang", GarmentSlot.Bottom, "kain-lilit",
            FashionStyleTag.Traditional | FashionStyleTag.Royal | FashionStyleTag.Hijab, 0xF6E6C6u, 0xD69D3Du, FabricPatternType.SongketGold, "sumsel", 0, true, 5),
        new("bottom-songket-minang", "Minang Rose Songket", "Songket Mawar Minang", GarmentSlot.Bottom, "kain-lilit",
            FashionStyleTag.Traditional | FashionStyleTag.Royal | FashionStyleTag.Wedding, 0xE6A1B4u, 0xE4BA5Cu, FabricPatternType.SongketGold, "sumbar", 180, true, 5),
        new("bottom-sasirangan-skirt", "Banjar Sasirangan Pleats", "Rok Lipit Sasirangan", GarmentSlot.Bottom, "flared-midi",
            FashionStyleTag.ModernEthnic | FashionStyleTag.Festival | FashionStyleTag.Cute, 0xE3B7E8u, 0xF3A6B8u, FabricPatternType.Sasirangan, "kalsel", 140, true, 4),
        new("bottom-tenun-ikat", "NTT Sunset Tenun Skirt", "Rok Tenun Ikat NTT", GarmentSlot.Bottom, "kain-lilit",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Tropical, 0xD98C72u, 0x4A7A8Cu, FabricPatternType.TenunIkat, "ntt", 160, true, 4),
        new("bottom-papua-weave", "Papua Heritage Skirt", "Rok Motif Tradisional Papua", GarmentSlot.Bottom, "flared-midi",
            FashionStyleTag.Traditional | FashionStyleTag.Festival, 0xE6C38Au, 0xA85838u, FabricPatternType.PapuaMotif, "papua", 160, true, 4),
        new("bottom-floral-pleats", "Kawaii Pastel Pleated Skirt", "Rok Lipit Pastel Kawaii", GarmentSlot.Bottom, "mini-pleats",
            FashionStyleTag.Kawaii | FashionStyleTag.Cute | FashionStyleTag.Casual | FashionStyleTag.School | FashionStyleTag.Streetwear, 0xF8C9D8u, 0xFFFFFFu, FabricPatternType.Solid, null, 0, true, 3),
        new("bottom-batik-betawi", "Betawi Pastel Batik Skirt", "Kain Batik Betawi Pastel", GarmentSlot.Bottom, "kain-lilit",
            FashionStyleTag.Traditional | FashionStyleTag.Cute | FashionStyleTag.ModernEthnic, 0xFAD7E0u, 0xE07494u, FabricPatternType.BatikKawung, "jakarta", 0, true, 4),
        new("bottom-sarung-bugis", "Bugis Silk Sarung", "Sarung Sutra Bugis", GarmentSlot.Bottom, "kain-lilit",
            FashionStyleTag.Traditional | FashionStyleTag.Party, 0xF4C2D7u, 0xDEAC52u, FabricPatternType.SongketGold, "sulsel", 150, true, 4),

        // --- FULL DRESSES (6) ---
        new("dress-royal-batik-gown", "Royal Nusantara Batik Gown", "Gaun Putri Batik Nusantara", GarmentSlot.Dress, "ballgown",
            FashionStyleTag.Princess | FashionStyleTag.Royal | FashionStyleTag.ModernEthnic | FashionStyleTag.Wedding, 0xF7B8CCu, 0xDFB25Cu, FabricPatternType.BatikParang, "yogya", 350, true, 5),
        new("dress-pastel-princess", "Sakura Starlight Ballgown", "Gaun Pesta Sakura Bintang", GarmentSlot.Dress, "ballgown",
            FashionStyleTag.Princess | FashionStyleTag.Party | FashionStyleTag.Kawaii, 0xFAD0E2u, 0xE6C2F7u, FabricPatternType.GlitterTulle, null, 280, true, 5),
        new("dress-ulos-couture", "Lake Toba Ulos Couture Dress", "Gaun Couture Ulos Toba", GarmentSlot.Dress, "a-line-couture",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Formal, 0xC95B6Eu, 0xE7BC66u, FabricPatternType.UlosBatak, "sumut", 260, true, 5),
        new("dress-maluku-cele", "Maluku Baju Cele Festive Dress", "Gaun Baju Cele Maluku", GarmentSlot.Dress, "a-line-couture",
            FashionStyleTag.Traditional | FashionStyleTag.Festival | FashionStyleTag.Party, 0xE87A8Eu, 0xFFF2E6u, FabricPatternType.Sasirangan, "maluku", 240, false, 4),
        new("dress-tropical-rajaampat", "Raja Ampat Lagoon Sundress", "Gaun Tropis Raja Ampat", GarmentSlot.Dress, "sundress",
            FashionStyleTag.Tropical | FashionStyleTag.Casual | FashionStyleTag.Cute, 0x9BE0DEu, 0xF8B4C4u, FabricPatternType.Solid, "papua", 0, true, 4),
        new("dress-hijab-ramadan", "Nusantara Pearl Abaya Gown", "Gaun Mutiara Pastel Hijab", GarmentSlot.Dress, "modest-gown",
            FashionStyleTag.Hijab | FashionStyleTag.Formal | FashionStyleTag.Royal | FashionStyleTag.Wedding, 0xF5EFE6u, 0xDFB664u, FabricPatternType.LaceBrocade, "aceh", 260, true, 5),

        // --- OUTERWEAR / SELENDANG (4) ---
        new("outer-selendang-silk", "Peach Silk Selendang Sash", "Selendang Sutra Peach", GarmentSlot.Outerwear, "selendang",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Princess, 0xF9C0A6u, 0xE3B25Au, FabricPatternType.SongketGold, "bali", 0, true, 4),
        new("outer-ulos-shawl", "Batak Ulos Heritage Shawl", "Selendang Ulos Batak", GarmentSlot.Outerwear, "shawl",
            FashionStyleTag.Traditional | FashionStyleTag.Formal, 0xC75B72u, 0xE6B95Eu, FabricPatternType.UlosBatak, "sumut", 160, true, 5),
        new("outer-organza-cape", "Starry Organza Fairy Cape", "Jubah Organza Berkilau", GarmentSlot.Outerwear, "fairy-cape",
            FashionStyleTag.Princess | FashionStyleTag.Party | FashionStyleTag.Kawaii, 0xF6D9F5u, 0xF4D58Du, FabricPatternType.GlitterTulle, null, 200, true, 5),
        new("outer-batik-bolero", "Modern Batik Cropped Bolero", "Bolero Batik Modern", GarmentSlot.Outerwear, "bolero",
            FashionStyleTag.ModernEthnic | FashionStyleTag.Streetwear | FashionStyleTag.Casual, 0xB7CFE8u, 0xE2B15Eu, FabricPatternType.BatikMegaMendung, "jabar", 120, true, 4),

        // --- SHOES (5) ---
        new("shoes-selop-gold", "Golden Embroidered Selop", "Selop Sulam Emas", GarmentSlot.Shoes, "selop",
            FashionStyleTag.Traditional | FashionStyleTag.Formal | FashionStyleTag.Royal, 0xEBC986u, 0xFFF3D6u, FabricPatternType.Solid, "jateng", 0, true, 4),
        new("shoes-sakura-ribbon", "Sakura Ribbon Ballet Flats", "Sepatu Balet Pita Sakura", GarmentSlot.Shoes, "ballet",
            FashionStyleTag.Cute | FashionStyleTag.Kawaii | FashionStyleTag.Princess, 0xF6B3C8u, 0xFFFFFFu, FabricPatternType.Solid, null, 0, true, 3),
        new("shoes-crystal-heels", "Crystal Runway Slippers", "Sepatu Kristal Runway", GarmentSlot.Shoes, "princess-slipper",
            FashionStyleTag.Princess | FashionStyleTag.Party | FashionStyleTag.Wedding, 0xE9D7F7u, 0xF5D27Au, FabricPatternType.GlitterTulle, null, 180, true, 5),
        new("shoes-pastel-sneakers", "Bandung Pastel Sneakers", "Sneakers Pastel Bandung", GarmentSlot.Shoes, "sneakers",
            FashionStyleTag.Streetwear | FashionStyleTag.Casual | FashionStyleTag.School, 0xFFFFFFu, 0xF49AB8u, FabricPatternType.Solid, "jabar", 0, true, 3),
        new("shoes-pearl-sandals", "Tropical Pearl Sandals", "Sandal Mutiara Tropis", GarmentSlot.Shoes, "sandals",
            FashionStyleTag.Tropical | FashionStyleTag.Casual | FashionStyleTag.ModernEthnic, 0xF9DFC7u, 0xE5B65Eu, FabricPatternType.Solid, "bali", 100, true, 3),

        // --- JEWELRY (5) ---
        new("jewel-pearl-bros", "Nusantara Pearl & Gold Brooch", "Bros Mutiara Emas Nusantara", GarmentSlot.Jewelry, "brooch-pearl",
            FashionStyleTag.Traditional | FashionStyleTag.Formal | FashionStyleTag.Royal | FashionStyleTag.Hijab, 0xE6B95Cu, 0xFFFDF8u, FabricPatternType.Solid, "yogya", 0, true, 4),
        new("jewel-kalung-susun", "Royal Tiered Gold Necklace", "Kalung Susun Emas Keraton", GarmentSlot.Jewelry, "tiered-gold",
            FashionStyleTag.Royal | FashionStyleTag.Traditional | FashionStyleTag.Wedding, 0xE7B752u, 0xF59BB8u, FabricPatternType.Solid, "jateng", 180, true, 5),
        new("jewel-dayak-beads", "Kalimantan Rainbow Bead Necklace", "Kalung Manik Kalimantan", GarmentSlot.Jewelry, "beaded",
            FashionStyleTag.Traditional | FashionStyleTag.Festival | FashionStyleTag.ModernEthnic, 0xE57A66u, 0x6EC4B8u, FabricPatternType.Solid, "kalbar", 140, true, 4),
        new("jewel-sakura-choker", "Kawaii Sakura Heart Choker", "Kalung Pita Hati Sakura", GarmentSlot.Jewelry, "ribbon-choker",
            FashionStyleTag.Kawaii | FashionStyleTag.Cute | FashionStyleTag.Party, 0xF48FB1u, 0xFFE5B4u, FabricPatternType.Solid, null, 0, true, 3),
        new("jewel-coral-pendant", "Raja Ampat Sea-Pearl Pendant", "Liontin Mutiara Raja Ampat", GarmentSlot.Jewelry, "pendant",
            FashionStyleTag.Tropical | FashionStyleTag.Casual | FashionStyleTag.Princess, 0x7ED4CFu, 0xFFF4DCu, FabricPatternType.Solid, "papua", 120, true, 4),

        // --- HEADWEAR (8) ---
        new("head-melati-crown", "White Jasmine Melati Garland", "Ronce Bunga Melati", GarmentSlot.Headwear, "melati-garland",
            FashionStyleTag.Traditional | FashionStyleTag.Wedding | FashionStyleTag.Princess, 0xFFFDF7u, 0xE5B658u, FabricPatternType.Solid, "jateng", 0, true, 5),
        new("head-kamboja-pin", "Bali Frangipani Gold Pin", "Bunga Kamboja Emas Bali", GarmentSlot.Headwear, "flower-pin",
            FashionStyleTag.Traditional | FashionStyleTag.Tropical | FashionStyleTag.Cute, 0xFFFDF4u, 0xF5CE5Eu, FabricPatternType.Solid, "bali", 0, true, 4),
        new("head-suntiang-gold", "Minangkabau Golden Suntiang", "Mahkota Suntiang Minang", GarmentSlot.Headwear, "suntiang",
            FashionStyleTag.Traditional | FashionStyleTag.Royal | FashionStyleTag.Wedding, 0xEBBE56u, 0xF78DA7u, FabricPatternType.Solid, "sumbar", 300, true, 5),
        new("head-siger-sunda", "Pastel Sunda Siger Tiara", "Mahkota Siger Sunda", GarmentSlot.Headwear, "tiara",
            FashionStyleTag.Traditional | FashionStyleTag.Princess | FashionStyleTag.Royal, 0xE8BC5Au, 0xF7B8CCu, FabricPatternType.Solid, "jabar", 240, true, 5),
        new("head-hijab-brooch", "Aceh Golden Hijab Pin", "Bros Hijab Bunga Aceh", GarmentSlot.Headwear, "hijab-pin",
            FashionStyleTag.Hijab | FashionStyleTag.Formal | FashionStyleTag.ModernEthnic, 0xE6B856u, 0xFFF9EEu, FabricPatternType.Solid, "aceh", 0, true, 4),
        new("head-cenderawasih-tiara", "Papua Cenderawasih Crown", "Mahkota Cenderawasih Papua", GarmentSlot.Headwear, "feather-crown",
            FashionStyleTag.Traditional | FashionStyleTag.Festival | FashionStyleTag.Royal, 0xF1C252u, 0xE0755Cu, FabricPatternType.Solid, "papua", 260, true, 5),
        new("head-dayak-feathers", "Dayak Floral Bead Crown", "Hiasan Kepala Manik Dayak", GarmentSlot.Headwear, "feather-crown",
            FashionStyleTag.Traditional | FashionStyleTag.Festival, 0xE8826Cu, 0xF3D478u, FabricPatternType.Solid, "kalbar", 200, true, 4),
        new("head-ribbon-bow", "Kawaii Velvet Ribbon Bow", "Pita Beludru Kawaii", GarmentSlot.Headwear, "ribbon-bow",
            FashionStyleTag.Kawaii | FashionStyleTag.Cute | FashionStyleTag.Casual | FashionStyleTag.School, 0xF284A8u, 0xFFF0F5u, FabricPatternType.Solid, null, 0, true, 3),
        new("head-bando-emas", "Makassar Golden Headband", "Bando Emas Makassar", GarmentSlot.Headwear, "tiara",
            FashionStyleTag.Traditional | FashionStyleTag.Party, 0xE8BA56u, 0xF9B8C8u, FabricPatternType.Solid, "sulsel", 150, true, 4),
        new("head-ntt-crescent", "NTT Golden Crescent Tiara", "Hiasan Bulan Sabit NTT", GarmentSlot.Headwear, "tiara",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic, 0xE5B454u, 0xFFF3DAu, FabricPatternType.Solid, "ntt", 180, true, 4),
        new("head-hibiscus-clip", "Manado Coral Hibiscus Clip", "Jepit Bunga Kembang Sepatu", GarmentSlot.Headwear, "flower-pin",
            FashionStyleTag.Tropical | FashionStyleTag.Cute | FashionStyleTag.Casual, 0xF27C8Eu, 0xFFE38Eu, FabricPatternType.Solid, "sulut", 0, true, 3),

        // --- HANDHELD (5) ---
        new("hand-batik-fan", "Hand-Painted Batik Silk Fan", "Kipas Sutra Batik", GarmentSlot.Handheld, "fan",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Royal, 0xF8C6D6u, 0xDFB158u, FabricPatternType.BatikParang, "yogya", 0, true, 4),
        new("hand-sketchbook", "Syubadubin Fashion Sketchbook", "Buku Sketsa Syubadubin", GarmentSlot.Handheld, "sketchbook",
            FashionStyleTag.Casual | FashionStyleTag.School | FashionStyleTag.Cute | FashionStyleTag.ModernEthnic, 0xFFF3E6u, 0xE26A94u, FabricPatternType.Solid, null, 0, true, 4),
        new("hand-woven-clutch", "Bali Rattan & Pearl Bag", "Tas Rotan Mutiara Bali", GarmentSlot.Handheld, "round-bag",
            FashionStyleTag.Tropical | FashionStyleTag.Casual | FashionStyleTag.ModernEthnic, 0xE6C698u, 0xF5A4BEu, FabricPatternType.Solid, "bali", 140, true, 4),
        new("hand-melati-bouquet", "Nusantara Floral Bouquet", "Buket Bunga Melati & Mawar", GarmentSlot.Handheld, "bouquet",
            FashionStyleTag.Wedding | FashionStyleTag.Princess | FashionStyleTag.Party, 0xF7AEC6u, 0xFFFDF8u, FabricPatternType.Solid, null, 180, true, 5),
        new("hand-star-wand", "Starlight Couture Ribbon Wand", "Tongkat Pita Bintang", GarmentSlot.Handheld, "wand",
            FashionStyleTag.Princess | FashionStyleTag.Kawaii | FashionStyleTag.Party, 0xF4C562u, 0xF8A4C6u, FabricPatternType.GlitterTulle, null, 220, false, 5),

        // --- AURA / VFX EFFECTS (5) ---
        new("aura-melati-petals", "Floating Jasmine Melati Petals", "Kelopak Melati Melayang", GarmentSlot.AuraEffect, "melati",
            FashionStyleTag.Traditional | FashionStyleTag.Wedding | FashionStyleTag.Royal, 0xFFFDF8u, 0xF5D487u, FabricPatternType.Solid, "jateng", 0, true, 4),
        new("aura-sakura-sparkle", "Sakura Blossom Shimmer", "Kilau Kelopak Sakura", GarmentSlot.AuraEffect, "sakura",
            FashionStyleTag.Princess | FashionStyleTag.Kawaii | FashionStyleTag.Cute, 0xF9B8CEu, 0xFFE8F1u, FabricPatternType.Solid, null, 0, true, 4),
        new("aura-golden-fireflies", "Nusantara Golden Fireflies", "Kunang-Kunang Emas Nusantara", GarmentSlot.AuraEffect, "fireflies",
            FashionStyleTag.Royal | FashionStyleTag.ModernEthnic | FashionStyleTag.Festival, 0xF6CF6Eu, 0xFFF1B8u, FabricPatternType.Solid, "bali", 150, true, 5),
        new("aura-rainbow-hearts", "Pastel Heart Bubbles", "Gelembung Hati Pastel", GarmentSlot.AuraEffect, "hearts",
            FashionStyleTag.Kawaii | FashionStyleTag.Party | FashionStyleTag.Cute, 0xF48FB1u, 0xC8B4F8u, FabricPatternType.Solid, null, 160, true, 4),
        new("aura-runway-spotlight", "Grand Runway Starlight", "Sorotan Bintang Runway", GarmentSlot.AuraEffect, "starlight",
            FashionStyleTag.Formal | FashionStyleTag.Party | FashionStyleTag.Princess | FashionStyleTag.Royal, 0xFFE59Cu, 0xF8C0DCu, FabricPatternType.Solid, null, 240, true, 5)
    ];

    public static IReadOnlyList<StudioBackdrop> Backdrops { get; } =
    [
        new("hero-boutique", "Syubadubin Dream Atelier", "Atelier Impian Syubadubin", "Nusantara", "hero-boutique.png", 0xFFF6F2u),
        new("bg-borobudur", "Borobudur Golden Sunrise", "Mentari Pagi Borobudur", "Jawa Tengah", "bg-borobudur.png", 0xFCE8D6u),
        new("bg-ubud-palace", "Ubud Royal Lotus Courtyard", "Istana Teratai Ubud", "Bali", "bg-ubud-palace.png", 0xFBEAD8u),
        new("bg-runway-palace", "Nusantara Grand Runway Hall", "Panggung Agung Nusantara", "Indonesia", "bg-runway-palace.png", 0xFCE4ECu),
        new("bg-raja-ampat", "Raja Ampat Turquoise Lagoon", "Laguna Biru Raja Ampat", "Papua", "bg-raja-ampat.png", 0xE4F7F6u),
        new("bg-monas-jakarta", "Jakarta Monas Sakura Twilight", "Senja Sakura Monas Jakarta", "DKI Jakarta", "bg-monas-jakarta.png", 0xF7E4F4u)
    ];

    public static IReadOnlyList<NusantaraRegion> Regions { get; } =
    [
        new("aceh", "Aceh", "Sumatra", "Sumatra", 0.08, 0.25,
            "Aceh Embroidered Kurung & Pastel Silk Hijab", "Baju Kurung Sulam Aceh & Hijab Sutra",
            "Aceh's traditional attire features intricate kasab gold-thread embroidery symbolizing hospitality, grace, and honor.",
            "Busana tradisional Aceh terkenal dengan sulaman benang emas kasab yang melambangkan keramahan, keanggunan, dan kehormatan.",
            "What is the traditional gold embroidery art of Aceh called?",
            "Apa nama seni sulaman benang emas tradisional khas Aceh?",
            ["Kasab Embroidery", "Origami Fold", "Tie-Dye Spiral"],
            ["Sulaman Kasab", "Lipat Origami", "Ikat Spiral"], 0, "top-kurung-aceh", "hero-boutique", 220, 0x7EB59Bu),

        new("sumut", "Sumatera Utara", "Sumatra", "Sumatra", 0.13, 0.34,
            "Lake Toba Ulos Batak Shawl & Couture", "Selendang & Gaun Ulos Batak",
            "Ulos is a sacred handwoven Batak cloth gifted at joyful milestones to share warmth and blessings.",
            "Ulos adalah kain tenun tangan Batak yang diberikan pada momen bahagia sebagai simbol kehangatan dan doa restu.",
            "What does gifting an Ulos cloth traditionally symbolize?",
            "Apa makna tradisi pemberian kain Ulos dalam budaya Batak?",
            ["Warmth and blessings", "Rainy weather", "Fast running"],
            ["Kehangatan dan doa restu", "Cuaca hujan", "Berlari cepat"], 0, "outer-ulos-shawl", "bg-runway-palace", 240, 0xC95B6Eu),

        new("sumbar", "Sumatera Barat", "Sumatra", "Sumatra", 0.16, 0.49,
            "Minangkabau Songket & Golden Suntiang", "Songket Minang & Mahkota Suntiang",
            "Suntiang is a radiant golden fan-like crown worn by Minangkabau brides, paired with shimmering Pandai Sikek songket.",
            "Suntiang adalah mahkota emas berkilau khas pengantin Minangkabau yang dipadukan dengan songket tenun Pandai Sikek.",
            "Which iconic golden crown comes from Minangkabau?",
            "Mahkota emas ikonik manakah yang berasal dari Minangkabau?",
            ["Suntiang", "Sombrero", "Beret"],
            ["Suntiang", "Sombrero", "Baret"], 0, "head-suntiang-gold", "bg-runway-palace", 280, 0xE5B552u),

        new("riau", "Riau", "Sumatra", "Sumatra", 0.21, 0.43,
            "Malay Baju Kurung & Pastel Songket", "Baju Kurung Melayu & Songket",
            "Riau's Malay Baju Kurung celebrates modest elegance with flowing silk silhouettes and delicate floral songket borders.",
            "Baju Kurung Melayu Riau memancarkan keanggunan santun dengan siluet sutra yang lembut dan tenun songket bunga.",
            "Which graceful traditional blouse is celebrated across Riau?",
            "Busana anggun manakah yang terkenal dari budaya Melayu Riau?",
            ["Baju Kurung Melayu", "Winter Parka", "Space Suit"],
            ["Baju Kurung Melayu", "Jaket Salju", "Baju Astronot"], 0, "hair-hijab-rose", "hero-boutique", 200, 0x82C0B8u),

        new("sumsel", "Sumatera Selatan", "Sumatra", "Sumatra", 0.25, 0.58,
            "Palembang Royal Golden Songket", "Songket Emas Palembang",
            "Palembang Songket is nicknamed the 'Queen of Cloths' because gold and silver threads are hand-woven into silk.",
            "Songket Palembang dijuluki 'Ratu Segala Kain' karena benang emas dan perak ditenun langsung dengan tangan pada kain sutra.",
            "Why is Palembang Songket called the 'Queen of Cloths'?",
            "Mengapa Songket Palembang dijuluki 'Ratu Segala Kain'?",
            ["Woven with gold & silver threads", "Made from paper", "Painted with chalk"],
            ["Ditenun dengan benang emas & perak", "Terbuat dari kertas", "Dilukis dengan kapur"], 0, "bottom-songket-gold", "bg-runway-palace", 250, 0xD9A243u),

        new("jakarta", "DKI Jakarta", "Java", "Jawa", 0.30, 0.72,
            "Betawi Kebaya Encim & Floral Batik", "Kebaya Encim Betawi & Batik Ceria",
            "Kebaya Encim blends graceful Malay, Chinese, and Betawi heritage with vibrant scalloped floral embroidery.",
            "Kebaya Encim memadukan warisan budaya Melayu, Tionghoa, dan Betawi dengan bordir bunga lengkung yang ceria.",
            "What makes Kebaya Encim Betawi instantly recognizable?",
            "Apa ciri khas utama Kebaya Encim Betawi?",
            ["Scalloped colorful floral embroidery", "Heavy wool fur", "Metal armor"],
            ["Bordir bunga warna-warni di tepinya", "Bulu wol tebal", "Baju zirah logam"], 0, "top-kebaya-encim", "bg-monas-jakarta", 220, 0xE66D96u),

        new("jabar", "Jawa Barat", "Java", "Jawa", 0.34, 0.76,
            "Sundanese Kebaya & Cirebon Mega Mendung", "Kebaya Sunda & Batik Mega Mendung",
            "Mega Mendung from Cirebon depicts layered pastel clouds symbolizing calm hearts and creative wisdom.",
            "Motif Mega Mendung dari Cirebon menggambarkan awan berlapis yang melambangkan ketenangan hati dan kebijaksanaan.",
            "What natural shape inspires the Cirebon Mega Mendung motif?",
            "Bentuk alam apakah yang menginspirasi motif Mega Mendung Cirebon?",
            ["Layered clouds", "Volcano rocks", "Cactus spines"],
            ["Awan berlapis", "Batu gunung", "Duri kaktus"], 0, "bottom-batik-megamendung", "hero-boutique", 230, 0x7BA9D8u),

        new("jateng", "Jawa Tengah", "Java", "Jawa", 0.40, 0.77,
            "Solo Parang Batik & Melati Sanggul", "Batik Parang Solo & Sanggul Melati",
            "Batik Parang features continuous diagonal ocean waves symbolizing perseverance, harmony, and royal grace.",
            "Batik Parang memiliki motif ombak diagonal bersambung yang melambangkan ketekunan, harmoni, dan keanggunan.",
            "What do the continuous diagonal waves of Batik Parang represent?",
            "Apa makna ombak diagonal yang tak terputus pada Batik Parang?",
            ["Perseverance and harmony", "Sleepiness", "Cold snow"],
            ["Ketekunan dan harmoni", "Rasa kantuk", "Salju dingin"], 0, "bottom-batik-parang", "bg-borobudur", 250, 0xD4A154u),

        new("yogya", "DI Yogyakarta", "Java", "Jawa", 0.42, 0.81,
            "Yogyakarta Kawung Batik & Royal Kebaya", "Batik Kawung Yogyakarta & Kebaya Kartini",
            "Batik Kawung displays symmetrical four-petal palm fruit blossoms, recognized by UNESCO as intangible cultural heritage.",
            "Batik Kawung menampilkan motif empat kelopak buah aren yang simetris dan diakui UNESCO sebagai warisan budaya dunia.",
            "Which plant fruit inspired the symmetrical Kawung pattern?",
            "Buah tanaman apakah yang menginspirasi motif simetris Batik Kawung?",
            ["Sugar palm fruit (kolang-kaling)", "Apple pie", "Pine cone"],
            ["Buah aren (kolang-kaling)", "Pai apel", "Biji pinus"], 0, "dress-royal-batik-gown", "bg-borobudur", 280, 0xC68E48u),

        new("jatim", "Jawa Timur", "Java", "Jawa", 0.47, 0.78,
            "Madura Floral Batik & Festive Ribbon", "Batik Madura Ceria & Pita Festival",
            "Madura Batik is famous for joyful, sun-kissed floral colors and bold hand-drawn canting wax brushwork.",
            "Batik Madura terkenal dengan warna-warna bunga yang ceria, hangat, dan goresan canting tulis yang ekspresif.",
            "What tool is used to draw liquid wax onto traditional hand-drawn batik?",
            "Alat apakah yang digunakan untuk melukis malam cair pada batik tulis?",
            ["Canting", "Hammer", "Telescope"],
            ["Canting", "Palu", "Teleskop"], 0, "hand-batik-fan", "bg-borobudur", 220, 0xE6856Eu),

        new("bali", "Bali", "Bali & Nusa Tenggara", "Bali & Nusa Tenggara", 0.53, 0.82,
            "Balinese Lace Kebaya, Kamen & Kamboja", "Kebaya Bali, Kamen & Bunga Kamboja",
            "In Bali, luminous lace kebaya is tied with a colorful silk sash (selendang) and adorned with fragrant frangipani blossoms.",
            "Di Bali, kebaya brokat cerah diikat dengan selendang sutra cantik dan dihiasi bunga kamboja yang harum.",
            "Which fragrant flower is famously worn behind the ear in Bali?",
            "Bunga harum apakah yang terkenal diselipkan di telinga di Bali?",
            ["Frangipani (Kamboja)", "Cactus flower", "Dandelion"],
            ["Bunga Kamboja", "Bunga kaktus", "Dandelion"], 0, "head-kamboja-pin", "bg-ubud-palace", 260, 0xE79BB2u),

        new("ntb", "Nusa Tenggara Barat", "Bali & Nusa Tenggara", "Bali & Nusa Tenggara", 0.58, 0.83,
            "Lombok Sasak Songket Weave", "Tenun Songket Sasak Lombok",
            "Sasak artisans in Sade & Sukarara weave intricate geometric diamonds using traditional backstrap looms.",
            "Perajin Sasak di Sade dan Sukarara menenun motif geometris indah menggunakan alat tenun tradisional.",
            "Which craft village in Lombok is famous for Sasak handweaving?",
            "Desa perajin manakah di Lombok yang terkenal dengan tenun Sasak?",
            ["Sukarara & Sade", "Antarctica", "Moon Base"],
            ["Sukarara & Sade", "Antartika", "Pangkalan Bulan"], 0, "hand-woven-clutch", "bg-ubud-palace", 220, 0xE3A96Bu),

        new("ntt", "Nusa Tenggara Timur", "Bali & Nusa Tenggara", "Bali & Nusa Tenggara", 0.65, 0.85,
            "NTT Tenun Ikat & Golden Crescent", "Tenun Ikat NTT & Bulan Sabit Emas",
            "Every island in NTT—Sumba, Flores, Timor—weaves unique Tenun Ikat dyed with natural roots, leaves, and indigo.",
            "Setiap pulau di NTT—Sumba, Flores, Timor—memiliki motif Tenun Ikat unik yang diwarnai bahan alami akar dan daun.",
            "How are traditional NTT Tenun Ikat threads colored?",
            "Bagaimana benang Tenun Ikat tradisional NTT diwarnai?",
            ["Natural roots, leaves & indigo", "Neon spray cans", "Ice cubes"],
            ["Bahan alami akar, daun & nila", "Cat semprot neon", "Es batu"], 0, "bottom-tenun-ikat", "bg-raja-ampat", 260, 0xD98B72u),

        new("kalbar", "Kalimantan Barat", "Kalimantan", "Kalimantan", 0.41, 0.48,
            "Dayak Beadwork Couture & Feathered Crown", "Busana Manik Dayak & Hiasan Kepala",
            "Dayak beadwork patterns depict hornbills and fern spirals celebrating nature, friendship, and courage.",
            "Motif manik-manik Dayak menggambarkan burung enggang dan pakis melingkar yang merayakan alam dan persahabatan.",
            "Which majestic bird inspires many Dayak textile motifs?",
            "Burung megah apakah yang banyak menginspirasi motif kain Dayak?",
            ["Hornbill (Burung Enggang)", "Penguin", "Ostrich"],
            ["Burung Enggang", "Penguin", "Burung Unta"], 0, "top-dayak-vest", "bg-ubud-palace", 250, 0xE37C66u),

        new("kalsel", "Kalimantan Selatan", "Kalimantan", "Kalimantan", 0.50, 0.57,
            "Banjar Sasirangan Rainbow Cloth", "Kain Pelangi Sasirangan Banjar",
            "Sasirangan comes from the word 'sirang' (stitch-and-tie), creating rippling pastel wave patterns in Banjar heritage.",
            "Sasirangan berasal dari kata 'sirang' (jelujur dan ikat), menghasilkan pola gelombang warna cerah khas Banjar.",
            "What technique creates Sasirangan's colorful wavy motifs?",
            "Teknik apakah yang menciptakan motif gelombang warna Sasirangan?",
            ["Stitching and tying before dyeing", "Carving wood", "Baking clay"],
            ["Menjelujur dan mengikat sebelum celup", "Mengukir kayu", "Membakar tanah liat"], 0, "bottom-sasirangan-skirt", "hero-boutique", 240, 0xC88BE0u),

        new("sulsel", "Sulawesi Selatan", "Sulawesi", "Sulawesi", 0.60, 0.62,
            "Makassar Pastel Silk Baju Bodo", "Baju Bodo Sutra Makassar",
            "Baju Bodo is one of the world's oldest airy silk blouses, famous for its joyful pastel colors and luminous sheer drape.",
            "Baju Bodo adalah salah satu busana sutra tertua di dunia, terkenal dengan warna-warna pastel cerah yang lembut.",
            "What makes Baju Bodo from South Sulawesi special?",
            "Apa keistimewaan Baju Bodo dari Sulawesi Selatan?",
            ["Airy colorful sheer silk silhouette", "Thick leather boots", "Wool scarf"],
            ["Siluet sutra tipis berwarna cerah", "Sepatu bot kulit tebal", "Syal wol"], 0, "top-baju-bodo", "bg-runway-palace", 260, 0xF59F8Eu),

        new("sulut", "Sulawesi Utara", "Sulawesi", "Sulawesi", 0.67, 0.42,
            "Minahasa Tropical Floral Elegance", "Busana Bunga Tropis Minahasa",
            "North Sulawesi celebrates bright coastal gardens, delicate white embroidery, and joyful Kolintang bamboo melodies.",
            "Sulawesi Utara memadukan keceriaan taman pesisir, bordir putih halus, serta alunan musik Kolintang yang riang.",
            "Which melodic wooden instrument hails from Minahasa, North Sulawesi?",
            "Alat musik kayu melodis manakah yang berasal dari Minahasa, Sulawesi Utara?",
            ["Kolintang", "Bagpipes", "Tuba"],
            ["Kolintang", "Bagpipe", "Tuba"], 0, "head-hibiscus-clip", "bg-raja-ampat", 220, 0x7DC8C4u),

        new("maluku", "Maluku", "Maluku & Papua", "Maluku & Papua", 0.77, 0.59,
            "Maluku Baju Cele Woven Check", "Baju Cele Tenun Maluku",
            "Baju Cele features crisp woven stripes and checkered borders in cheerful crimson-rose and ivory tones.",
            "Baju Cele menampilkan garis dan kotak tenun rapi dengan warna merah mawar dan gading yang ceria.",
            "What signature pattern decorates Maluku's Baju Cele?",
            "Motif khas apakah yang menghiasi Baju Cele Maluku?",
            ["Crisp woven stripes and checks", "Polka-dot foam", "Camouflage"],
            ["Garis dan kotak tenun rapi", "Busa polkadot", "Kamuflase"], 0, "dress-maluku-cele", "bg-raja-ampat", 270, 0xE57A8Eu),

        new("papua", "Papua", "Maluku & Papua", "Maluku & Papua", 0.90, 0.60,
            "Papua Cenderawasih & Heritage Weave", "Motif Papua & Mahkota Cenderawasih",
            "Papua's artistic motifs honor the shimmering Bird of Paradise (Cenderawasih) and the crystal islands of Raja Ampat.",
            "Motif seni Papua memuliakan keindahan Burung Cenderawasih yang berkilau dan gugusan pulau kristal Raja Ampat.",
            "Which dazzling bird is an emblem of Papua's natural beauty?",
            "Burung indah manakah yang menjadi lambang keindahan alam Papua?",
            ["Bird of Paradise (Cenderawasih)", "Flamingo", "Seagull"],
            ["Burung Cenderawasih", "Flamingo", "Camar"], 0, "head-cenderawasih-tiara", "bg-raja-ampat", 320, 0xE6A94Eu)
    ];

    public static IReadOnlyList<StoryChapter> StoryChapters { get; } =
    [
        new(1, "ch1-salon", "My First Beauty Salon", "Salon Cantik Pertamaku", "Jakarta", "Kak Kirana", "kirana",
            "Welcome to Syubadubin Atelier! Let's start with a gentle, joyful pastel look and soft blush makeup.",
            "Selamat datang di Atelier Syubadubin! Yuk mulai dengan gaya pastel ceria dan riasan pipi yang lembut.",
            "Create a Cute or Traditional look scoring at least 65 in Runway Contest.",
            "Buat gaya Cute atau Tradisional dengan skor minimal 65 di Kontes Runway.",
            FashionStyleTag.Cute | FashionStyleTag.Traditional, "jakarta", 65, 250, 5, "hair-bob-ribbon"),

        new(2, "ch2-school", "Fashion School Harmony", "Sekolah Fashion & Warna", "Bandung", "Kak Kirana", "kirana",
            "Color harmony makes every outfit sing! Pair pastel pinks with warm cream or Nusantara gold.",
            "Harmoni warna membuat busana makin bersinar! Padukan pink pastel dengan krem hangat atau emas Nusantara.",
            "Style a harmonious School or Casual look scoring at least 70.",
            "Rancang gaya Sekolah atau Kasual yang harmonis dengan skor minimal 70.",
            FashionStyleTag.School | FashionStyleTag.Casual | FashionStyleTag.Cute, "jabar", 70, 280, 6, "top-tropical-blouse"),

        new(3, "ch3-jakarta", "Jakarta Fashion Dream", "Mimpi Fashion Jakarta", "DKI Jakarta", "Melati", "ayu",
            "The twilight promenade at Monas is glowing! Show off modern Betawi Kebaya Encim flair.",
            "Taman senja Monas sedang berkilau! Tampilkan gaya Kebaya Encim Betawi modern yang memukau.",
            "Walk the runway with Modern Ethnic or Cute styling (score 72+).",
            "Melenggang di runway dengan gaya Modern Etnik atau Cute (skor 72+).",
            FashionStyleTag.ModernEthnic | FashionStyleTag.Cute, "jakarta", 72, 320, 7, "bottom-batik-betawi"),

        new(4, "ch4-bandung", "Bandung Creative Streetwear", "Fashion Kreatif Bandung", "Bandung", "Putri", "ayu",
            "Bandung is Indonesia's creative design hub! Mix modern batik bolero or Mega Mendung with pastel streetwear.",
            "Bandung adalah kota desain kreatif! Padukan bolero batik atau Mega Mendung dengan streetwear pastel.",
            "Score 74+ with Streetwear or Modern Ethnic pieces.",
            "Raih skor 74+ dengan busana Streetwear atau Modern Etnik.",
            FashionStyleTag.Streetwear | FashionStyleTag.ModernEthnic, "jabar", 74, 340, 8, "outer-batik-bolero"),

        new(5, "ch5-yogya", "Yogyakarta Batik Heritage", "Warisan Batik Yogyakarta", "Yogyakarta", "Sekar", "ayu",
            "Visit the Batik Lab and craft your own canting motif, or wear classic Parang & Kawung batik with pride!",
            "Kunjungi Lab Batik dan lukis motif canting milikmu, atau kenakan Batik Parang & Kawung dengan bangga!",
            "Wear Traditional Batik styling and reach 76+ points.",
            "Kenakan busana Batik Tradisional dan capai skor 76+.",
            FashionStyleTag.Traditional | FashionStyleTag.Royal, "yogya", 76, 380, 9, "dress-royal-batik-gown"),

        new(6, "ch6-bali", "Bali Fashion Festival", "Festival Fashion Bali", "Ubud, Bali", "Kak Kirana", "kirana",
            "Frangipani blossoms fill the Ubud courtyard! Pair lace kebaya, golden kamen, and warm sunlit makeup.",
            "Bunga kamboja menghiasi halaman istana Ubud! Padukan kebaya brokat, kamen emas, dan riasan hangat.",
            "Create a Bali Festival or Princess look scoring 78+.",
            "Wujudkan gaya Festival Bali atau Putri dengan skor 78+.",
            FashionStyleTag.Festival | FashionStyleTag.Traditional | FashionStyleTag.Princess, "bali", 78, 420, 10, "aura-golden-fireflies"),

        new(7, "ch7-sumatra", "Sumatra Royal Songket", "Pesona Songket Sumatra", "Minangkabau & Aceh", "Zahra", "zahra",
            "From Aceh's delicate silk hijab to Minangkabau's golden Suntiang—let royal Sumatran weaving sparkle!",
            "Dari hijab sutra Aceh hingga Suntiang emas Minangkabau—biarkan tenun songket Sumatra berkilau!",
            "Present a Royal or Hijab Traditional ensemble scoring 80+.",
            "Tampilkan busana Royal atau Hijab Tradisional dengan skor 80+.",
            FashionStyleTag.Royal | FashionStyleTag.Hijab | FashionStyleTag.Traditional, "sumbar", 80, 460, 12, "head-suntiang-gold"),

        new(8, "ch8-kalimantan", "Kalimantan Cultural Bloom", "Pesona Budaya Kalimantan", "Kalimantan", "Intan", "kirana",
            "Celebrate Dayak beadwork and Banjar Sasirangan waves with bold creative accessories!",
            "Rayakan manik-manik Dayak dan ombak Sasirangan Banjar dengan aksesori penuh kreativitas!",
            "Score 82+ with Festival or Modern Ethnic creativity.",
            "Raih skor 82+ dengan kreativitas Festival atau Modern Etnik.",
            FashionStyleTag.Festival | FashionStyleTag.ModernEthnic, "kalbar", 82, 500, 14, "jewel-dayak-beads"),

        new(9, "ch9-east", "Eastern Indonesia Radiance", "Kilau Nusantara Timur", "NTT, Maluku & Papua", "Citra", "zahra",
            "Tenun Ikat, Baju Cele, and Papua's Cenderawasih shine bright over Raja Ampat's turquoise waters!",
            "Tenun Ikat, Baju Cele, dan Cenderawasih Papua bersinar terang di atas laguna biru Raja Ampat!",
            "Style a Tropical or Heritage Festival ensemble scoring 84+.",
            "Rancang busana Tropis atau Festival Budaya dengan skor 84+.",
            FashionStyleTag.Tropical | FashionStyleTag.Festival | FashionStyleTag.Traditional, "papua", 84, 550, 16, "dress-maluku-cele"),

        new(10, "ch10-final", "Indonesian Fashion Grand Final", "Grand Final Fashion Indonesia", "Istana Nusantara", "Ariana & Kak Kirana", "ayu",
            "The spotlight is yours! Blend Nusantara heritage, dazzling makeup, custom batik, and pure imagination to become Indonesian Fashion Star!",
            "Sorotan panggung milikmu! Padukan warisan Nusantara, makeup berkilau, batik kreasimu, dan imajinasi untuk menjadi Indonesian Fashion Star!",
            "Win the Grand Final Runway with a score of 86 or higher!",
            "Menangkan Grand Final Runway dengan skor 86 atau lebih!",
            FashionStyleTag.Royal | FashionStyleTag.Princess | FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic, null, 86, 900, 25, "hair-fantasy-ombre")
    ];

    public static IReadOnlyList<ContestTheme> ContestThemes { get; } =
    [
        new("princess-of-java", "Princess of Java", "Putri Jawa Berkilau", "Nusantara Cup", "Piala Nusantara",
            "Natural luminous makeup, golden eyeshadow, soft rose lips, pastel kebaya, batik skirt & jasmine crown.",
            "Riasan natural bercahaya, eyeshadow emas, bibir mawar lembut, kebaya pastel, kain batik & mahkota melati.",
            FashionStyleTag.Traditional | FashionStyleTag.Princess | FashionStyleTag.Royal,
            [0xF5AFC6u, 0xDFB164u, 0xFFF5E6u], "jateng", "bg-borobudur", 500, 10, 78),

        new("royal-bali-princess", "Royal Bali Princess", "Putri Istana Bali", "Nusantara Cup", "Piala Nusantara",
            "Lace Balinese kebaya, golden songket kamen, peach silk selendang, frangipani flower & warm glowing makeup.",
            "Kebaya brokat Bali, kamen songket emas, selendang sutra peach, bunga kamboja & riasan hangat.",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Festival,
            [0xFDEAE0u, 0xE6B15Cu, 0xF9C0A6u], "bali", "bg-ubud-palace", 520, 12, 80),

        new("elegant-hijab-nusantara", "Elegant Hijab Couture", "Hijab Elegan Nusantara", "Daily Challenge", "Tantangan Harian",
            "Graceful pastel silk hijab, golden embroidered baju kurung or pearl gown & delicate brooch.",
            "Hijab sutra pastel yang anggun, baju kurung sulam emas atau gaun mutiara & bros cantik.",
            FashionStyleTag.Hijab | FashionStyleTag.Formal | FashionStyleTag.Royal,
            [0xC6DECBu, 0xFAF2E1u, 0xD8A84Eu], "aceh", "hero-boutique", 460, 10, 76),

        new("pink-pastel-princess", "Pink Sakura Princess", "Putri Sakura Pastel", "Daily Challenge", "Tantangan Harian",
            "Dreamy sakura-pink & lavender princess silhouette, shimmering glitter accents, tiara & sparkle aura.",
            "Siluet putri warna sakura dan lavender yang manis, sentuhan glitter berkilau, mahkota & aura bintang.",
            FashionStyleTag.Princess | FashionStyleTag.Kawaii | FashionStyleTag.Party,
            [0xFAD0E2u, 0xE6C2F7u, 0xF5D27Au], null, "bg-runway-palace", 440, 8, 75),

        new("tropical-raja-ampat", "Tropical Lagoon Beauty", "Pesona Tropis Raja Ampat", "Weekly Tournament", "Turnamen Mingguan",
            "Breezy tropical resort fashion, vibrant coral & turquoise accents, floral hair clip & fresh radiant glow.",
            "Fashion tropis yang segar, aksen koral & biru laguna, jepit bunga & riasan cerah bercahaya.",
            FashionStyleTag.Tropical | FashionStyleTag.Cute | FashionStyleTag.Casual,
            [0x9BE0DEu, 0xF8B4C4u, 0xFFE38Eu], "papua", "bg-raja-ampat", 480, 10, 76),

        new("grand-nusantara-queen", "Grand Nusantara Championship", "Kejuaraan Agung Nusantara", "Grand Final", "Grand Final",
            "Your ultimate masterpiece combining Indonesian cultural couture, creative color harmony & luminous runway presence!",
            "Mahakarya terbaikmu yang memadukan busana budaya Nusantara, harmoni warna kreatif & pesona runway!",
            FashionStyleTag.Royal | FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Princess,
            [0xF5A8C0u, 0xE6B95Cu, 0xE7D4F5u], null, "bg-runway-palace", 750, 20, 84)
    ];

    public static IReadOnlyList<BoutiqueFacility> Facilities { get; } =
    [
        new("beauty-salon", "Beauty Salon", "Salon Kecantikan", "Upgrades makeup brushes & skincare sparkle rewards.", "Meningkatkan kuas makeup & bonus kilau perawatan kulit.", 300, 35, 5),
        new("hair-salon", "Hair Salon", "Salon Rambut", "Adds luxury silk care & sanggul styling stations.", "Menambah perawatan sutra & meja sanggul mewah.", 320, 35, 5),
        new("fashion-boutique", "Fashion Boutique", "Butik Busana", "Expands pastel couture racks & client coin tips.", "Memperluas rak busana pastel & tip koin pelanggan.", 350, 45, 5),
        new("makeup-store", "Makeup Store", "Toko Kosmetik", "Stocks shimmering Nusantara gold palettes.", "Menyediakan palet kosmetik emas Nusantara berkilau.", 380, 40, 5),
        new("jewelry-shop", "Jewelry Shop", "Galeri Perhiasan", "Displays pearl brooches, tiaras & Dayak beadwork.", "Menampilkan bros mutiara, mahkota & manik Dayak.", 420, 50, 5),
        new("designer-studio", "Batik Designer Studio", "Studio Desainer Batik", "Adds canting wax tables & natural dye vats.", "Menambah meja canting batik & pewarna kain alami.", 450, 55, 5),
        new("photo-studio", "Photo Studio", "Studio Foto Majalah", "Installs softbox lighting for magazine shoots.", "Menambah pencahayaan studio untuk pemotretan majalah.", 400, 45, 5),
        new("fashion-academy", "Fashion Academy", "Akademi Fashion", "Boosts XP earned from every client and contest.", "Meningkatkan XP dari setiap pelanggan dan kontes.", 500, 60, 5),
        new("runway-hall", "Grand Runway Hall", "Aula Runway Agung", "Hosts sparkling Nusantara fashion shows & VIP guests.", "Menggelar peragaan busana Nusantara & tamu VIP.", 650, 80, 5)
    ];

    public static IReadOnlyList<BoutiqueClientBrief> ClientBriefs { get; } =
    [
        new("client-1", "Dina Larasati", "Ubud, Bali",
            "I'm attending my cousin's garden wedding in Ubud! Please style a modern pastel kebaya with floral elegance.",
            "Aku akan menghadiri pesta pernikahan taman di Ubud! Tolong rancang kebaya pastel modern dengan sentuhan bunga.",
            FashionStyleTag.Traditional | FashionStyleTag.ModernEthnic | FashionStyleTag.Wedding, 0xF5AFC6u, "bali", 320, 65),
        new("client-2", "Rania Safitri", "Banda Aceh",
            "I need an elegant pastel hijab ensemble with golden embroidery for our cultural heritage evening.",
            "Aku butuh busana hijab pastel elegan dengan sulam emas untuk malam apresiasi budaya.",
            FashionStyleTag.Hijab | FashionStyleTag.Formal | FashionStyleTag.Traditional, 0xC6DECBu, "aceh", 340, 70),
        new("client-3", "Tasha Aurelia", "Bandung",
            "My school is hosting a creative art festival! Style something cute, pastel, and full of youthful energy.",
            "Sekolahku mengadakan festival seni kreatif! Rancang gaya yang lucu, pastel, dan penuh semangat ceria.",
            FashionStyleTag.Cute | FashionStyleTag.Kawaii | FashionStyleTag.School | FashionStyleTag.Streetwear, 0xF8C9D8u, "jabar", 280, 55),
        new("client-4", "Lestari Ningrum", "Yogyakarta",
            "I'm presenting a Javanese Batik showcase at Keraton! Classic Parang or Kawung batik with jasmine would be dreamy.",
            "Aku tampil di pameran Batik Jawa! Batik Parang atau Kawung klasik dengan bunga melati pasti memukau.",
            FashionStyleTag.Traditional | FashionStyleTag.Royal | FashionStyleTag.Formal, 0xDFB164u, "yogya", 360, 75),
        new("client-5", "Bella Papuana", "Sorong, Papua",
            "I'm shooting a travel vlog at Raja Ampat! Give me a breezy tropical look with sparkling island colors.",
            "Aku sedang syuting vlog wisata di Raja Ampat! Berikan gaya tropis segar dengan warna pulau yang berkilau.",
            FashionStyleTag.Tropical | FashionStyleTag.Festival | FashionStyleTag.Cute, 0x9BE0DEu, "papua", 330, 68),
        new("client-6", "Nadya Minang", "Padang",
            "It's our family royal celebration! Shimmering golden songket and a glamorous crown will make me shine.",
            "Ini perayaan keluarga besar kami! Songket emas berkilau dan mahkota glamor pasti membuatku bersinar.",
            FashionStyleTag.Royal | FashionStyleTag.Traditional | FashionStyleTag.Party, 0xE6B95Cu, "sumbar", 380, 80)
    ];

    public static WardrobeItem? FindItem(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        for (int i = 0; i < Wardrobe.Count; i++)
            if (string.Equals(Wardrobe[i].Id, id, StringComparison.OrdinalIgnoreCase))
                return Wardrobe[i];
        return null;
    }

    public static SkinTonePreset FindSkinTone(string? id)
    {
        for (int i = 0; i < SkinTones.Count; i++)
            if (string.Equals(SkinTones[i].Id, id, StringComparison.OrdinalIgnoreCase))
                return SkinTones[i];
        return SkinTones[3];
    }

    public static CharacterPreset FindCharacter(string? id)
    {
        for (int i = 0; i < Characters.Count; i++)
            if (string.Equals(Characters[i].Id, id, StringComparison.OrdinalIgnoreCase))
                return Characters[i];
        return Characters[0];
    }

    public static StudioBackdrop FindBackdrop(string? id)
    {
        for (int i = 0; i < Backdrops.Count; i++)
            if (string.Equals(Backdrops[i].Id, id, StringComparison.OrdinalIgnoreCase))
                return Backdrops[i];
        return Backdrops[0];
    }
}
