# GAP_MATRIX — GDD'ye göre implementasyon durumu

## Nasıl okunur
- **Eksik bir şey sorun değildir.** Kodda olmayan bir özellik yalnızca **henüz implement edilmemiştir**. GDD'de TBD olan kısımlar, o özellik eklenirken doldurulur (Bahadır, 2026-12-17).
- Bu tablo "sırada ne var, neyi nereye yazacağız" haritasıdır.
- **Kaynak:** yalnız güncel GDD (`Documentation/CTIS-GDD/`). Kod ile GDD farklıysa GDD esastır.
- Kod yolları `Assets/_Project/` köküne göredir.

**Durum etiketleri**
- **VAR:** GDD'ye uygun.
- **KISMİ:** bir parçası var ya da bağlanmamış.
- **HENÜZ YOK:** implement edilmedi.
- **UYARLANACAK:** kodda var ama GDD'den farklı; GDD'ye çevrilecek (bkz. `CONFLICTS.md`).
- **GDD'DE TBD:** tasarım henüz yazılmadı, bekliyor.

İş büyüklüğü S/M/L bir VARSAYIM'dır: S ≈ gün, M ≈ 1–2 hafta, L ≈ çok haftalık.

## 1. Stage zinciri ve boss'lar
| Özellik | Durum | Kaynak GDD | Kod yolu | İş | Bağımlılık |
|---|---|---|---|---|---|
| Boss çatısı (spawn, HP barı, immunity, horde'u durdurma) | HENÜZ YOK | `01-stages.md §Boss Fights & Rewards`, `00-overview.md §Global Combat Rules` | `Scripts/Bosses/` (boş) | L | — |
| Vending → boss çağırma | KISMİ: eşik event'i var ama onu dinleyen yok | `01-stages.md §Stage 1` | `Economy/VendingMachine.cs:108` | S | Boss çatısı |
| Boss ölümü → Stage tamamlandı | KISMİ: `ServerCompleteCurrentSection` var ama çağrılmıyor | `01-stages.md` | `Core/GameFlow/SectionManager.cs:121` | S | Boss çatısı |
| Boss Reward | HENÜZ YOK | `01-stages.md`, her stage'in `§Boss Reward` bölümü | — | M | Boss çatısı |
| **Wall Weaver** (Stage 1 boss'u) | HENÜZ YOK | `01-stage-regular.md` (sayılar TBD) | — | L | Boss çatısı |
| The Family, Frost Chanteuse | HENÜZ YOK | `01-stage-family.md`, `01-stage-frozen.md` | — | L ×2 | Themed Stage'ler eklenince |
| Desert / Forest / Void boss'ları | GDD'DE TBD | ilgili stage dosyaları | — | — | Stage eklenirken |

## 2. Kahramanlar (MVP: 8 kahraman)
| Özellik | Durum | Kaynak GDD | Kod yolu | İş | Bağımlılık |
|---|---|---|---|---|---|
| Kit çatısı: slotlar, CD/charge, Passive/Final Passive, Primary Attack | VAR | `03-hero-system.md` | `Core/Abilities/*`, `Heroes/Base/*` | — | — |
| Bahadır | VAR, ama UYARLANACAK: Skill 2 4 charge, Ultimate boss hedefi | `03-4-roster-commander.md` | `Heroes/Commanders/Bahadir/` | S | Boss (Ultimate için) |
| Gobluna | VAR, ama UYARLANACAK: Feature teleport, Ultimate %40 heal | `03-5-roster-guardian.md` | `Heroes/Guardians/Gobluna/` | S | — |
| Kerem, AP | KISMİ: yalnız Primary Attack | `03-2-roster-gladiator.md` | `Heroes/Gladiators/{Kerem,AP}/` | M ×2 | — |
| Diğer MVP kahramanları | HENÜZ YOK: hangi 8 kahramanın seçileceği bekleniyor | `03-2…03-5` | — | M/kahraman | — |
| Rol modeli (4 GDD rolü) | UYARLANACAK (C-48) | `03-hero-system.md` | `Data/HeroStatsData.cs:9` | S | Onay |
| Roll: 8 s / 5 s CD | UYARLANACAK (C-13) | `00-overview.md:25` | `Heroes/Base/HeroController.cs:324` | S | — |
| Barrier Block | HENÜZ YOK | `03-hero-system.md`, `00-overview.md:112` | — | M | MVP'de Barrier varsa |
| Guardian teleport (Space) | UYARLANACAK (C-18) | `03-hero-system.md §Feature` | `GoblunaFeatureRuntime.cs` | S | — |
| Primary Attack arketipleri (9) | KISMİ: Bounce Orb var, Rapid Needle'da Sec2 eksik | `03-1-primary-attacks.md` | `Data/BasicAttacks/` | M | Seçilen kahramanlar |
| Glitch Form + PP ile revive | HENÜZ YOK; revive bedeli GDD'DE TBD | `01-stages.md:31-32` | `Heroes/Base/BaseHero.cs:140` | M | — |

## 3. Düşmanlar
| Özellik | Durum | Kaynak GDD | Kod yolu | İş |
|---|---|---|---|---|
| Regular düşmanlar (27) | 26 VAR (HP'ler birebir); Pegasus HENÜZ YOK | `07-enemies.md` | `Data/Enemies/Roster/`, `Scripts/Enemies/Roster/` | S |
| SpawnDirector (Threat, frustum, Attention) | VAR | `00-overview.md` | `Enemies/Spawning/SpawnDirector.cs` | — |
| Stun Safety / Stagger | HENÜZ YOK (süreler GDD'DE TBD) | `00-overview.md §Global Combat Rules` | — | M |
| Themed düşmanlar: Desert 8, Family 7, Forest 7, Frozen 6, Void 6 | HENÜZ YOK; her biri kendi stage'iyle gelir | `01-stage-*.md §Enemies` | `Scripts/Enemies/<Biyom>/` (boş) | L/stage |

## 4. Themed Stage mekanikleri (her biri kendi stage'iyle gelir)
| Özellik | Durum | Kaynak GDD | Kod yolu |
|---|---|---|---|
| Stage 2–3 için rastgele 2 Themed seçimi | VAR; açıklanma zamanı UYARLANACAK (C-07) | `01-stages.md §Stage Selection` | `Core/GameFlow/EnvironmentManager.cs` |
| Desert: Sunburn Bar, Sinking Sands, Mirage, Sandstorm | KISMİ: Sandstorm için yalnız spawn bayrağı | `01-stage-desert.md` | `Enemies/Spawning/SpawnSystemTypes.cs:33` |
| Frozen: Frostbite Bar, Blizzard, Cracking Ice, Icicles | HENÜZ YOK | `01-stage-frozen.md` | — |
| Forest: Vine Webs, Spore Pockets, Sunbeam, Toxic Ivy, Booby Traps, Night Phase | KISMİ: Night Phase için yalnız bayrak | `01-stage-forest.md` | `SpawnSystemTypes.cs:32` |
| Family: Watcher Paintings / Mark of Guilt, Looping Halls, Toybox, Room Lock | KISMİ: Mark of Guilt veri alanları var | `01-stage-family.md` | `Enemies/Spawning/SectionEncounterSO.cs:100-105` |
| Void: Hull A/B, Rift, Rupture, Turbulence | HENÜZ YOK; son eklenecek stage'lerden | `01-stage-void.md` | — |
| Portallar | GDD'de beklemede | `02-portals.md` | — |

## 5. Final ve meta sistemler
| Özellik | Durum | Kaynak GDD | Kod yolu | Not |
|---|---|---|---|---|
| Final (oylama, Defender, Escape) | UYARLANACAK (C-01…C-04); sahneye bağlı değil | `01-stages.md §Stage 4` | `Scripts/Finale/*` | En son yapılacak |
| Pixel Points ekonomisi | VAR | `01-stages.md` | `Scripts/Economy/*` | Bedeller GDD'DE TBD |
| Item'lar (en fazla 3, 1/2/3 tuşları) | HENÜZ YOK; mevcut şema UYARLANACAK (C-34) | `05-items.md` | `Data/ItemData.cs` | — |
| Label'lar (13 Origin, 10 Class) | HENÜZ YOK | `04-labels.md` | — | — |
| Skill Tree | KISMİ: yalnız node şeması + stat sistemi | `06-skill-tree.md` | `Data/SkillNodeData.cs`, `Data/StatSystem.cs` | — |

## Özet
- Çekirdek döngünün eksik parçası **Wall Weaver + boss çatısı**. Bunlar gelince Stage 1 baştan sona oynanabilir: horde → PP → Vending → boss → Stage tamamlandı.
- Themed Stage içerikleri (düşman, hazard, boss) stage stage eklenecek; Void son sıralarda.
- Kodda GDD'ye çevrilecek küçük işler: Roll CD, Guardian teleport, rol enum'u, Bahadır/Gobluna değerleri.
