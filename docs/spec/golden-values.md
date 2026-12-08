# Altın değerler (golden values)

Bu dosya, testlerin beklediği kesin sonuçları listeler. `tools/check_golden.py` bu değerleri tamsayı aritmetiğiyle yeniden hesaplar.

## Kurallar

- Ölçek: SCALE = 10_000. Tüm değerler ölçekli tamsayıdır; 1.5 = 15000.
- Bölme ve çarpma sıfıra doğru kesilir (C# tamsayı bölmesi). Örnek: −1 × 5000 / 10000 = 0.
- Her değer, testinin yazılacağı aşamayla birlikte listelenir (Aşama sütunu). Aşama 0'da altın değer testi yoktur; yalnızca smoke testi vardır.
- Tolerans sıfırdır. Bir değer farklıysa kod ya da spesifikasyon hatalıdır; beklenen değer değiştirilmez.
- Bu değerler spesifikasyonu doğrular, C# kodunu doğrudan test etmez. C# testleri aynı değerleri birebir üretmelidir.

## Sayısal değerler

| ID | Aşama | Konu | Girdi | Beklenen | Not |
|---|---|---|---|---|---|
| G01 | 1 | Mul | 1.5 × 2.0 | 30000 | 3.0 |
| G02 | 1 | Div | 1.5 / 2.0 | 7500 | 0.75 |
| G03 | 1 | Div (kesme) | 1 / 3 | 3333 | 0.3333 |
| G04 | 1 | Mul (negatif) | −0.0001 × 0.5 | 0 | Sıfıra doğru kesme |
| G05 | 3 | Eyalet değeri (Rhineland 1936) | taban 10, insan gücü 61.5, çelik 35, bina 99 | 2055000 | 205.5 |
| G05b | 3 | Bina toplamı | 48 + 24 + 20 + 4 + 3 | 99 | Megalopolis, askeri, sivil, altyapı, hava üssü |
| G06 | 5 | CAS genişlik sınırı | 3 × 20 × (1 − 0.10) | 54 | Tamsayı birim |
| G07 | 5 | CAS bonusu | %25 × 48 / 54 | 2222 | %22.22 |
| G08 | 3 | Barış skoru | W = 1.35 × 100 × 0.5 | 675000 | 67.5; türetilmiş vektör |
| G09 | 3 | Çekişmeli çarpan dizisi | 1.00 başlangıç, ×1.20 her tur, tavan 15.00 | 10000, 12000, 14400, 17280, 20736, 24883, 29859, 35830, 42996, 51595, 61914, 74296, 89155, 106986, 128383, 150000 | Tavan 15. turda |
| G10 | 3 | Forfeit iadesi | 100% başlangıç, −8 puan her tur, taban 76% | 10000, 9200, 8400, 7600, 7600 | |
| G11 | 3 | Çekişmesiz adım | t = 0..4 için min(16000, 11500 + 1500t) | 11500, 13000, 14500, 16000, 16000 | `c` çarpanı hariç (D-016) |
| G12 | 5 | İsabet profili | görünürlük 10, hız 30, silah 50 | 4443 | 0.4443; FixedMath sırası |
| G13 | 5 | İsabet profili kırpma | görünürlük 120, hız 8, silah 30 | 10000 | Üst sınıra kırpılır |
| G14 | 5 | Deniz HP hasarı | dmg 2.5 | 15000 | 0.60 × 2.5 = 1.5 (E01) |

## PRNG

Algoritmalar (ARCHITECTURE §3):

- SplitMix64: state += 0x9E3779B97F4A7C15; z = state; z = (z ^ (z >> 30)) × 0xBF58476D1CE4E5B9; z = (z ^ (z >> 27)) × 0x94D049BB133111EB; çıktı = z ^ (z >> 31). Tüm işlemler 64 bit, taşmasız (unchecked).
- xoshiro256**: result = rotl(s1 × 5, 7) × 9; t = s1 << 17; s2 ^= s0; s3 ^= s1; s1 ^= s2; s0 ^= s3; s2 ^= t; s3 = rotl(s3, 45).
- Akış başlatma: x = masterSeed XOR (streamId × 0x9E3779B97F4A7C15). Dört durum sözcüğü, x'ten başlayan ardışık dört SplitMix64 çıktısıdır.

| ID | Aşama | Girdi | Beklenen | Kaynak |
|---|---|---|---|---|
| G15a | 1 | SplitMix64, durum 0, 1. çıktı | 0xE220A8397B1DCDAF | Yaygın referans vektörü |
| G15b | 1 | SplitMix64, durum 0, 1.–3. çıktılar | 0xE220A8397B1DCDAF, 0x6E789E6AA1B965F4, 0x06C45D188009454F | Yaygın referans vektörü |
| G16 | 1 | xoshiro256**, durum [1, 2, 3, 4], 1.–4. çıktılar | 11520, 0, 1509978240, 1215971899390074240 | Yaygın referans vektörü |
| G17 | 1 | Akış (masterSeed 12345, streamId 1), 1.–3. çıktılar | 15644863824077923962, 11347426106432351635, 13107477737336794434 | Regresyon vektörü (tanım gereği) |

G15 ve G16 bağımsız referans değerleridir. G17 yalnızca akış başlatma tanımını sabitler.

## Nasıl çalıştırılır

```bash
python3 tools/check_golden.py
```

Beklenen çıktı: `OK: all 19 golden checks reproduced.` Bir FAIL satırı, spesifikasyon ya da kod hatasıdır. Beklenen değeri değiştirmeden önce DECISIONS.md içinde bir kayıt açın.
