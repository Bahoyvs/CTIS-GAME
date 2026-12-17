# LEVEL_INPUTS — Level tasarımına girdiler

_Bu dosya, GDD'de ve kodda level/sahne tasarımını kısıtlayan her maddeyi bir yerde toplar. 🔒 = sabit kabul edilen yapı: kat düzeni, 1.55x yatay ölçek ve `FloorTransitionZone`. Bunlar burada yeniden tartışılmaz, yalnız etkileşimleri işaretlenir. Sayı verilmeyen her yer **TBD** ya da AÇIK_SORU olarak bırakıldı. Kaynakta olmayan öneriler **ÖNERİ**/VARSAYIM olarak etiketli._

## 1. Mevcut sahne gerçeği (🔒)
- GameScene'de 22 `FloorTransitionZone` ve 5 kat var: Bodrum, Zemin, Kat_1, Kat_2, Yangın. 1.55 ölçek örnekleri mevcut [`PROJECT_MAP.md` §Sahneler; `Assets/Scenes/GameScene.unity`].
- GDD'de çok katlı harita çelişkili (C-10): changelog'a göre "jumping between floors no longer exists", Open Questions'ta ise "Do stages have multiple floors?" soruluyor. 🔒 katlar korunur. GDD'deki "kat" referansları (Falling Icicles, Ug) bu katlara eşlenir (VARSAYIM).

