# 01-stage-desert.md — Themed Stage: Desert

Kaynak: `Documentation/CTIS-GDD/01-stage-desert.md` (49 satır). Kısaltma: `[DES § bölüm]`.

## Amaç ve kapsam
Kuma gömülmüş çöl karakolu C Binası [DES §Setting]. 8 stage'e özel düşman, Sinking Sands, Sandstorm, Mirage Traps ve stage'in core bar'ı **Sunburn Bar**. Boss/ödül tasarlanmadı.

## Anahtar kararlar ve kurallar
- Bandit çaldıktan sonra 5 s görünür + parlayan loot işareti; ölmezse item kalıcı kaybolur [DES §Enemies].
- Highwayman'a vurdukça Pixel Points orantılı geri gelir; öldürünce hepsi [DES §Enemies].
- Desert Worm yüzeye çıkana kadar hedeflenemez [DES §Enemies].
- Sinking Sands'te batan oyuncu Stun'lıdır; Space mash Guardian teleport'unu tetiklemez [DES §Sinking Sands].
- Swallowed süresi Sunburn'ü etkilemez [DES §Sinking Sands].
- Sandstorm sırasında item kullanılamaz [DES §Sandstorms].
- Sunburn heal ile veya zamanla geçer [DES §Sunburn Bar].

## Sayısal değerler
| Birim | HP | Değerler | Kaynak |
|---|---|---|---|
| Bandit | 900 | skill ile vurulana dek görünmez; 5 s pencere | DES §Enemies |
| Highwayman | 1300 | çalınan PP miktarı TBD | DES §Enemies |
| Sphinx (Elite) | 1900 | 1–2 s hortum (yenilmez), TBD s'de bir | DES §Enemies |
| Scarab | 1200 | Scarab Poison süre ekler; ölümde 4 × 80 HP Tiny Scarab | DES §Enemies |
| Scorpion | 300 | her Basic çift vuruş | DES §Enemies |
| Mummy | 700 | sinek: ses bozma + DoT, birikir | DES §Enemies |
| Desert Worm | 2600 | Sinking Sands/Sandstorm'dan çıkar | DES §Enemies |
| Prophet | 550 | en yüksek HP'li 4 düşmana iyileştiren tünel (aralık/süre TBD) | DES §Enemies |
| Sinking Sands | — | Bel → Boyun (Space mash) → Yutulma 3 s, kritik düşük HP ile çıkış | DES §Sinking Sands |
| Sandstorm | — | 2 kez/stage, 30–45 s; görüş/hız düşer, item yok, CC uzar, daha çok Bandit | DES §Sandstorms |
| Sunburn Bar | — | skill kullanımıyla dolar; 10 s skill'siz → azalır; dolu: bulanık görüş, alınan hasar "önemli ölçüde" artar | DES §Sunburn Bar |

## Bağımlılıklar
Item sistemi (Bandit çalar, Sandstorm kilitler) [`05-items.md`]; Pixel Points [OV]; Guardian Feature (Space) [`03-hero-system.md`]; Stun Safety istisnası [OV].

## Net olmayan / TBD
Highwayman PP miktarı, Sphinx/Prophet aralıkları [OV §Open Questions]; Sunburn dolum hızı ve hasar çarpanı sayısız; Mash eşikleri; Sinking Sands "çok yavaş hareket" eşiği; boss + ödül.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Desert düşmanları | YOK | `Scripts/Enemies/Desert/` boş |
| Sandstorm bayrağı (Bandit ağırlığı) | KISMİ | `SpawnSystemTypes.cs:33` |
| Sunburn hasar artışı | KISMİ (sadece altyapı: hasar çarpanı pipeline'ı yorumlarda Sunburn'ü örnek veriyor; Sunburn Bar kodu YOK) | `Core/Combat/IDamageModifier.cs:5`, `Core/StatusEffects/GenericStatusEffect.cs:10` |
| Sinking Sands / Mirage | YOK | — |
