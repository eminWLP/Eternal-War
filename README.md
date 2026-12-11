# Eternal-War

Eternal-War; deterministik ve başsız (headless) bir C# (.NET 10) strateji simülasyon çekirdeği ile Godot 4.7.1 (.NET) istemcisinden oluşan, Hearts of Iron IV mekaniklerinden ilham alan bir büyük strateji oyunu projesidir.

> **Durum:** Aşama 1 çekirdeği çalışıyor (komut kuyruğu, saatlik tick, durum hash'i, JSON replay, bir oyun yılı). Sıradaki iş: Aşama 2 veri ve odak ağacı (bkz. `STATUS.md`). Lisans hâlâ açık (D-014).

Bu proje Paradox Interactive veya Hearts of Iron IV ile bağlantılı değildir. Oyunun dosyaları, metinleri ve varlıkları bu depoda kullanılmaz.

## Hedefler

- **Deterministik simülasyon:** Aynı tohum ve aynı komut dizisi her platformda aynı sonucu üretir. Çekirdekte ondalıklı sayı kullanılmaz; hesaplar int64 sabit noktalı aritmetikle yapılır.
- **Başsız çekirdek:** Simülasyon Godot'a bağlı değildir ve testler motor olmadan çalışır.
- **İnce istemci:** İstemci yalnızca komut gönderir ve anlık görüntüleri okur.
- **Veriyle tanımlı denge:** Katsayılar koda gömülmez; `data/` altındaki şemalı dosyalardan yüklenir.
- **Ücretsiz araçlar:** Godot, .NET SDK, GitHub (public repo ve Actions) ve ücretsiz ajan katmanlarıyla geliştirilir.

## Belgeler

| Dosya | İçerik |
|---|---|
| `docs/PLAN.md` | Aşamalar, kapılar, kapsam ve riskler |
| `docs/DECISIONS.md` | Karar kaydı ve açık sorular |
| `docs/spec/` | Sistem spesifikasyonları, altın değerler ve düzeltmeler |
| `ARCHITECTURE.md` | Değişmez mimari kurallar |
| `AGENTS.md` | Yapay zekâ ajanları için giriş noktası |
| `STATUS.md` | Güncel aşama ve sıradaki iş |

## Teknoloji

| Bileşen | Sürüm ve not |
|---|---|
| Çekirdek ve testler | C# / .NET 10 LTS, xUnit (Aşama 0 sonrası) |
| İstemci | Godot 4.7.1 (.NET) |
| CI | GitHub Actions (Linux ve Windows) |

## Doğrulama komutları

```bash
python3 tools/determinism_guard.py   # sınır ve determinizm kuralları
python3 tools/check_golden.py        # spesifikasyon sayılarının kontrolü
dotnet test --no-restore             # solution oluşturulduktan sonra
```

## Lisans

Henüz belirlenmedi (D-014). Lisans eklenene kadar kod için yeniden kullanım izni verilmiş sayılmaz.
