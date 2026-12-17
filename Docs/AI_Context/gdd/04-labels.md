# 04-labels.md — Labels (Origin & Class)

Kaynak: `Documentation/CTIS-GDD/04-labels.md` (142 satır). Kısaltma: `[LAB § bölüm]`.

## Amaç ve kapsam
Hero Type'tan bağımsız sinerji sistemi. Her kahramanın 2–3 Label'ı vardır (1 Origin + 1 Class + opsiyonel 3.); takımda ≥2 kahraman aynı Label'ı paylaşırsa buff alırlar. Kahraman→Label haritası (29 satır), 13 Origin (Mistral dahil) ve 10 Class tanımı [LAB §Core Rules, §Map].

## Anahtar kararlar ve kurallar
- Tek sahipli Label çalışmaz [LAB §Core Rules].
- Tier `a/b/c` = 2/3/4 sahip [LAB §Core Rules].
- Aynı kahraman bir takımda iki kez seçilemez [LAB §Core Rules].
- HUD: halkalar karakter üstünde [LAB §Core Rules].
- Royal Label Knight'ları AP'nin Knight'larından görsel olarak ayrı olmalı [LAB §Royal].
- Fate: her Fate kahramanı oyun başında bağımsız Blessed/Cursed olur [LAB §Fate].
- Executioner: execute = skill tanımlı koşulla öldürme; sıradan öldürme değil [LAB §Executioner].
- Catalyst puanı yalnızca kendi skill'lerinin müttefike/kendine hasarından [LAB §Catalyst].

## Sayısal değerler
| Label | Sahipler | Etki (2/3/4) | Kaynak |
|---|---|---|---|
| Witch (O) | CB, Ug | Coven Queen HP x/2x/3x; blast 7/5/3 s | LAB §Witch |
| Ancient (O) | CB, AP, Drago, Locada | CC direnci %15/20/30; Stage'de ilk <%30 HP'de Shield | LAB §Ancient |
| Royal (O) | AP, Ironworks, Kart | 1/2/3 Knight | LAB §Royal |
| Forsaken (O) | Erdem, Bay | müttefik ölünce hasar/hız/Life Steal (süre TBD) | LAB §Forsaken |
| Techno (O) | Bahadır, Barış, Ironworks, Horo, Bult | 12/6/3 s'de "en tehlikeli düşman" verisi; PP cap 3× | LAB §Techno |
| Fate (O) | Zga, Kerem, Gobluna | Blessed: menzil TBD, CDR %10/20/35; Cursed: hız TBD, Life Steal %5/7/10, 5+ Stun'da 2 s görünmez | LAB §Fate |
| Ronin (O) | Yeliz, Bay | yalnız savaşınca hasar + Life Steal (değer TBD) | LAB §Ronin |
| Ebonwood (O) | OK, TL | daire etkileri menzili %15/30 | LAB §Ebonwood |
| CTIS (O) | Erdem, Kerem, Bahadır, Barış | Ult kullanınca diğer CTIS'lere %30/50/100 Ult CDR + hız | LAB §CTIS |
| Swordsman (O) | Mui, Scha, Shi, Güno, Scy | her TBD m'de armor pen (max %15/20/30) + Life Steal (max %10/15/25) | LAB §Swordsman |
| Etherborn (O) | Sta, Güno, Qiwaci | daire x/2x/3x, düşman projectile −%30; Ult'ta y/2y/3y hasar | LAB §Etherborn |
| Anomaly (O) | Elastikya, Anaporta (geçici) | TBD | LAB §Anomaly |
| Mistral (O) | Wiro, Ug, Mui | TBD | LAB §Mistral |
| Enchanter (C) | Kerem, Bahadır, Sta | skill başına +%4/6/10, max 5/7/12 stack | LAB §Enchanter |
| Catalyst (C) | Erdem, CB | bar 400/300/150 → şok dalgası + Slow | LAB §Catalyst |
| Captain (C) | OK, Ug, Güno | aura: 5 s'de %3/5/10 DR + 3/5/10 s Ult CDR | LAB §Captain |
| Warrior (C) | Yeliz, Drago, Horo, Locada | bar 1000/850/500; boşalma 4/6/10 s | LAB §Warrior |
| Executioner (C) | Bay, Shi | execute → heal + 3/5/15 s CDR | LAB §Executioner |
| Tempo (C) | AP, TL | her 4./3./2. PA çift + hız | LAB §Tempo |
| Engineer (C) | Barış, Ironworks | deployment/trace süresi +%35/50/75 | LAB §Engineer |
| Phantom (C) | Mui, Kart | görünmezlikten çıkınca hız + 2/3/4 s %60/70/85 dodge; ilk saldırı +%15 | LAB §Phantom |
| Fracturer (C) | Zga, Scha, Scy, Qiwaci, Elastikya | düşmanı yer değiştirince mesafeyle ölçekli HP | LAB §Fracturer |
| Siphoner (C) | Gobluna | heal'in %50/65'i en yakın düşmana hasar (tek sahip → pasif) | LAB §Siphoner |

## Bağımlılıklar
Tüm roster; HUD halka gösterimi; Pixel Points (Techno); Stage başlangıcı tetikleri (Witch, Ancient, Swordsman); Knight görselleri (AP).

## Net olmayan / TBD
Anomaly ve Mistral etkisi; Bult/Anaporta/Wiro Class'ı; Forsaken süresi; Ronin değerleri ve "yalnız savaşma" tanımı; Swordsman mesafe; Etherborn x/y; Coven Queen x; Enchanter reset süresi; Executioner/Phantom CD'leri; "most dangerous enemy" seçimi; armor/armor pen tanımı; "traces" tanımı [OV §Open Questions]. Not: "Siphoner — tek sahip" olduğundan şu an etkisiz; ancak tier'ı sadece 2 değer (50/65) veriyor.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Label sistemi | YOK (grep `Label/Origin` = yalnız UI fill yorumları) | — |
| Siphoner benzeri pasif (Gobluna'ya özel) | KISMİ (kahraman pasifi olarak, Label değil) | `Heroes/Guardians/Gobluna/GoblunaHeroController.cs` |
| Enchanter stack mantığı | YOK — VARSAYIM: Kerem yorumunda "label bonuses" geçiyor ama uygulama yok | `KeremBasicAttackController.cs` özet |
