# Eternal-War — Revize uygulama planı

Durum tarihi: 8 Aralık 2026. Bu belge eski "Faz 0–5" planının yerine geçer. Eşleme için `docs/spec/corrections.md` (S1).

## 1. Amaç

Tek geliştirici ve ücretsiz yapay zekâ ajanlarıyla (Codex, Antigravity CLI) ücretsiz araçlarla oynanabilir bir strateji oyunu yapmak. Oyun, Hearts of Iron IV mekaniklerinden ilham alır; birebir kopya değildir.

Her aşamanın sonunda şunlar olmalıdır:
- oynanabilir (ya da doğrudan gösterilebilir) bir sonuç,
- tekrar edilebilir bir replay,
- yeşil CI.

## 2. Kapsam dışı (şimdilik)

- Birebir HoI4 kopyası; Paradox dosyaları, metinleri ve markası.
- Çok oyunculu oyun.
- Mod API'si ve plugin yükleyici.
- VLM veya ekran görüntüsü tabanlı görsel onay (D-011).
- Tarayıcı (web) dağıtımı. C# için web çıktısı deneysel (D-012).
- Tüm HoI4 mekaniklerinin tamamı. Hedef, dilimlerle ilerlemektir.

## 3. Değişmez kararlar (özet)

| Konu | Karar | Kayıt |
|---|---|---|
| Çekirdek | Başsız C#, .NET 10 LTS | D-002 |
| İstemci | Godot 4.7.1 (.NET); 4.8 ayrı bir görev | D-003 |
| Sayılar | int64 sabit nokta, SCALE = 10_000 | ARCHITECTURE §2 |
| Zaman | Saatlik tick; oyun günü = 24 tick | D-023 |
| İş parçacığı | Tek iş parçacığı (Aşama 0–3) | D-004 |
| Eksik değer | Placeholder ve karar kaydı; uydurma yok | D-007 |
| Dağıtım | Masaüstü ve itch.io | D-012 |

## 4. Aşamalar

Her aşamanın bitiş kriteri, "testler yeşil" koşulunun üstüne eklenir.

### Aşama 0 — Temel

- Hedef: Doğrulama hattı çalışır. Henüz oyun kodu yok.
- İşler:
  1. Lisans kararı (D-014) ve LICENSE dosyası.
  2. `global.json`, `Directory.Build.props`, `.gitignore`, `.github/workflows/ci.yml` (bu revizyonda hazır).
  3. Çözüm: `src/EternalWar.Contracts`, `src/EternalWar.Core`, `tests/EternalWar.Core.Tests`. Client bu aşamada yok.
  4. Smoke testi: Core ve Contracts derlenir, en az bir xUnit testi çalışır. Altın değer testleri Aşama 1'den itibaren, her değerin kendi aşamasında yazılır (bkz. `golden-values.md`, Aşama sütunu).
  5. CI: guard, golden check ve testler; Linux ve Windows.
- Bitiş kriteri: `dotnet test`, `tools/determinism_guard.py` ve `tools/check_golden.py` hem yerelde hem CI'da yeşil.
- Boyut: küçük.

### Aşama 1 — Deterministik çekirdek (konsol)

- Hedef: Simülasyonun kalbi kanıtlanır. Henüz oyun kuralı yok.
- İşler:
  1. FixedMath (Int128 ara değerler, sıfıra doğru kesme). Testler: G01–G04.
  2. SplitMix64 + xoshiro256** ve alt sistem akışları (ARCHITECTURE §3). Testler: G15–G17.
  3. Komut kuyruğu ve sıralama (TickIndex, IssuerCountryId, SequenceNumber).
  4. Saatlik tick döngüsü ve SimulationSchedule.
  5. Test için sahte bir alt sistem: her tick rastgele sayı çeker ve bir sayaç günceller. Replay testlerinin anlamlı olması için gerekir.
  6. FNV-1a state hash, JSON replay dosyası ve replay oynatıcısı.
