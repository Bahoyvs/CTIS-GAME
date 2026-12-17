# 01-stage-void.md — Themed Stage: Void

Kaynak: `Documentation/CTIS-GDD/01-stage-void.md` (41 satır). Kısaltma: `[VOID § bölüm]`.

## Amaç ve kapsam
C Binası yörüngeye fırlatılmış ve ikiye bölünmüş: **Hull A / Hull B**, Rift Portal'larla bağlı [VOID §Map Structure]. 6 stage'e özel düşman ve 5 hazard. Boss/ödül tasarlanmadı. Ayrı bir bar yok; karakteristik sistem iki gövde + periyodik Vacuum Rupture.

## Anahtar kararlar ve kurallar
- Rift Portal oyuncuyu diğer Hull'a taşır [VOID §Map Structure].
- Emergency Rift Portal aynı Hull'da **rastgele** noktaya taşır [VOID §Vacuum Ruptures].
- Gravity Turbulence asla Vacuum Rupture ile çakışmaz; 1.5 s uyarı [VOID §Gravity Turbulence].
- Xenomorph klonları bölünemez [VOID §Enemies].
- 230-PLT Primary Attack'lardan 0 hasar alır [VOID §Enemies].

## Sayısal değerler
| Birim | HP | Değerler | Kaynak |
|---|---|---|---|
| Space Ranger "Marksman" 555-LZr | 750 | 1.5 s kilit, delici Beam (aradakiler de) | VOID §Enemies |
| "Striker" FX5-ZPL | 930 | vur-kaç sıçrama | VOID §Enemies |
| "Bulwark" 230-PLT | 2200 | her 2. Basic 1 s Stun; Primary Attack'a bağışık | VOID §Enemies |
| Wraithframe Drone | 600 | Knockback; duvara çarpanın üstüne enkaz: ek hasar + 2 s Stun | VOID §Enemies |
| Xenomorph Strain | 620 | 300 kümülatif hasarda tam HP klon | VOID §Enemies |
| Rift Singularity | 900 | Gravity Well 12 s sonra patlar; 4.5 s+ içerde → diğer Hull | VOID §Enemies |
| Vacuum Rupture | — | 90 s'de bir koridor/oda çöker; içerde kalan ölür | VOID §Vacuum Ruptures |
| Electrostatic Conduits | — | 0.75 s telegraf; 1.5 s Stun | VOID §Electrostatic |
| Debris Showers | — | X/Y ekseninde UI uyarısı; sürüklenme + Crush | VOID §Debris |
| Gravity Turbulence | — | herkes −%40 hız, saldırı/skill/pasif yok; süre TBD | VOID §Gravity Turbulence |
| Zero-G Launchpad | — | sürtünmesiz kayışla Rift Portal'a | VOID §Zero-G Air-Locks |

## Bağımlılıklar
Level: iki gövdeli harita, portal çiftleri, çökebilir oda zemini (`LEVEL_INPUTS.md`). Crush/Knockback/Stun statüleri; Stun Safety Rule.

## Net olmayan / TBD
Gravity Turbulence süresi; Stage Boss + ödül; Rupture'ın hangi odaları seçtiği; Hull'ların 🔒 mevcut kat sistemiyle ilişkisi (VARSAYIM: Hull = ayrı kat grubu olabilir — AÇIK_SORU).

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Void düşmanları | YOK (Void Invoker Regular düşman olup `Data/Enemies/Void/` altında) | `Scripts/Enemies/Void/` boş |
| Vacuum / DebrisShower bayrakları | KISMİ (spawn ağırlıkları için) | `Enemies/Spawning/SpawnSystemTypes.cs:34-35` |
| Rift Portal / Hull | YOK | — |
