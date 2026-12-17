# 01-stage-regular.md — Stage 1 Regular + Wall Weaver

Kaynak: `Documentation/CTIS-GDD/01-stage-regular.md` (53 satır). Kısaltma: `[REG § bölüm]`.

## Amaç ve kapsam
Her run'ın ilk Stage'i. Düşman havuzu Regular Enemies (`07-enemies.md`). Dokümanın asıl içeriği Stage'in tek (şimdilik) boss'u **Wall Weaver**: toprak manipülasyonu, takımı duvarlarla bölme, hareketi cezalandırma ve izole/Stun'lı hedefi infaz etme üzerine bir boss [REG §Core Mechanics]. Ödülü The Monolith Shard.

## Anahtar kararlar ve kurallar
- Wall Weaver şu an Regular Stage'in tek boss'u, sonra yenileri eklenebilir [REG §Stage Boss].
- Denge notu: skill'ler Stun zinciri yaparsa cooldown ve kısa Stun süreleriyle dengelenir [REG §Core Mechanics].
- Concentric Spikes her cast'te farklı oyuncuyu hedefler (canlı az ise tekrar olabilir) [REG §Concentric Spikes].
- Focal Fire kayaları projectile'dır, **Block** edilebilir [REG §Focal Fire].
- Monolith Conjure duvarları oyuncuları birbirinden ayıracak şekilde konur [REG §Monolith Conjure].
- Demolition yalnızca Monolith duvarları aktifken [REG §Demolition].
- Siphon Bulwark kalan FP'si boss'a kalıcı Shield'e dönüşür [REG §Siphon Bulwark].

## Sistemler ve sayısal değerler
| Yetenek | Değerler | Kaynak |
|---|---|---|
| Tectonic Slam (Basic) | orta AoE, 0.25 s Micro-Stun | REG §Basic Attack |
| Seismic Expanse | 180° ön yay, sonsuz menzil, duvardan geçer, orta hasar, 1.5 s Stun | REG §Seismic Expanse |
| Concentric Spikes | 3 cast; ana spike ağır hasar+Stun; 1 s sonra 4 halka; üzerinde yürüme sürekli hasar + ağır Slow (merkeze yakın daha fazla) | REG §Concentric Spikes |
| Focal Fire | 4 paralel hat; vurulan 3 s Stun + 3 artillery kaya (yıkıcı AoE) | REG §Focal Fire |
| Monolith Conjure | 3 geçilmez taş duvar | REG §Monolith Conjure |
| Demolition | duvara durdurulamaz dash; yakın: büyük Crush + Knockback; yol: düşük hasar + Knockback | REG §Demolition |
| Siphon Bulwark | 4 s, FP barlı, oyuncu projectile'larını yutar | REG §Siphon Bulwark |
| Ödül: Monolith Shard | Knockback hasarı −%25, mesafe −%15, Knockback'te küçük Shield | REG §Boss Reward |

## Bağımlılıklar
`07-enemies.md`, Global Combat Rules (Stun Safety, Stagger) [OV], Block (Barrier) [`03-hero-system.md`], FP tanımı [OV §Glossary].

## Net olmayan / TBD
Boss HP, hasar değerleri, cast sırası/cooldown'ları, arena boyutu yok. "Kısa süre" kalan spike'lar ve Concentric gecikmesi sayısız.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Regular düşman havuzu | VAR (26/27) | `Data/Enemies/Roster`, `Enc_Sec1.asset` |
| Wall Weaver | YOK | `Scripts/Bosses/` boş |
| Monolith Shard ödülü / Boss Reward sistemi | YOK | — |
| FP barı | YOK | — |
