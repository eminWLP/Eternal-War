# Arşiv: Orijinal uygulama checklist'i (§5)

> DURUM: Güncel değil. Yerine `docs/PLAN.md` (Aşama 0–6) geçer (S1, S2).
> Orijinal fazların kapısı yalnızca `dotnet test` idi. Yeni kapı, oynanabilir çıktı ve insan onayını da içerir.

## 5. Uygulama Checklist (Faz 0 – Faz 5)

- **YAP:** Fazları Faz 0'dan Faz 5'e sırayla tamamla. Bir faz tamamlanmadan sonrakine geçme.
- **YAP:** Her faz kapısını `dotnet test EternalWar.sln --no-restore` komutunun hatasız geçmesiyle kapat.
- **YAP:** Her commit öncesi 4.3'teki doğrulama döngüsünü çalıştır; `src/EternalWar.Client/` veya `.tscn`/`.gdshader` dosyaları değiştiyse 3. bölümdeki UI denetimini de çalıştır.
- **ASLA YAPMA:** Bir değişikliği, tüm çekirdek testleri ve DST tekrar oynatma paketi yeşil geçmeden tamamlama.

### Faz 0 — Monorepo ve Ajan Harness'i

- [ ] 4.1'deki klasör ağacını oluştur.
- [ ] 4.3, 4.4 ve 4.5'teki şablonlardan `AGENTS.md`, `llms.txt` ve `ARCHITECTURE.md` dosyalarını oluştur.
- [ ] `.cgcignore` içine `bin/`, `obj/`, `.godot/` ve `artifacts/` yollarını ekle.
- [ ] `EternalWar.sln` içinde Contracts, Core, Client, Plugins.SampleDlc, Core.Tests ve DstReplayer projelerini oluştur. Bağımlılık yönü `Client -> Contracts <- Core <- Plugins` olsun.
- [ ] Test projelerinin referansları yalnızca Core ve Contracts olsun.
- [ ] `EternalWar.Core.Tests` içinde en az bir çalışan smoke testi ekle.
- [ ] 4.6'daki CGC boru hattını kur: kurulum, dışlama, indeksleme, izleme, Git kancası ve MCP kaydı.
- [ ] `dotnet test EternalWar.sln --no-restore` komutu geçti.

### Faz 1 — Sözleşmeler ve Deterministik Çekirdek Temeli

- [ ] `EternalWar.Contracts` içinde `ICommand`, `ISnapshotReader`, `IEventMessage`, `IPlugin`, `ModifierTag` ve `UnitRenderRecord` tiplerini tanımla (1.6). Dış paket bağımlılığı ekleme.
- [ ] `EternalWar.Core` içinde GodotSharp veya herhangi bir motor assembly'sine referans olmadığını doğrula.
- [ ] `FixedMath` (2.1) uygula: `SCALE = 10_000L`, ara hesaplarda `Int128`.
- [ ] Seed'e bağlı PRNG uygula.
- [ ] Saatlik `Tick()` iskeletini ve Command Queue Seam sırasını (`TickIndex`, `IssuerCountryId`, `SequenceNumber`) uygula.
- [ ] Çift tamponlu SoA snapshot'ı uygula: `FrontBuffer` / `BackBuffer`, sabitlenmiş diziler, `Interlocked.Exchange`.
- [ ] `src/EternalWar.Core/` ve `plugins/` içinde `float`, `double`, `DateTime`, `Random.Shared` ve sırasız `Dictionary` iterasyonu bulunmadığını doğrula.
- [ ] `dotnet test EternalWar.sln --no-restore` komutu geçti.

### Faz 2 — Veri Katmanı ve DAG Motorları

- [ ] `data/defines.json` ve `data/schemas/` dizinlerini oluştur; şemaları başlangıçta doğrulat.
- [ ] Odak ve teknoloji ağaçlarını 2.2'deki DAG modeliyle uygula: `prerequisiteGroups` (gruplar arası VE, grup içi VEYA) ve `mutuallyExclusive` (`LockedByExclusion`).
- [ ] Teknoloji genişletmelerini ekle: `historicalYear`, `baseResearchCostDays`, `researchSlotId`.
- [ ] `DailyProgress = SCALE * (1 + SpeedModifier)` kuralını, `completionModifiers` → `ModifierTree` yazımını ve Message + Observer olay yayınını uygula.
- [ ] 2.1'deki kaynak durumu tablosunda eksik olarak işaretlenen katsayıları, değer uydurmadan şemaya bağlı anahtarlar olarak tanımla.
- [ ] `dotnet test EternalWar.sln --no-restore` komutu geçti.

