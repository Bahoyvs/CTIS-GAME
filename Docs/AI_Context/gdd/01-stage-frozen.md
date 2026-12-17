# 01-stage-frozen.md — Themed Stage: Frozen + boss The Frost Chanteuse

Kaynak: `Documentation/CTIS-GDD/01-stage-frozen.md` (82 satır). Kısaltma: `[FRZ § bölüm]`.

## Amaç ve kapsam
Buz kristalinden kale C Binası [FRZ §Setting]. 6 stage'e özel düşman, 4 hazard (Cracking Ice, Blizzard, **Frostbite Bar**, Falling Icicles) ve tam tasarlanmış boss The Frost Chanteuse (+ ödül Tuning Fork of the Ice Queen). Takımı Ice Shell kırmak için koordinasyona zorlar.

## Anahtar kararlar ve kurallar
- Frostbite Bar zamanla ve **skill kullanmazken** dolar; her skill biraz azaltır. Dolunca: Frozen (Ice Shell kırılana dek Stun) + skill/Ult CD'leri yeniden başlar, sonraki ilk kullanım biraz daha uzun CD [FRZ §Frostbite Bar].
- Ice Shell'e düşman hasarı da sayılır ama azaltılmış [FRZ §Frostbite Bar].
- Shaman Woman'ın iptal ettirdiği skill Frostbite'ı azaltmaz [FRZ §Enemies].
- Ice Archer'ın ilk-vuruş dondurması, Frostbite ile donulunca sıfırlanır [FRZ §Enemies].
- Falling Icicles: kat ne kadar alttaysa o kadar çok buz sarkıtı hedefler; düşmeden önce çatırtı sesi [FRZ §Falling Icicles].
- Boss çığlıklarından önce 1.5 s nefes telegrafı [FRZ §Passive].
- Aurora tavandaki kırılabilir kristallerle beslenir [FRZ §Aurora].

## Sayısal değerler
| Birim/Yetenek | HP | Değerler | Kaynak |
|---|---|---|---|
| Shaman Woman | 520 | hasar yok; 0.25 s Stun döngüsü (aralık TBD), farklı oyuncu; hedef ışını | FRZ §Enemies |
| Ice Archer | 830 | ilk hasarda Frozen (küçük Shell) | FRZ §Enemies |
| Troll | 2000 | birikimli Anti-Heal | FRZ §Enemies |
| Froster | 650 | Slow; Frozen oyuncunun Shell'ini güçlendirir | FRZ §Enemies |
| Behemoth | 3600 | şok dalgası buz karosu yaratır/çatlatır; kırarsa saldırı CD sıfırlanır | FRZ §Enemies |
| Glacial Wolf | 1300 | Stranded oyuncuya 2× hız + artmış hasar; Frozen'a Shell'i yok sayıp 2× hasar | FRZ §Enemies |
| Cracking Ice | — | kıran oyuncu mevcut HP'sinin %30'u kadar hasar alana dek Frozen | FRZ §Cracking Ice |
| Blizzard | — | 2 kez/stage, 30–45 s; görüş/hız düşer, havadaki projectile iptal, menzil kısalır, CD biraz artar, ses boğuklaşır | FRZ §Blizzard |
| Scream of Cold Desperation | — | %50 HP: 4 s; %15 HP: 7 s; orta yarıçap; 1.5 s telegraf | FRZ §Passive |
| Glacial Glissando (Basic) | — | 3 iğne; Frostbite'a ~%10 (TBD) | FRZ §Basic Attack |
| Glacial Isolation | — | hedef Frozen; 8 s arya, 2 s'de bir ağır AoE + hafif Knockback | FRZ §Glacial Isolation |
| Aurora Manifestation | — | CD'ler %35 hızlı + HP regen; kristal sayısı/HP TBD | FRZ §Aurora |
| Cryo-Cocoon | — | FP barlı; içindeyken saldıramaz/hasar almaz | FRZ §Cryo-Cocoon |
| Winter Tracker | — | 2 oyuncu → arena uçlarına, Stranded | FRZ §Winter Tracker |
| Field of Frozen Spikes | — | %99 Slow, 2 s'de bir ağır hasar | FRZ §Field |
| Ice-Shock Bolt | — | Stranded'a ani ağır hasar + Micro-Stun | FRZ §Conditional Attack |
| Ödül: Tuning Fork | — | CC'den müttefik kurtaran oyuncu küçük heal + hız darbesi yayar | FRZ §Boss Reward |

## Bağımlılıklar
Stun Safety istisnası (Frozen) [OV]; Stranded tanımı [OV]; çok katlı harita (Falling Icicles) → 🔒 kat sistemi; FP [OV].

## Net olmayan / TBD
Shaman stun aralığı, Glissando dolumu, Aurora kristalleri [OV §Open Questions]; Frostbite dolum/azalma hızları; Boss HP ve CD'leri; "Frozen until 30% current HP damage" Cracking Ice'ta, Frostbite'ta ise eşik belirtilmemiş.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Frozen düşmanları | YOK | `Scripts/Enemies/Frozen/` boş |
| Frost Chanteuse | YOK | — |
| Frostbite Bar / Blizzard | YOK (EnvironmentalEventType'ta Blizzard yok) | `SpawnSystemTypes.cs:29-36` |
| Shaman Woman (eski GDD'de Forest'ta!) | YOK | bkz. `CONFLICTS.md` |
