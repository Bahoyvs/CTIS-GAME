# 03-hero-system.md — Hero System

Kaynak: `Documentation/CTIS-GDD/03-hero-system.md` (70 satır). Kısaltma: `[HS § bölüm]`.

## Amaç ve kapsam
Tüm kahramanların ortak kit şablonunu tanımlar: 4 Hero Type, Primary Attack, Roll, tipe özel Feature, Passive, Final Passive, Skill 1/2 (+mini-passive), Ultimate (Stealable bayrağı). Cleanse araçlarını ve fedakârlık (Final Passive) rework yönünü kaydeder; roster index'ini verir (29 kahraman).

## Anahtar kararlar ve kurallar
- 4 tip: Barrier (tank, sarı), Gladiator (DPS, kırmızı), Commander (kontrol, mavi), Guardian (destek, yeşil) — renkler Figma'dan [HS §Hero Types].
- Hero Type ≠ Label [HS §Hero Types].
- Primary Attack = Sol tık. Barrier/Commander/Guardian evrensel havuzdan arketip kullanır; Gladiator'ların kendine özgü PA'sı vardır. İstisna: Zga (Barrier), Kart (Guardian) — PA'ları Passive'den gelir [HS §Primary Attack].
- Roll = Shift, herkes, 1 charge, 8 s CD (Commander 5 s) [HS §Roll].
- Feature: Gladiator → benzersiz PA + Stage upgrade'leri; Commander → Roll modifikasyonu; Barrier → sağ tık Block; Guardian → müttefike teleport (Space) + kahramana özel efekt [HS §Feature].
- Space şimdilik yalnızca Guardian'larda [HS §Feature].
- Block: anlık parry (pencere TBD), 1.5 s CD, başarılıda yarıya; sağ tık Block sadece Barrier; diğerleri kitlerinde Block efekti taşıyabilir [HS §Feature].
- Her Ultimate Stealable / Non-Stealable bayraklı [HS §Ultimate].
- Final Passive: kahraman kendini feda edince aktive olur; henüz hiçbir kahramanda kesin değil [HS §Final Passive].
- Rework yönü: feda edilen oyuncu oyunda kalır; kalan takıma pasif bırakır + yukarıdan (Hela/Marvel Rivals referansı) kullanılan 1 skill + 1 ult-benzeri sınırlı aktif kit [HS §Final Passive — Direction].

## Sayısal değerler
| Değer | Miktar | Kaynak |
|---|---|---|
| Roll | 1 charge, 8 s / Commander 5 s | HS §Roll |
| Block CD | 1.5 s (başarılıda ×0.5) | HS §Feature |
| Roster | Gladiator 8, Barrier 8, Commander 6, Guardian 7 = 29 | HS §Roster |

## Bağımlılıklar
`03-1-primary-attacks.md`, roster dosyaları, `04-labels.md`, Family boss (Stealable), Final Stage (`01-stages.md`).

## Net olmayan / TBD
Block parry penceresi; Guardian teleport menzili ve CD'si [OV §Open Questions]; Final Passive'lerin çoğu "in development" veya TBD; Stealable/Non-Stealable bayrakları hiçbir kahraman için **atanmamış** (roster dosyalarında yok).

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| 4 rol | KISMİ (enum Tank/DPS/Controller/Support) | `Data/HeroStatsData.cs:9` |
| Kit slotları (Skill1/2/Ult/Feature) + cooldown/charge | VAR | `Core/Abilities/AbilityController.cs`, `AbilityEnums.cs` |
| Primary Attack (composed + bespoke) | VAR | `Heroes/Base/ComposedBasicAttackBehaviour.cs`, `IBasicAttackBehaviour.cs` |
| Roll | KISMİ (CD yok, charge yok) | `Heroes/Base/HeroController.cs:324` |
| Commander Roll modifikasyonu | VAR (arayüz) | `Heroes/Base/IRollBehaviour.cs`, `BahadirRollController.cs` |
| Barrier Block | YOK | — |
| Guardian teleport (Space) | ÇELİŞKİLİ (Gobluna Feature "Leap", Space yok) | `Heroes/Guardians/Gobluna/GoblunaFeatureRuntime.cs` |
| Passive / Final Passive altyapısı | VAR | `Core/Abilities/PassiveController.cs`, `BahadirFinalPassiveRuntime.cs` |
| Final rework "yukarıdan aktif kit" | KISMİ (Spirit vision + tek Spirit ability) | `Finale/SpiritVisionController.cs`, `SpiritAbilityController.cs` |
| Stealable bayrağı | YOK | — |
