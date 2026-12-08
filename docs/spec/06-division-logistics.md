# 06 — Tümen tasarımcısı, lojistik ve komuta

> Kaynak: §2.5.
> Kullanım: Aşama 4 yalnızca "Lojistik Defteri" bölümünü kullanır. Kalan kısım Aşama 6.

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

