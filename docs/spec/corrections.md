# Düzeltmeler ve yapısal değişiklikler

Orijinal dosyanın değiştirilmemiş tam metni `docs/archive/roadmap-original.md` içinde (706 satır). Bu tablo, orijinal metinden yapılan her değişikliği ve gerekçesini kaydeder. Spesifikasyon dosyalarındaki E ve S işaretleri buraya işaret eder.

## İçerik düzeltmeleri

| ID | Konum (orijinal) | Sorun | Düzeltme | Kanıt |
|---|---|---|---|---|
| E01 | §2.6, deniz hasarı satırı | `(dmg * 6_000L) / SCALE / dmg` her girdide 0 üretiyor. Satır "Doğrulandı" olarak işaretliydi. | HP: `(dmg * 6_000L) / SCALE`; Org: `dmg` | Yeniden hesaplandı; amaçlanan değer 0,6 × dmg. G14. |
| E02 | §2.6, çekişmesiz çarpan | Formülde `c` ve 15.0 tavanı var, kod satırında yok. Satır "Doğrulandı" olarak işaretliydi. | "Kısmen doğrulandı"; D-016 | Formül ile kod uyuşmuyor. G11. |
| E03 | §1.6, render kaydı ve snapshot arayüzü | Core'un üreteceği snapshot `float` içeriyordu; Core float yasağıyla çelişiyor. Owner dizisi `byte` olduğu için en fazla 256 ülke. | `int MapXScaled`, `int MapYScaled`; `ReadOnlySpan<ushort> GetProvinceOwnerSpan()` | D-005, D-006 |
| E04 | §1.2, çift tampon | İş parçacığı modeli yok; tamponun gerekçesi belirsiz. | Tek iş parçacığı; tampon profil kanıtıyla eklenir | D-004 |
| E05 | §1.1, "30–50 kat daha hızlı" | Kaynak yok. | Doğrulanmadı olarak işaretlendi | Bu depoda kaynak yok |
| E06 | §1.4, "12 → 120 FPS" ölçümü | Kaynak yok. | Doğrulanmadı olarak işaretlendi | Bu depoda kaynak yok |
| E07 | §1.4, godot#108789 | Bağlantı bu depoda doğrulanamadı. | Doğrulanmadı olarak işaretlendi | Erişim kısıtlıydı |
| E08 | §4.6, CGC ortam kısıtı | Varsayılan veritabanının Kùzu olduğu ve FalkorDB'nin Windows'ta desteklenmediği belirtilmemişti. | Kùzu varsayılan; FalkorDB yalnızca WSL veya Docker | CGC paketi ve README (PyPI ve GitHub) |
| E09 | §4.6, "C# dahil 23 dil" | Sayı kaynaksız. | Doğrulanmadı olarak işaretlendi | — |
| E10 | §4.6, adım 3 (agy MCP kaydı) | `cgc mcp setup`'ın agy'yi otomatik tanıyacağı varsayılıyor. Bir CGC README kopyasındaki sihirbaz listesinde Gemini CLI ve Codex var; agy açıkça yok. | Elle yapılandırma olasılığı belirtildi | Kurulumdan sonra kontrol edin |
| E11 | §2.2, "Her günlük tikte" | Çekirdek saatlik tick ile çalışır; "günlük tik" tanımsızdı. | Oyun günü = 24 saatlik tick | D-023 |
| E12 | §2.4, eskort kusuru | Orijinal oyunun bir kusuru "birebir sadakat" adına taklit ediliyordu. | Varsayılan kapalı | D-021 |
| E13 | Arşiv §4.2 ve §4.5; eski README | Client yalnızca Contracts ve GodotSharp'a bağlı deniyordu, ama simülasyonu çalıştıracak giriş noktası tanımlı değildi. | Client yalnızca SimulationHost.cs ile Core'a bağlanır; guard zorlar | D-013 |
| E14 | §2, "Kaynak durumu" tablosu | "Birincil kaynakta doğrulanmış" iddiaları için bu depoda kaynak yok. | İddia olarak okunmalı | — |

## Yapısal değişiklikler

| ID | Değişiklik | Gerekçe |
|---|---|---|
| S1 | Faz 0–5 yerine Aşama 0–6 (docs/PLAN.md). Eski Faz 0 → Aşama 0; Faz 1 → Aşama 1; Faz 2 → Aşama 2. Eski Faz 3 ve Faz 4'ün kapsamı Aşama 3–6'ya bölündü. Eski Faz 5'teki DST replayer Aşama 1'e taşındı; plugin ve CGC ertelendi. | Oynanabilir çıktı daha erken gelsin; dilimleme |
| S2 | Kapı tanımı genişletildi: yalnızca `dotnet test` değil; çıkış kriteri, STATUS güncellemesi ve insan onayı da. | Testler yeşil olsa da oyun henüz olmayabilir |
| S3 | §3 görsel doğrulama ertelendi (D-011). | Önce geometri ve smoke testi |
| S4 | §4.1–4.5 şablonları ve §5 checklist'i docs/archive/ altına taşındı. | Yerlerini kök dosyalar aldı |
| S5 | Orijinal dosya docs/spec/ altında bölündü. Kök dizindeki orijinal dosya arşivlenmeli veya silinmeli. | Ajanların bağlam bütçesi |
| S6 | Ajan süreç dosyaları İngilizce; spesifikasyonlar Türkçe kaldı. | D-001 |
| S7 | Yeni araçlar: `tools/determinism_guard.py` ve `tools/check_golden.py` (Python; CI'da çalışır). | Kuralları koda bağlayıp zorunlu kılmak |

## Doğrulama notları

- Yeniden hesaplanan örnekler: Rhineland (205.5), CAS (54 ve %22.22) ve FixedMath hit-profile fonksiyonu. Hit-profile sonucu (0.4443) gerçek değere (0.4444) on binde bir hassasiyetle yakın; fark tamsayı kesmesinden kaynaklanıyor ve beklenen davranış.
- Bu düzeltmeler 8 Aralık 2026 tarihinde yapıldı.
