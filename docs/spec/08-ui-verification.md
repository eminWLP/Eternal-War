# 08 — Görsel arayüz doğrulaması (ERTELENDİ)

> Kaynak: §3.
> Durum: Ertelendi (D-011). Aşama 4 sonrasında, gerçek bir görsel regresyon yaşanırsa yeniden değerlendirilecek.
> Aşama 3 için yalnızca `docs/PLAN.md` içindeki geometri ve sahne yükleme testleri geçerlidir. Bu dosyayı okumanız gerekmez.

## 3. Otonom Ajanlar İçin Başsız Görsel Arayüz Testi ve Regresyon Doğrulaması

Godot 4 sahnelerinde (`.tscn`) ajan değişikliklerinin UI taşmalarına, üst üste binen panellere veya gölgelendirici (shader) bozulmalarına yol açıp açmadığını doğrula.

- **ASLA YAPMA:** Yalnızca `--display-driver headless` bayrağına güvenme. Bu bayrak otomatik olarak `--rendering-driver dummy` sürücüsünü seçer ve piksel çıktısı üretmez.
- **ASLA YAPMA:** Linux konteynerlerinde `xvfb-run` altında Vulkan veya yazılım tabanlı Lavapipe/SwiftShader kullanma. Bu kombinasyon Godot 4'te `BadAtom with X_GetProperty` hatasıyla çökmelere yol açabilir.
- **YAP:** Linux CI ve otonom ajan görsel test boru hattında kanonik profil olarak Compatibility görüntüleyicisini kullan: `--rendering-method gl_compatibility --rendering-driver opengl3`.
- **YAP:** Proje ayarlarında `Rendering > Rendering Device > Fallback to OpenGL 3` seçeneğini yönet. Bu, başsız Linux ortamlarında yazılım OpenGL (llvmpipe) üzerinden tutarlı ekran görüntüsü üretir.
- **ASLA YAPMA:** VLM denetimini tek başına onay kapısı olarak kullanma. Önce deterministik C# geometri denetimi ve altın referans farkı geçilmeli; VLM yalnızca son anlamsal doğrulama katmanı olarak çalıştırılmalıdır.

Gerekçe: Çok modlu VLM tabanlı UI test doğruluğu için bağımsız bir kıyaslama ölçütü yoktur.

| Doğrulama Aşaması | Çalıştırma Yöntemi | Yakaladığı Hata Sınıfı | Başarı / Red Kriteri |
|---|---|---|---|
| 1. Geometri ve Çakışma Denetimi | Godot C# test koşucusu (`--headless --script`) | Panel taşması, sıfır boyutlu Control, kardeş düğüm çakışması | Görünür UI kontrollerinin dikdörtgenleri ebeveyn ve ekran sınırları içinde kalmalı |
| 2. Offscreen Ekran Görüntüsü | `xvfb-run` + `--rendering-method gl_compatibility --rendering-driver opengl3` | Shader derleme hatası, bozuk harita rengi, eksik font/doku | Sahneler 1920x1080 PNG olarak sıfır motor hata loguyla işlenmeli |
| 3. Algısal Fark (Perceptual Diff) | Altın referans (golden PNG) ile piksel/SSIM farkı | İstenmeyen düzen kaymaları, kaybolan harita katmanları | Algısal fark skoru tanımlı tolerans eşiğinin altında kalmalı |
| 4. Çok Modlu VLM Denetimi | Ekran görüntüsü + sahne ağaç JSON'unun VLM'e sunulması | Metin okunabilirliği, kontrast ve görsel hizalama bozuklukları | Yapılandırılmış JSON yanıtında `severity == "pass"` dönmeli |

**Başsız UI ve shader denetim komutu (CI ve ajanlar için):**

```bash
# CI ve otonom ajanlar için başsız OpenGL3 UI/Shader denetim komutu
export LIBGL_ALWAYS_SOFTWARE=1
xvfb-run -a -s "-screen 0 1920x1080x24" \
  godot4 --path src/EternalWar.Client \
  --rendering-method gl_compatibility \
  --rendering-driver opengl3 \
  -- --run-ui-audit --scenes res://scenes/ui/peace_conference.tscn,res://scenes/map/world_map.tscn \
  --out-dir artifacts/ui-audit/
```

