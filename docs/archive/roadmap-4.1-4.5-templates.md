# Arşiv: Harness şablonları (orijinal §4.1–4.5)

> DURUM: Güncel değil. Yerine kök dizindeki `AGENTS.md`, `ARCHITECTURE.md`, `llms.txt` ve `src/*/AGENTS.md` geçer (D-022).
> E13: Orijinal §4.2 ve §4.5, `EternalWar.Client`'ın yalnızca `Contracts` ve `GodotSharp`'a bağlı olduğunu yazar. Bu kural değiştirildi: istemci yalnızca `SimulationHost.cs` üzerinden `Core`'a bağlanır (D-013). Gerekçe: simülasyonu çalıştıracak bir giriş noktası olmadan istemci çalışamaz.

### 4.1 Monorepo Klasör Ağacı

```text
Eternal-War/
├── AGENTS.md
├── ARCHITECTURE.md
├── llms.txt
├── EternalWar.sln
├── .cgcignore
├── data/
│   ├── defines.json
│   ├── schemas/
│   ├── focuses/
│   ├── technologies/
│   └── units/
├── src/
│   ├── EternalWar.Contracts/
│   ├── EternalWar.Core/
│   └── EternalWar.Client/
├── plugins/
│   └── EternalWar.Plugins.SampleDlc/
├── tests/
│   ├── EternalWar.Core.Tests/
│   ├── EternalWar.DstReplayer/
│   └── replays/
└── tools/
    ├── ui-audit/
    └── cgc-hooks/
```

### 4.2 Katman Sorumlulukları

| Dizin / Dosya Yolu | Mimari Katman | Bağımlılık Kuralı | Sorumluluk |
|---|---|---|---|
| `AGENTS.md` | Kök Harness | Tüm ajanlar için zorunlu giriş noktası | Komutlar, yasaklar, CGC MCP kapısı, test protokolü |
| `llms.txt` | Kök Harness | Makine okunabilir indeks | Kritik dokümanlar, şemalar ve alt sistem giriş yolları |
| `ARCHITECTURE.md` | Kök Harness | Değişmez mimari kurallar | int64 determinizm, ALC sınırları, bellek kontratları |
| `.cgcignore` | CodeGraphContext | Dizin dışlama filtresi | `bin/`, `obj/`, `.godot/`, `artifacts/` yollarını hariç tutar |
| `src/EternalWar.Contracts/` | Sözleşme | Sıfır dış bağımlılık | `ICommand`, `ISnapshotReader`, `IPlugin`, `ModifierTag` |
| `src/EternalWar.Core/` | Çekirdek | Yalnızca Contracts | Saatlik `Tick()`, ECS/SoA, PRNG, HoI4 mekanikleri |
| `src/EternalWar.Client/` | Görsel Katman | Contracts + GodotSharp | Godot 4 sahneleri, RenderingServer, MultiMesh, UI |
| `plugins/` | Eklentiler | Yalnızca Contracts | `AssemblyLoadContext(isCollectible: true)` modülleri |
| `tests/` | Test & DST | Core + Contracts | `dotnet test` paketleri ve deterministik tekrar oynatıcı |
| `tools/` | Otomasyon | Bağımsız CLI araçları | Başsız UI/SSIM/VLM denetleyicisi ve CGC kancaları |

### 4.3 AGENTS.md Somut Şablonu

- **YAP:** Aşağıdaki içeriği depo kökünde `AGENTS.md` olarak oluştur.

