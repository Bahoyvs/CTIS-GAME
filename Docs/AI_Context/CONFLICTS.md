# CONFLICTS — Dokümanlar (ve kod) arası tutarsızlıklar

_Kısaltmalar: **NEW** = `Documentation/CTIS-GDD/*` (güncel, Ekim 2026) · **OLD** = `Documentation/Project_C-Building_GDD_SOURCE.md` ≡ `Documentation/GDD/**` (Temmuz 2026) · **FMR** = `Documentation/Finale_Mimari_Review.md` (2026-07-15) · **CODE** = `Assets/_Project/...`. Önerilen çözümlerin hepsi **ÖNERİ**dir; karar kullanıcıya aittir._

Önem: 🔴 kod/mimariyi etkiler · 🟠 içerik/denge · 🟢 isim/kozmetik

## A. Final bölüm ve run çatısı
| # | Konu | A değeri | B değeri | Önerilen çözüm |
|---|---|---|---|---|
| C-01 🔴 | Defender oylaması eşitliği | NEW `01-stages.md §Phase 1`: **en yüksek** HP'li Defender olur | FMR §6.4 + CODE `Finale/VotingManager.cs`: **en düşük** HP'li, kalan eşitlik rastgele | FMR kararı bilinçli bir revizyon (Runner'a sağlıklı oyuncu kalsın). Kullanıcı onaylarsa NEW güncellenmeli. AÇIK_SORU. |
| C-02 🔴 | Defender'ın rolü | NEW: Portal Core'da dalgalara karşı bombayı korur, ölebilir (Early Collapse) | FMR §6.1 + CODE: Defender = HP'siz **Spirit**, yukarıdan görüş + tek yetenek; beden ölse de devam | Bu iki tasarım birbirini dışlıyor; Final'in tek kaynağına karar verilmeli. AÇIK_SORU. |
| C-03 🔴 | Kaybetme koşulu | NEW `§Phase 3 B`: Defender düşerse yine **galibiyet** (koridordaki Runner'lar ölür) | FMR §6.5: tüm Runner'lar ölürse **anında Game Over**; FMR §6.7 Escape Timer 300–600 s, bitince kayıp | Karar C-02'ye bağlı. |
| C-04 🔴 | Escape geometrisi | NEW: "final corridor of obstacles" → extraction | FMR §3 + CODE `FinaleTypes.cs`: kat 0 Bodrum → kat 4 Çatı, kat başına Convergence Zone | Level tasarımını doğrudan etkiler (LEVEL_INPUTS). AÇIK_SORU. |
| C-05 🟠 | Fedakârlık / Final Passive | OLD §2: Section 4'te bir kahraman Final Passive ile **kendini öldürüp** yolu açar | NEW `03-hero-system.md §Final Passive — Direction`: feda edilen oyunda kalır (yukarıdan kit); NEW `01-stages` notu: Defender ile ilişkisi açık | NEW kazanır (ÖNERİ). Defender = feda edilen kahraman olursa C-02 ile birleşir. |
| C-06 🔴 | Oyuncu sayısı | NEW: "4-player co-op", "3 Runners" | CODE `NetworkGameManager.cs:21,25` + FMR §6.3: min 2 / max 4, Runner = N−1 | GDD'ye "2–4 oyuncu, N−1 Runner" eklenmeli (ÖNERİ). |
| C-07 🟠 | Themed Stage'in açıklanma zamanı | NEW `01-stages §Stage Selection`: **kahraman seçiminden önce** | CODE `EnvironmentManager.OnNetworkSpawn` → `ServerRollBiomes()` GameScene'de, lobiden **sonra** | Roll'u lobiye taşımak (ÖNERİ). |
| C-08 🟢 | Terim: Section vs Stage | NEW: Stage (2026-10-22'den beri) | CODE/README/FMR: Section (`SectionManager`, `Enc_Sec1..4`) | Kodda yeniden adlandırma pahalı; sözlükte eşleme yeterli (ÖNERİ). |
| C-09 🟢 | Stage 1 adı | NEW: Regular Stage | CODE: "Intact C-Building" | Sözlük eşlemesi. |
| C-10 🟠 | Çok katlı harita | NEW `03-3 Ug` + changelog 10-23: "jumping between floors no longer exists"; Open Questions: "Do stages have multiple floors?" | CODE/🔒: GameScene'de Bodrum/Zemin/Kat_1/Kat_2/Yangın + 22 `FloorTransitionZone`; NEW Frozen Falling Icicles "lower floors" | 🔒 Kat sistemi sabit kabul ediliyor → GDD açık sorusu "evet, katlar var, geçiş FloorTransitionZone ile" diye kapatılabilir (ÖNERİ). |

## B. Kahraman ve sistemler
| # | Konu | A değeri | B değeri | Önerilen çözüm |
|---|---|---|---|---|
| C-11 🟠 | Kahraman sayısı | README + OLD: **25** | NEW §Index: **29** (changelog 10-23: 28, Wiro ile 29) | NEW kazanır; README güncellenmeli. |
| C-12 🟠 | Roster değişimi | OLD: Echo, Eub var; "Etherborn Swordsman", "Etherborn Enchanter (Spark)" | NEW: Echo/Eub yok; Güno (= Etherborn Swordsman kiti), Sta (= Spark kiti); yeni: Qiwaci, Elastikya, Anaporta, Locada, Scy, Wiro | NEW kazanır. Echo/Eub'un kesin çıkarıldığı teyit edilmeli (AÇIK_SORU). |
| C-13 🔴 | Roll cooldown | NEW: 8 s / Commander 5 s (changelog'daki ~25 s/~10 s girişi aynı gün geçersizleşti) | CODE `HeroController.PerformRoll`: CD yok; Bahadır Feature CD 14 s + 4 s kanal (`Ability_Bahadir_Feature.asset`) | Koda Roll CD eklenmeli; Commander Feature'ı Roll'a bağlanmalı. |
| C-14 🟠 | Bahadır Skill 2 | NEW: 4 charge, CDR 2 s | OLD: CDR 1 s, ekstra charge; CODE: maxCharges **2**, CDR 2 s | Asset 4 charge'a çekilmeli. |
| C-15 🟠 | Bahadır Ultimate | NEW: spawn zone **veya Stage Boss** (Hacked) | OLD + CODE: yalnız spawn alanı | Boss sistemi gelince eklenmeli. |
| C-16 🟢 | Bahadır Bugged | NEW: "Bugged" | CODE: `Fx_Glitch`, `Fx_ApplyGlitch_Enemies` | Glitch Form ile karışmaması için yeniden adlandırma (ÖNERİ). |
| C-17 🟠 | Bahadır zorluk / pasif | NEW: 4/5; pasif = Spyware dönüşü veya müttefik yakınlığı | OLD: 3.5/5; "5 s skill atmazsan" | NEW kazanır (kod zaten Spyware/yakınlık). |
| C-18 🔴 | Guardian Feature | NEW: Space ile müttefike **teleport** | OLD: "Jumps to an ally"; CODE Gobluna: "Leap & Heal Aura", CD 12 s, Space yok | Gobluna Feature teleport + Space'e taşınmalı. |
| C-19 🟠 | Gobluna Ultimate heal | NEW: blast **gönderme** başına %40 maxHP self-heal | OLD + CODE: "full self-heal" (`Ability_Gobluna_Ult` açıklaması) | NEW değerine uyarlanmalı. |
| C-20 🟠 | AP Royalty Points | NEW: TBD eşikten sonra **azalan getiri** | OLD: "infinitely"; CODE: "UNCAPPED" (`APBasicAttackController` özeti) | Azalan getiri eğrisi eklenmeli (eşik AÇIK_SORU). |
| C-21 🟠 | Mui Momentum | NEW: 2 s, Swordsman+Mistral / Phantom | OLD: 3 s, Swordsman / Executioner-Elusive | NEW. |
| C-22 🟠 | Horo kopya limiti | NEW: max 4 | OLD: max 5 | NEW. |
| C-23 🟠 | CB Skill 2 / Skill 1 | NEW: 12 s; Skill 1 kaybı "TBD hasar verince" geri | OLD: 20 s; "5 düşman öldürünce" | NEW. |
| C-24 🟠 | Güno Meditation | NEW: 4 s | OLD: 7 s | NEW. |
| C-25 🟠 | Ironworks kiti | NEW: Hex Barrier / Magnetic Pylon / Overdrive Overlord | OLD: Portable Cover / Explosive Arc Trap / Fortress Fabrication | NEW (tam yeniden tasarım). |
| C-26 🟠 | Barış Improvement sıklığı | NEW: Stage başı + her boss öncesi | OLD: her 10 dakikada | NEW. |
| C-27 🟠 | Ug Final Passive | NEW `03-3 Ug`: çift zıplama | NEW aynı dosya + changelog: zıplama kaldırıldı | NEW içi çelişki; Final Passive yeniden tasarlanmalı (zaten not düşülmüş). |
| C-28 🟠 | Kerem kiti | NEW: Show Your Weakness + Seize, Arcane 6 charge, Convergence 3 charge | OLD: geniş hilal saldırılar, 10 skill charge | CODE NEW ile uyumlu (Primary Attack). |
| C-29 🟢 | Origin sayısı | NEW §Index: "12 Origins" | NEW `04-labels.md`: 13 (Mistral 2026-10-29'da eklendi) | Index metni güncellenmeli. |
| C-30 🟢 | Siphoner tier | Tier kuralı a/b/c (2/3/4) | Siphoner yalnız "50/65%" iki değer | Küçük düzeltme (ÖNERİ). |

## C. Item'lar
| # | Konu | A değeri | B değeri | Önerilen çözüm |
|---|---|---|---|---|
| C-31 🟠 | Serpil Hoca'nın Debugger'ı | NEW: Glitched müttefikleri %50 HP diriltir, ölü yoksa kullanılamaz; Stage'de 1 | OLD: tek sefer, hepsini diriltir, canlıları full heal, +1 extra life | NEW (changelog 10-27: Extra Life kaldırıldı). |
| C-32 🟢 | Duygu Hoca item nadirliği | NEW: High-Normal | OLD: Normal | NEW. |
| C-33 🟢 | Kurabiye dağıtımı | NEW: her atış o anki en düşük HP'li müttefike | OLD: en düşükten en yükseğe sırayla | NEW. |
| C-34 🔴 | Item modeli | NEW: aktif tek kullanımlık efekt, 1/2/3 tuşu | CODE `ItemData`: pasif stat modifier listesi | Şema yeniden tasarlanmalı. |

## D. Stage içerikleri (eski vs yeni)
| # | Konu | A değeri | B değeri | Önerilen çözüm |
|---|---|---|---|---|
| C-35 🟠 | Shaman Woman'ın stage'i | NEW: **Frozen**, "extreme range", her seferinde farklı oyuncu | OLD: **Forest** "Special Enemy", "infinite range", rastgele | NEW. |
| C-36 🟠 | Forest hazard seti | NEW: Vine Webs (hasarla yıkılır), Spore Pockets (%50/%50), Sunbeam, Toxic Ivy, Booby Traps, Night Phase | OLD: Balance Meter, Vine Webs "Pruned by teammates", Lantern, Photosynthesis/Feral Roots, Animal Echoes | NEW. |
| C-37 🟠 | Void hazard seti | NEW: Hull A/B, Rupture öldürür, Electrostatic 1.5 s Stun | OLD: Zero-G momentum + Magnet Brake, vizör 5 s, 1 s Stun + %10 oksijen, Magnet Boots | NEW. |
| C-38 🟠 | Desert Swallowed | NEW: 3 s | OLD: 10 s | NEW. |
| C-39 🟠 | Sunburn dolumu | NEW: skill kullanımıyla | OLD: zamanla **ve** skill kullanımıyla | NEW. |
| C-40 🟠 | Cracking Ice | NEW: kıran oyuncu Frozen (mevcut HP'nin %30'u hasara kadar) | OLD: alt kata düşme hasarı | NEW; alt kata düşme 🔒 kat sistemiyle çelişirdi. |
| C-41 🟠 | Family Father | NEW: skill/pasif kilidi + Slow | OLD: Slow + Silence | NEW. |
| C-42 🟠 | Family Middle-child | NEW: TBD s'de 1 Creation + 1 Equipment | OLD: 6 araçtan herhangi 2 | NEW. |

## E. Repo/README ↔ gerçek
| # | Konu | A değeri | B değeri | Önerilen çözüm |
|---|---|---|---|---|
| C-43 🔴 | Ağ | README: Unity Multiplayer Services (Relay/Lobby) | CODE: direkt IP, port 7777; FMR §1.2 bilinçli olarak UGS yazılmadı | README düzeltilmeli; Relay ayrı iş kalemi. |
| C-44 🟢 | Geliştirme durumu | NEW §Project Overview: "development not started" | Repo: ~17k satır, 2 oynanabilir kahraman | GDD durumu güncellenmeli. |
| C-45 🟢 | GDD yolu | README: `Documentation/GDD/` | Güncel: `Documentation/CTIS-GDD/` | README güncellenmeli. |
| C-46 🟠 | Vending Machine bedeli | NEW: değer yok (Stage Completion formülü buna bağlı) | CODE: 100 PP; drop 5–15/düşman | Değer GDD'ye girmeli (AÇIK_SORU). |
| C-47 🟢 | Void Invoker konumu | NEW `07-enemies.md`: Regular | CODE: `Data/Enemies/Void/`, `Prefabs/Enemies/Void/` | Klasör taşınabilir (ÖNERİ; bu fazda değişiklik yok). |

## En önemli 5 (özet)
1. **C-02/C-03** Final: Defender = bombayı koruyan ölümlü oyuncu (NEW) mı, HP'siz Spirit (FMR+kod) mu? Kaybetme koşulu da buna bağlı.
2. **C-01** Eşitlik bozma: en yüksek HP (NEW) vs en düşük HP (FMR+kod).
3. **C-13** Roll: GDD 8 s/5 s CD, kodda CD yok; Bahadır Feature 14 s.
4. **C-18** Guardian Feature: GDD Space-teleport, kod (Gobluna) leap.
5. **C-11/C-43** README: 25 kahraman + Relay, gerçek: 29 tasarım / 2 oynanabilir + direkt IP.