## 2. Final / Escape koridoru
| Girdi | Değer | Kaynak |
|---|---|---|
| Escape yapısı (GDD) | "final corridor of obstacles and hazards" → extraction point | `01-stages.md §Phase 2`, `00-overview.md §Escape Sequence` |
| Escape yapısı (kod) | Kat 0 Bodrum (Core/başlangıç) → kat 4 Çatı (extraction); her katta Convergence Zone (tüm Runner'lar toplanınca kat geçilir) | `Scripts/Finale/FinaleTypes.cs:16-20`, `ConvergenceZone.cs`, `FloorConvergenceTracker.cs` |
| Spirit/üst kamera sınırı | Kat başına bir `FinaleFloorBounds` hacmi; Spirit kamerası o anki katla sınırlı | `Scripts/Finale/SpiritVisionController.cs:14`, `FinaleFloorBounds.cs` |
| Koridor genişliği | **Hiçbir kaynakta yok** → AÇIK_SORU | — |
| Early Collapse | Defender ölürse koridordaki Runner'lar ölür; koridor "içeride" sayılacak bir hacim gerektirir | `01-stages.md §Phase 3 B` |
| Sahne durumu | Finale bileşenleri GameScene'de **yok** | `PROJECT_MAP.md` |

> Hangi modelin geçerli olduğu (koridor mu, Bodrum→Çatı katları mı) C-02…C-04 kararına bağlıdır. Karar gelmeden Final level'ı kurulmamalı (ÖNERİ).

### "Overwatch kamerası çatı kuralı"
Güncel GDD'de yok. Kodda yalnız yorumlarda, **yerine yenisi gelen eski Final tasarımı** olarak geçiyor [`Scripts/Finale/FinaleManager.cs:15`, `FinaleTypes.cs:5`]. Yerine gelen sistem `SpiritVisionController`. "Çatı kuralı"nın yazılı kaynağı bulunamadı → AÇIK_SORU.

## 3. Ekonomi ve etkileşim noktaları
| Girdi | Değer | Kaynak |
|---|---|---|
| Vending Machine | Pixel Point harcanıp Stage Boss çağrılır. GameScene'de 15 örnek var. Eşik kodda 100 PP, GDD'de değer yok | `01-stages.md §Stage 1`, `00-overview.md §Vending Machine`, `Scripts/Economy/VendingMachine.cs` |
| Vending ↔ boss arenası | Çağrılan boss nerede doğar? Tanımsız → AÇIK_SORU | — |
| Teacher's Office | "Exists in every Stage for now". Ofis konamazsa item başka yerde bulunur | `00-overview.md:91`, `05-items.md §Core Rules` |
| Item yeniden doğması | Nadirliğe göre ofiste (Highest: run'da 1, High: Stage'de 1 …) | `05-items.md`, `00-overview.md:293` |

## 4. Spawn
| Girdi | Değer | Kaynak |
|---|---|---|
| Spawn Zone | Oyuncuya **görünür**; Bahadır'ın Rootkit'i ve Ult'u hedefler (hack) | `00-overview.md:62`, `03-4-roster-commander.md` |
| Kamera dışı spawn | SpawnDirector frustum kontrolü + mesafe bandı | `Scripts/Enemies/Spawning/SpawnDirector.cs` |
| Boss sırasında | Horde spawn durur | `01-stages.md §Boss Fights & Rewards` |
| Desert Worm | Sinking Sands bölgelerinden ya da Sandstorm'da oyuncunun altından çıkar | `01-stage-desert.md:16` |
| Family Echoes | Mark of Guilt taşıyan oyuncunun yakınında çıkar (kod: en yakın spawn node) | `01-stage-family.md §Watcher Paintings`, `SectionEncounterSO.cs:100-105` |
| Ceiling Spider (Family) | Tavanda görünmez bekler | `01-stage-family.md:14` |

## 5. Boss arenaları
| Boss | Level gereksinimi | Kaynak |
|---|---|---|
| Wall Weaver | 180° şok dalgası "arena boyunca harita sınırına kadar" gider → net sınırlı arena. Arena boyutu yok | `01-stage-regular.md:19-20`, §Open |
| The Family | 5 üye "bond radius" (TBD m) içinde kalır → geniş tek oda (VARSAYIM) | `01-stage-family.md §Core Mechanics` |
| Frost Chanteuse | Tavanda kırılabilir kristaller (Aurora besler); "arena'nın uzak uçları" (Winter Tracker, Stranded); oda çapında aria | `01-stage-frozen.md:55-67` |
| Desert / Forest / Void boss | Tasarım yok | ilgili stage dosyaları |

## 6. Biyom hazard yerleşimi
| Stage | Hazard | Yerleşim ihtiyacı | Kaynak |
|---|---|---|---|
| Forest | Sunbeam Clearings | **Nadir, dairesel** ışık şaftları; içinde yavaş heal | `01-stage-forest.md:29-30` |
| Forest | Vine Webs | Dar koridor ve kapı ağızlarını tıkar; yıkılabilir (HP TBD) | `01-stage-forest.md:21` |
| Forest | Toxic Ivy Walls | Beton duvarlar boyunca; **1.5 m** yakınlıkta tetiklenir | `01-stage-forest.md:32-33` |
| Forest | Snap-Log Trap | Koridor boyunca tavandan sallanan kütük + tripwire | `01-stage-forest.md:36` |
| Forest | Spore Pockets, Night Phase | Night Phase harita çapında olay | `01-stage-forest.md` |
| Desert | Sinking Sands | "Loose-sand zones": belirli gevşek kum alanları | `01-stage-desert.md:21-23` |
| Desert | Mirage Traps, Sandstorm | Sandstorm harita çapında | `01-stage-desert.md` |
| Family | Watcher Paintings | Duvara asılı portreler + bakış yarıçapı | `01-stage-family.md:20-21` |
| Family | Looping Halls | Bazı koridorlar sonsuz döngü; çıkış = herkes birlikte geri yürür | `01-stage-family.md:23-24` |
| Family | Toybox Scatters | Yürüme yolları, köşeler, etkileşim noktalarının yanı | `01-stage-family.md` |
| Family | Room Lock + Exit Displacement | Odaya girince kapı kilitlenir; çıkışta binada başka yere ışınlanabilir | `01-stage-family.md` |
| Frozen | Cracking Ice | Kırılan buz zemin karoları | `01-stage-frozen.md` |
| Frozen | Falling Icicles | **Alt katlarda daha çok** sarkıt; kırılma sesi telegrafı | `01-stage-frozen.md:36-37` |
| Frozen | Blizzard | Harita çapında | `01-stage-frozen.md` |
| Void | Hull A / Hull B + Rift Portal | Bina iki yarıya bölünür; portallar Hull'lar arası geçiş | `01-stage-void.md:6-7` |
| Void | Vacuum Rupture | 90 s'de bir koridor/oda çöker; Emergency Rift Portal aynı Hull'da rastgele noktaya taşır → çökebilir oda setleri gerekir | `01-stage-void.md:23`, `00-overview.md:75` |
| Void | Zero-G Air-Locks / Launchpad | Rift Portal'a sürtünmesiz kayış | `01-stage-void.md:34` |

## 7. AÇIK_SORULAR (level)
1. Escape koridoru mu, Bodrum→Çatı katları mı (C-04)? Koridor genişliği?
2. Overwatch "çatı kuralı"nın kaynağı nedir? Hâlâ geçerli mi?
3. Void Hull A/B ile 🔒 kat sistemi nasıl eşlenir: Hull = kat grubu mu, ayrı sahne mi?
4. Stage'ler ayrı sahne mi, aynı GameScene'in biyom varyantları mı? Kod bugün tek GameScene + `EnvironmentManager` kullanıyor.
5. Boss nerede doğar: Vending'in yanında mı, sabit bir arenada mı?
6. Vending Machine sayısı ve dağılımı: 15 örnek bilinçli mi?
