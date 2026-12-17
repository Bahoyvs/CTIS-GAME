# 03-3-roster-barrier.md — Barrier roster (8)

Kaynak: `Documentation/CTIS-GDD/03-3-roster-barrier.md` (308 satır). Kısaltma: `[BAR § kahraman]`.

## Amaç ve kapsam
Tank rolündeki 8 Barrier. Hepsi sağ tıkla anlık parry (Block) yapar; Feature, Block'un kahramana özel getirisidir [BAR giriş]. Companion'lı (Erdem–Garı, Drago–Dragon), deployment'lı (Ironworks), hologram'lı (Horo) ve elastik (Elastikya) kitler içerir.

## Kahraman özeti
| Kahraman | Range | Zorluk | Label | PA | Çekirdek |
|---|---|---|---|---|---|
| Erdem | Melee | 4 | Forsaken, CTIS · Catalyst | Duelist's Advance | CD yok, skill = %maxHP bedeli + 1 s global gecikme; **Garı** (koç) hasarı paylaşır |
| Zga | Semi-Melee | 3 | Fate · Fracturer | Özel gülle (Passive) | gülle/zincir/gövde; Ult'ta parçalar 3 müttefike |
| Ironworks | Melee | 3.5 | Techno, Royal · Engineer | Impact Slam | 6 s'de Shield; Hex Barrier + Magnetic Pylon deployment'ları |
| Ug | Melee (şemsiye açıkken ranged) | 3.5 | Witch, Mistral · Captain | Cleave Sweep | Zephyr Stack (max 4), Windborne (Knockback bağışık) |
| Drago | Melee | TBD | Ancient · Warrior | TBD | Dragon; yürürken heal; hız tavanı → Shield |
| Güno | Melee | 3 | Swordsman, Etherborn · Captain | TBD | Meditation (4 s hareketsiz) |
| Horo | Melee | 3.5 | Techno · Warrior | Impact Slam | Hologram Copy (max 4), Reflect Ult |
| Elastikya | Melee | 3.5 (geçici) | Anomaly · Fracturer | Trinity Brawler | Rubber Body DR, **Holed** |

## Anahtar kararlar ve kurallar (seçme)
- Erdem: Garı ölürse 20 s sonra döner (portrede sayaç); Call Garı ile erken (~%25 maxHP); Ult Garı'yı diriltir, Erdem maxHP'si süre boyunca 2×; ranged düşmanlar Ult dairesine ateş edebilir [BAR §Erdem].
- Zga: PA Stun 0.25–0.5 s, Stun başına %1–5 maxHP heal; her 4. PA koni; Skill 2'de 3. basış erken bitirir; Ult parçaları 3 s içinde alınmazsa Zga'ya döner; yumruk başına ~0.5 kalıcı maxHP [BAR §Zga].
- Ironworks: deployment varken PA uzun menzilli ışın, Impact Slam upgrade'lerini miras alır; Ult'ta ilk ölümcül hasarda 1 HP + %50 maxHP Shield [BAR §Ironworks].
- Ug: zıplama/süzülme kaldırıldı → Windborne; Final Passive (çift zıplama) kaldırılmış zıplamaya dayanıyor (yeniden ele alınacak) [BAR §Ug].
- Drago: Smoldering (eski adı Corked) tetiklenince tükenir; Skill 2'de boss zorla yürütülemez [BAR §Drago].
- Güno: Meditation hasar alınca bozulmaz; Ult 2 charge [BAR §Güno].
- Horo: kopyaların parry'si sadece hasar siler (Feature tetiklemez); kopyalar müttefik değil; Warrior Bar'ı %50 doldurur; Ult maxHP kazancı cast başına max +%5 [BAR §Horo].
- Elastikya: Holed CD TBD; Skill 2 max 2 duvar sekmesi; Block CD diğer Barrier'lardan biraz uzun [BAR §Elastikya].

## Sayısal değerler
| Kahraman | Değer | Kaynak |
|---|---|---|
| Erdem | Garı respawn 20 s; global gecikme 1 s; Call Garı ~%25 maxHP; Ult maxHP ×2; Final Passive +%30 maxHP | BAR §Erdem |
| Zga | Skill 1 max 5 s şarj, >4 s → Crush %50–75 Slow; Skill 2 7–10 s, %90 Slow 3.5 s; Ult Shield %15–20 maxHP, parçalar 15–20 s, gülle 3–4 s'de heal | BAR §Zga |
| Ironworks | Shield 6 s (Ult 3 s); heal %10 (Ult %25) emilen hasardan; Hex alımı %30 DR; Pylon 2 s'de Shield; Final Passive 3 drone, 6 m, %1 maxHP/s, +%5 hız | BAR §Ironworks |
| Ug | Zephyr +%5 hız/stack, max 4; 2 s hareket → +%20 hız + Wind Current; Skill 1 2 charge, Shield eşiği ~%40 | BAR §Ug |
| Drago | yürüme heal ~2 s; Skill 1 ~2 s nefes, ~1 s yanma → Smoldering; Skill 2 ~6 s | BAR §Drago |
| Güno | Meditation 4 s; %5 +%2/s, max %25; Skill 2 nöbet ~5 s, sweep ~0.5 s; Ult 3 nokta ~10 s, 1 s'de Shield; Feature CDR ~2 s | BAR §Güno |
| Horo | kopya %50 maxHP, 15 s, max 4, Shield'in %80'i; Ult Reflect ~%50 (kopyada %25) | BAR §Horo |
| Elastikya | DR %20 (%90–100 HP) → %2 (%0–10 HP); Holed: 1 s'de ≥%35 maxHP; Skill 1 5 × 360° | BAR §Elastikya |

## Bağımlılıklar
Block mekaniği [`03-hero-system.md`]; Label'lar (Catalyst, Warrior, Captain, Engineer, Fracturer); FP [OV]; Taunt/Reflect/Crush/Smoldering statüleri; çok katlı harita kararı (Ug).

## Net olmayan / TBD
Erdem Ult maxHP miktarı; Ironworks Ult'ta skill kilidi, Hex FP, Range label; Drago PA, zorluk, Smoldering süresi, hız tavanı, Dragon FP, yükselirken hedeflenebilirlik; Güno PA, Feature eşiği; Horo Skill 1 DR süresi, Ult süresi/Reflect%; Elastikya Holed CD, high-five tekrar, el takip süresi, Ult süresi; Ug tüm süre değerleri + Final Passive; Final Passive'ler (Drago, Güno, Elastikya TBD) [OV §Open Questions].

## Kod karşılığı
Tüm 8 Barrier: **YOK** (`Scripts/Heroes/Barriers/`, `Data/Heroes/Barriers/` boş). Block mekaniği de YOK.
