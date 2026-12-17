# 03-5-roster-guardian.md — Guardian roster (7)

Kaynak: `Documentation/CTIS-GDD/03-5-roster-guardian.md` (299 satır). Kısaltma: `[GUA § kahraman]`.

## Amaç ve kapsam
Destek/iyileştirici 7 Guardian. Feature = müttefike teleport (Space) + kahramana özel efekt [GUA giriş]. Kitler takım içi bağlara dayanır: CB'nin Faith Ally'si, TL'nin Hit Streak'i, Kart'ın desteleri, Gobluna'nın Green Fire'ı, Bult'un botları, Scy'nin tırpanı, Wiro'nun Gust'ı.

## Kahraman özeti
| Kahraman | Range | Zorluk | Label | PA | Feature (teleport efekti) |
|---|---|---|---|---|---|
| CB | Ranged | 4 | Witch, Ancient · Catalyst | TBD | etrafına diken |
| TL | Ranged | 3 | Ebonwood · Tempo | Rapid Needle | müttefik +%30 heal alır, 4 s |
| Kart | Ranged | TBD | Royal · Phantom | Deste (Passive) | ikisi görünmez, sonraki saldırı 3'lü |
| Gobluna | Ranged | 2 | Fate · Siphoner | Bounce Orb | müttefik etrafında heal dairesi |
| Bult | Ranged | 4 | Techno · TBD | Pierce Bolt | ikisine Friend Bot |
| Scy | Melee | 4 | Swordsman · Fracturer | Recycler Claws | ikisine büyük atk speed |
| Wiro | Ranged | 3.5 | Mistral · TBD | Flak Shot (geçici) | ikisine Shield + Skill 2 CD reset |

## Anahtar kararlar ve kurallar (seçme)
- CB Faith Ally: Stage başında aday, Vow kabul etmeli; azaltılmış başlar; %50 Stage Completion'da stat 2× taban; %75'te full heal + CD reset + Double Cast (Ult bir kez). Stage Completion = toplanan PP ÷ boss çağırma bedeli. Double Cast: anlık efekt 0.3 s sonra tekrar; süreli/mod/toggle +%50 süre; charge/kaynak ikiye katlanmaz [GUA §CB].
- CB Skill 2: 12 s Neutralized + Spirit Ally; beden ölürse müttefik ölür; Ult Cleanse Skill 2'yi bitirir (bilinçli risk) [GUA §CB].
- TL Hit Streak: aynı hedefe ardışık PA (Tempo çift = 2); öldürmede 1 s içinde devreder; 3 vuruş bonus, 7 vuruş alan heal (yenilenir, birikmez) [GUA §TL].
- Kart: 52 kart, her atış 3 rastgele kart, her kart ayrı hedef; Deck Preview 3; Pair +%50, Flush alan, Three of a Kind patlama; Ult sonunda tam deste [GUA §Kart].
- Gobluna: Skill 1 ~1 s CD, basılı tutunca otomatik; Skill 2 CD'siz, Green Fire süresiz; Step 2 barı dolunca tüm yananları 1.5 s Stun; Ult ~18 s, ~5 s'de bir blast, blast gönderme %40 maxHP self-heal, Skill 1 ~0.4 s [GUA §Gobluna].
- Bult: bot Revert → ilgili skill iadesi (charge'lı: 1 charge, zamanlayıcı devam); max 10 bot; Friend Bot full HP veya zaten botu olana verilmez [GUA §Bult].
- Scy: her 5. PA Scythe Throw ~2 s; heal daireleri kendine değil, müttefik başına 0.5 s'de 1; Ult hedef 3 s içinde ölürse reset [GUA §Scy].
- Wiro: Gust kaynakları PA +5, Skill 1 +10, Skill 2 adım +10, ışın +7/PA, Boingo +10/15 s; cap 150 (Ult 200); 5 s kazanımsız → birer birer azalır; Gale ≥120 [GUA §Wiro].

## Sayısal değerler
| Kahraman | Değer | Kaynak |
|---|---|---|
| CB | Vow eşikleri %50/%75; Double Cast 0.3 s / +%50 süre; Skill 1 Shield 20 s; Skill 2 12 s | GUA §CB |
| TL | Feature +%30 heal 4 s; streak 3/7; devretme 1 s; Skill 1 2 charge, duvarda 5 s + 1.5 s Stun, duvarsız 3 s Root; Seed 8 yön | GUA §TL |
| Kart | 52 kart (4×13); Pair +%50; Spades −0.25 s S1/S2 CD; Skill 1 3 charge, 4 kart; Skill 2 5 kart klon; Ult +52 altın kart | GUA §Kart |
| Gobluna | Step 2 Stun 1.5 s; Skill 1 ~1 s (Ult ~0.4 s); Ult ~18 s, ~5 s, %40 maxHP | GUA §Gobluna |
| Bult | Skill 1 4 charge, Hostile ~%35 / Bult'a ~%75 hasar azaltma; Skill 2 3 charge; max 10 bot | GUA §Bult |
| Scy | Throw her 5. PA, ~2 s; daire 0.5 s/müttefik; Skill 1 120° dalga; Skill 2 2 charge; Ult 3 s reset penceresi | GUA §Scy |
| Wiro | Gust cap 150/200, Gale 120, decay 5 s; Skill 1 hold 0.3 s; Ult max 6 s, %50 hız | GUA §Wiro |

## Bağımlılıklar
Pixel Points + boss bedeli (CB Stage Completion) → Economy; Cleanse; Label'lar (Witch Coven, Tempo, Siphoner, Phantom); TL Ult kamera çekilmesi (kamera sistemi); Kart Deck Preview HUD.

## Net olmayan / TBD
CB: PA, Faith Ally başlangıç değerleri, Skill 1 hasar eşiği, Ult süre/drain. TL: daire yarıçapı, 7-vuruş süresi, Seed menzil/Stun, Ult süre/menzil. Kart: zorluk, suit süreleri, Poker değerleri, reload, Skill 1 alanı, Ult süre/kart hızı. Gobluna: Feature daire süre/yarıçap, pasif heal oranı, Green Fire hasarı, bar dolum hızları, Ult değerleri. Bult: Class, Final Passive, Hostile/Friend max, Mine kurulma süresi, Range Bot, Stun Bot değerleri, Beam süresi. Scy: çoğu süre + Final Passive. Wiro: Class, PA, Skill süreleri [OV §Open Questions]. Guardian teleport menzil/CD [OV].

## Kod karşılığı
| Kahraman | Durum | Yol |
|---|---|---|
| Gobluna | KISMİ/ÇELİŞKİLİ — kit kodlu (Siphoner pasif, Skill 1 darts CD 1, Skill 2 Green Fire + bar Stun, Ult 18 s mod + blast, Skill 1 0.4 s); Feature **leap** (CD 12) olarak kodlu (GDD: Space ile teleport); Ult "full self-heal" (GDD: blast başına %40) — eski GDD'ye göre | `Heroes/Guardians/Gobluna/*`, `Data/Heroes/Guardians/Gobluna/Abilities/*.asset` |
| CB, TL, Kart, Bult, Scy, Wiro | YOK | — |
