# 07-enemies.md — Regular Enemies

Kaynak: `Documentation/CTIS-GDD/07-enemies.md` (35 satır). Kısaltma: `[ENM]`.

## Amaç ve kapsam
Temel düşman kadrosu (Regular Enemies): 27 zombi tipi, rol, HP ve davranış. Stage'e özel düşmanlar kendi stage dosyalarında [ENM giriş]. Regular Stage'in ve büyük ihtimalle tüm Stage'lerin taban havuzu (VARSAYIM: Themed Stage'lerde de Regular düşman olup olmadığı yazılmamış).

## Anahtar kararlar ve kurallar
- Rail-Spitter Ranged; tüm oyuncu ve engelleri deler [ENM].
- Vanguard kalkanı önden %50 bloklar, kırılınca kalıcı [ENM].
- Phoenix-Ghoul: ölümcül hasarda 2.5 s Fiery Egg; yok edilmezse %100 HP doğar [ENM].
- Fission Spawn: 1→2 (500)→4 (250); her bölünme hasar yarı, atk speed 2× [ENM].
- The Greedy >700 hasarlı tek vuruşu, The Contented <550 hasarlı tek vuruşu tamamen yer [ENM].
- Stalker-Stitch yaklaşma ses ipucu kararsız [ENM].

## Sayısal değerler
| Düşman | Rol | HP | Anahtar değer |
|---|---|---|---|
| The Shambler | Melee | 900 | — |
| The Leaper | Fast Melee | 700 | %20 Slow |
| The Spit Bile | Ranged Area Denier | 550 | yavaşlatan su birikintisi |
| The Grunt | Melee Brawler | 1600 | — |
| Vanguard Vanguardian | Shield-Bearer | 540 + 500 Shield | önden %50 blok |
| The Tri-Archer | Ranged Spread | 640 | 3 ok koni |
| Rail-Spitter | Ranged | 830 | her şeyi deler |
| Void Invoker | Ranged Artillery | 900 | telegraflı meteor |
| Poison Weaver | Ranged DoT | 870 | birikimli Poison |
| Phoenix-Ghoul | Mid-Range AoE | 1030 | 3 ateş topu; Egg 2.5 s |
| Curse-Binder | Ranged Debuffer | 850 | Anti-Heal + Damage Decrease 4 s |
| Heavy Gunner | Ranged Off-Tank | 1260 | sürekli ateş |
| Hyper-Sprinter | Ranged Assassin | 380 | kiting |
| The Ground-Slammer | Vanguard CC | 2300 | 8 s'de bir dikdörtgen şok, 1.5 s Stun |
| Big Bertha | Berserker Tank | 2800 | ilk vuruşta +%100 atk speed 10 s |
| Blood-Hound | Chaser | 920 | yeni hedefe +%60 hız |
| Wyrmling | Cone-Burner | 1320 | nefes aralık/süre TBD |
| Fission Spawn | Splitter | 1500 | → 2×500 → 4×250 |
| Sweeper-Claw | Disrupter | 1650 | 6 s'de bir / hedef değişince koni Stun |
| Stalker-Stitch | Stealth Assassin | 750 | görünme yarıçapı TBD |
| Bile-Vomiter | Corrosive Support | 950 | birikinti 5 s |
| Juggernaut Blender | Scaling AoE | 1310 | üstel artan hasar, cap TBD |
| Alarm-Bringer | Shield Catalyst | 1100 | 15 s'de bir: kendine 450, çevreye 250 Shield |
| The Screamer | Aggro Buffer | 560 | çevreye +%30 hız + Slow bağışıklığı 4 s (aralık TBD) |
| The Greedy | Blocking Tank | 2100 | >700 tek vuruşu yer |
| The Contented | Blocking Tank | 2750 | <550 tek vuruşu yer |
| Pegasus | Transporter | 1390 | 3 düşman taşır, bırakınca hız |

## Bağımlılıklar
Status sistemi (Slow, Poison, Anti-Heal, Damage Decrease, Stun); Shield/IDamageModifier; SpawnDirector encounter'ları; Stun Safety Rule.

## Net olmayan / TBD
Wyrmling nefes süre/aralık, Stalker-Stitch yarıçap ve ses, Screamer aralık, Juggernaut cap [OV §Open Questions]; hasar, hız, menzil değerleri yok (kod kendi varsayılanlarını kullanıyor). Hangi düşmanın "elite" olduğu tanımlı değil (Sphinx dışında).

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| 26/27 düşman (EnemyData + prefab + davranış) | VAR — HP'ler GDD ile birebir | `Data/Enemies/Roster/`, `Data/Enemies/Void/ED_VoidInvoker.asset`, `Prefabs/Enemies/Roster/`, `Scripts/Enemies/Roster/` |
| Pegasus | YOK | — |
| Davranış bileşenleri (FrontalShieldBlocker, RebirthEgg, FissionOnDeath, DamageBandBlocker, SirenShieldOnHit, SpinUpAura, StealthUntilClose, PeriodicGroundSlam, EnrageOnHit, ChaseFrenzy, AllyBuffShriek, KitingBehaviour) | VAR | `Scripts/Enemies/Roster/`, `Scripts/Enemies/Spawning/FissionOnDeath.cs` |
| Uygulama notları / sadeleştirmeler | VAR | `Assets/_Project/Docs/EnemyRoster_Implementation.md` |
