# 03-1-primary-attacks.md — Primary Attack System

Kaynak: `Documentation/CTIS-GDD/03-1-primary-attacks.md` (73 satır). Kısaltma: `[PA § bölüm]`.

## Amaç ve kapsam
Sol tıka bağlı Primary Attack'ı dövüş ritminin çekirdeği olarak tanımlar [PA giriş]. Gladiator dışındaki tüm kahramanların seçtiği 9 evrensel arketipi (4 Ranged, 5 Melee) ve her birinin Stage 2/Stage 3 upgrade'ini listeler.

## Anahtar kararlar ve kurallar
- Gladiator'lar havuzu kullanmaz [PA §Rules].
- Arketipler Stage 2 ve Stage 3'e girişte upgrade alır [PA §Rules].
- PA Stun'ları boss'u etkilemez (küçük bonus hasar); elitlerde azalan getiri [PA §Rules].
- Impact Slam S2 Stun süresi her zaman saldırı aralığından kısa → kalıcı stun-lock yok [PA §Impact Slam].
- Recycler Claws S3 CDR **vuruş başına değil swing başına** [PA §Recycler Claws].
- Bounce Orb düşük HP önceliği: uygun iyileştirme hedefi TBD% altındaysa her zaman ona sekiyor [PA §Bounce Orb].

## Sistemler ve sayısal değerler
| Arketip | Taban | Stage 2 | Stage 3 | Kullananlar (roster'dan) |
|---|---|---|---|---|
| Pierce Bolt (R) | 3 düşman deler | hız↑, 4 deler, delme başına hasar↑ | duvardan geçer | Bahadır, Barış, Bult |
| Bounce Orb (R) | 2 sekme, hafif AoE | 4 sekme, kullanıcıyı iyileştirir | 5 sekme, duvar + müttefik iyileştirme | Gobluna |
| Rapid Needle (R) | düşük hasar, yüksek hız | 5. atışta mark; mark'a vuran hem vuranı hem kullanıcıyı iyileştirir | atk speed↑, mark 3 stack, ölümde 1 stack ile atlar | TL |
| Flak Shot (R) | ilk düşmanda patlar, %30 splash | %25 Slow 1.5 s | vurulan Stun, splash hafif itme | OK, Wiro (tentative) |
| Cleave Sweep (M) | 180°, yana itme | her 3. saldırı 360° | %35 Block şansı | Ug |
| Impact Slam (M) | tek hedef yüksek + %40 splash | tek hedef Stun (< saldırı aralığı) | Crush, splash↑ + Slow | Ironworks, Horo |
| Trinity Brawler (M) | 135° sağ, 135° sol, düz yumruk 1 s Stun | 1-2. vuruş 180° | 3. vuruş hasar↑ + Shield | Elastikya |
| Recycler Claws (M) | 60° hızlı | her 3. ardışık → Double Hit | her 3. Double Hit 2 s hız; swing başına −0.15 s S1/S2 CD | Anaporta, Scy |
| Duelist's Advance (M) | mikro-dash bıçak + geri adım bash | 1. vuruş Life Steal, 2. Shield | etkiler↑; 1. Bleed, 2. Stun | Erdem, Locada |

Menzil ve saldırı hızı: 9 arketipin **hepsinde TBD** [PA her bölüm].

## Bağımlılıklar
`03-hero-system.md`, roster dosyaları (arketip ataması), Global Combat Rules (boss Stun kuralı), Stage geçişi (upgrade tetikleyici).

## Net olmayan / TBD
Tüm menzil/saldırı hızları; Bounce Orb düşük HP eşiği; Rapid Needle mark süresi; Bounce Orb "aynı hedefe bir kez sekme" önerisi onay bekliyor [OV §Open Questions]; Luck stat fikri. Arketipi TBD olan kahramanlar: CB, Drago, Güno, Scha.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Section'a göre PA SO değiştirme | VAR | `Heroes/Base/ComposedBasicAttackBehaviour.cs` (GS-17 §7.1) |
| Bounce Orb Sec1-3 | VAR | `Data/BasicAttacks/BounceOrb/` |
| Rapid Needle | KISMİ (Sec2 CA eksik, "Sec1 2" kopyası var) | `Data/BasicAttacks/RapidNeedle/` |
| Diğer 7 arketip | YOK | — |
| Boss'a PA Stun → bonus hasar | YOK | — |
