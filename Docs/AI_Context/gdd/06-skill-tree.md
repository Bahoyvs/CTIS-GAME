# 06-skill-tree.md — Skill Tree (Leveling)

Kaynak: `Documentation/CTIS-GDD/06-skill-tree.md` (21 satır). Kısaltma: `[SKT § bölüm]`.

## Amaç ve kapsam
Maç içi seviye atlama ve her seviyede elmas (diamond) şekilli ağaçtan seçim yapma konsepti. Yapı üzerinde uzlaşıldı, node'lar tasarlanmadı [SKT giriş]. Run içi ilerlemenin tek kaynağı; run'lar arası kalıcı ilerleme tanımlanmamış.

## Anahtar kararlar ve kurallar
- Maç içinde XP → seviye; her seviyede bir seçim; run başına ~20 seviye [SKT §Leveling].
- 4 kenar: Barrier (Tank), Gladiator (Damage), Commander (Control), Guardian (Support) [SKT §Structure].
- Border node: iki kenarın birleştiği hibrit node'lar (elmas şeklinin nedeni) [SKT §Structure].
- Herkes merkezden başlar; yalnızca sahip olunan node'a komşu node açılabilir; dıştaki node'lar daha güçlü [SKT §Structure].
- Kendi Hero Type kenarındaki ilk node açık başlar [SKT §Structure].
- Cross-pick serbest ve bedava [SKT §Structure].
- Her uç Capstone: güçlü, mekanik değiştiren node [SKT §Structure].

## Sayısal değerler
| Değer | Miktar | Kaynak |
|---|---|---|
| Seviye / run | ~20 | SKT §Leveling |
| Kenar | 4 + Border + 4 Capstone | SKT §Structure |

## Bağımlılıklar
XP kaynakları (tanımsız), UI (savaş ortasında seçim), stat sistemi.

## Net olmayan / TBD
XP kaynakları; node listesi; savaş ortasında seçimin nasıl yapılacağı; Quick Pick önerisi (seviye atlayınca 3 kart, tuşla seç — ilk playtest sonrası) [OV §Open Questions].

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Node veri şeması (önkoşul, maliyet, stat modifier) | KISMİ | `Data/SkillNodeData.cs` |
| Stat/modifier sistemi | VAR | `Data/StatSystem.cs`, `Heroes/Base/HeroStatController.cs` |
| XP, seviye, elmas ağaç, UI | YOK (yalnızca `NetworkGameManager.cs:189` yorumunda hook) | — |
