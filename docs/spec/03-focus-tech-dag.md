# 03 — Odak ve teknoloji ağacı (DAG)

> Kaynak: §2.2.
> Düzeltmeler: E11 (oyun günü = 24 saatlik tick) — bkz. `corrections.md`.
> Kullanım: Aşama 2.

### 2.2 Ulusal Odak Ağacı ve Teknoloji Ağacı Motoru

Ulusal Odak ve Teknoloji ağaçlarının günlük PP tüketimi, dinamik süre değiştiricileri ve Teknoloji ağacının çağ öncesi (ahead-of-time) ceza katsayıları kaynakta sayısal tablo olarak yer almaz. Özel odaklar yalnızca belirli değiştiriciler ekler; örneğin Etiyopya'nın bir odağı barış konferansı teklif maliyetini 0.55 ile çarpar.

- **ASLA YAPMA:** Bu sayıları (günlük PP tüketimi, süre değiştiricileri, çağ öncesi ceza katsayıları) koda gömme. `data/defines.json` üzerinden yükle.
- **YAP:** Ağaç mantığını tamamen veri odaklı bir Yönlü Çevrimsiz Graf (DAG) durum makinesi olarak kur.
- **YAP:** Her düğüm için iki kenar türü tanımla:
  - `prerequisiteGroups`: Gruplar arasında VE, aynı grup içindeki düğümler arasında VEYA mantığı uygular. Bu, HoI4'ün çoklu prerequisite dallarının birebir karşılığıdır.
  - `mutuallyExclusive`: Simetrik kenardır. Bir düğüm seçildiği veya tamamlandığı anda karşıt dalları kalıcı olarak `LockedByExclusion` durumuna kilitler.
- **YAP:** Teknoloji ağacında aynı DAG çekirdeğini `historicalYear`, `baseResearchCostDays` ve `researchSlotId` alanlarıyla genişlet.
- **YAP:** Her oyun gününde (24 saatlik tick) bir kez, aktif düğüme `DailyProgress = SCALE * (1 + SpeedModifier)` kadar ilerleme ekle. **(E11: Çekirdek saatlik tick ile çalışır; "günlük tik" ifadesi 24 saatlik tick anlamına gelir.)**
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

