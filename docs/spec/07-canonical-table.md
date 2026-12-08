# 07 — Kanonik denklem tablosu

> Kaynak: §2.6.
> Düzeltmeler: E01 (deniz hasarı), E02 (çekişmesiz çarpan).
> Kullanım: Birim testleri için referans. Sayısal örnekler `golden-values.md` ile eşleşmelidir.

### 2.6 Kanonik Denklem ve Sabit Noktalı Eşleme Tablosu

Aşağıdaki tablo, 2.1–2.5 bölümlerindeki denklemlerin kanonik ve sabit noktalı karşılıklarını ve kaynak durumlarını listeler.

| Sistem / Formül | Kanonik Denklem / Değer | Sabit Noktalı (int64, SCALE = 10_000L) Temsili | Kaynak Durumu |
|---|---|---|---|
| Barış Konferansı Skoru | $W = 1.35 \cdot v \cdot p$ | `(13_500L * vScaled * pScaled) / (SCALE * SCALE)` | Doğrulandı |
| Çekişmeli Teklif Çarpanı | $\min(15,\; 1.20^k)$ | `Math.Min(150_000L, (prev * 12_000L) / SCALE)` | Doğrulandı |
| Çekişmesiz Teklif Çarpanı | $\min(15,\; c \cdot \min(1.60,\; 1.15 + 0.15t))$ | `step = Math.Min(16_000L, 11_500L + t * 1_500L)` | Kısmen doğrulandı (E02): `c` çarpanı ve 15.0 tavanı kodda yok (D-016) |
| CAS Cephe Genişliği | $3 \cdot W_{\text{cephe}} \cdot (1 - p_{\text{arazi}})$ | `(3L * width * (SCALE - penaltyScaled)) / SCALE` | Doğrulandı |
| Deniz İsabet Profili Faktörü | $\min(1,\; (P_{\text{hedef}} / P_{\text{silah}})^2)$ | `r = Div(targetProf, gunProf); Clamp(Mul(r, r), 0, SCALE)` | Doğrulandı |
| Deniz Hasarı (HP / Org) | HP: `0.60 * Dmg`; Org: `1.00 * Dmg` | HP: `(dmg * 6_000L) / SCALE`; Org: `dmg` | Düzeltildi (E01); birim testi bekliyor |
| Tümen Zırh ve Deliş | `0.40 * Max + 0.60 * Avg` | `(4_000L * maxStat + 6_000L * avgWeightedStat) / SCALE` | Doğrulandı |

