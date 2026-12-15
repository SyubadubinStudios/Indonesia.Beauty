namespace IndonesianBeauty.Core.Services;

public enum AppLanguage
{
    Indonesian,
    English
}

public sealed class LocalizationService
{
    private AppLanguage _language = AppLanguage.Indonesian;

    public AppLanguage Language
    {
        get => _language;
        set
        {
            if (_language == value) return;
            _language = value;
            LanguageChanged?.Invoke(value);
        }
    }

    public bool IsIndonesian => _language == AppLanguage.Indonesian;

    public event Action<AppLanguage>? LanguageChanged;

    public string Pick(string en, string id) => IsIndonesian ? id : en;

    public string T(string key)
    {
        if (Strings.TryGetValue(key, out var pair))
            return IsIndonesian ? pair.Id : pair.En;
        return key;
    }

    private static readonly Dictionary<string, (string En, string Id)> Strings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["app.title"] = ("Indonesian Beauty", "Indonesian Beauty"),
        ["app.tagline"] = ("Dress Your Dreams, Shine Your Style!", "Cantik dengan Gayamu, Bersinar dengan Kreativitasmu!"),
        ["app.credits.banner"] = (
            "Created by Ariana Mischa Fadhila from Syubadubin Studios  *  Indonesian Beauty  *  Celebrating Nusantara Diversity & Creative Fashion  *  Built with .NET 10, Avalonia UI & Blitz.Net  *  ",
            "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios  *  Indonesian Beauty  *  Merayakan Keberagaman & Kreativitas Fashion Nusantara  *  Dibangun dengan .NET 10, Avalonia UI & Blitz.Net  *  "),
        ["app.credits.short"] = (
            "Created by Ariana Mischa Fadhila — Syubadubin Studios",
            "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios"),

        ["nav.home"] = ("Home", "Beranda"),
        ["nav.character"] = ("Model", "Karakter"),
        ["nav.makeup"] = ("Makeup", "Makeup"),
        ["nav.dressup"] = ("Dress-Up", "Busana"),
        ["nav.batik"] = ("Batik Lab", "Batik"),
        ["nav.nusantara"] = ("Nusantara", "Nusantara"),
        ["nav.contest"] = ("Runway", "Kontes"),
        ["nav.story"] = ("Story", "Cerita"),
        ["nav.boutique"] = ("Boutique", "Butik"),
        ["nav.minigames"] = ("Mini-Games", "Mini-Game"),
        ["nav.photo"] = ("Magazine", "Majalah"),
        ["nav.credits"] = ("Credits", "Kredit"),

        ["home.eyebrow"] = ("SYUBADUBIN STUDIOS  ·  NUSANTARA FASHION ATELIER", "SYUBADUBIN STUDIOS  ·  ATELIER FASHION NUSANTARA"),
        ["home.hero.title"] = ("Design your dream Nusantara fashion story.", "Wujudkan kisah fashion Nusantara impianmu."),
        ["home.hero.sub"] = (
            "Style 12 diverse Indonesian models, paint interactive makeup, craft wearable Batik fabrics, walk the royal runway, and publish Indonesian Beauty Magazine.",
            "Rias 12 model Nusantara yang beragam, lukis makeup interaktif, rancang kain Batik siap pakai, melenggang di runway istana, dan terbitkan Majalah Indonesian Beauty."),
        ["home.cta.start"] = ("Open Dress-Up Atelier", "Mulai Studio Busana"),
        ["home.cta.story"] = ("Play Story Mode", "Main Mode Cerita"),
        ["home.cta.contest"] = ("Enter Fashion Contest", "Ikuti Kontes Fashion"),

        ["common.coins"] = ("Beauty Coins", "Koin Cantik"),
        ["common.gems"] = ("Fashion Gems", "Permata Fashion"),
        ["common.level"] = ("Level", "Level"),
        ["common.save"] = ("Save Look", "Simpan Gaya"),
        ["common.saved"] = ("Saved to your atelier", "Tersimpan di atelier-mu"),
        ["common.reset"] = ("Reset", "Atur Ulang"),
        ["common.undo"] = ("Undo", "Urungkan"),
        ["common.apply"] = ("Apply", "Terapkan"),
        ["common.unlock"] = ("Unlock", "Buka"),
        ["common.unlocked"] = ("Owned", "Dimiliki"),
        ["common.play"] = ("Play", "Mainkan"),
        ["common.back"] = ("Back", "Kembali"),
        ["common.close"] = ("Close", "Tutup"),
        ["common.sound.on"] = ("Audio On", "Suara Aktif"),
        ["common.sound.off"] = ("Audio Muted", "Suara Senyap"),
        ["common.ai.stylist"] = ("Kak Kirana AI Stylist", "Kak Kirana AI Stylist"),
        ["common.inspire"] = ("Inspire Me", "Beri Inspirasi"),

        ["parental.title"] = ("Parental Gate — Safe Export", "Gerbang Orang Tua — Ekspor Aman"),
        ["parental.desc"] = (
            "To keep Indonesian Beauty safe for kids, please ask a parent to solve this quick math check before saving a PNG magazine cover.",
            "Agar Indonesian Beauty selalu aman untuk anak, minta bantuan orang tua menyelesaikan hitungan singkat ini sebelum menyimpan cover majalah PNG."),
        ["parental.wrong"] = ("Not quite right — try the new question.", "Belum tepat — coba pertanyaan baru."),
        ["parental.export.ok"] = ("Magazine cover exported as PNG!", "Cover majalah berhasil disimpan sebagai PNG!"),

        ["contest.judge.title"] = ("Nusantara Fashion Jury", "Dewan Juri Fashion Nusantara"),
        ["contest.criteria.theme"] = ("Theme Alignment (30%)", "Kesesuaian Tema (30%)"),
        ["contest.criteria.color"] = ("Color Harmony (20%)", "Kombinasi Warna (20%)"),
        ["contest.criteria.creativity"] = ("Creativity & Flair (20%)", "Kreativitas & Gaya (20%)"),
        ["contest.criteria.makeup"] = ("Makeup & Hair (15%)", "Makeup & Rambut (15%)"),
        ["contest.criteria.accessories"] = ("Accessories (10%)", "Aksesori (10%)"),
        ["contest.criteria.culture"] = ("Nusantara Heritage (5%)", "Bonus Budaya Nusantara (5%)"),
    };
}
