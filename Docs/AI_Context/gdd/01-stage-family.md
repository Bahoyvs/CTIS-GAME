# 01-stage-family.md — Themed Stage: Family + boss The Family

Kaynak: `Documentation/CTIS-GDD/01-stage-family.md` (74 satır). Kısaltma: `[FAM § bölüm]`.

## Amaç ve kapsam
C Binası'nın sıcak, eski ev versiyonu; oyunun en karanlık karşılaşmasını saklar: 5 kişilik zombi aile boss'u [FAM §Setting]. 7 stage'e özel düşman, 4 hazard (Watcher Paintings → **Mark of Guilt**, Looping Halls, Toybox, Room Lock) ve tam tasarlanmış boss + ödül (Family Portrait).

## Anahtar kararlar ve kurallar
- Ebeveynler 3 çocuk ölmeden öldürülemez [FAM §Core Mechanics].
- Bir üye ölünce kalanların recharge süreleri kısalır [FAM §Core Mechanics].
- Family Bond: bağ yarıçapı dışındaki üyenin recharge zamanlayıcıları durur [FAM §Core Mechanics].
- Stun üyenin bireysel zamanlayıcılarını durdurur [FAM §Core Mechanics].
- Okunabilirlik: her üyeye ayrı renk + ses dili; Middle-child'ın Equipment'ı silüetten okunmalı [FAM §Readability note].
- Mother'ın misilleme şıklatması oyuncu başına TBD s'de bir [FAM §Mother].
- Youngest: Ult çalma hazırken görünür "ready to steal" (parlayan oyuncak) [FAM §Youngest].
- Her kahraman Ultimate'i Stealable/Non-Stealable bayraklı [FAM §Youngest; `03-hero-system.md`].
- Looping Halls'tan çıkış: değişimi fark edip **hep birlikte geri yürümek** [FAM §Looping Halls].
- Odaya girince kapı kapanır; çıkışta başka yerde belirebilir [FAM §Room Lock].

## Sayısal değerler
| Birim | HP | Değerler | Kaynak |
|---|---|---|---|
| Housekeeper | 700 | tabak zemini 5 s (Slow + yüksek hasar); 12 tabakta 3 s reload | FAM §Enemies |
| The Chef | 1550 | Rusty Oven (HP TBD); şarj/sürüklemede HP<350 → yakalama başarısız, +400 HP, spatula | FAM §Enemies |
| Seamstress | 850 | iplik 4 sekme; 2 oyuncu → 6 s Stitched (max 3 m) | FAM §Enemies |
| Family Physician | 1100 | 1 s'de tarama; 1.5 s kanal, %30 maxHP heal; aynı hedef 8 s; Stage-Specific hedefe +%50 hız | FAM §Enemies |
| Ceiling Spider | 400 | görünmez; birikimli Slow | FAM §Enemies |
| Porcelain Doll | 1250 | eksik HP ile atk speed/hasar artar; ölümde AoE | FAM §Enemies |
| Nightmare Ghost | 100 | ölene kadar görüş/ses bozma | FAM §Enemies |
| Toybox Scatters | — | kısa Blind + 0.5 s Stun | FAM §Toybox |
| Mother | — | 4 teleport (canlı sayısından bağımsız); Isolated TBD s | FAM §Mother |
| Middle-child | — | TBD s'de 1 Creation + 1 Equipment; 5 drone, 4 kafes, ~10 tuzak | FAM §Middle-child |
| Family Portrait | — | oyuncular birbirine yakınken daha az hasar | FAM §Boss Reward |

## Bağımlılıklar
Hero Ultimate'lerinin Stealable bayrağı (tüm roster); Isolated/Stitched/Blind/Mark of Guilt statüleri [OV]; Family Echoes (tanımsız).

## Net olmayan / TBD
Rusty Oven HP, Family Echoes içeriği, Family Bond yarıçapı, tüm boss zamanlayıcıları (Father dalga aralığı/Slow süresi, Mother aralık/Isolation süresi, misilleme CD, Middle-child aralığı, tuzak sayısı, Youngest Toybox aralığı, Ult çalma CD) [OV §Open Questions]. Boss üyelerinin HP'leri yok. "Watcher Paintings'e uzun bakmak" süresi/yarıçapı yok.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Family düşmanları | YOK | `Scripts/Enemies/Family/` boş |
| The Family boss | YOK | `Scripts/Bosses/` boş |
| Mark of Guilt → Family Echo spawn | KISMİ (encounter verisinde guiltMarkEffect + en yakın node'a Echo spawn alanları; `GenericStatusEffect` hasar çarpanı) | `Enemies/Spawning/SectionEncounterSO.cs:100-105`, `Core/StatusEffects/EffectDataSO.cs:43` |
| Stealable bayrağı | YOK | — |