- Bitiş kriteri:
  - 8.760 tick (bir oyun yılı) simülasyon çalışır.
  - Aynı tohum ve komutlar aynı checkpoint hash'lerini üretir.
  - Windows ve Linux CI işlerinde hash'ler birebir aynıdır.
- Boyut: orta.

### Aşama 2 — Veri ve DAG

- Hedef: Odak ve teknoloji ağaçları veriyle tanımlanır.
- İşler:
  1. `data/defines.json` ve `data/schemas/`; açılışta doğrulama.
  2. Placeholder sistemi (`status`, `decisionRef`).
  3. Odak DAG'i: gruplar arası VE, grup içi VEYA, karşılıklı dışlama, `LockedByExclusion`, döngü tespiti.
  4. Günlük ilerleme: her 24 tick'te bir kez (E11).
  5. Replay dosyasına veri hash'i.
- Bitiş kriteri: 10 düğümlü bir odak ağacı konsolda ilerler. Döngülü veya bozuk veri açılışta reddedilir. Farklı veriyle yapılan replay hata verir.
- Boyut: orta.

### Aşama 3 — İlk oynanabilir dilim

- Hedef: Oyuncu bir savaş açabilir ve barış konferansı yapabilir. Projenin ilk gerçek oyunudur.
- Kapsam (D-019 ile kesinleşir):
  - 3 ülke, 25 eyalet ve komşuluk grafı.
  - Savaş ilanı ve basit kara muharebesi.
  - Savaş Katılımı (WP) ve kör teklifli barış konferansı (`04-diplomacy-peace.md`). Çekişmesiz çarpan için D-016 gerekir. Testler: G05–G11.
  - Hava ve deniz yok.
- İstemci:
  - Tek bir Godot sahnesi. Harita tek bir ImageTexture olarak yerinde güncellenir.
  - Tıkla ve komut gönder. İlerleme paneli.
  - Headless sahne yükleme smoke testi. CI'da Godot 4.7.1 Linux sürümü indirilip çalıştırılır.
- Bitiş kriteri:
  - Bir oyuncu bir komşusuna savaş açıp barış masasına oturabilir.
  - Aynı replay aynı sonucu verir.
  - Smoke testi yeşildir.
- Boyut: büyük.

### Aşama 4 — Ekonomi ve diplomasi

- Hedef: Oyunun ikinci katmanı.
- İşler:
  - Dünya Tansiyonu (eşikler D-017 ile belirlenene kadar placeholder).
  - Sade bir ideoloji modeli.
  - Sanayi kapasitesi (IC).
  - Lojistik Defteri (`06-division-logistics.md` içinde yalnızca bu bölüm).
- Bitiş kriteri: Tanımlı bir iki oyunculu senaryo baştan sona oynanır ve replay tutarlıdır.
- Boyut: orta-büyük.

### Aşama 5 — Hava, sonra deniz

- Hava: tespit, engelleme, eskort ve yakın hava desteği (CAS). Kaynak: `05-air-naval.md`.
- Deniz: dört muharebe hattı, perdeleme, isabet profili, hasar (E01 düzeltmesiyle) ve konvoy baskını.
- Sıra: önce hava, sonra deniz. Deniz en büyük ve en riskli alt sistemdir.
- Testler: G06–G07 (CAS), G12–G14 (isabet ve hasar).
- Bitiş kriteri: Her biri ayrı bir senaryoda doğrulanır ve replay tutarlıdır.
- Boyut: büyük.

### Aşama 6 — Cila ve dağıtım

- Tümen tasarımcısı, komuta zinciri ve özellikler (`06-division-logistics.md`, kalan kısım).
- İçerik ve TR/EN yerelleştirme (anahtar tabanlı dosyalar).
- Ücretsiz ses ve görseller. Her paketin lisansı kayıt altına alınır.
- itch.io için masaüstü derlemeleri, lisans ve krediler.
- Yayın kapısı: açık placeholder kalmamalıdır.
- Bitiş kriteri: Dışarıdan biri indirip oynayabilir.
- Boyut: büyük.

