# Eternal-War İçin Üretim Düzeyinde Mühendislik Standartları ve Birebir HoI4 Mekanik Spesifikasyonu

## 1. Saf C# Çekirdek ve Godot 4 (.NET) Veri Köprüsü Standartları

### 1.1 Katman İzolasyonu ve Komut Kuyruğu

Saf C# döngüleri (örneğin flood-fill veya sürü algoritmaları) Godot 4 (.NET) içinde GDScript'e göre 30–50 kat daha hızlı çalışır. Godot 4.4 üzerinde ticari oyun geliştirmede öne çıkan performans riskleri şunlardır: C# çöp toplayıcısının (GC) öngörülemeyen anlarda duraklamaya yol açabilmesi ve Godot Node/GDScript sınırından sık veri geçirilmesinin ağır marshalling maliyeti doğurması. Verinin neredeyse tamamı C# tarafında tutulmalıdır; her karede Godot düğüm özelliklerini çağırmak C# hız avantajını ortadan kaldırır.

- **YAP:** `EternalWar.Core` projesini GodotSharp dahil hiçbir motor DLL'ine referans vermeyen saf bir .NET sınıf kütüphanesi olarak tut.
- **ASLA YAPMA:** `EternalWar.Client` içinden çekirdek durumunu doğrudan değiştir.
- **YAP:** Görsel katmandan çekirdeğe yalnızca serileştirilebilir `ICommand` nesneleri gönder (Komut Kuyruğu Dikişi / Command Queue Seam).
- **YAP:** Çekirdekte komut kuyruğunu her saatlik `Tick()` başlangıcında sırayla işle.
- **YAP:** Her tik sonunda istemciye yalnızca salt okunur anlık görüntü (Snapshot) ve delta olaylarını aktar.
- **ASLA YAPMA:** Simülasyon verisini her karede Godot düğüm özellikleri üzerinden okuyup yazma.

### 1.2 Çift Tamponlu Anlık Görüntü ve Sıfır Tahsisli Aktarım

Saatlik tiklerde GC baskısını önlemek için çekirdek ile istemci arasında Yapıların Dizisi (SoA — Structure of Arrays) düzeninde önceden ayrılmış iki sabit tampon tutulur: `FrontBuffer` ve `BackBuffer`.

- **YAP:** Yazma işlemini yalnızca `BackBuffer` üzerinde yap.
- **YAP:** Tamponları `GC.AllocateArray<T>(..., pinned: true)` ile sabitlenmiş, yalın unmanaged struct dizileri olarak ayır.
- **YAP:** Tik sonunda atomik indeks değişimi (`Interlocked.Exchange`) yap.
- **YAP:** Godot ana iş parçacığında (`_Process`) `FrontBuffer` üzerindeki güncel dilimi `ReadOnlySpan<T>` veya `ReadOnlyMemory<T>` ile sıfır bellek tahsisiyle oku.

### 1.3 Görsel Katman Çizim Standartları

Harita üzerindeki binlerce birimi (tümen simgeleri, konvoylar, hava filoları, eyalet sınır dolguları) ayrı `Sprite2D` veya `Node` olarak yönetmek sahne ağacı darboğazına ve binlerce çizim çağrısına (draw call) yol açar. `RenderingServer`, sahne/düğüm sistemini atlayarak çizim yükünü düşürür; `MultiMesh` ise tek bir çizim ilkeliyle milyonlarca nesneyi GPU üzerinde işleyebilir.

Yoğun sahne ölçümü: Godot 4.6 (Forward+) üzerinde yüzlerce nesne içeren sahnede `AnimatedSprite2D` yerine tür ve animasyon karesine göre bucket'lara ayrılmış `MultiMeshInstance2D` ile paralel `PackedFloat32Array` yapısına geçildiğinde kare hızı 12 FPS tabanından çıkarak sürenin %80'inde 120 FPS üzerine ulaşmış; en düşük değer 60 FPS olmuştur.

- **YAP:** Harita birimlerini `RenderingServer` ve bucket'lara ayrılmış `MultiMeshInstance2D` tamponlarıyla çiz.
- **YAP:** `EternalWar.Client` içinde `ReadOnlySpan<UnitRenderRecord>` verisini önceden ayrılmış `PackedFloat32Array` tamponuna yaz.
- **ASLA YAPMA:** Binlerce `Node2D` veya `Sprite2D` üzerinde özellik güncelleme yapma.

### 1.4 Dinamik Harita Dokusu ve Performans Ölçümü

Harita modları (siyasi, ikmal, hava üstünlüğü kaplamaları) dinamik doku olarak güncellenir. Bu yolda iki davranış dikkate alınmalıdır:

- `ImageTexture.CreateFromImage()` her çağrıda doku için yeniden bellek ayırır.
- C# `byte[]` dizisini `.Clone()` ile kopyalamadan doğrudan görüntü fonksiyonuna geçirmek (godot#108789) bellek tüketimini RAM dolana kadar sınırsız artırır.

- **YAP:** Doku boyutu değişmediği sürece harita dokusunu bir kez oluştur ve yerinde güncelle.
- **ASLA YAPMA:** Her tikte `ImageTexture.CreateFromImage()` çağırma.
- **ASLA YAPMA:** C# `byte[]` dizisini `.Clone()` olmadan görüntü fonksiyonuna geçirme.
- **YAP:** Harita doku güncelleme yollarını yayın öncesi bellek sızıntısı testine tabi tut.
- **YAP:** Performans izlemesinde `Performance` sınıfı monitörlerini (`RENDER_TOTAL_DRAW_CALLS_IN_FRAME`, `RENDER_TEXTURE_MEM_USED`, `add_custom_monitor`) harici .NET profilleyicileriyle birlikte çalıştır.
- **ASLA YAPMA:** Yalnızca Godot dahili profilleyicisine güvenme. Godot'nun dahili araçları C# kodunun içini profilleyemez.

### 1.5 Sınır Katmanı Kuralları

