# GLOSSARY — Oyun terimleri sözlüğü

_Not (2026-12-17): eski GDD (`[OLD]`) sütunları yalnız tarihsel bilgi içindir ve geçersizdir; güncel GDD esastır. Tek tanım + kaynak. Birincil kaynak güncel GDD sözlüğü `[OV §Glossary]` = `Documentation/CTIS-GDD/00-overview.md`. "Farklı kullanım" sütunu eski GDD (`Documentation/GDD/**`, `Project_C-Building_GDD_SOURCE.md` = `[OLD]`), Final review (`Documentation/Finale_Mimari_Review.md` = `[FMR]`), README veya kodla farkları gösterir. Tam kahraman-özel mekanik listesi için `[OV §Hero Mechanics]`._

## Run yapısı
| Terim | Tanım | Kaynak | Farklı kullanım |
|---|---|---|---|
| Stage | Run'ı oluşturan 4 eskalasyonlu bölümden biri. 1–3 boss ile biter, 4 Final. | OV §Run Structure | Eski adı **Section** (2026-10-22'de değişti). Kod/README hâlâ "Section" (`SectionManager`, `Enc_Sec1..4`). |
| Regular Stage | Her run'ın Stage 1'i. | OV | Kodda "Intact C-Building" (`EnvironmentManager.cs`). |
| Themed Stage | Kendi hazard'ı, özel düşmanı ve tek boss'u olan stage: Family, Desert, Frozen, Void, Forest. Stage 2–3 bu havuzdan. | OV, `01-stages.md` | Eski/kod: **biome**, "Section 2-3 havuzu". |
| Stage-Specific Enemies | Yalnızca bir Themed Stage'de çıkan düşmanlar. | OV | Eski: "Special Enemies". |
| Environmental Hazard | Stage'e özel, oyuncuya zarar veren harita öğesi. | OV | — |
| Spawn Zone | Horde'un doğduğu alan; oyunculara görünür (Rootkit hedefi). | OV | Kod: `SpawnNode` (`IHackable`). |
| Stage Boss | Stage 1–3 boss'u; Vending Machine'de Pixel Points harcanarak çağrılır; dövüşte horde durur. | OV | Eski: "Section Boss". |
| Stage Completion | Toplanan Pixel Points ÷ boss çağırma bedeli (CB Faith Ally). | OV | — |
| Boss Reward | Boss yenilince tüm takıma, run sonuna kadar (ör. Monolith Shard). | OV | — |
| Final Stage | Stage 4; Portal Core'da Defender sekansıyla biter. | OV | Kod/FMR: "Section 4 / Finale". |
| Portal Core | Final Stage'deki düşman hedefi; yıkılınca run kazanılır. | OV | — |
| Defender | Oylamayla seçilip Portal Core'da bombayı koruyan oyuncu. | OV §Final Stage Roles | **ÇELİŞKİLİ:** FMR/kod'da Defender = HP'siz **Spirit**, yukarıdan görüş + tek yetenekle Runner'lara destek (bkz. CONFLICTS C-02). |
| Runners | Defender dışındaki oyuncular; Escape Sequence'e girer. | OV | GDD "3 Runner"; FMR/kod N−1 (2–4 oyuncu). |
| Escape Sequence | Runner'ların engelli son koridor koşusu → extraction. | OV | FMR/kod: Bodrum→Çatı kat-kat ilerleme, Escape Timer 300–600 s, kat başına Convergence Zone. |
| Flawless Victory | Defender tüm Runner'lar çıkana kadar dayanır; tam ödül. | OV | — |
| Early Collapse | Defender önce düşer; yine galibiyet, temel ödül. | OV | FMR: tüm Runner'lar ölürse anında Game Over. |
| Jack-in | Final'de Voting'den sonra Defender bedeninin Core'a, Runner'ların Bodrum'a ışınlandığı sunum fazı. | `Finale/FinaleManager.cs:19`, README | **GDD'de yok.** |
| Spirit / Ruh, Spirit Vision, Ruh Enerjisi | Defender'ın Final'deki formu: kat sınırlı free-cam, monokrom görüş, kullanımda tükenen enerji barıyla tek yetenek. | FMR §3,§6 | GDD'de yok; HS §Final Passive Direction'daki "yukarıdan aktif kit" ile ilişkili olabilir (VARSAYIM). "God's Eye" adı kullanılmamalı [FMR §1.5]. |
| Convergence Zone | Final'de her kattaki tetik hacmi; hayattaki tüm Runner'lar aynı anda girince kat ilerler. | FMR §3, `Finale/ConvergenceZone.cs` | GDD'de yok. |
| Glitch Form / Glitched | Ölü kahraman: düşmana görünmez, sadece hareket eden piksel hayalet; sonraki Stage veya revive'a kadar. | OV §Heroes | Eski: "Dead characters remain dead until next section" (form yok). Kod: yok. Ghost Effect ile ilgisiz. |
| Portal | Ara sıra çıkan, ayrı meydan okuma bölgesine kapı. Beklemede. | OV, `02-portals.md` | Eski: "Portal Challenges" (aktif özellik gibi). İsim çakışması: Rift Portal, Portal Core, Anaporta. |
| Section | Bkz. Stage. | — | — |