## 5. Kapılar

Her aşamanın kapısı dört koşuldan oluşur:
1. CI yeşil (testler, guard, golden check).
2. Bitiş kriteri sağlanmış.
3. `STATUS.md` güncel.
4. Sizin onayınız.

Yalnızca `dotnet test` yeşil olması yeterli değildir (S2).

## 6. Ertelenenler

| Konu | Ne zaman yeniden değerlendirilir | Kayıt |
|---|---|---|
| Plugin yükleyici (AssemblyLoadContext) | İkinci bir yazar veya DLC ihtiyacı doğduğunda | D-010 |
| VLM ve SSIM görsel denetimi | Gerçek bir görsel regresyon yaşandığında | D-011 |
| MultiMesh ve çift tampon | Profil bunları gerektirdiğinde | D-004 |
| CodeGraphContext (CGC) | Kod tabanı büyüyüp ajanlar çağrı zincirini bulamadığında. Önce ripgrep ve iyi AGENTS.md yeterlidir. | D-009 |
| Derleme zamanı analizörü (BannedApiAnalyzers) | Python guard yetersiz kaldığında | D-024 |
| Çok oyunculu oyun | Kapsam dışı | — |

## 7. Riskler

| Risk | Olasılık | Azaltım |
|---|---|---|
| Kapsamın büyümesi (HoI4 sadakati) | Yüksek | Aşama kapıları; her aşamada "bu aşamada yok" listesi; hava ve deniz en sonda |
| Ücretsiz ajan kotasının tükenmesi | Yüksek | Küçük görevler; iki araç; yerel model yedeği; küçük düzenlemeler için IDE Komut isteklerini kullanma (kotaya dahil değil) |
| Determinizmin bozulması | Orta | Guard; golden değerler; Windows ve Linux replay karşılaştırması |
| Ajanın eksik değeri uydurması | Yüksek | Placeholder kuralı; "dur ve bildir" koşulları (AGENTS.md) |
| Varlık ve marka sorunları | Orta | Varlık kaynak listesi; lisans kontrolü; "ilham" dili |
| Godot veya .NET sürüm kayması | Orta | Sürüm kilidi; ayrı geçiş görevleri |
| Ücretsiz katman koşullarının değişmesi | Yüksek | Her aşama başında kullanım koşullarını ve kotayı kontrol etme |

## 8. Ücretsiz araç seti (8 Aralık 2026 itibarıyla)

| Araç | Kullanım | Not |
|---|---|---|
| .NET 10 SDK | Çekirdek ve testler | Ücretsiz |
| Godot 4.7.1 (.NET) | İstemci | Ücretsiz, açık kaynak |
| GitHub (public repo) | Kod ve CI | Public repoda standart runner'lar ücretsiz; büyük runner'lar ücretli (kaynak: GitHub Docs) |
| Codex | Ajan | ChatGPT Free planına dahil; kullanım limitli; model erişimi değişken |
| Antigravity CLI (`agy`) | Ajan | Individual katman $0; haftalık ajan kotası; Komut istekleri kotaya dahil değil |
| Natural Earth | Harita (öneri, D-020) | Kamu malı; kullanım koşullarını yine de kontrol edin |
| Kenney | Görseller | Çoğu paket CC0; her paketi kontrol edin |
| Google Fonts | Yazı tipleri | Çoğu OFL; her fontu kontrol edin |
| Ollama veya LM Studio | Yedek yerel model | Ücretsiz; donanım gerektirir |

## 9. Yasal not

Bu plan hukuki görüş değildir. Hearts of Iron IV ve Paradox markaları ilgili sahiplerine aittir. Oyunu yayınlamadan önce bir hukukçuya danışmanız önerilir.