| Sınır Katmanı | ASLA YAPMA | YAP | Doğrulama Metriği |
|---|---|---|---|
| Çekirdek -> İstemci Aktarımı | Her `Tick()` sonunda `List<T>` veya `Dictionary` döndürmek | Sabitlenmiş çift tamponlu SoA dizileri + `ReadOnlySpan<T>` / `ReadOnlyMemory<T>` | Çekirdek dışı snapshot okuma yolunda sıfır yönetilen bellek tahsisi |
| Godot C# -> Rendering API | Binlerce `Node2D`/`Sprite2D` üzerinde özellik güncellemek | `RenderingServer` ve bucket'lara ayrılmış `MultiMesh` (`PackedFloat32Array`) tamponu | `RENDER_TOTAL_DRAW_CALLS_IN_FRAME` değerinin minimumda kalması |
| Dinamik Harita Dokusu | Her tikte `ImageTexture.CreateFromImage()` çağırmak | Tek seferlik `ImageTexture` tahsisi, yerinde güncelleme ve sızıntı denetimi | `RENDER_TEXTURE_MEM_USED` ve OS RAM kullanımının sabit kalması |
| İstemci -> Çekirdek Etkileşimi | C# olaylarıyla çekirdek nesnelerini doğrudan değiştirmek | Sıralı `ICommand` kuyruğu + `Tick()` başlangıcında atomik işleme | DST tekrar oynatıcısında (replayer) bit-birebir eşleşme |
| Performans Ölçümü | Yalnızca Godot dahili profiler'ına güvenmek | `Performance.add_custom_monitor` + harici C# profiler araçları | Kare süresi ve GC duraklama profilinin doğrulanması |

### 1.6 Sözleşme Tipleri

- **YAP:** Aşağıdaki sözleşme tiplerini `EternalWar.Contracts/Rendering` altında birebir uygula. Alan sırası ve `Pack = 1` düzeni değiştirilmez.

```csharp
using System;
using System.Runtime.InteropServices;

namespace EternalWar.Contracts.Rendering;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly record struct UnitRenderRecord(
    int EntityId,
    int ProvinceId,
    float MapX,
    float MapY,
    ushort CountryIndex,
    ushort IconAtlasIndex,
    byte OrganizationRatioByte,
    byte StrengthRatioByte,
    byte Flags);

public interface ISnapshotReader
{
    ulong CurrentTick { get; }
    ReadOnlySpan<UnitRenderRecord> GetUnitRenderSpan();
    ReadOnlySpan<byte> GetProvinceOwnerSpan();
}
```

## 2. Birebir HoI4 Sistemlerinin Matematiksel ve Algoritmik Çözümlemesi

- **YAP:** Tüm simülasyon mekaniklerini deterministik `int64` sabit noktalı aritmetikle çalıştır.
- **ASLA YAPMA:** Simülasyon mekaniklerinde işletim sistemi saatini veya standart `float`/`double` aritmetiğini kullanma. Bu aritmetik donanımlar arasında sapma üretebilir.
- **YAP:** Bu spesifikasyondaki tüm HoI4 formüllerinde kanonik ölçek `SCALE = 10_000L` kullan (1.0000 = 10_000L, on binde bir hassasiyet).
- **YAP:** Ara çarpımlarda taşmayı önlemek için .NET `Int128` ara türünü kullan.
- **YAP:** Durum döngülerinde `SortedDictionary` veya indeksli SoA dizilerini kullan.
- **ASLA YAPMA:** Durum döngülerinde iterasyon sırası deterministik olmayan standart `Dictionary` kullanma.
- **YAP:** Tüm sayısal sabitleri `data/defines.json` dosyasından yükle; kod içine gömme.
- **ASLA YAPMA:** Kaynakta eksik olan katsayılar için değer uydurma.
- **YAP:** Eksik katsayıları, tümü `data/defines.json` şemalarına bağlanan deterministik `int64` durum makineleri olarak tanımla.

### 2.1 Sayısal Temel ve Kaynak Durumu

**Kaynak durumu**

| Konu | Kaynak Durumu | Zorunlu Uygulama |
|---|---|---|
| Barış Konferansı, Savaş Katılımı, Hava Muharebesi, Deniz Muharebesi ve tümen zırh/deliş formülleri | Birincil kaynakta doğrulanmış | Bu bölümdeki formüllerle uygula |
| Ulusal Odak ve Teknoloji ağacının günlük siyasi güç/ilerleme katsayıları | Kaynakta yok | `data/defines.json` üzerinden yükle |
| Dünya Tansiyonu yüzde eşikleri | Kaynakta yok | Diplomasi tablosunu `data/defines.json` üzerinden oku |
| Deniz Üstünlüğü (naval supremacy) tam denklemi | Kaynakta yok | `naval_defines.json` üzerinden yapılandır |
| Tümen Tasarımcısı lojistik/komuta sınırı katsayıları | Kaynakta yok | `data/defines.json` üzerinden yükle |
| Godot 4 C# `ReadOnlySpan<T>` aktarımı | Bağımsız kıyaslama verisi yok | Kendi profil ölçümünle doğrula (bkz. 1.4) |
| VLM tabanlı UI test doğruluğu | Bağımsız kıyaslama verisi yok | VLM'i tek başına onay kapısı yapma (bkz. 3) |

**Referans uygulama: FixedMath**

- **YAP:** Tüm sabit noktalı çarpma, bölme ve kırpma işlemlerinde aşağıdaki `FixedMath` yardımcılarını kullan.

```csharp
using System;

namespace EternalWar.Core.Combat;

public static class FixedMath
{
    public const long Scale = 10_000L;

    public static long Mul(long a, long b) => (long)(((Int128)a * b) / Scale);

    public static long Div(long a, long b) => b == 0 ? 0 : (long)(((Int128)a * Scale) / b);

    public static long Clamp(long v, long min, long max) => v < min ? min : (v > max ? max : v);

    // visibilityScaled ve speedScaled Scale (10_000L) çarpanlıdır.
    public static long ComputeHitProfileFactor(long visibilityScaled, long speedScaled, long gunProfileScaled)
    {
        if (speedScaled <= 0 || gunProfileScaled <= 0) return Scale;
        long shipProfileScaled = Div(visibilityScaled * 100L, speedScaled);
        long ratioScaled = Div(shipProfileScaled, gunProfileScaled);
        long squaredScaled = Mul(ratioScaled, ratioScaled);
        return Clamp(squaredScaled, 0L, Scale);
    }
}
```

### 2.2 Ulusal Odak Ağacı ve Teknoloji Ağacı Motoru

Ulusal Odak ve Teknoloji ağaçlarının günlük PP tüketimi, dinamik süre değiştiricileri ve Teknoloji ağacının çağ öncesi (ahead-of-time) ceza katsayıları kaynakta sayısal tablo olarak yer almaz. Özel odaklar yalnızca belirli değiştiriciler ekler; örneğin Etiyopya'nın bir odağı barış konferansı teklif maliyetini 0.55 ile çarpar.

