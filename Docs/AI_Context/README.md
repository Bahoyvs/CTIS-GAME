# Docs/AI_Context — CTIS Game bilgi tabanı

Bu klasör, oturumlar arası kalıcı proje hafızasıdır. 2026-12-17'de yalnız okuma yapılarak üretildi: kod, sahne ve asset'lere dokunulmadı. Her iddia `[dosya § bölüm]` ile kaynaklıdır. Kaynaksız çıkarımlar **VARSAYIM**, öneriler **ÖNERİ**, bilinmeyenler **AÇIK_SORU** olarak etiketlidir.

## Yeni oturumda önce bunu oku
1. [`SUMMARY_1PAGE.md`](SUMMARY_1PAGE.md): oyun, mimari, durum ve 10 kural (2 dk).
2. [`CONFLICTS.md`](CONFLICTS.md) §"En önemli 5": hangi konular karara bağlanmadı.
3. Görevine göre:
   - Kod işi → `PROJECT_MAP.md` + `GAP_MATRIX.md`
   - Tasarım → ilgili `gdd/*.md`
   - Level → `LEVEL_INPUTS.md`
4. Asıl kaynağa git: `Documentation/CTIS-GDD/<dosya>.md`. Buradaki özet, kaynakla çelişirse kaynak kazanır.

🔒 Kat düzeni, 1.55x yatay ölçek ve `FloorTransitionZone` sistemi sabittir. Hiçbir öneri bunları değiştirmez.

## Dosyalar
| Dosya | Ne içerir | Ne zaman güncellenir |
|---|---|---|
| `SUMMARY_1PAGE.md` | Oyun, mimari, durum, en önemli 10 kural | Büyük tasarım kararı ya da milestone sonrası |
| `PROJECT_MAP.md` | Klasör ağacı, Unity/paket/sahne bilgisi, modüller, ağ, bağımlılık diyagramı, içerik envanteri, teknik borç | Klasör yapısı, paket, sahne ya da modül değişince |
| `GDD_INDEX.md` | 19 GDD listesi, eksik/fazla dokümanlar, hiyerarşi, çelişki öncelik sırası (ÖNERİ) | GDD eklenince, silinince ya da yeniden adlandırılınca |
| `gdd/<ad>.md` (19 adet) | GDD başına amaç, anahtar kararlar, sayılar, bağımlılıklar, TBD'ler, kod karşılığı | Kaynak GDD'nin changelog'u değişince ya da ilgili kod yazılınca |
| `GLOSSARY.md` | Terimler ve farklı kullanımları (GDD / eski GDD / kod) | Yeni terim ya da yeniden adlandırma olunca |
| `CONFLICTS.md` | C-01…C-47: dokümanlar ve kod arası çelişkiler + önerilen çözüm | Bir çelişki çözülünce satıra "ÇÖZÜLDÜ + karar kaynağı" eklenir |
| `GAP_MATRIX.md` | Özellik başına VAR/KISMİ/YOK/ÇELİŞKİLİ, kaynak, kod yolu, S/M/L, bağımlılık | Her özellik merge'ünden sonra |
| `ROADMAP_SUGGESTION.md` | Önce gereken kararlar, bloker zinciri, vertical slice, faz sırası (tamamı ÖNERİ) | Planlama toplantısı sonrası |
| `LEVEL_INPUTS.md` | Final/escape, Vending, ofis, spawn, boss arenası, biyom hazard yerleşimi, level AÇIK_SORULARI | Level ya da stage tasarımı değişince |
| `README.md` | Bu dizin + QC kaydı | Dosya eklenince |

## AÇIK_SORULAR (toplu)
1. Final: Defender ölümlü mü, Spirit mi? Tie-break (en yüksek / en düşük HP)? Kaybetme koşulu? Escape koridoru mu, Bodrum→Çatı mı? [C-01…C-04]
2. Echo ve Eub kalıcı olarak mı çıkarıldı? [C-12]
3. Vending Machine bedeli (kodda 100 PP) ve Glitch revive bedeli [C-46; `01-stages.md` "cost TBD"].
4. Themed Stage'in açıklanma zamanı: lobi mi, GameScene mi? [C-07]
5. Void Hull A/B, 🔒 katlara nasıl eşlenir? [`LEVEL_INPUTS.md`]
6. "Overwatch kamerası çatı kuralı"nın kaynağı nedir? Kodda yalnız eski Final tasarımının adı olarak geçiyor.
7. "Sistemdeki Hayalet" dokümanı nerede? Repo, Drive ve Notion'da bulunamadı [`GDD_INDEX.md`].
8. AP Royalty Points: azalan getiri eşiği [C-20].
9. Eksik referans dokümanlar: Section Design Doc v2.0, "Uçtan Uca Game Loop Mimarisi", GS-n spec'leri [`GDD_INDEX.md`].
10. Rol enum'u (Tank/DPS/…) GDD rollerine çevrilecek mi? [`GAP_MATRIX.md`]

## QC kaydı (Faz 5, 2026-12-17)
12 olgusal iddia rastgele seçildi ve kaynağına karşı yeniden kontrol edildi. **11 doğru, 1 yanlış** çıktı; yanlış olan düzeltildi.

| # | İddia | Kontrol | Sonuç |
|---|---|---|---|
| 1 | Roll 8 s / Commander 5 s | `00-overview.md:25,110` | ✓ |
| 2 | Block CD 1.5 s | `00-overview.md:112` | ✓ |
| 3 | Vending eşiği 100 | `VendingMachine.cs:31` | ✓ |
| 4 | Drop 5–15 PP | `EnemyLootDropper.cs:29-30` | ✓ |
| 5 | Min 2 / Max 4 oyuncu | `NetworkGameManager.cs:21,25` | ✓ |
| 6 | HeroCatalog'da 2 kahraman | `HeroCatalog.asset` | ✓ |
| 7 | Bahadır Skill 2 maxCharges 2 | `Ability_Bahadir_Skill2.asset:23` | ✓ |
| 8 | Gobluna Feature CD 12 s | `Ability_Gobluna_Feature.asset:20` | ✓ |
| 9 | GameScene: 22 FloorTransitionZone, 15 VendingMachine | GUID sayımı | ✓ |
| 10 | Tie-break kodda en DÜŞÜK HP (C-01) | `VotingManager.cs:13,134` | ✓ (yan bulgu: `FinaleManager.cs:18` yorumu eski, "en yüksek" diyor) |
| 11 | Desert Worm 2600 HP; Toxic Ivy 1.5 m | `01-stage-desert.md:16`, `01-stage-forest.md:33` | ✓ |
| 12 | GLOSSARY: "Overwatch" repo'da grep = 0 | `FinaleManager.cs:15`, `FinaleTypes.cs:5` | ✗ → düzeltildi: eski Final tasarımının adı olarak geçiyor |

Önceki fazlarda yakalanıp düzeltilen hatalar:
- "11 Class" yazılmıştı, doğrusu 10.
- Açık soru sayısı "59" yazılmıştı, doğrusu 58.
- Kaynaksız iki kod iddiası (Family guilt spawn, Desert sunburn) grep ile yeniden kaynaklandı.
