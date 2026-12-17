# GDD_INDEX — 19 GDD dokümanının envanteri

_Üretim: 2026-12-17. Konum: repo içi `Documentation/CTIS-GDD/`. Tümü tek commit ile eklendi: `7e1de12` "docs: add current CTIS Game GDD (19 files + combined MD)", 2026-12-17 16:35 +0300 (PR #2). Dosyalarda ayrı sürüm numarası yok; sürüm bilgisi = `00-overview.md` §Changelog (son giriş 2026-10-29)._

## 1. Liste — tam 19 tane bulundu ✓

| # | Dosya | Satır | Konu | Durum (00-overview §Index) | Analiz |
|---|---|---|---|---|---|
| 1 | `00-overview.md` | 388 | MASTER: genel bakış, tasarım ilkeleri, Global Combat Rules, index, sözlük, açık sorular, changelog | — | [gdd/00-overview.md](gdd/00-overview.md) |
| 2 | `01-stages.md` | 59 | Run yapısı (4 Stage), boss/ödül, ölüm kuralları, Final Stage (Defender) | Core structure documented | [gdd/01-stages.md](gdd/01-stages.md) |
| 3 | `01-stage-regular.md` | 53 | Stage 1 Regular + boss Wall Weaver | Documented | [gdd/01-stage-regular.md](gdd/01-stage-regular.md) |
| 4 | `01-stage-forest.md` | 49 | Themed: Forest (düşman, hazard, Night Phase) | Boss pending | [gdd/01-stage-forest.md](gdd/01-stage-forest.md) |
| 5 | `01-stage-void.md` | 41 | Themed: Void (Hull A/B, düşman, hazard) | Boss pending | [gdd/01-stage-void.md](gdd/01-stage-void.md) |
| 6 | `01-stage-family.md` | 74 | Themed: Family + boss The Family | Documented | [gdd/01-stage-family.md](gdd/01-stage-family.md) |
| 7 | `01-stage-desert.md` | 49 | Themed: Desert (Sunburn Bar, Sinking Sands) | Boss pending | [gdd/01-stage-desert.md](gdd/01-stage-desert.md) |
| 8 | `01-stage-frozen.md` | 82 | Themed: Frozen (Frostbite Bar) + boss Frost Chanteuse | Documented | [gdd/01-stage-frozen.md](gdd/01-stage-frozen.md) |
| 9 | `02-portals.md` | 8 | Portallar (konsept, beklemede) | Concept; on hold | [gdd/02-portals.md](gdd/02-portals.md) |
| 10 | `03-hero-system.md` | 70 | Hero Type, kit şablonu, Roll/Block/Feature, Final Passive yönü | Core rules documented | [gdd/03-hero-system.md](gdd/03-hero-system.md) |
| 11 | `03-1-primary-attacks.md` | 73 | 9 Primary Attack arketipi + Stage upgrade | Ranges/speeds TBD | [gdd/03-1-primary-attacks.md](gdd/03-1-primary-attacks.md) |
| 12 | `03-2-roster-gladiator.md` | 313 | 8 Gladiator | Placeholders open | [gdd/03-2-roster-gladiator.md](gdd/03-2-roster-gladiator.md) |
| 13 | `03-3-roster-barrier.md` | 308 | 8 Barrier | Placeholders open | [gdd/03-3-roster-barrier.md](gdd/03-3-roster-barrier.md) |
| 14 | `03-4-roster-commander.md` | 241 | 6 Commander | Placeholders open | [gdd/03-4-roster-commander.md](gdd/03-4-roster-commander.md) |
| 15 | `03-5-roster-guardian.md` | 299 | 7 Guardian | Placeholders open | [gdd/03-5-roster-guardian.md](gdd/03-5-roster-guardian.md) |
| 16 | `04-labels.md` | 142 | Label sistemi: 13 Origin (12 + Mistral), 10 Class | Documented | [gdd/04-labels.md](gdd/04-labels.md) |
| 17 | `05-items.md` | 70 | Teacher-Office Artifacts (item) | In progress | [gdd/05-items.md](gdd/05-items.md) |
| 18 | `06-skill-tree.md` | 21 | Diamond skill tree | Concept | [gdd/06-skill-tree.md](gdd/06-skill-tree.md) |
| 19 | `07-enemies.md` | 35 | Regular Enemies (27) | Documented | [gdd/07-enemies.md](gdd/07-enemies.md) |

**Son değişiklik tarihi:** git'e göre hepsi 2026-12-17; içerik tarihi changelog'dan: 2026-10-22 … 2026-10-29.

### Fazladan bulunanlar (19'a dahil değil)
| Dosya | Ne | Statü |
|---|---|---|
| `Documentation/CTIS-GDD/README.md` | 19 dosyanın içindekiler tablosu | Navigasyon |
| `Documentation/CTIS-GDD/CTIS-GDD-Full.md` (2474 satır) | 19 dosyanın tek dosyada birleşimi ("in index order") | Türev — ayrıca analiz edilmedi. **VARSAYIM:** içerik birebir aynı (başlık + `<!-- Source: x.md -->` işaretleriyle birleştirilmiş; tam diff yapılmadı) |
| `Documentation/Project_C-Building_GDD_SOURCE.md` (2026-07-06) | ESKİ monolitik GDD, 25 kahraman, "Section" terminolojisi | **Eski sürüm** |
| `Documentation/GDD/**` (31 dosya, 2026-07-06) | ESKİ GDD'nin konu bazlı bölünmüşü (+ "Engineering note" satırları) | **Eski sürüm** |
| `Documentation/Finale_Mimari_Review.md` (2026-07-15, TR) | Final bölüm mimari review + Kerem'in 7 kararı | Karar kaydı (kodla bağlantılı) |
| `Assets/_Project/Docs/*.md` | GS-17, EnemyRoster, Lobby, SpawnSystem uygulama notları | Uygulama notu, GDD değil |

### Bulunamayanlar / OKUNAMAYANLAR
| Aranan | Sonuç |
|---|---|
| "Sistemdeki Hayalet" final bölüm dokümanı | Repo, Google Drive ve Notion'da bulunamadı (grep "hayalet/ghost in the system" = 0; Drive fullText + Notion arama sonuçsuz). Final için mevcut kaynaklar: `01-stages.md` §Stage 4 ve `Finale_Mimari_Review.md`. |
| Ayrı UI/HUD, ekonomi/ilerleme, ağ & co-op, level tasarımı GDD'leri | 19 dosya arasında **yok**. Bu konular dağınık: UI → `00-overview` §Design Principles + roster notları; ekonomi → `00-overview` sözlük, `01-stages`, `05-items`, `06-skill-tree`; ağ → hiç yok; level → stage dosyalarındaki hazard'lar. |
| "Section 2-3 havuzu" dokümanı | Ayrı doküman yok; `01-stages.md` §Stage Selection (Themed Stage havuzu) karşılıyor. |
| "C-Building: Uçtan Uca Game Loop Mimarisi" | `Finale_Mimari_Review.md`'de referans var, repoda yok. |
| "Section Design Doc v2.0" | `EnvironmentManager.cs` yorumunda referans var, repoda yok. |
| GS-n ticket spesifikasyonları (GS-2, 5, 9, 16, 17…) | Kodda referans var; GS-17 dışındaki spec'ler repoda yok. |
| Figma (roster kartları, diamond grid, Hero Type renkleri) | GDD referans veriyor (`03-hero-system.md`, `06-skill-tree.md`), erişim yok. |
| "Bölüm 8" (Spirit yetenek içerikleri) | `Finale_Mimari_Review.md` §3,§4 referans veriyor, repoda yok. |

## 2. Hiyerarşi

```
00-overview.md  (MASTER: sözlük + Global Combat Rules + changelog + açık sorular)
├── 01-stages.md  (run yapısı)
│   ├── 01-stage-regular.md (Stage 1)
│   └── Themed havuzu: 01-stage-{forest,void,family,desert,frozen}.md
│       └── 07-enemies.md (Regular düşmanlar; Themed düşmanlar kendi dosyasında)
├── 02-portals.md (beklemede)
├── 03-hero-system.md  (kit şablonu)
│   ├── 03-1-primary-attacks.md
│   └── 03-2..03-5 roster dosyaları
├── 04-labels.md
├── 05-items.md
└── 06-skill-tree.md
Eski: Project_C-Building_GDD_SOURCE.md ≡ Documentation/GDD/** (Tem 2026)
Yan: Finale_Mimari_Review.md (Final bölüm kararları, Tem 2026)
```

## 3. Çelişki halinde öncelik sırası — ÖNERİ

1. **ÖNERİ:** Aynı doküman içinde `00-overview.md` §Changelog'daki en yeni tarihli giriş kazanır (ör. Roll: 2026-10-23 "~25 s" girişi aynı gün "8 s / 5 s finalized" ile geçersiz).
2. **ÖNERİ:** Alt sistem dosyası (ör. roster, stage) ile master sözlük çelişirse **alt sistem dosyası** kazanır; sözlük özet olarak güncellenmeli.
3. **ÖNERİ:** Güncel GDD (`CTIS-GDD/`, Ekim 2026) > eski GDD (`GDD/`, `SOURCE.md`, Temmuz 2026). Eski GDD yalnızca güncelde olmayan içerik için (Echo, Eub, görsel stil, kamera) referans; yine de "eski" etiketiyle.
4. **ÖNERİ — Final bölüm istisnası:** `Finale_Mimari_Review.md` §6 (Kerem kararları, 2026-07-15) daha eski ama daha **spesifik ve kodlanmış**; `01-stages.md` §Stage 4 daha yeni ama kendi notunda "rework ediliyor, açık soru" diyor. Kullanıcı karar verene kadar ikisi de AÇIK_SORU (bkz. `CONFLICTS.md` C-01).
5. **ÖNERİ:** Kod, tasarım kaynağı değildir; kod ↔ GDD farkı GDD lehine "boşluk" sayılır (`GAP_MATRIX.md`).