- **ASLA YAPMA:** Bu sayıları (günlük PP tüketimi, süre değiştiricileri, çağ öncesi ceza katsayıları) koda gömme. `data/defines.json` üzerinden yükle.
- **YAP:** Ağaç mantığını tamamen veri odaklı bir Yönlü Çevrimsiz Graf (DAG) durum makinesi olarak kur.
- **YAP:** Her düğüm için iki kenar türü tanımla:
  - `prerequisiteGroups`: Gruplar arasında VE, aynı grup içindeki düğümler arasında VEYA mantığı uygular. Bu, HoI4'ün çoklu prerequisite dallarının birebir karşılığıdır.
  - `mutuallyExclusive`: Simetrik kenardır. Bir düğüm seçildiği veya tamamlandığı anda karşıt dalları kalıcı olarak `LockedByExclusion` durumuna kilitler.
- **YAP:** Teknoloji ağacında aynı DAG çekirdeğini `historicalYear`, `baseResearchCostDays` ve `researchSlotId` alanlarıyla genişlet.
- **YAP:** Her günlük tikte aktif düğüme `DailyProgress = SCALE * (1 + SpeedModifier)` kadar ilerleme ekle.
- **YAP:** İlerleme hedef eşiğine ulaştığında veya `bypassConditions` sağlandığında `completionModifiers` etiketlerini merkezi `ModifierTree` yapısına yaz ve olayı olay veriyoluna (Message + Observer) yayınla.

Örnek referans veri şeması:

```json
{
  "$schema": "https://eternal-war.local/schemas/focus-node.v1.json",
  "id": "generic_industrial_effort",
  "costDays": 70,
  "dailyPoliticalPowerCostScaled": 10000,
  "prerequisiteGroups": [
    ["generic_army_effort", "generic_naval_effort"]
  ],
  "mutuallyExclusive": ["generic_early_mobilization"],
  "bypassConditions": [
    { "type": "HasMinimumFactories", "threshold": 50 }
  ],
  "allowConditions": [
    { "type": "IsAtPeace", "expected": true }
  ],
  "completionModifiers": [
    { "tag": "research_speed_factor", "valueScaled": 1000, "durationDays": -1 }
  ]
}
```

### 2.3 Diplomasi, Dünya Tansiyonu ve Barış Konferansı Algoritmaları

HoI4 diplomasisi ve yama 1.12 ile gelen kör teklif (blind-bid) barış konferansı sistemi aşağıdaki formüllerle uygulanır.

#### Savaş Katılımı (WP)

Savaş sırasında her iki tarafın ülkeleri Savaş Katılımı (War Participation — WP) puanı biriktirir. Bir ülkenin kendi tarafındaki katılım payı:

$$p = \frac{w}{s}$$

Burada $w$ ülkenin toplam WP puanını, $s$ ise o taraftaki tüm ülkelerin toplam WP puanını ifade eder.

- **YAP:** Varsayılan olarak kapalı olan iki özel oyun kuralını destekle:
  - **Faction Members to Faction Leader:** Her ittifak üyesinin WP puanının %10'unu ittifak liderine aktarır.
  - **Redistribute Low Scores:** %5'in altındaki yapay zekâ ülkelerinin WP puanlarını %10'un üzerindeki ülkelere dağıtır.

#### Savaş Katılım Puanı Kalemleri

Kalemler aşağıdaki denklemlerle hesaplanır:

$$w_{\text{işgal}} = 4 \cdot \left(\frac{0.2 \cdot s_{\text{eyalet}}}{p_{\text{vilayet}}} + 0.2 \cdot v + 1\right)$$

$$w_{\text{kara}} = [1.2] \cdot 0.1 \cdot c + 0.08 \cdot i_{\text{kara}}, \quad w_{\text{hava}} = 0.08 \cdot i_{\text{uçak}}, \quad w_{\text{bombardıman}} = 0.02 \cdot b - 0.1 \cdot f \cdot t$$

$$w_{\text{deniz}} = 0.1 \cdot i_{\text{gemi}} + 0.004 \cdot m, \quad w_{\text{kayıp}} = k_{\text{kapitüle}} \cdot c_{\text{bin}}, \quad w_{\text{ödünç}} = 0.003 \cdot (i_s + f_s) - 0.002 \cdot (i_r + f_r)$$

Değişkenler:

- $s_{\text{eyalet}}$: eyalet değeri
- $p_{\text{vilayet}}$: eyaletteki vilayet sayısı
- $v$: vilayet zafer puanı (VP)
- $c$: verilen güç/HP hasarı
- $i$: kaybedilen ekipman/uçak/geminin üretim (IC) maliyeti
- $b$: stratejik bombardıman hasarı
- $f$: aktif sivil fabrika sayısı
- $t$: geçen ay sayısı
- $m$: gemiyle kaybedilen insan gücü
- $c_{\text{bin}}$: her 1,000 insan gücü kaybı
- $k_{\text{kapitüle}}$: normal ülkeler için 0.5 (5_000L); teslim olmuş (kapitüle) ülkeler için 0.25 (2_500L)

- **YAP:** Kara hasarındaki `[1.2]` çarpanı dahil tüm WP katsayılarını `defines.json` üzerinden yama profiline bağla.
- Deniz ve konvoy kalemlerinde kayıtlı yama Defines değişimleri:
  - `WAR_SCORE_GAIN_FOR_SUNK_SHIP_PRODUCTION_COST_FACTOR`: 0.004 yerine 0.02
  - Gemi insan gücü: 0.001 yerine 0.004
  - Batırılan konvoy: 0.05 yerine 0.08
  - Üretilen konvoy düşüşü: 0.03 yerine 0.01

#### Barış Konferansı Skoru ve Eyalet Değeri

Barış konferansı başında her galibe dağıtılan toplam savaş skoru kaynakta `w = svpc` biçiminde gösterilir. Tüm sayısal örneklerde uygulanan form:

$$W = s \cdot v \cdot p$$

- $s = 1.35$ (13_500L): Defines ölçek faktörü.
- $v$: savaş başlangıcında düşman tarafından kontrol edilen tüm eyaletlerin toplam değeri.
- $p$: galibin savaş katılım payı.

Her eyaletin statik değeri şu bileşenlerden oluşur:

- Taban puan: 10
- İnsan gücü: nüfus / 100_000
- Yalnızca doğal kaynakların toplamı (rafineri gibi binaların ürettiği kaynaklar hariç)
- Eyalet kategorisi ile bina seviyelerinin toplamı

Örnek (1936 Rhineland): 10 taban + 61.5 insan gücü + 35 çelik + 99 bina [48 Megalopolis + 24 askeri + 20 sivil + 4 altyapı + 3 hava üssü] = 205.5

#### Teklif Maliyeti

Barış konferansı teklif maliyeti, temel eyalet değerinin çarpımsal değiştiricilerle (İdeoloji, Etki Mesafesi, İşgal, Çekişmeli/Çekişmesiz Tur Çarpanı) çarpılmasıyla elde edilir.

