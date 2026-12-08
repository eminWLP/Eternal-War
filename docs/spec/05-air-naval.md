# 05 — Hava ve deniz harekâtı

> Kaynak: §2.4.
> Düzeltmeler: E12 (orijinal kusurun taklidi varsayılan olarak kapalı) — bkz. `corrections.md`.
> Kullanım: Aşama 5. Deniz hasar tablosu düzeltmesi için bkz. `07-canonical-table.md` (E01).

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
- HoI4'ün özgün motorunda aktif eskort sayısı ülkeler arası geçişte sıfırlanmaz; bu durum müttefik bombardımanların korunamamasına veya sıraya bağlı eskort verimine yol açar. **(E12: Orijinal oyun kusurunun taklidi varsayılan olarak kapalıdır; açılması D-021 kararı gerektirir.)**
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

