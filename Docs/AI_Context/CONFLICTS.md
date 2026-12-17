# CONFLICTS — GDD ile kod/diğer kaynaklar arasındaki farklar

## Kural (Bahadır, 2026-12-17)
- **Güncel GDD (`Documentation/CTIS-GDD/`) her zaman esastır.** Kod, README, `Finale_Mimari_Review.md` (FMR) ya da başka bir kaynak GDD'den farklıysa GDD'ye uyarlanır. Uyarlama, o kısım implement edilirken yapılır.
- **Eski GDD** (`Project_C-Building_GDD_SOURCE.md`, `Documentation/GDD/**`) **yok sayılır.** Eski GDD ↔ yeni GDD satırları bu dosyadan çıkarıldı. Atlanan numaralar onlardı; ID'ler başka dosyalardaki referanslar bozulmasın diye korundu.
- GDD'de TBD olan değerler çelişki değildir. İlgili kısım eklenirken doldurulur.

Önem: 🔴 kod/mimariyi etkiler · 🟠 içerik/denge · 🟢 isim/kozmetik

## A. Kod/FMR ↔ GDD (GDD esas → kod uyarlanacak)
| # | Konu | GDD (esas) | Kod / diğer kaynak | Ne yapılacak |
|---|---|---|---|---|
| C-01 🔴 | Defender oylamasında eşitlik | En **yüksek** anlık HP'li oyuncu Defender olur [`01-stages.md:44`] | `Finale/VotingManager.cs:13,134` en **düşük** HP'yi seçiyor (FMR §6 madde 4) | Final implement edilirken kod GDD'ye çevrilir |
| C-02 🔴 | Defender'ın rolü | Portal Core'da dalgalara karşı bombayı korur, ölebilir [`01-stages.md:47`] | Kod + FMR: Defender HP'siz bir Spirit, üst kamera + tek yetenek | Final implement edilirken kod GDD'ye çevrilir |
| C-03 🔴 | Defender ölürse | Early Collapse: koridordaki Runner'lar da ölür, sonuç yine galibiyet [`01-stages.md:57-58`] | FMR §6.5: tüm Runner'lar ölürse Game Over | Final implement edilirken kod GDD'ye çevrilir |
| C-04 🔴 | Escape geometrisi | "Final corridor of obstacles and hazards" → extraction [`01-stages.md:48`] | Kod: kat 0 Bodrum → kat 4 Çatı, kat başına Convergence Zone (`Finale/FinaleTypes.cs`) | Final implement edilirken kod GDD'ye çevrilir |
| C-06 🟢 | Oyuncu sayısı | 4 oyuncu, 3 Runner [`00-overview.md:8`, `01-stages.md`] | Kod 2–4 oyuncu, Runner = N−1 (`NetworkGameManager.cs:21,25`) | Çelişmez: kod 4 oyuncuyu destekliyor; not olarak duruyor |
| C-07 🟠 | Themed Stage'in açıklanma zamanı | Kahraman seçiminden **önce** [`01-stages.md §Stage Selection`] | Biyom GameScene'de, lobiden **sonra** seçiliyor (`EnvironmentManager.OnNetworkSpawn`) | Seçim lobiye taşınır |
| C-08 🟢 | Terim | Stage | Kod: Section (`SectionManager`, `Enc_Sec1..4`) | Sözlükteki eşleme yeterli |
| C-09 🟢 | Stage 1'in adı | Regular Stage | Kod: "Intact C-Building" | Sözlükteki eşleme yeterli |
| C-13 🔴 | Roll cooldown | 1 charge, 8 s (Commander 5 s) [`00-overview.md:25`] | `HeroController.PerformRoll`'da CD yok | Kod GDD'ye çevrilir |
| C-14 🟠 | Bahadır Skill 2 | 4 charge [`03-4`] | `Ability_Bahadir_Skill2.asset`: maxCharges 2 | Asset GDD'ye çevrilir |
| C-15 🟠 | Bahadır Ultimate hedefi | Spawn zone **veya Stage Boss** [`03-4`] | Yalnız spawn node | Boss eklenince |
| C-16 🟢 | Bahadır "Bugged" | Bugged [`03-4`; changelog 10-23] | `Fx_Glitch`, `Fx_ApplyGlitch_Enemies` | Glitch Form ile karışmasın diye asset adları "Bugged" yapılabilir |
| C-18 🔴 | Guardian Feature | Space ile müttefike teleport [`03-hero-system.md §Feature`] | Gobluna: "Leap & Heal Aura", CD 12 s, Space tuşu yok | Kod GDD'ye çevrilir |
| C-19 🟠 | Gobluna Ultimate heal | Blast başına %40 maxHP self-heal [`03-5`] | "Full self-heal" | Asset/kod GDD'ye çevrilir |
| C-20 🟠 | AP Royalty Points | TBD bir eşikten sonra azalan getiri [`03-2`] | "UNCAPPED" | Eşik GDD'de belirlenince |
| C-34 🔴 | Item modeli | Aktif, tek kullanımlık efekt, 1/2/3 tuşları [`05-items.md`] | `ItemData`: pasif stat modifier listesi | Item'lar implement edilirken şema GDD'ye göre yeniden yazılır |
| C-46 🟠 | Vending bedeli | GDD'de değer yok (TBD) | Kodda 100 PP (geçici); drop 5–15 PP | Değer belli olunca |
| C-47 🟢 | Void Invoker'ın yeri | Regular düşman [`07-enemies.md`] | `Data/Enemies/Void/`, `Prefabs/Enemies/Void/` | Klasör taşınabilir |
| C-48 🟠 | Rol modeli | Gladiator / Barrier / Commander / Guardian [`03-hero-system.md`] | `HeroRole` enum'u: Tank / DPS / Controller / Support (`Data/HeroStatsData.cs:9`) | Onaylandı (2026-12-17); enum Barrier/Gladiator/Commander/Guardian olarak değiştirildi (int değerleri korundu) |

