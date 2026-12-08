# 02 — Sayısal temel (sabit nokta ve FixedMath)

> Kaynak: §2 giriş ve §2.1.
> Düzeltmeler: E14 — bkz. `corrections.md`.
> Kullanım: Aşama 1 (FixedMath, PRNG) ve tüm sayısal görevler.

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

> **E14 — Not:** Bu depoda birincil kaynak bağlantısı yoktur. 'Birincil kaynakta doğrulanmış' ifadeleri, kaynak eklenene kadar iddia olarak okunmalıdır.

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

