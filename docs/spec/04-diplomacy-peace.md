# 04 — Diplomasi, Savaş Katılımı ve barış konferansı

> Kaynak: §2.3.
> Açık kararlar: D-016 (çekişmesiz çarpan), D-017 (Dünya Tansiyonu değişkenleri ve eşikleri).
> Kullanım: Aşama 3 (Savaş Katılımı, kör teklif); Aşama 4 (Dünya Tansiyonu).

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