## B. README ↔ gerçek
| # | Konu | README | Gerçek | Ne yapılacak |
|---|---|---|---|---|
| C-11 🟢 | Kahraman sayısı | 25 | GDD'de belgelenmiş roster 29 [`00-overview.md:51`]. Tasarımı bitmeyen kahramanlar GDD'ye sonra eklenecek | README güncellenir |
| C-43 🔴 | Ağ | Relay/Lobby | Direkt IP, port 7777 | README düzeltilir |
| C-44 🟢 | Geliştirme durumu | GDD: "development not started" | ~17k satır kod, 2 oynanabilir kahraman | GDD metni güncellenebilir |
| C-45 🟢 | GDD yolu | `Documentation/GDD/` | `Documentation/CTIS-GDD/` | README güncellenir |

## C. GDD'nin kendi içindeki tutarsızlıklar (GDD sahibine not)
| # | Konu | Yer A | Yer B |
|---|---|---|---|
| C-10 🟠 | Çok katlı harita | Changelog 10-23: "jumping between floors no longer exists" | Open Questions: "Do stages have multiple floors?". 🔒 kat sistemi sabit |
| C-27 🟠 | Ug Final Passive | `03-3 Ug`: çift zıplama | Aynı dosya + changelog: zıplama kaldırıldı |
| C-29 🟢 | Origin sayısı | `00-overview §Index`: 12 | `04-labels.md`: 13 (Mistral 10-29'da eklendi) |
| C-30 🟢 | Siphoner tier | Tier kuralı: a/b/c (2/3/4) | Siphoner yalnız iki değer veriyor (%50/%65) |

## Öne çıkanlar
- **Final (C-01…C-04):** GDD esas. Final en son yapılacak; mevcut `Scripts/Finale/*` o zaman GDD'ye çevrilir.
- **Yakın vadede kodu etkileyenler:** C-13 Roll CD, C-18 Guardian teleport, C-48 rol enum'u, C-14 ve C-19 asset değerleri.
