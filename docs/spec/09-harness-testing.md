# 09 — Harness, test ve tekrar oynatma kuralları

> Kaynak: §4 giriş ve §4.6. (§4.1–4.5 şablonları arşivde: `docs/archive/`.)
> Düzeltmeler: E08, E09, E10 — bkz. `corrections.md`.
> Durum: CGC ertelendi (D-009). Yalnızca CGC'yi kurmaya karar verildiğinde okuyun.

## 4. Üretime Hazır AI Harness Şablonları ve Standart ASCII Klasör Mimarisi

Otonom kodlama ajanlarının hata ayıklama verimliliği 2–3 iterasyon sonunda %60–%80 oranında düşer ve belirsiz bağlam hata oranını artırır. Hedef ajanlar OpenAI Codex CLI ve Google Antigravity (agy CLI) istemcileridir. Bu dokümanlar, ajanların insan müdahalesi olmadan projeyi genişletebileceği tek gerçeklik kaynağıdır.

- **YAP:** Monorepo bağımlılık yönünü (`Client -> Contracts <- Core <- Plugins`) hem dosya yerleşimiyle hem de makine okunabilir harness belgeleriyle kilitle.
- **YAP:** Aşağıdaki klasör ağacını birebir uygula.

### 4.6 Test, DST Replayer ve CodeGraphContext (CGC) MCP Entegrasyon Kuralları

Ajanların büyük C# kod tabanında dosya dökümleriyle bağlam penceresini tüketmesini önlemek için MIT lisanslı CodeGraphContext (CGC) yerel bilgi grafiği sunucusu olarak yapılandırılır.

- CGC, Python 3.10+ ortamında Tree-sitter ile C# dahil birçok dili ayrıştırır. **(E09: "23 dil" sayısı bu depoda doğrulanmadı.)**
- CGC varsayılan olarak Kùzu veritabanını kullanır; Windows, macOS ve Linux'ta ek kurulum gerekmez. FalkorDB Lite Windows'ta desteklenmediği için yalnızca WSL veya Docker üzerinde kullanılır. **(E08)**
- CGC'nin Neo4j kurulum maliyeti ağır bulunabilir. Gömülü FalkorDB Lite/KuzuDB arka uçları harici sunucu yükünü ortadan kaldırır.
- `.csproj` dosyaları üzerinden isteğe bağlı SCIP indeksleyici desteğiyle derleyici düzeyinde çağrı ve kalıtım çözümlemesi sağlanır.
- Yanıt token yükünü azaltmak için isteğe bağlı GCF çıktı biçimi etkinleştirilebilir.
- Aynı kategorideki CodeGraph aracı, kendi beyanına göre 7 depoluk test havuzunda araç çağrılarını %88, token kullanımını %62 azaltmıştır. Bu rakamlar CodeGraph'a aittir; CGC için bağımsız kıyaslama değildir.

- **ASLA YAPMA:** CodeGraph'ın %88 ve %62 rakamlarını CGC performansı olarak raporlama.

**Entegrasyon boru hattı şu sırayla zorunludur:**

1. **Kurulum ve dışlama:** `pip install codegraphcontext` ile kur; kök dizindeki `.cgcignore` dosyasına `bin/`, `obj/`, `.godot/`, `artifacts/` yollarını ekle.
2. **İndeksleme ve güncel tutma:** İlk kurulumda `cgc index .` çalıştır. Geliştirme akışında canlı dosya izleyiciyi (`cgc watch .`) ve Git commit kancasını (`cgc hook install`) devreye al.
3. **Ajan MCP kaydı:** OpenAI Codex CLI ve Google Antigravity (`agy` CLI) istemcileri için `cgc mcp setup` ile yapılandırma oluştur; `cgc mcp start` ile başlat. **(E10: agy için kurulum sihirbazı otomatik tanımlamayabilir; elle yapılandırmayı doğrulayın.)**
4. **İdempotency kapısı ve DST hata yeniden üretimi:** Ajan her görev başında önce `list_indexed_repositories` aracını çağırarak grafiğin hazır olduğunu doğrular. Çökme veya senkronizasyon sapması yakalandığında ajan `EternalWar.DstReplayer` aracını hatalı tohum (seed) ve komut günlüğüyle çalıştırır; hatayı bir `dotnet test` birim testine indirger.

- **ASLA YAPMA:** Değişikliği, tüm çekirdek testleri ve DST tekrar oynatma paketi yeşil geçmeden tamamlama.