### Faz 3 — HoI4 Savaş, Diplomasi ve Lojistik Formülleri

- [ ] Savaş katılımını uygula: `p = w / s`, WP kalemleri ve iki özel oyun kuralı (varsayılan kapalı).
- [ ] Barış konferansı skorunu (`W = s · v · p`) ve eyalet statik değerini uygula.
- [ ] Teklif çarpanlarını (çekişmeli, çekişmesiz), forfeit iadelerini, uyum ve ek talep maliyetlerini uygula.
- [ ] Dünya Tansiyonu formülünü (`t`) uygula; eşik ve diplomasi sabitlerini `defines.json`'dan oku.
- [ ] Kör teklif çözümleyicisini 2.3'teki dört adımla ve `MaxConferenceRounds` tavanıyla uygula.
- [ ] Hava harekâtını uygula: tespit, engelleme, eskort, `N_CAS`, CAS bonusu, AA hasar azaltımı ve hava deneyimi.
- [ ] Deniz harekâtını uygula: dört hat, perdeleme olasılıkları, isabet profili, hasar, kritik vuruş, uçak sortisi, üs tamiri ve konvoy baskını.
- [ ] Tümen zırh/deliş formülünü (%40 + %60), lojistik defterini, komuta zincirini, `OvercapPenalty` mekaniğini ve trait XP birikimini uygula.
- [ ] 2.6 tablosundaki her formülün sabit noktalı karşılığını birim testiyle doğrula.
- [ ] `dotnet test EternalWar.sln --no-restore` komutu geçti.
- [ ] `dotnet run --project tests/EternalWar.DstReplayer -- --verify-corpus tests/replays/` komutu geçti.

### Faz 4 — Godot 4 İnce İstemci ve Başsız UI Denetimi

- [ ] İstemcinin yalnızca `ICommand` gönderdiğini ve çekirdek durumunu doğrudan değiştirmediğini doğrula.
- [ ] Harita birimlerini `RenderingServer`, bucket'lara ayrılmış `MultiMeshInstance2D` ve `PackedFloat32Array` ile çiz.
- [ ] `ReadOnlySpan<UnitRenderRecord>` verisini önceden ayrılmış tampona yaz.
- [ ] Harita dokusunu bir kez oluştur ve yerinde güncelle; bellek sızıntısı testini geçir; `.Clone()` kuralına uy (1.4).
- [ ] `RENDER_TOTAL_DRAW_CALLS_IN_FRAME`, `RENDER_TEXTURE_MEM_USED` ve `add_custom_monitor` ölçümlerini harici .NET profilleyicisiyle birlikte al.
- [ ] `tools/ui-audit/` içinde 4 aşamalı denetimi (geometri, offscreen PNG, perceptual diff, VLM) uygula.
- [ ] 3. bölümdeki `xvfb-run` komutunu sıfır motor hata logu ile çalıştır.
- [ ] `dotnet test EternalWar.sln --no-restore` komutu geçti.

### Faz 5 — Eklenti İzolasyonu, DST ve CGC Kapanışı

- [ ] `plugins/` projelerinin yalnızca `EternalWar.Contracts`'a derlendiğini doğrula.
- [ ] Her eklentiyi `AssemblyLoadContext(isCollectible: true)`, `AssemblyDependencyResolver` ve shadow-copy ile yükle; dosya kilidi olmadan yeniden yüklemeyi test et.
- [ ] `EternalWar.Plugins.SampleDlc` örnek eklentisinin yüklenip kaldırılabildiğini doğrula.
- [ ] DST Replayer'ı seed ve komut günlüğüyle bit-birebir tekrar üretecek şekilde tamamla; çökmeleri `dotnet test` birim testine indirgeyen akışı uygula.
- [ ] `tests/replays/` korpusunu `--verify-corpus` ile doğrula.
- [ ] Her görev başında `list_indexed_repositories` ile CGC hazırlığını kontrol et.
- [ ] `dotnet test EternalWar.sln --no-restore` ve DST corpus doğrulaması birlikte geçti.