- **Etki Mesafesi (Influence):** 0.7–1.0 aralığındadır. Piksel mesafesinin `INFLUENCE_DISTANCE_DIVISOR = 22.0` değerine bölünmesiyle hesaplanır.
- Kaynak metninde ağırlıklar başkent %20, en yakın çekirdek eyalet %30 ve en yakın kontrol edilen eyalet %50 olarak verilir. Defines'ta ise `INFLUENCE_RATIO_CAPITAL = 0.05` yer alır. Küçük (minor) ülkeler bu indirimden %35 daha az yararlanır.
- **ASLA YAPMA:** Birbiriyle çelişen bu iki değerden birini kaynak doğrulaması olmadan koda gömme. İkisini de `defines.json` içinde ayrı anahtarlar olarak tut.
- **Çekişmeli (Contested):** Bir eyalete aynı turda birden fazla galip talip olduğunda çarpan 1.20 ile başlar; her çekişmeli turda 1.20 ile çarpılarak büyür ve `PEACE_COST_FACTOR_CONTESTED_MAX = 15` ile sınırlanır (formül için bkz. 2.6).
- **Forfeit (teklifi geri çekme):** Teklifi geri çeken taraf ilk çekişmeli turda %100 iade alır. Sonraki her çekişmeli turda iade oranı %8 azalır ve en düşük %76'ya iner.
- **Çekişmesiz (Uncontested):** Çarpan 1.15 ile başlar; her turda 0.15 adım eklenerek tur çarpanı en fazla 1.60'a kadar büyür. Sonuç `PEACE_COST_FACTOR_UNCONTESTED_MAX = 15` ile sınırlanır (formül için bkz. 2.6).
- **Uyum (compliance):** İşgalci ülkenin uyum düzeyi %0–30 arasındaysa maliyet çarpanı 1.0, %70 üzerindeyse 0.8'dir.
- **YAP:** %30–70 ara kademesini `defines.json` içine ekle; bu kademe Defines çıktısında eksiktir.
- **Yığılabilir talepler:** Silahtan arındırılmış bölge ve savaş tazminatı gibi talepler maliyeti +%25 (0.25) artırır.
- **Sermaye ve perdeleme gemisi talepleri:** IC başına 0.005.
- **Hükümet değişikliği zorlaması:** 100 taban maliyet.
- **Kukla devlet oluşturma:** %100 taban faktör.
- **Teslim olmamış mağlup devletin eyaletleri:** Teslimiyet eşiğine kalan her yüzde puanı için 0.0012 ek maliyet çarpanı.

#### Dünya Tansiyonu ve Diplomasi Sabitleri

Her talebin Dünya Tansiyonu üzerindeki değişimi:

$$t = \frac{2f \cdot \ln(3b + 5v + r + 2)}{20}$$

- $f, b, v, r$ değişkenlerinin tanımları ile ideoloji ve Dünya Tansiyonu yüzde eşikleri kaynakta eksiktir.
- **YAP:** Bu eşik değerlerini diplomasi `defines.json` tablosundan oku.

Diplomasi sabitleri (Defines):

- Ateşkes bozma: 200 PP (kalan ateşkes süresine oranlı)
- Günlük savaş gerekçesi (wargoal) üretimi: 0.2 PP
- Minimum gerekçe süresi: 10 gün
- Savaşta olan büyük güce karşı: -0.75 wargoal maliyet indirimi
- Parti popülaritesi artırma: 0.25 PP/gün (0.1 günlük kayma)
- Darbe hazırlama: 0.5 PP/gün (toplam 200 PP)

#### Kör Teklif Çözümleme Algoritması

Kör teklif turlarında sonsuz döngü veya kilitlenmeyi (deadlock) önlemek için şu deterministik adımlar uygulanır:

1. Her turda tüm aktif galiplerin (yapay zekâ ve insan) geçerli taleplerini (`SubmitPeaceBidCommand`) kuyruğa gönder. Teklif vermeyen veya kalan skoru en ucuz geçerli talebi karşılamayan galibi otomatik olarak `Passed` (pas) durumuna geçir.
2. Geçerli teklifleri `NegotiatorId` artan sırasına göre işle. Aynı eyalet veya gemi üzerindeki çakışmalarda `Contested` bayrağını işaretle ve `ContestedMultiplier` değerini `min(15.0, current * 1.20)` ile güncelle.
3. Teklif çekişmesiz kaldığında veya rakipler `Forfeit` / `Passed` durumuna geçtiğinde talebi kesinleştir ve alıcı (`Beneficiary`) ülkeye ata.
4. Bir turda yeni teklif gelmezse veya çekişmeli taleplerde geri çekilme durursa maksimum tur tavanını (`MaxConferenceRounds`) uygula: mevcut en yüksek teklif sahiplerine kesinleştirme yap (eşitlikte `WarParticipation` değeri yüksek olana, ikincil eşitlikte `CountryId` sırasına göre) ve konferansı kapat.

### 2.4 Hava ve Deniz Harekâtı Sistemleri

Stratejik hava bölgelerindeki muharebe; tespit (detection), hava-hava muharebesi, müdahale/engelleme (disruption), eskort koruması ve yer/deniz hedeflerine destek fazlarından oluşur.

#### Hava Tespiti

- Bölgesel tespit oranı eklemeli hesaplanır:
  - Kara işgali: en fazla +%10
  - Radar kapsaması: en fazla +%50
  - Bölgede uçan hava görevleri: en fazla +%80 (3,000 uçakta azami; savaşçı dışındaki uçaklar %50 verimlilikle)
