# 01-stage-forest.md — Themed Stage: Forest

Kaynak: `Documentation/CTIS-GDD/01-stage-forest.md` (49 satır). Kısaltma: `[FOR § bölüm]`.

## Amaç ve kapsam
C Binası'nın sarmaşık/kök/mantarla kaplı "canlı orman tapınağı" versiyonu [FOR §Setting]. 7 stage'e özel düşman, 5 hazard grubu ve rastgele **Night Phase** olayı tanımlar. Boss ve ödül henüz tasarlanmadı. Forest'ın kendine ait bir "core mechanic barı" **yok**; karakteristik sistem Night Phase.

## Anahtar kararlar ve kurallar
- Matriarch eşiği hareket hızı stat'ına bakar; dash/teleport sayılmaz [FOR §Enemies].
- Snap-Log Trap düşmanlara da vurur; tripwire oyuncu yakındayken parlar [FOR §Booby Traps].
- Spore Pockets bilinçli kumar (%50/%50) [FOR §Spore Pockets].
- Sporevision için hareket-hastalığı erişilebilirlik çözümü gerekli (TBD) [FOR §Spore Pockets].
- Gün-gece döngüsü yok; gece nadir, rastgele, max süreli [FOR §Night Phase].

## Sayısal değerler
| Birim | HP | Değerler | Kaynak |
|---|---|---|---|
| Tribe Leader | 1050 | 10 s'de bir 3–4 Tribe Member (550 HP, liderin %60 hasarı) | FOR §Enemies |
| Matriarch | 820 | Seeking Roots: 2 s Stun, Ult hazırsa CD barının %15'i silinir | FOR §Enemies |
| Spitting Cobra | 900 | 8 s'de bir yarım daire bulut, 3 s Silence | FOR §Enemies |
| Mushroom Giant | 2500 | 10 s'de bir 4 s Spore Cloud, zombilere %5 maxHP/s heal, oyunculara hafif Slow | FOR §Enemies |
| Dart Hunter | 540 | Vulnerable to Nature: hazard hasarı +%50, 6 s | FOR §Enemies |
| The Grizzly | 1850 | <%30 HP ilk kez: Enrage, +%40 atk speed, %20 Life Steal | FOR §Enemies |
| Night Predator | 1000 | 5 s hareketsiz oyuncuya orta menzilden atılır | FOR §Enemies |
| Vine Webs | — | 2 s Root + hafif Bleed; yıkılabilir (FP/HP TBD) | FOR §Vine Webs |
| Spore Pockets | — | %50: 150 HP/s heal; %50: 0.5 s Stun + 5 s Sporevision | FOR §Spore Pockets |
| Sunbeam Clearings | — | nadir dairesel ışık; içinde yavaş sürekli heal | FOR §Sunbeam Clearings |
| Toxic Ivy Walls | — | 1.5 m yakınlık → Poison + %25 Damage Decrease, 4 s | FOR §Toxic Ivy Walls |
| Night Phase | — | görüş −%60, skill Attention +%60, spawn artışı | FOR §Night Phase |

## Bağımlılıklar
Attention sistemi (tanımsız) [OV §Open Questions]; Vulnerable to Nature → hazard'lar; Root/Bleed/Silence statüleri [OV §Glossary]; OK'nin Flashburst'ü karanlığı aydınlatır [`03-4` OK].

## Net olmayan / TBD
Vine Webs dayanıklılık tipi; Matriarch hız eşiği; Night Phase max süresi; Sporevision erişilebilirlik; Stage Boss ve Boss Reward; Spore-Mine "yakındaki düşmanları uyarma" Attention/farkındalık sistemine bağlı.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Forest düşmanları | YOK | `Scripts/Enemies/Forest/` boş |
| Hazard'lar | YOK | — |
| Night Phase bayrağı + Attention çarpanı | KISMİ | `Enemies/Spawning/SpawnSystemTypes.cs:32`, `SpawnDirector.cs:180,295` |
| Forest ortam kökü | KISMİ (EnvironmentManager'da biyom girişi; sahne içeriği doğrulanmadı) | `Core/GameFlow/EnvironmentManager.cs` |