```markdown
# AGENTS.md — Eternal-War Autonomous Engineering Contract

## 1. Prime Directives

Target Runtime: .NET C# Headless Simulation Core + Godot 4 (.NET) Thin Client.

Determinism Law: NEVER use float, double, DateTime, Random.Shared, or unordered Dictionary iteration inside src/EternalWar.Core/ or plugins/. Use FixedMath (int64, SCALE = 10_000L), seed-bound PRNG, and SortedDictionary or SoA index arrays.

Boundary Law: src/EternalWar.Core/ MUST NEVER reference GodotSharp or any engine assembly. src/EternalWar.Client/ MUST NEVER mutate Core state directly; submit ICommand instances only.

Data-Driven Law: No hardcoded HoI4 gameplay constants. Load all modifiers and balance coefficients from data/ validated against data/schemas/.

## 2. Mandatory Context & CodeGraphContext (CGC) Gate

Before grepping across multiple files or modifying shared interfaces:

1. Check CGC index readiness via MCP tool `list_indexed_repositories`.
2. If unindexed or stale, run `cgc index .` (embedded FalkorDB Lite / KuzuDB + .csproj SCIP support).
3. Query callers, callees, class hierarchies, and blast radius via CGC MCP (prefer `gcf` compact format when enabled) before editing `src/EternalWar.Contracts/`.

## 3. Verification Loop (Required Before Every Commit)

- Core & Formula Tests: `dotnet test EternalWar.sln --no-restore`
- Determinism Check: `dotnet run --project tests/EternalWar.DstReplayer -- --verify-corpus tests/replays/`
- Headless UI & Shader Audit (when `src/EternalWar.Client/` or `.tscn`/`.gdshader` changed):
  `LIBGL_ALWAYS_SOFTWARE=1 xvfb-run -a -s "-screen 0 1920x1080x24" godot4 --path src/EternalWar.Client --rendering-method gl_compatibility --rendering-driver opengl3 -- --run-ui-audit`
```

### 4.4 llms.txt Somut Şablonu

- **YAP:** Aşağıdaki içeriği depo kökünde `llms.txt` olarak oluştur.

```markdown
# Eternal-War

Open-source (MIT/Apache-2.0), deterministic int64 pure-C# grand strategy simulation core with a thin Godot 4 (.NET) presentation layer and AssemblyLoadContext plugin isolation.

## Core Documentation

- AGENTS.md: Autonomous agent rules, prohibited APIs, CGC MCP workflow, and test gates.
- ARCHITECTURE.md: Memory layout, double-buffered snapshot bridge, int64 scaling, and plugin boundaries.
- Technical Roadmap: Foundational architectural decisions.

## Contracts & Simulation Core

- Contracts: Pure interfaces (ICommand, ISnapshotReader, IPlugin, ModifierTag).
- Core: Headless hourly Tick() loop, FixedMath (SCALE=10000), DAG Focus/Tech engine, Peace Conference, Air/Naval combat.
- Client: Godot 4 (.NET) RenderingServer & MultiMesh renderer, UI scenes.

## Data, Plugins & Verification

- Data Schemas: JSON schemas validated at startup (defines, national_focus, technology, units).
- Plugins: Collectible AssemblyLoadContext feature/DLC modules.
- Unit & Mechanics Tests: dotnet test suite.
- DST Crash Replayer: Seed + command log bit-exact replay verifier.
```

### 4.5 ARCHITECTURE.md Somut Şablonu

- **YAP:** Aşağıdaki içeriği depo kökünde `ARCHITECTURE.md` olarak oluştur.

```markdown
# ARCHITECTURE.md — Eternal-War System Invariants

## 1. Layer Isolation & Dependency DAG

- EternalWar.Contracts: Zero external packages. Defines ICommand, ISnapshotReader, IEventMessage, IPlugin.
- EternalWar.Core: Depends strictly on EternalWar.Contracts. Runs headless at fixed hourly ticks (Tick()).
- `plugins/*`: Each plugin compiles against EternalWar.Contracts and loads inside its own AssemblyLoadContext(isCollectible: true) paired with AssemblyDependencyResolver and shadow-copy support for lock-free hot reload.
- EternalWar.Client: Depends on EternalWar.Contracts and GodotSharp. Reads double-buffered SoA snapshots via ReadOnlySpan<T> and submits ICommand objects to the Core queue.

## 2. Determinism & Fixed-Point Standard

- Fixed-point scale: 1.0000 = 10_000L (int64). Intermediate products use Int128 to prevent overflow.
- Order-preserving iteration: State mutation loops iterate strictly over contiguous SoA arrays or SortedDictionary<int, T>.
- Command Queue Seam: External inputs and AI decisions execute sequentially at the beginning of Tick() sorted by (TickIndex, IssuerCountryId, SequenceNumber).

## 3. Visual Rendering Boundaries

- Bulk map entities render through RenderingServer and bucketed MultiMeshInstance2D buffers backed by PackedFloat32Array.
- Dynamic map overlays allocate ImageTexture once at initialization and update in place without reallocating per tick.
```

