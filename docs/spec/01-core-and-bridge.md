# 01 — Çekirdek ve Godot köprüsü

> Kaynak: `Oyunu Teknik Yol Haritası.md` §1 (bölünmüş; düzeltmeler işaretli).
> Düzeltmeler: E03, E04, E05, E06, E07 — bkz. `corrections.md`.
> Kullanım: Aşama 1 (çekirdek) ve Aşama 3 (istemci köprüsü) görevleri.

## 1. Saf C# Çekirdek ve Godot 4 (.NET) Veri Köprüsü Standartları

### 1.1 Katman İzolasyonu ve Komut Kuyruğu

Saf C# döngüleri (örneğin flood-fill veya sürü algoritmaları) Godot 4 (.NET) içinde GDScript'e göre 30–50 kat daha hızlı çalışır. Godot 4.4 üzerinde ticari oyun geliştirmede öne çıkan performans riskleri şunlardır: C# çöp toplayıcısının (GC) öngörülemeyen anlarda duraklamaya yol açabilmesi ve Godot Node/GDScript sınırından sık veri geçirilmesinin ağır marshalling maliyeti doğurması. Verinin neredeyse tamamı C# tarafında tutulmalıdır; her karede Godot düğüm özelliklerini çağırmak C# hız avantajını ortadan kaldırır. **(E05: Bu oran kaynaksızdır; doğrulanmadı.)**

- **YAP:** `EternalWar.Core` projesini GodotSharp dahil hiçbir motor DLL'ine referans vermeyen saf bir .NET sınıf kütüphanesi olarak tut.
- **ASLA YAPMA:** `EternalWar.Client` içinden çekirdek durumunu doğrudan değiştir.
- **YAP:** Görsel katmandan çekirdeğe yalnızca serileştirilebilir `ICommand` nesneleri gönder (Komut Kuyruğu Dikişi / Command Queue Seam).
- **YAP:** Çekirdekte komut kuyruğunu her saatlik `Tick()` başlangıcında sırayla işle.
- **YAP:** Her tik sonunda istemciye yalnızca salt okunur anlık görüntü (Snapshot) ve delta olaylarını aktar.
- **ASLA YAPMA:** Simülasyon verisini her karede Godot düğüm özellikleri üzerinden okuyup yazma.

### 1.2 Çift Tamponlu Anlık Görüntü ve Sıfır Tahsisli Aktarım

> **E04 — Düzeltme:** İlk sürümde simülasyon tek iş parçacığında çalışır. Çift tampon ve `Interlocked` değişimi yalnızca profil kanıtı olduğunda eklenir (bkz. ARCHITECTURE.md §4). Aşağıdaki çift tampon kuralları ileri aşama referansıdır.

Saatlik tiklerde GC baskısını önlemek için çekirdek ile istemci arasında Yapıların Dizisi (SoA — Structure of Arrays) düzeninde önceden ayrılmış iki sabit tampon tutulur: `FrontBuffer` ve `BackBuffer`.

- **YAP:** Yazma işlemini yalnızca `BackBuffer` üzerinde yap.
- **YAP:** Tamponları `GC.AllocateArray<T>(..., pinned: true)` ile sabitlenmiş, yalın unmanaged struct dizileri olarak ayır.
- **YAP:** Tik sonunda atomik indeks değişimi (`Interlocked.Exchange`) yap.
- **YAP:** Godot ana iş parçacığında (`_Process`) `FrontBuffer` üzerindeki güncel dilimi `ReadOnlySpan<T>` veya `ReadOnlyMemory<T>` ile sıfır bellek tahsisiyle oku.

### 1.3 Görsel Katman Çizim Standartları

Harita üzerindeki binlerce birimi (tümen simgeleri, konvoylar, hava filoları, eyalet sınır dolguları) ayrı `Sprite2D` veya `Node` olarak yönetmek sahne ağacı darboğazına ve binlerce çizim çağrısına (draw call) yol açar. `RenderingServer`, sahne/düğüm sistemini atlayarak çizim yükünü düşürür; `MultiMesh` ise tek bir çizim ilkeliyle milyonlarca nesneyi GPU üzerinde işleyebilir.

Yoğun sahne ölçümü: Godot 4.6 (Forward+) üzerinde yüzlerce nesne içeren sahnede `AnimatedSprite2D` yerine tür ve animasyon karesine göre bucket'lara ayrılmış `MultiMeshInstance2D` ile paralel `PackedFloat32Array` yapısına geçildiğinde kare hızı 12 FPS tabanından çıkarak sürenin %80'inde 120 FPS üzerine ulaşmış; en düşük değer 60 FPS olmuştur. **(E06: Bu ölçüm kaynaksızdır; doğrulanmadı.)**

- **YAP:** Harita birimlerini `RenderingServer` ve bucket'lara ayrılmış `MultiMeshInstance2D` tamponlarıyla çiz.
- **YAP:** `EternalWar.Client` içinde `ReadOnlySpan<UnitRenderRecord>` verisini önceden ayrılmış `PackedFloat32Array` tamponuna yaz.
- **ASLA YAPMA:** Binlerce `Node2D` veya `Sprite2D` üzerinde özellik güncelleme yapma.

### 1.4 Dinamik Harita Dokusu ve Performans Ölçümü

Harita modları (siyasi, ikmal, hava üstünlüğü kaplamaları) dinamik doku olarak güncellenir. Bu yolda iki davranış dikkate alınmalıdır:

- `ImageTexture.CreateFromImage()` her çağrıda doku için yeniden bellek ayırır.
- C# `byte[]` dizisini `.Clone()` ile kopyalamadan doğrudan görüntü fonksiyonuna geçirmek (GitHub issue #108789; **E07: doğrulanmadı**) bellek tüketimini RAM dolana kadar sınırsız artırır.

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

> **E03 — Düzeltme:** Koordinatlar `float` yerine SCALE (10_000) ile ölçeklenmiş `int` olarak tutulur; istemci yalnızca çizim için `float`'a çevirir. Owner dizisi `ushort` olur (`ushort.MaxValue` = yok). Bkz. D-005, D-006.

- **YAP:** Aşağıdaki sözleşme tiplerini `EternalWar.Contracts/Rendering` altında birebir uygula. Alan sırası ve `Pack = 1` düzeni değiştirilmez.

```csharp
using System;
using System.Runtime.InteropServices;

namespace EternalWar.Contracts.Rendering;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly record struct UnitRenderRecord(
    int EntityId,
    int ProvinceId,
    int MapXScaled,
    int MapYScaled,
    ushort CountryIndex,
    ushort IconAtlasIndex,
    byte OrganizationRatioByte,
    byte StrengthRatioByte,
    byte Flags);

public interface ISnapshotReader
{
    ulong CurrentTick { get; }
    ReadOnlySpan<UnitRenderRecord> GetUnitRenderSpan();
    ReadOnlySpan<ushort> GetProvinceOwnerSpan();
}
```

