# 03-2-roster-gladiator.md — Gladiator roster (8)

Kaynak: `Documentation/CTIS-GDD/03-2-roster-gladiator.md` (313 satır). Kısaltma: `[GLA § kahraman]`.

## Amaç ve kapsam
Ana hasar/düello rolündeki 8 Gladiator'ın tam kitleri. Gladiator'ların Feature'ı, Stage 2/3 upgrade'li **benzersiz Primary Attack**'tır. İsimler çalışma ismidir; Final Passive'ler kesin değil; bazı Stage upgrade'leri TBD [GLA giriş].

## Kahraman özeti
| Kahraman | Range | Zorluk | Label (Origin · Class) | Çekirdek mekanik |
|---|---|---|---|---|
| Kerem | Ranged/Melee | 2 | Fate, CTIS · Enchanter | 3'lü üçgen mermi, 4 segmentli ikon, **Seize** (>0.3 s basılı tut) |
| Yeliz | Melee | 3.5 | Ronin · Warrior | dikdörtgen/yelpaze çift vuruş, Block → **Stabbed** |
| Bay | Ranged | 3 | Forsaken, Ronin · Executioner | her 5. → spin; Bleed + execute (<%10, elit <%5) |
| AP | Ranged | 4 | Royal, Ancient · Tempo | **Royalty Points**, hareket ederken saldıramaz (at hariç); geç oyun carry |
| Mui | Melee | 5 | Swordsman, Mistral · Phantom | **Momentum** (max 3), Ghost Effect |
| Sta | Ranged | 3 | Etherborn · Enchanter | imleçte büyüyen kıvılcım; hasar kaynakları çarpışınca patlama / **Black Hole** |
| Shi | Ranged/Melee | 4.5 | Swordsman · Executioner | **Pin** (dash + bıçak sapla), Poison = mevcut HP → execute |
| Qiwaci | Mid/Ranged | 3.5 | Etherborn · Fracturer | **Water Ring**, Hydro-Sphere (max 10), Electrified |

## Anahtar kararlar ve kurallar (seçme)
- Kerem: boss seize edilemez; elit 2 s sonra bırakılır; spirit max 8; Stage 3'te melee menzilinde tıklama → melee (denge yedeği: 2 segment) [GLA §Kerem].
- Yeliz: pasif heal yalnız skill'lerden; açılan yelpaze vuruşları Stabbed uygulamaz; Skill 2 imleç yönünde 90° koni [GLA §Yeliz].
- Bay: Skill 2 cooldown'suz (bıçak yok olunca tekrar); duvara 2 s saplanır; Ult max 7 atlama, öldürme/<%10'da %20 maxHP heal [GLA §Bay].
- AP: Tempo çift vuruşu RP verir; ek atışlar ve Ult ışını RP vermez; RP Stage'ler arası kalır; <%15 HP'de Royal Knights + birkaç sn yenilmezlik, Stage başı sıfırlanır [GLA §AP].
- Mui: Momentum 2 s kesintisiz hareket; skill/saldırı/durma bozar (Ult'ta bozmaz); ölüm-kaçış HP bandı x–y% TBD [GLA §Mui].
- Sta: Skill 1 üç ayrı basış (her biri skill kullanımı) + yörünge önizleme [GLA §Sta].
- Shi: düşük atk speed + düşük maxHP; Poison stack 1 dk; zehirli düşmanın her 5. hasarında Stun; Shi ölünce zehri dağılır; taşındığı mesafe Swordsman'e sayılmaz; Hero Type Commander da düşünüldü [GLA §Shi].
- Qiwaci: Stage 2 aynı tıkta menzile göre whip/ranged; Electrified Micro-Stun boss dahil saniyede 1; Ult'ta boss yalnız 1 kez itilir [GLA §Qiwaci].

## Sayısal değerler
| Kahraman | Değer | Kaynak |
|---|---|---|
| Kerem | Seize eşiği 0.3 s; elit 2 s; spirit 3 s'de bir, 12 s ömür, max 8; Arcane 6 charge / 1.5 s iç CD; Convergence 3 charge; pasif CDR ~0.2 s (TBD) | GLA §Kerem |
| Yeliz | S2 5. PA 1 s spin; S3 mini yelpaze 2 sekme; Skill 1 reset ≥5 düşman; Skill 2 1 s Block, 90°/270°; Ult 3 s | GLA §Yeliz |
| Bay | 5. saldırı → 0.5 s spin; execute <%10 (elit <%5); bıçak duvarda 2 s; Ult 1–1.5 s/hedef, max 7, %20 heal | GLA §Bay |
| AP | her 10 RP → atk speed↑; S2 +2 en yakın; S3 +3 en uzak; pasif <%15 HP | GLA §AP |
| Mui | Momentum 2 s / max 3; +%25 Ghost; hasar başına ~+%0.005 Ghost, max %50; S2 afterimage 0.3 s %50; Skill 1 execute <%5 (Ult'ta <%10); Ult +%50 Ghost, levitasyon 2 s; chip <%5 HP bağışıklık | GLA §Mui |
| Sta | Skill 1 hız x / 2x / 4x; Ult her 3 s döngü × 6, anchor 3 atış 2 s arayla | GLA §Sta |
| Shi | Poison 1 dk; 5. hasarda Stun; Skill 1 2 charge, duvara ~2 s tutunma / %50 CD iade; Skill 2 2 charge, ~5 s, %75 DR, ~2 s spin; Ult execute'ta %50 zehir yayılır | GLA §Shi |
| Qiwaci | her 4. ranged → Hydro-Sphere; skill başına +4 sphere, max 10; Electrified 5 s | GLA §Qiwaci |

## Bağımlılıklar
`03-hero-system.md`, `04-labels.md` (Tempo/Enchanter/Executioner/Swordsman), Global Combat Rules (execute/forced-move/boss), Section/Stage geçişi (PA upgrade tetik), Ghost Effect, Bleed/Poison statüleri.

## Net olmayan / TBD
Kerem: pasif CDR, Seize yarıçapı, charge süreleri, Ult Mode süresi. Yeliz: Ult hedef limiti. Bay: Stage 2/3 upgrade'leri tamamen TBD. AP: RP azalan getiri eşiği. Mui: dodge HP aralığı, ağır saldırı eşiği, Skill 2 döngüsü, Ult süresi, Final Passive. Sta: Stage 3 yıldız süresi, black hole eşiği. Shi: Hero Type, elit execute eşiği, Stage 2 heal/menzil, Poison aralığı, Ult süresi, Final Passive. Qiwaci: atk speed boost, Skill 2 max tutma, Ult süresi, Final Passive [OV §Open Questions].

## Kod karşılığı
| Kahraman | Durum | Yol |
|---|---|---|
| Kerem | KISMİ — yalnız Primary Attack (tap 3'lü + hold Seize); prefab/katalog yok, pasif/skill/ult yok | `Heroes/Gladiators/Kerem/KeremBasicAttackController.cs` |
| AP | KISMİ — Primary Attack (RP, chain shots S2/S3, Ult beam modu); prefab/katalog yok. RP kodda "UNCAPPED" (GDD: azalan getiri) | `Heroes/Gladiators/AP/APBasicAttackController.cs` |
| Yeliz, Bay, Mui, Sta, Shi, Qiwaci | YOK | — |