- Ardından gece operasyonu (-%20) ve kötü hava koşulları (-%90'a varan düşüş) uygulanır.
- Yakın Hava Desteği (CAS) görevindeki uçaklar 2 kat, liman saldırısındaki uçaklar 10 kat daha görünürdür (azami %100 tavanıyla).

#### Engelleme (Disruption)

- Hava üstünlüğü ve önleme görevindeki avcılar rakip bombardıman uçaklarını engeller.
- Engelleme etkisi; uçağın çevikliği, saldırısı, hızı (`hız / 800`), tespit oranı ve taşıyıcı çarpanı ile belirlenir. Taşıyıcı çarpanı normal muharebede 4, uçak gemisi muharebesinde 6'dır.
- **YAP:** Çeviklik ve saldırı ondalık katsayılarını `air_defines.json` üzerinden tanımla. Kaynakta bu katsayılar `0.` biçiminde kesik çıktığı için bu dosya zorunludur.
- Eskort avcıları `2 + hız/800 + çeviklik/100 + saldırı/100` ve tespit bileşenleriyle bu engellemeyi azaltır.
- HoI4'ün özgün motorunda aktif eskort sayısı ülkeler arası geçişte sıfırlanmaz; bu durum müttefik bombardımanların korunamamasına veya sıraya bağlı eskort verimine yol açar.
- **YAP:** Birebir sadakat için ülke döngüsünü `CountryId` artan sırasına sabitle.
- Kalan engelleme; bombardıman filosunun savunma (`savunma/200`), saldırı (`saldırı/200`), hız (`hız/800`) ve uçak sayısı faktörleriyle kısmen kırılır. Güdümlü füzeler engellemeyi %100 sıfırlar.

#### Uçaksavar ve Hava Deneyimi

- Eyalet uçaksavarı (AA), uçak düşürme olayını %10 taban ihtimalle tetikler.
- Hava deneyimi, hava-hava muharebesinde ve saldırıya uğramadan `uçak * verimlilik * 0.001` oranında; stratejik bombardımanda `uçak * verimlilik * 0.0002` oranında kazanılır.

#### Kara Muharebelerinde CAS

CAS katılım sınırı:

$$N_{\text{CAS}} = 3 \cdot W_{\text{cephe}} \cdot (1 - p_{\text{arazi}})$$

Örnek: Hava üstünlüğü -%10 cezalı Orman arazisinde, cephe genişliği `20` olan bir muharebeye en fazla `3 * 20 * 0.9 = 54` CAS uçağı katılabilir.

Sahadaki CAS uçakları kara birliklerine taban +%25 saldırı bonusu sağlar. Bu bonus, mevcut CAS uçağı sayısının gerekli sayıya oranıyla doğrusal ölçeklenir:

$$\text{Bonus} = 25\% \cdot \frac{N_{\text{mevcut}}}{N_{\text{CAS}}}$$

Örnek: 48/54 uçakta bonus +%22.22'dir.

- **ASLA YAPMA:** CAS saldırılarında hedef kara biriminin savunmasını, sertliğini ve zırhını hesaba katma. CAS bu değerleri tamamen yok sayar.
- İhtiyatlar dahil tüm kara tümenlerinin ortalama uçaksavar değeri hasarı azaltır: 4.3 ortalama AA saldırısında azami %75 hasar azaltımına ulaşılır.

#### Deniz Harekâtı

Deniz harekâtı dört muharebe hattı üzerinden işler:

- Perdeleme hattı (Screening group)
- Muharebe hattı (Battle-line)
- Taşıyıcı hattı (Carrier group — uçak gemileri ve konvoylar)
- Denizaltı kurt sürüsü

Torpidoların ulaşma olasılıkları:

- Perdeleme hattını aşıp ana gemilere ulaşma: $1 - E_{\text{perde}}$
- Taşıyıcı hattına ulaşma: $(1 - E_{\text{perde}}) \cdot (1 - E_{\text{taşıyıcı}})$

Perdeleme ve konumlanma kuralları:

- Optimal perdeleme oranı 4:1'dir (perde gemisi : arka hat gemisi). %100 perdeleme, arka hatlara +%40 isabet şansı ve +%20 geri çekilme hızı kazandırır.
- Taşıyıcı perdelemesinde 1:1 ana gemi oranı +%10 sorti verimliliği ve +%20 geri çekilme hızı sağlar.
- Konumlanma (positioning) %0 olduğunda hem perdeleme katkısı hem silah hasarı doğrusal olarak -%50'ye kadar düşer ve gereken perdeleme oranını 2 katına çıkarabilir.
- **YAP:** Konumlanma cezasının başlangıç oranını ve Deniz Üstünlüğü (naval supremacy) ağırlık formüllerini `naval_defines.json` üzerinden yapılandır. Bu değerler kaynakta yer almaz.
- Mayınlar deniz üstünlüğünü artırır, gemi hızını düşürmez (0%), istila cezasını +%50'ye ve kaza şansını +%5'e kadar çıkarır. Bu etkiler doğrulanmıştır.

Atış ve isabet:

- Toplar saatte 1 kez, torpidolar her 4 saatte 1 kez ateş eder (Drill Master özelliğiyle 3 saatte).
- Temel isabet olasılığı toplar ve torpidolar için %10, sualtı bombaları (depth charge) için %20'dir.
- Düşük insan gücü (-%25'e kadar) ve düşük organizasyon (-%50'ye kadar) isabet olasılığını azaltır. En az %0.05 isabet şansı korunur.

İsabet profili:

$$P_{\text{hedef}} = \frac{V_{\text{görünürlük}} \cdot 100}{S_{\text{hız}}}, \quad F_{\text{profil}} = \min\!\left(1,\; \left(\frac{P_{\text{hedef}}}{P_{\text{silah}}}\right)^2\right)$$

- Konvoyların isabet profili sabit 120'dir.
- Silah isabet profilleri: hafif top 30, ağır top 50, torpido 180, sualtı bombası 120.
- Zırh delinemezse hasar -%90'a kadar azalır.
- Hasar rastgeleliği için kaynakta iki değer vardır: -%2.5 ile +%47.5 arası ve ±%15 aralığı.
- **YAP:** Bu parametreyi `naval_defines.json` içinde seçilebilir yap.

Hasar ve kritik vuruş:

- Her vuruş hedefin HP değerine %60, organizasyon değerine %100 oranında işler (formül için bkz. 2.6).
- Kritik vuruş çarpanları gemi tipine göre ölçeklenir: denizaltı ve perdeleme 10x, ana gemi 50x, uçak gemisi 200x.
- Güvenilirlik %100'den %0'a düştükçe 1x–5x arasında doğrusal bonus verilir; torpidolarda bu çarpan sabit 2x'tir.

Uçaklar ve deniz üsleri:

- Uçaklar deniz muharebesinde her 8 saatte bir (00:00, 08:00, 16:00) sorti yapar.
- Savaşan uçak gemisinden kalkan uçaklar %500 (5x) hasar vurur. Yalnızca hedeflenen gemi uçaksavar ateşi açar; bu da azami %50 hava hasarı azaltımı sağlar.
- Deniz üsleri saatte `0.075 * üs_seviyesi` HP tamir gücünü tamirdeki gemilere eşit böler.
- Konvoy baskınında her akıncı görev gücü 1.5 stratejik bölgeyi tam verimle örter.
- Kıyı bombardımanı desteği en fazla -%33 düşman cezasıyla sınırlıdır.

### 2.5 Tümen Tasarımcısı, Lojistik ve Komuta Zinciri

Tümen tasarımcısında muharebe taburları ve destek bölüklerinin istatistik birleşimi için doğrulanmış birincil formül zırh (Armor) ve deliş (Piercing) hesaplamasıdır. Başlangıçtaki %40 + %70 yazım hatası %40 + %60 olarak düzeltilmiştir. Zırh ve deliş için aynı formül geçerlidir:

$$\text{Zırh}_{\text{tümen}} = 0.40 \cdot \max(\text{Zırh}_{\text{tabur}}) + 0.60 \cdot \bar{x}_{\text{ağırlıklı}}(\text{Zırh}_{\text{tüm birimler}})$$

$$\text{Deliş}_{\text{tümen}} = 0.40 \cdot \max(\text{Deliş}_{\text{tabur}}) + 0.60 \cdot \bar{x}_{\text{ağırlıklı}}(\text{Deliş}_{\text{tüm birimler}})$$

- **ASLA YAPMA:** Ağırlığı `%40 + %70` olarak kullanma. Doğru ağırlık `%40 + %60`'tır.
- **YAP:** Zırh ve deliş için aynı formülü uygula.

Kaynakta birincil sayısal formülü bulunmayan alt sistemler şunlardır:

- Tümenlerin Yumuşak/Sert Saldırı toplamları
- Organizasyon ve Toparlanma ortalamaları
- Ekipman havuzu takviye öncelik kuyrukları
- Yakıt tüketim kesintileri
- General/mareşal komuta sınırları
- Terfi ve özellik (trait) XP kazanım eşikleri

- **ASLA YAPMA:** Bu alt sistemler için formül veya katsayı uydurma.
- **YAP:** Bu alt sistemleri `EternalWar.Core` içinde, katsayılarını `defines.json` üzerinden alan aşağıdaki deterministik sözleşmelerle kur.

#### Lojistik Defteri (Logistics Ledger)

- **YAP:** Her `DivisionTemplate` için muharebe taburlarının ve destek bölüklerinin `EquipmentArchetypeId` gereksinimlerini tanımla.
- **YAP:** Şablon değişikliğinde yalnızca net ekipman farkını (`DeltaEquipmentRequired`) hesapla.
- **YAP:** Ülke deposunda (`EquipmentStockpile`) ekipmanları varyant bazında tut.
- **YAP:** Günlük takviye dağıtıcısını deterministik öncelik kademesiyle çalıştır: `High = 2`, `Normal = 1`, `Low = 0`; eşitlikte `DivisionId` artan sırasını uygula.

#### Komuta Zinciri ve Özellik Deneyimi (Command Hierarchy)

- **YAP:** Ordu Grubu (Mareşal) -> Ordu (General) -> Tümen ağacını her zaman `NodeId` sırasıyla değerlendir.
- **YAP:** Komuta sınırı aşıldığında (`AssignedCount > CommandLimit`) cezayı `OvercapPenalty = Clamp(Div((AssignedCount - CommandLimit) * Scale, CommandLimit), 0, MaxOvercapPenalty)` formülüyle ölçekle.
- **YAP:** Özellik (trait) XP birikimini her muharebe saati sonunda aktif savaş koşullarına göre `TraitProgress[TraitId] += HourlyGainScaled` biçiminde işle.

### 2.6 Kanonik Denklem ve Sabit Noktalı Eşleme Tablosu

Aşağıdaki tablo, 2.1–2.5 bölümlerindeki denklemlerin kanonik ve sabit noktalı karşılıklarını ve kaynak durumlarını listeler.

| Sistem / Formül | Kanonik Denklem / Değer | Sabit Noktalı (int64, SCALE = 10_000L) Temsili | Kaynak Durumu |
|---|---|---|---|
| Barış Konferansı Skoru | $W = 1.35 \cdot v \cdot p$ | `(13_500L * vScaled * pScaled) / (SCALE * SCALE)` | Doğrulandı |
| Çekişmeli Teklif Çarpanı | $\min(15,\; 1.20^k)$ | `Math.Min(150_000L, (prev * 12_000L) / SCALE)` | Doğrulandı |
| Çekişmesiz Teklif Çarpanı | $\min(15,\; c \cdot \min(1.60,\; 1.15 + 0.15t))$ | `step = Math.Min(16_000L, 11_500L + t * 1_500L)` | Doğrulandı |
| CAS Cephe Genişliği | $3 \cdot W_{\text{cephe}} \cdot (1 - p_{\text{arazi}})$ | `(3L * width * (SCALE - penaltyScaled)) / SCALE` | Doğrulandı |
| Deniz İsabet Profili Faktörü | $\min(1,\; (P_{\text{hedef}} / P_{\text{silah}})^2)$ | `r = Div(targetProf, gunProf); Clamp(Mul(r, r), 0, SCALE)` | Doğrulandı |
| Deniz Hasarı (HP / Org) | `0.60 * Dmg / 1.00 * Dmg` | `(dmg * 6_000L) / SCALE / dmg` | Doğrulandı |
| Tümen Zırh ve Deliş | `0.40 * Max + 0.60 * Avg` | `(4_000L * maxStat + 6_000L * avgWeightedStat) / SCALE` | Doğrulandı |

## 3. Otonom Ajanlar İçin Başsız Görsel Arayüz Testi ve Regresyon Doğrulaması

Godot 4 sahnelerinde (`.tscn`) ajan değişikliklerinin UI taşmalarına, üst üste binen panellere veya gölgelendirici (shader) bozulmalarına yol açıp açmadığını doğrula.

- **ASLA YAPMA:** Yalnızca `--display-driver headless` bayrağına güvenme. Bu bayrak otomatik olarak `--rendering-driver dummy` sürücüsünü seçer ve piksel çıktısı üretmez.
- **ASLA YAPMA:** Linux konteynerlerinde `xvfb-run` altında Vulkan veya yazılım tabanlı Lavapipe/SwiftShader kullanma. Bu kombinasyon Godot 4'te `BadAtom with X_GetProperty` hatasıyla çökmelere yol açabilir.
- **YAP:** Linux CI ve otonom ajan görsel test boru hattında kanonik profil olarak Compatibility görüntüleyicisini kullan: `--rendering-method gl_compatibility --rendering-driver opengl3`.
- **YAP:** Proje ayarlarında `Rendering > Rendering Device > Fallback to OpenGL 3` seçeneğini yönet. Bu, başsız Linux ortamlarında yazılım OpenGL (llvmpipe) üzerinden tutarlı ekran görüntüsü üretir.
- **ASLA YAPMA:** VLM denetimini tek başına onay kapısı olarak kullanma. Önce deterministik C# geometri denetimi ve altın referans farkı geçilmeli; VLM yalnızca son anlamsal doğrulama katmanı olarak çalıştırılmalıdır.

Gerekçe: Çok modlu VLM tabanlı UI test doğruluğu için bağımsız bir kıyaslama ölçütü yoktur.

| Doğrulama Aşaması | Çalıştırma Yöntemi | Yakaladığı Hata Sınıfı | Başarı / Red Kriteri |
|---|---|---|---|
| 1. Geometri ve Çakışma Denetimi | Godot C# test koşucusu (`--headless --script`) | Panel taşması, sıfır boyutlu Control, kardeş düğüm çakışması | Görünür UI kontrollerinin dikdörtgenleri ebeveyn ve ekran sınırları içinde kalmalı |
| 2. Offscreen Ekran Görüntüsü | `xvfb-run` + `--rendering-method gl_compatibility --rendering-driver opengl3` | Shader derleme hatası, bozuk harita rengi, eksik font/doku | Sahneler 1920x1080 PNG olarak sıfır motor hata loguyla işlenmeli |
| 3. Algısal Fark (Perceptual Diff) | Altın referans (golden PNG) ile piksel/SSIM farkı | İstenmeyen düzen kaymaları, kaybolan harita katmanları | Algısal fark skoru tanımlı tolerans eşiğinin altında kalmalı |
| 4. Çok Modlu VLM Denetimi | Ekran görüntüsü + sahne ağaç JSON'unun VLM'e sunulması | Metin okunabilirliği, kontrast ve görsel hizalama bozuklukları | Yapılandırılmış JSON yanıtında `severity == "pass"` dönmeli |

**Başsız UI ve shader denetim komutu (CI ve ajanlar için):**

```bash
# CI ve otonom ajanlar için başsız OpenGL3 UI/Shader denetim komutu
export LIBGL_ALWAYS_SOFTWARE=1
xvfb-run -a -s "-screen 0 1920x1080x24" \
  godot4 --path src/EternalWar.Client \
  --rendering-method gl_compatibility \
  --rendering-driver opengl3 \
  -- --run-ui-audit --scenes res://scenes/ui/peace_conference.tscn,res://scenes/map/world_map.tscn \
  --out-dir artifacts/ui-audit/
```

## 4. Üretime Hazır AI Harness Şablonları ve Standart ASCII Klasör Mimarisi

Otonom kodlama ajanlarının hata ayıklama verimliliği 2–3 iterasyon sonunda %60–%80 oranında düşer ve belirsiz bağlam hata oranını artırır. Hedef ajanlar OpenAI Codex CLI ve Google Antigravity (agy CLI) istemcileridir. Bu dokümanlar, ajanların insan müdahalesi olmadan projeyi genişletebileceği tek gerçeklik kaynağıdır.

- **YAP:** Monorepo bağımlılık yönünü (`Client -> Contracts <- Core <- Plugins`) hem dosya yerleşimiyle hem de makine okunabilir harness belgeleriyle kilitle.
- **YAP:** Aşağıdaki klasör ağacını birebir uygula.

### 4.1 Monorepo Klasör Ağacı

```text
Eternal-War/
├── AGENTS.md
├── ARCHITECTURE.md
├── llms.txt
├── EternalWar.sln
├── .cgcignore
├── data/
│   ├── defines.json
│   ├── schemas/
│   ├── focuses/
│   ├── technologies/
│   └── units/
├── src/
│   ├── EternalWar.Contracts/
│   ├── EternalWar.Core/
│   └── EternalWar.Client/
├── plugins/
│   └── EternalWar.Plugins.SampleDlc/
├── tests/
│   ├── EternalWar.Core.Tests/
│   ├── EternalWar.DstReplayer/
│   └── replays/
└── tools/
    ├── ui-audit/
    └── cgc-hooks/
```

### 4.2 Katman Sorumlulukları

| Dizin / Dosya Yolu | Mimari Katman | Bağımlılık Kuralı | Sorumluluk |
|---|---|---|---|
| `AGENTS.md` | Kök Harness | Tüm ajanlar için zorunlu giriş noktası | Komutlar, yasaklar, CGC MCP kapısı, test protokolü |
| `llms.txt` | Kök Harness | Makine okunabilir indeks | Kritik dokümanlar, şemalar ve alt sistem giriş yolları |
| `ARCHITECTURE.md` | Kök Harness | Değişmez mimari kurallar | int64 determinizm, ALC sınırları, bellek kontratları |
| `.cgcignore` | CodeGraphContext | Dizin dışlama filtresi | `bin/`, `obj/`, `.godot/`, `artifacts/` yollarını hariç tutar |
| `src/EternalWar.Contracts/` | Sözleşme | Sıfır dış bağımlılık | `ICommand`, `ISnapshotReader`, `IPlugin`, `ModifierTag` |
| `src/EternalWar.Core/` | Çekirdek | Yalnızca Contracts | Saatlik `Tick()`, ECS/SoA, PRNG, HoI4 mekanikleri |
| `src/EternalWar.Client/` | Görsel Katman | Contracts + GodotSharp | Godot 4 sahneleri, RenderingServer, MultiMesh, UI |
| `plugins/` | Eklentiler | Yalnızca Contracts | `AssemblyLoadContext(isCollectible: true)` modülleri |
| `tests/` | Test & DST | Core + Contracts | `dotnet test` paketleri ve deterministik tekrar oynatıcı |
| `tools/` | Otomasyon | Bağımsız CLI araçları | Başsız UI/SSIM/VLM denetleyicisi ve CGC kancaları |

### 4.3 AGENTS.md Somut Şablonu

- **YAP:** Aşağıdaki içeriği depo kökünde `AGENTS.md` olarak oluştur.

```markdown
# AGENTS.md — Eternal-War Autonomous Engineering Contract

## 1. Prime Directives

Target Runtime: .NET C# Headless Simulation Core + Godot 4 (.NET) Thin Client.

Determinism Law: NEVER use float, double, DateTime, Random.Shared, or unordered Dictionary iteration inside src/EternalWar.Core/ or plugins/. Use FixedMath (int64, SCALE = 10_000L), seed-bound PRNG, and SortedDictionary or SoA index arrays.

Boundary Law: src/EternalWar.Core/ MUST NEVER reference GodotSharp or any engine assembly. src/EternalWar.Client/ MUST NEVER mutate Core state directly; submit ICommand instances only.

Data-Driven Law: No hardcoded HoI4 gameplay constants. Load all modifiers and balance coefficients from data/ validated against data/schemas/.

## 2. Mandatory Context & CodeGraphContext (CGC) Gate

Before grepping across multiple files or modifying shared interfaces:

1. Check CGC index readiness via MCP tool `list_indexed_repositories`.
2. If unindexed or stale, run `cgc index .` (embedded FalkorDB Lite / KuzuDB + .csproj SCIP support).
3. Query callers, callees, class hierarchies, and blast radius via CGC MCP (prefer `gcf` compact format when enabled) before editing `src/EternalWar.Contracts/`.

## 3. Verification Loop (Required Before Every Commit)

- Core & Formula Tests: `dotnet test EternalWar.sln --no-restore`
- Determinism Check: `dotnet run --project tests/EternalWar.DstReplayer -- --verify-corpus tests/replays/`
- Headless UI & Shader Audit (when `src/EternalWar.Client/` or `.tscn`/`.gdshader` changed):
  `LIBGL_ALWAYS_SOFTWARE=1 xvfb-run -a -s "-screen 0 1920x1080x24" godot4 --path src/EternalWar.Client --rendering-method gl_compatibility --rendering-driver opengl3 -- --run-ui-audit`
```

### 4.4 llms.txt Somut Şablonu

- **YAP:** Aşağıdaki içeriği depo kökünde `llms.txt` olarak oluştur.

```markdown
# Eternal-War

Open-source (MIT/Apache-2.0), deterministic int64 pure-C# grand strategy simulation core with a thin Godot 4 (.NET) presentation layer and AssemblyLoadContext plugin isolation.

## Core Documentation

- AGENTS.md: Autonomous agent rules, prohibited APIs, CGC MCP workflow, and test gates.
- ARCHITECTURE.md: Memory layout, double-buffered snapshot bridge, int64 scaling, and plugin boundaries.
- Technical Roadmap: Foundational architectural decisions.

## Contracts & Simulation Core

- Contracts: Pure interfaces (ICommand, ISnapshotReader, IPlugin, ModifierTag).
- Core: Headless hourly Tick() loop, FixedMath (SCALE=10000), DAG Focus/Tech engine, Peace Conference, Air/Naval combat.
- Client: Godot 4 (.NET) RenderingServer & MultiMesh renderer, UI scenes.

## Data, Plugins & Verification

- Data Schemas: JSON schemas validated at startup (defines, national_focus, technology, units).
- Plugins: Collectible AssemblyLoadContext feature/DLC modules.
- Unit & Mechanics Tests: dotnet test suite.
- DST Crash Replayer: Seed + command log bit-exact replay verifier.
```

### 4.5 ARCHITECTURE.md Somut Şablonu

- **YAP:** Aşağıdaki içeriği depo kökünde `ARCHITECTURE.md` olarak oluştur.

```markdown
# ARCHITECTURE.md — Eternal-War System Invariants

## 1. Layer Isolation & Dependency DAG

- EternalWar.Contracts: Zero external packages. Defines ICommand, ISnapshotReader, IEventMessage, IPlugin.
- EternalWar.Core: Depends strictly on EternalWar.Contracts. Runs headless at fixed hourly ticks (Tick()).
- `plugins/*`: Each plugin compiles against EternalWar.Contracts and loads inside its own AssemblyLoadContext(isCollectible: true) paired with AssemblyDependencyResolver and shadow-copy support for lock-free hot reload.
- EternalWar.Client: Depends on EternalWar.Contracts and GodotSharp. Reads double-buffered SoA snapshots via ReadOnlySpan<T> and submits ICommand objects to the Core queue.

## 2. Determinism & Fixed-Point Standard

- Fixed-point scale: 1.0000 = 10_000L (int64). Intermediate products use Int128 to prevent overflow.
- Order-preserving iteration: State mutation loops iterate strictly over contiguous SoA arrays or SortedDictionary<int, T>.
- Command Queue Seam: External inputs and AI decisions execute sequentially at the beginning of Tick() sorted by (TickIndex, IssuerCountryId, SequenceNumber).

## 3. Visual Rendering Boundaries

- Bulk map entities render through RenderingServer and bucketed MultiMeshInstance2D buffers backed by PackedFloat32Array.
- Dynamic map overlays allocate ImageTexture once at initialization and update in place without reallocating per tick.
```

### 4.6 Test, DST Replayer ve CodeGraphContext (CGC) MCP Entegrasyon Kuralları

Ajanların büyük C# kod tabanında dosya dökümleriyle bağlam penceresini tüketmesini önlemek için MIT lisanslı CodeGraphContext (CGC) yerel bilgi grafiği sunucusu olarak yapılandırılır.

- CGC, Python 3.10+ ortamında Tree-sitter ile C# dahil 23 dili ayrıştırır.
- CGC, Unix/WSL üzerinde Python 3.12+ ile çalışır ve grafik veritabanını harici veritabanı kurulumu gerektirmeyen FalkorDB Lite (veya çapraz platform gömülü KuzuDB) üzerinde tutar.
- CGC'nin Neo4j kurulum maliyeti ağır bulunabilir. Gömülü FalkorDB Lite/KuzuDB arka uçları harici sunucu yükünü ortadan kaldırır.
- `.csproj` dosyaları üzerinden isteğe bağlı SCIP indeksleyici desteğiyle derleyici düzeyinde çağrı ve kalıtım çözümlemesi sağlanır.
- Yanıt token yükünü azaltmak için isteğe bağlı GCF çıktı biçimi etkinleştirilebilir.
- Aynı kategorideki CodeGraph aracı, kendi beyanına göre 7 depoluk test havuzunda araç çağrılarını %88, token kullanımını %62 azaltmıştır. Bu rakamlar CodeGraph'a aittir; CGC için bağımsız kıyaslama değildir.

- **ASLA YAPMA:** CodeGraph'ın %88 ve %62 rakamlarını CGC performansı olarak raporlama.

**Entegrasyon boru hattı şu sırayla zorunludur:**

1. **Kurulum ve dışlama:** `pip install codegraphcontext` ile kur; kök dizindeki `.cgcignore` dosyasına `bin/`, `obj/`, `.godot/`, `artifacts/` yollarını ekle.
2. **İndeksleme ve güncel tutma:** İlk kurulumda `cgc index .` çalıştır. Geliştirme akışında canlı dosya izleyiciyi (`cgc watch .`) ve Git commit kancasını (`cgc hook install`) devreye al.
3. **Ajan MCP kaydı:** OpenAI Codex CLI ve Google Antigravity (`agy` CLI) istemcileri için `cgc mcp setup` ile yapılandırma oluştur; `cgc mcp start` ile başlat.
4. **İdempotency kapısı ve DST hata yeniden üretimi:** Ajan her görev başında önce `list_indexed_repositories` aracını çağırarak grafiğin hazır olduğunu doğrular. Çökme veya senkronizasyon sapması yakalandığında ajan `EternalWar.DstReplayer` aracını hatalı tohum (seed) ve komut günlüğüyle çalıştırır; hatayı bir `dotnet test` birim testine indirger.

- **ASLA YAPMA:** Değişikliği, tüm çekirdek testleri ve DST tekrar oynatma paketi yeşil geçmeden tamamlama.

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
