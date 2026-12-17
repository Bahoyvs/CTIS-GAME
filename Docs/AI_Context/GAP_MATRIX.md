# GAP_MATRIX — GDD ↔ Kod boşluk matrisi

_Kaynak GDD kısaltmaları `CTIS-GDD/` dosya adlarıdır. Kod yolları `Assets/_Project/` köküne göredir. Durum: **VAR** (GDD'ye uygun çalışıyor) · **KISMİ** (bir kısmı var ya da bağlanmamış) · **YOK** · **ÇELİŞKİLİ** (kod, GDD'den farklı bir tasarımı uyguluyor; bkz. `CONFLICTS.md`). İş büyüklüğü: **S** ≈ gün, **M** ≈ 1–2 hafta, **L** ≈ çok haftalık. Büyüklükler VARSAYIM; tahmin, ölçülmüş değil._

## 1. Boss'lar (öncelik 1)
| Özellik | Durum | Kaynak GDD | Kod yolu | İş | Bağımlılık |
|---|---|---|---|---|---|
| Boss çatısı (spawn, faz, HP barı, immunity, horde durdurma) | YOK | `01-stages.md §Boss Fights & Rewards`, `00-overview.md §Global Combat Rules` | `Scripts/Bosses/`, `Data/Bosses/` boş | L | Vending→boss bağlantısı, Stun Safety/Stagger |
| Vending Machine → boss çağırma | KISMİ (eşik 100 PP, `OnBossThresholdReached` event'i var, dinleyen yok) | `01-stages.md §Stage 1` | `Scripts/Economy/VendingMachine.cs:108` | S | Boss çatısı |
| Boss ölümü → Stage tamamlama | KISMİ (`ServerCompleteCurrentSection` var, çağıran yok) | `01-stages.md §Boss Fights & Rewards` | `Scripts/Core/GameFlow/SectionManager.cs:121` | S | Boss çatısı |
| Boss Reward (takım geneli, run boyu) | YOK | `01-stages.md`, her stage `§Boss Reward` | — | M | Boss çatısı, stat sistemi (VAR) |
| Wall Weaver (Regular) | YOK | `01-stage-regular.md` | — | L | Boss çatısı, arena (LEVEL_INPUTS) |
| The Family (5 üyeli) | YOK | `01-stage-family.md §Boss` | — | L | Boss çatısı, Family hazard'ları |
| The Frost Chanteuse | YOK | `01-stage-frozen.md §Boss` | — | L | Boss çatısı, Frostbite Bar |
| Desert / Forest / Void boss'u | YOK — **tasarım yok** | `01-stage-desert/forest/void.md` (boss TBD) | — | — | Tasarım kararı |

## 2. Kahramanlar (öncelik 2)
| Özellik | Durum | Kaynak GDD | Kod yolu | İş | Bağımlılık |
|---|---|---|---|---|---|
| 29 kahramanlık roster | KISMİ: 2 oynanabilir (Bahadır, Gobluna), 2 yalnız Primary Attack (Kerem, AP), 25 YOK | `03-2…03-5` | `Scripts/Heroes/**`, `Data/Heroes/HeroCatalog.asset` (2 giriş) | L (kahraman başına M) | Kit çatısı (VAR), Label, Primary Attack arketipleri |
| Rol modeli: Gladiator / Barrier / Commander / Guardian | ÇELİŞKİLİ (enum Tank/DPS/Controller/Support) | `03-hero-system.md` | `Scripts/Data/HeroStatsData.cs:9` | S | — |
| Roll 8 s (Commander 5 s) | KISMİ (Roll var, cooldown yok) | `03-hero-system.md`, `00-overview.md` | `Scripts/Heroes/Base/HeroController.cs:324` | S | — |
| Barrier Block (1.5 s CD) | YOK | `03-hero-system.md` | — | M | DamageModifierPipeline (VAR) |
| Guardian Feature: Space ile müttefike teleport | ÇELİŞKİLİ (Gobluna: leap, CD 12 s) | `03-hero-system.md`, `03-5` | `Scripts/Heroes/Guardians/Gobluna/GoblunaFeatureRuntime.cs` | S | — |
| Bahadır'ı yeni GDD'ye çekmek (Skill 2 4 charge, Ult boss hack) | ÇELİŞKİLİ | `03-4-roster-commander.md` | `Data/Heroes/Commanders/Bahadir/*`, `BahadirUltimateRuntime.cs` | S (+boss hack için Boss çatısı) | Boss çatısı |
| Gobluna Ult heal %40/blast | ÇELİŞKİLİ ("full self-heal") | `03-5-roster-guardian.md` | `Data/Heroes/Guardians/Gobluna/Ability_Gobluna_Ult*` | S | — |
| Kerem, AP prefab + tam kit | KISMİ | `03-2-roster-gladiator.md` | `Scripts/Heroes/Gladiators/{Kerem,AP}/` | M ×2 | AP RP azalan getiri eşiği (AÇIK_SORU) |
| 9 Primary Attack arketipi | KISMİ (Bounce Orb tam, Rapid Needle Sec2 eksik, 7 YOK) | `03-1-primary-attacks.md` | `Data/BasicAttacks/`, `Heroes/Base/ComposedBasicAttackBehaviour.cs` | M | — |
| Passive / Final Passive altyapısı | VAR | `03-hero-system.md` | `Core/Abilities/PassiveController.cs` | — | — |
| Glitch Form + PP ile diriliş | YOK (ölüde "MVP: leave the body") | `01-stages.md §Death`, `00-overview.md` | `Scripts/Heroes/Base/BaseHero.cs:140` | M | Ekonomi (VAR), revive bedeli (AÇIK_SORU) |

## 3. Düşmanlar (öncelik 3)
| Özellik | Durum | Kaynak GDD | Kod yolu | İş | Bağımlılık |
|---|---|---|---|---|---|
| Regular düşmanlar (27) | KISMİ: 26 VAR (HP birebir), **Pegasus YOK** | `07-enemies.md` | `Data/Enemies/Roster/`, `Scripts/Enemies/Roster/` | S (Pegasus: taşıma davranışı) | — |
| Desert düşmanları (8) | YOK | `01-stage-desert.md §Enemies` | `Scripts/Enemies/Desert/` boş | L | Sinking Sands |
| Family düşmanları (7) | YOK | `01-stage-family.md §Enemies` | `Scripts/Enemies/Family/` boş | L | Mark of Guilt (KISMİ) |
| Forest düşmanları (7) | YOK | `01-stage-forest.md §Enemies` | `Scripts/Enemies/Forest/` boş | L | Night Phase (KISMİ) |
| Frozen düşmanları (6) | YOK | `01-stage-frozen.md §Enemies` | `Scripts/Enemies/Frozen/` boş | L | Frostbite Bar |
| Void düşmanları (6) | YOK | `01-stage-void.md §Enemies` | `Scripts/Enemies/Void/` boş | L | Hull/Rift |
| SpawnDirector (Threat Capacity, frustum, Attention) | VAR | `00-overview.md §Attention`, `01-stages.md` | `Enemies/Spawning/SpawnDirector.cs` | — | — |
| Stun Safety / Stagger (global) | YOK | `00-overview.md §Global Combat Rules` | — | M | StatusEffectController (VAR) |

## 4. Biyom mekanikleri (öncelik 4)
| Özellik | Durum | Kaynak GDD | Kod yolu | İş | Bağımlılık |
|---|---|---|---|---|---|
| Stage 2–3 için rastgele 2 Themed | VAR (açıklanma zamanı ÇELİŞKİLİ, C-07) | `01-stages.md §Stage Selection` | `Core/GameFlow/EnvironmentManager.cs` | S (lobide gösterim) | Lobi UI |
| Desert: Sunburn Bar, Sinking Sands, Mirage, Sandstorm | KISMİ (Sandstorm spawn bayrağı; Sunburn yalnız yorumda) | `01-stage-desert.md` | `Enemies/Spawning/SpawnSystemTypes.cs:33` | M | Bar HUD |
| Frozen: Frostbite Bar, Blizzard, Cracking Ice, Icicles | YOK (Blizzard enum'da yok) | `01-stage-frozen.md` | `SpawnSystemTypes.cs:29-36` | M | Bar HUD |
| Forest: Vine Webs, Spore Pockets, Sunbeam, Toxic Ivy, Booby Traps, Night Phase | KISMİ (yalnız Night Phase bayrağı) | `01-stage-forest.md` | `SpawnSystemTypes.cs:32` | M | Level yerleşimi |
| Family: Watcher Paintings→Mark of Guilt, looping halls, room locks | KISMİ (Mark of Guilt veri alanları) | `01-stage-family.md` | `Enemies/Spawning/SectionEncounterSO.cs:100-105` | M | Level yerleşimi |
| Void: Hull A/B, Rift Portal, Rupture, Electrostatic | KISMİ (Vacuum/DebrisShower bayrakları) | `01-stage-void.md` | `SpawnSystemTypes.cs:34-35` | L | 🔒 kat sistemiyle ilişki (AÇIK_SORU) |
| Portallar | YOK — GDD'de beklemede | `02-portals.md` | — | — | Tasarım |

## 5. Run döngüsü, Final ve meta sistemler
| Özellik | Durum | Kaynak GDD | Kod yolu | İş | Bağımlılık |
|---|---|---|---|---|---|
| Stage ilerleyişi 1→4 | KISMİ (yönetici var, tetik yok) | `01-stages.md` | `Core/GameFlow/SectionManager.cs` | S | Boss çatısı |
| Final (oylama, Defender, escape) | ÇELİŞKİLİ + sahneye bağlı değil (`ServerBeginFinale` çağrılmıyor, GameScene'de Finale bileşeni yok) | `01-stages.md §Stage 4`, `Documentation/Finale_Mimari_Review.md` | `Scripts/Finale/*` | M (karar sonrası) | C-01…C-04 kararları, Stage 3 tamamlama |
| Pixel Points ekonomisi | VAR (drop 5–15) | `01-stages.md`, `00-overview.md` | `Scripts/Economy/*` | — | — |
| Item'lar (Teacher-Office Artifacts, 3 slot, 1/2/3 tuşu) | YOK / ÇELİŞKİLİ şema (`ItemData` = pasif stat) | `05-items.md` | `Scripts/Data/ItemData.cs`; `Scripts/Items/`, `Data/Items/` boş | L | Ofis yerleşimi (LEVEL_INPUTS) |
| Label'lar (13 Origin, 10 Class) | YOK | `04-labels.md` | — | L | Kahraman roster'ı |
| Skill Tree (elmas, ~20 seviye, XP) | KISMİ (yalnız `SkillNodeData` şeması + stat sistemi) | `06-skill-tree.md` | `Scripts/Data/SkillNodeData.cs`, `Scripts/Data/StatSystem.cs` | L | XP kaynağı (tasarım) |
| Ağ: 2–4 oyuncu, direkt IP | VAR (Relay yok) | `00-overview.md` (4 oyuncu) | `Core/Network/*` | M (Relay istenirse) | C-43 |

## En büyük 5 boşluk
1. **Boss çatısı + 3 tasarlı boss**: hiçbir Stage bitemiyor. Run, Stage 1'de takılı kalıyor.
2. **27 kahraman eksik**, Block ve Roll CD yok. Rol enum'u GDD rolleriyle uyuşmuyor.
3. **34 Themed düşman + Pegasus** yok; 5 Themed biyomun hiçbirinin düşmanı yok.
4. **Biyom mekanikleri**: barlar (Sunburn/Frostbite), hazard'lar ve Void Hull yok; yalnız spawn bayrakları var.
5. **Meta sistemler**: Item, Label, Skill Tree, Glitch Form yok. Final kodu var ama sahneye bağlı değil ve GDD ile çelişiyor.