## Kaynaklar ve etkileşimler
| Terim | Tanım | Kaynak | Farklı kullanım |
|---|---|---|---|
| Pixel Points (PP) | Düşmanlardan düşen para; Vending Machine'de ve Glitched müttefiki diriltmede harcanır. | OV §Resources | Kod: düşman başına 5–15, Vending eşiği 100 (`EnemyLootDropper.cs:29`, `VendingMachine.cs:31`). Revive kullanımı kodda yok. |
| Vending Machine | Pixel Points harcanarak Stage Boss çağrılan kampüs etkileşimi. | OV | Kod: paylaşımlı havuz, eşik event'i (dinleyen yok). |
| Item / Teacher-Office Artifact | Tek kullanımlık güçlü obje; bir CTIS hocasını temsil eder, ofisinde bulunur; max 3, tuş 1/2/3. | OV, `05-items.md` | Kod `ItemData`: stat modifier'lı "consumable" — farklı model. |
| Teacher's Office | Item'ın toplandığı oda (ör. Serpil Hoca'nın Ofisi); şimdilik her Stage'de. | OV | — |
| Item Rarity | Highest/High/High-Normal/Normal/Normal-Low/Low → respawn süresi. | OV | Eski GDD'de High-Normal yok; Duygu item'ı Normal'di. |
| Experience / Level | Maç içi XP, ~20 seviye/run, her seviye bir Skill Tree seçimi. | OV | — |
| Skill Tree / Border Node / Capstone | Elmas ağaç (4 kenar); kenar birleşimindeki hibrit node; uçlardaki mekanik değiştiren node. | OV, `06-skill-tree.md` | Eski: "four branches (Tank, Damage, Control, Support)". |

## Kahraman sistemi
| Terim | Tanım | Kaynak | Farklı kullanım |
|---|---|---|---|
| Hero Type | Barrier (tank) / Gladiator (DPS) / Commander (kontrol) / Guardian (destek). | OV | Eski: "Role". Kod enum: Tank/DPS/Controller/Support. |
| Primary Attack | Kahramanın sol tık standart saldırısı. | OV | Eski ve kod: "Basic Attack" (`IBasicAttackBehaviour`, `Data/BasicAttacks`). |
| Basic Attack | Yalnızca düşman/boss standart saldırısı. | OV | Bkz. yukarı. |
| Primary Attack Archetype | 9 evrensel PA'dan biri (4 Ranged, 5 Melee). | OV, `03-1` | — |
| Stage Upgrade | PA'nın Stage 2 ve 3'e girişte aldığı upgrade. | OV | Kod: "Sec1/Sec2/Sec3" SO'ları. |
| Roll | Herkesin Shift ileri atılması; 1 charge, 8 s (Commander 5 s). | OV | Eski: "Universal Dash". Kod: CD'siz. |
| Feature | Hero Type'a özel modifikasyon (Gladiator: özel PA; Commander: Roll mod; Barrier: Block; Guardian: Space ile müttefike teleport). | OV | Eski Guardian: "Teleportation/Ally interaction", kodda Gobluna "leap". |
| Block | Bloklanan yönden gelen hasarı siler; Barrier sağ tık parry, 1.5 s CD, başarılıda yarı. | OV | — |
| Reflect | Gelen hasarın bir kısmını kaynağına döndürür. | OV | — |
| Cleanse | Zararlı etkileri (Stun vb.) kaldırır. | OV | — |
| Charges | Skill'in birden çok kullanım saklaması. | OV | — |
| Mini-passive | Belirli Skill 1/2'ye bağlı pasif. | OV | — |
| Deployment | Skill ile sahaya konan obje (Hex Barrier, Pylon, Cookie launcher). | OV | — |
| Ultimate Mode / State | Kiti süreli dönüştüren Ultimate (Kerem, Mui). | OV | Kod: `IsInUltimateMode` (AP). |
| Stealable / Non-Stealable | Family'nin Youngest'ı Ultimate'i çalabilir mi bayrağı. | OV | Hiçbir kahramana atanmamış. |
| Final Passive | Kahraman kendini feda edince aktive olur; müttefikleri güçlendirir. | OV | Eski: "Final Passive (Sacrifice)… Kills the user". Rework yönü: feda edilen oyunda kalır. |
| Difficulty | 1–5 icra zorluğu. | OV | — |
| Label / Origin / Class / Label Tier | 2–3 etiket (1 Origin + 1 Class + ops.); ≥2 sahipte buff; a/b/c = 2/3/4 sahip. | OV, `04-labels.md` | Eski: "Labels (Tags)". |

## Stage'e özel sistemler (biyom "core mechanic"leri)
| Terim | Tanım | Kaynak | Farklı kullanım |
|---|---|---|---|
| Night Phase (Forest) | Rastgele tutulma: görüş −%60, skill Attention +%60, daha çok spawn. | OV, `01-stage-forest.md` | Kod: `EnvironmentalEventType.NightPhase`. Eski: Forest'ta Balance Meter vardı (kaldırıldı). |
| Hull A / Hull B, Rift Portal, Emergency Rift Portal, Zero-G Launchpad (Void) | İki yarım bina; portal diğer Hull'a; acil portal aynı Hull'da rastgele noktaya; fırlatma rampası. | OV, `01-stage-void.md` | Eski: Zero-G momentum, Magnet Brake, oksijen. |
| Vacuum Rupture (Void) | 90 s'de bir oda/koridor çöker; içerde kalan ölür. | OV | Eski: "Vacuum Breaches… 5 s visor". Kod: `Vacuum` bayrağı. |
| Gravity Turbulence / Gravity Well (Void) | Harita geneli −%40 hız ve aksiyon kilidi / 12 s'de patlayan kuyu, 4.5 s+ içerde → diğer Hull. | OV | — |
| Mark of Guilt (Family) | Watcher Painting bakışında çok kalan oyuncu: Family boss'tan artmış hasar + yakınında Family Echoes. | OV | Kod: encounter'da `guiltMarkEffect` + Echo spawn. |
| Family Echoes | Mark of Guilt ile doğan özel düşmanlar; detay TBD. | OV | — |
| Family Bond | Bağ yarıçapı dışındaki aile üyesinin recharge'ı durur. | OV | — |
| Rızık (Family) | Father'ın dalgası havadaki oyuncu yeteneğini iptal edince oluşur; rastgele üyeyi iyileştirir + CD'lerini sıfırlar. | OV | — |
| Sunburn Bar / Sunburned (Desert) | Skill kullanımıyla dolar, 10 s skill'siz azalır; dolunca bulanık görüş + çok artan alınan hasar. | OV | Eski: "Builds over time/when using abilities". |
| Sandstorm (Desert) | Stage'de 2 kez 30–45 s: görüş/hız düşer, item yok, CC uzar, daha çok Bandit. | OV | Kod: `Sandstorm` bayrağı. |
| Sinking Sands (Desert) | Hareketsiz/yavaş oyuncu batar; Space mash; yutulma 3 s. | `01-stage-desert.md` | Eski: yutulma 10 s. |
| Frostbite Bar (Frozen) | Zamanla ve skill kullanmazken dolar, skill azaltır; dolunca Frozen + CD'ler yeniden başlar. | OV | — |
| Blizzard (Frozen) | 2 kez 30–45 s: görüş/hız düşer, projectile iptal, menzil kısa, CD uzun, ses boğuk. | OV | Kod'da bayrak yok. |
| Attention | TBD — oyuncunun ürettiği farkındalık (skill kullanımı); Night Phase'de artar. | OV §Status Effects | Kod: SpawnDirector'da sayaç; dolunca özel havuzdan elit salınır (`SpawnDirector.cs:184`). |

> Not: Kullanıcı bağlamındaki "her biyomun kendi core mechanic barı" yalnızca Desert (Sunburn) ve Frozen (Frostbite) için bar şeklindedir; Forest/Void/Family'de bar yok.

## Statüler ve dövüş terimleri
| Terim | Tanım | Kaynak |
|---|---|---|
| Stun | TBD (aksiyonu engeller); Stun Safety Rule ve Boss Stagger ile sınırlı. | OV |
| Stun Safety Rule | TBD s pencerede TBD s Stun → kurtulma + 2 s bağışıklık (Frozen, Sinking Sands hariç). | OV §Global Combat Rules |
| Stagger | Boss'ta Stun'la dolan bar; dolunca TBD s Stun bağışıklığı. | OV |
| Micro-Stun | Çok kısa Stun (ör. 0.25 s). | OV |
| Crush | Bitince Slow uygulayan Stun ("Crash" yazımı da geçer). | OV |
| Smoldering | Sonraki hasarda Stun + biraz ek hasar, sonra tükenir (Drago). Eski: "Corked". | OV |
| Frozen / Ice Shell | Yeterli hasarla Ice Shell kırılana dek süren Stun. | OV |
| Isolated | Oyuncu sadece kendini görür/duyar (Mother). | OV |
| Stranded | Pozisyonel: takımdan ayrı düşmüş oyuncu. Eski GDD'de "isolated players" (Glacial Wolf). | OV |
| Stitched | İki oyuncu ≤3 m bağlı (Seamstress). | OV |
| Stabbed | Yeliz'in Block'ladığı düşman; Yeliz'den hasar alınca yelpaze açılır. | OV |
| Blind | Oyuncuda ekran kararır; düşmanda hedef kaybı + ıska. | OV |
| Vulnerable | Tüm kaynaklardan artan hasar (Locada). ≠ Vulnerable to Nature (hazard +%50). | OV |
| Slow / Root / Silence / Taunt / Burn / Bleed / Invisibility | Tanımları TBD (kullanım yerleri sözlükte). | OV |
| Poison / Scarab Poison | DoT; Scarab'da stack süre ekler. Shi'nin Poison'ı execute eşiği taşır. | OV |
| Anti-Heal / Damage Decrease | Alınan heal azalır / verilen hasar azalır. | OV |
| Sporevision | HUD tamamen bozuk ve titrek (Hallucinogenic Spores). | OV |
| Enrage | Güçlenmiş stat'larla düşman durum değişimi (Grizzly). | OV |
| Execute | Skill tanımlı koşulla anlık öldürme; boss bağışık. | OV |
| Ghost Effect | Birimin yok saydığı çarpışma yüzdesi; %100 = çarpışma yok. Glitch Form'la ilgisiz. | OV |
| Fortification Points (FP) | TBD; bariyer/koza dayanıklılık barı (Siphon Bulwark, Cryo-Cocoon, Hex Barrier, Dragon). | OV |
| Shield / Life Steal | Önce emilen geçici HP / verilen hasarın yüzdesi kadar heal. | OV |

## Label mekanikleri (özet)
Coven Bar/Coven Queen (Witch), Knight (Royal), Blessed/Cursed (Fate), Catalyst Points (Catalyst), Captain Aura (Captain), Warrior Points (Warrior), Circle (Ebonwood), Mistral (TBD) — tanımlar `[OV §Label Mechanics]` ve `gdd/04-labels.md`.

## Kodda olup GDD'de olmayan terimler
| Terim | Anlam | Kaynak |
|---|---|---|
| Threat Capacity | SpawnDirector'ın aynı anda sahada tutabileceği tehdit bütçesi. | `Enemies/Spawning/SpawnDirector.cs:322` |
| SectionEncounterSO | Section başına encounter ağırlıkları/olay modifikasyonları. | `Enemies/Spawning/SectionEncounterSO.cs` |
| Composed Ability (Delivery × Effect × TeamFilter) | Veri güdümlü yetenek modeli. | README, `Core/Abilities/Delivery/` |
| Bugged vs "glitched" | Bahadır Form 0 işareti; GDD 10-23'te "glitched" → **Bugged** oldu; kodda hâlâ `Fx_Glitch`/`Fx_ApplyGlitch_Enemies`. | OV §Changelog, `Data/Heroes/Commanders/Bahadir/Effects/` |
| Overwatch kamerası | Güncel GDD'de yok. Kodda yalnız yorumlarda **eski Final tasarımının adı** olarak geçer: "eski Overwatch/God's Eye/Hack-Tuzak-Marking/Upload-Bar … tasarımının yerini alır". Yerine gelen: `SpiritVisionController` (Final'de Spirit'in, o anki katın `FinaleFloorBounds` hacmiyle sınırlı kamerası). "Çatı kuralı"nın yazılı kaynağı bulunamadı (AÇIK_SORU). | `Assets/_Project/Scripts/Finale/FinaleManager.cs:15`, `FinaleTypes.cs:5`, `SpiritVisionController.cs:14` |
