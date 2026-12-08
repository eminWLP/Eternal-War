# Karar kaydı

Durumlar:
- **Kabul**: uygulanıyor.
- **Açık**: sizin kararınızı bekliyor.
- **Öneri**: onayınızı bekliyor; onaylanmadan uygulanmaz.
- **Ertelendi**: şimdilik yapılmıyor; koşulu PLAN.md içinde yazılı.

Bir kararı değiştirmek için yeni bir kayıt açılır. Eski kayıt silinmez; "Değiştirildi" olarak işaretlenir.

| ID | Konu | Durum | Karar veya öneri | Etki |
|---|---|---|---|---|
| D-001 | Dil politikası | Kabul | Ajan süreç dosyaları İngilizce; spesifikasyonlar ve insan dosyaları Türkçe; kod İngilizce | Tüm dosyalar |
| D-002 | .NET sürümü | Kabul | .NET 10 LTS. Godot 4.8 .NET için de .NET 10 gerektiriyor. | global.json; yol haritasındaki ".NET 7 veya üzeri" ifadesi geçersiz |
| D-003 | Godot sürümü | Kabul | Godot 4.7.1 (.NET) ile başla. 4.8 kararlı çıkınca ayrı bir geçiş görevi. | src/EternalWar.Client/AGENTS.md |
| D-004 | Simülasyon iş parçacığı | Kabul | Tek iş parçacığı. Çift tampon ve Interlocked yalnızca profil kanıtıyla. | E04; ARCHITECTURE §4 |
| D-005 | Snapshot sayı biçimi | Kabul | Yalnızca tamsayı. İstemci float'a yalnızca çizim için çevirir. | E03 |
| D-006 | Ülke indeksi | Kabul | ushort; ushort.MaxValue = yok. | E03 |
| D-007 | Eksik katsayılar | Kabul | Placeholder ve bu kayıt. Uydurma yok. | AGENTS.md; ARCHITECTURE §7 |
| D-008 | Deniz hasarı formülü | Kabul | HP: (dmg * 6_000) / SCALE; Org: dmg. | E01; G14 |
| D-009 | CodeGraphContext | Ertelendi | Kod tabanı büyüyünce değerlendirilecek. Windows'ta varsayılan Kùzu ile çalışır; FalkorDB yalnızca WSL veya Docker'da. | E08 |
| D-010 | Plugin sistemi | Ertelendi | Gerçek bir ihtiyaç doğana kadar yok. | ARCHITECTURE §10 |
| D-011 | Görsel test | Ertelendi | VLM ve SSIM yok; önce geometri ve smoke testi. | docs/spec/08-ui-verification.md |
| D-012 | Dağıtım | Kabul | Masaüstü ve itch.io. Web (C#) deneysel olduğu için ertelendi. | PLAN §2 |
| D-013 | Client–Core bağımlılığı | Kabul | Client yalnızca SimulationHost.cs üzerinden Core'a referans verir. Guard zorlar. | E13; determinism_guard.py |
| D-014 | Lisans | Açık | MIT (en sade) veya Apache-2.0 (açık patent hükmü). Godot ve .NET MIT lisanslıdır. Karar sizde. | Aşama 0; README |
| D-015 | Ürün dili | Öneri | "Hearts of Iron IV'ten ilham alan" ifadesi kullanılsın; "birebir" kelimesi kullanılmasın. | README; PLAN §9 |
| D-016 | Çekişmesiz çarpan (c ve 15.0 tavanı) | Açık | Çarpanın c değeri ve tavanı tanımlanmalı. Aşama 3'ten önce gerekir. | E02; G11 |
| D-017 | Dünya Tansiyonu değişkenleri ve eşikleri | Açık | f, b, v, r tanımları ve yüzde eşikleri. Aşama 4'ten önce gerekir. | docs/spec/04-diplomacy-peace.md |
| D-018 | Kayıt (save) formatı | Açık | Aşama 3'ten önce karar verilmeli. | ARCHITECTURE §8 |
| D-019 | İlk dilim: ülkeler ve bölge | Açık | 3 ülke ve 25 eyalet için bölge seçimi. Aşama 3'ten önce gerekir. | PLAN, Aşama 3 |
| D-020 | Harita kaynağı | Öneri | Natural Earth (kamu malı; koşullar kontrol edilecek) veya elle çizim. HoI4 haritası kullanılmaz. | PLAN, Aşama 3 |
| D-021 | Orijinal oyun kusurlarının taklidi | Öneri | Varsayılan kapalı. | E12 |
| D-022 | Eski şablonlar ve checklist | Kabul | docs/archive/ altına taşındı. | S4 |
| D-023 | Oyun günü tanımı | Kabul | Oyun günü = 24 saatlik tick. | E11 |
| D-024 | Derleme zamanı analizörü | Ertelendi | İlk aşamada Python guard yeterli. | PLAN §6 |
