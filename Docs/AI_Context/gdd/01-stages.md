# 01-stages.md — Run yapısı, ölüm kuralları, Final Stage

Kaynak: `Documentation/CTIS-GDD/01-stages.md` (59 satır). Kısaltma: `[ST § bölüm]`.

## Amaç ve kapsam
Bir run'ın 4 Stage'den oluşan iskeletini tanımlar: Stage seçimi, ortak çekirdek döngü, boss dövüşü/ödül kuralları, ölüm (Glitch Form) kuralları ve Stage 4 Final (Portal Core, Defender/Runner ayrımı). 2026-10-22'de "Section"dan "Stage"e yeniden adlandırılmış [ST başlık notu].

## Anahtar kararlar ve kurallar
- Stage 1 her zaman Regular Stage [ST §Stage Selection].
- Stage 2 ve 3, Themed havuzundan (Family, Desert, Frozen, Void, Forest) rastgele çekilir ve **kahraman seçiminden önce** açıklanır [ST §Stage Selection].
- Çekirdek döngü: düşman öldür → Pixel Points topla → Vending Machine'de harcayarak Stage Boss'u çağır → yen [ST §Stage 1].
- Themed Stage = aynı döngü + çevresel hazard + stage'e özel düşman + tam olarak 1 Stage Boss [ST §Stages 2 & 3].
- Boss dövüşünde horde spawn'ı durur [ST §Boss Fights & Rewards].
- Boss Reward tüm takıma, run sonuna kadar [ST §Boss Fights & Rewards].
- Ölü kahraman revive edilmezse sonraki Stage başına kadar ölü kalır; Glitch Form (görünmez, sadece hareket) [ST §Death Rules].
- Revive: takım Pixel Point harcar; yöntem ve bedel TBD [ST §Death Rules].
- Final: Portal Core'a varınca bomba kurulur; oylama UI'ı ile Defender seçilir; **eşitlikte o anki en yüksek HP'li** seçilir [ST §Phase 1].
- Defender özel dalgalara karşı bombayı korur; 3 Runner Escape Sequence koridorunu geçip extraction'a ulaşır [ST §Phase 2].
- Flawless Victory: Defender tüm Runner'lar çıkana kadar dayanır → bombayı patlatır → %100 loot, Defender MVP [ST §Phase 3 A].
- Early Collapse: Defender önce ölür → çekirdek kararsız çöker, koridordaki Runner'lar da ölür; yine **galibiyet**, temel XP/loot [ST §Phase 3 B].
- Not: Fedakârlık/Final Passive kavramı rework'te; Defender sekansıyla bağlantısı açık soru [ST §Stage 4 Note].

## Sayısal değerler
| Değer | Miktar | Kaynak |
|---|---|---|
| Stage sayısı | 4 | ST giriş |
| Themed havuzu | 5 (2 seçilir) | ST §Stage Selection |
| Boss / Themed Stage | 1 | ST §Stages 2 & 3 |
| Runner sayısı | 3 (4 oyunculu varsayımla) | ST §Phase 2 |
| Flawless ödülü | %100 loot | ST §Phase 3 |

## Bağımlılıklar
`01-stage-*.md` (içerik), `05-items.md` (Get Together Poster Final başında), `03-hero-system.md` (Final Passive), `00-overview` sözlük (Glitch Form, Defender, Runner).

## Net olmayan / TBD
- Revive yöntemi ve Pixel Point bedeli.
- Final Passive ↔ Defender ilişkisi.
- Escape Sequence süresi, engelleri, Defender dalga içeriği yok.
- "Loot / rare items / cosmetics" (meta-ilerleme) tanımsız — save sistemi gerektirir.
- 2–3 oyunculu oturumda Runner sayısı belirtilmemiş (metin "3 Runners" diyor).
- Regular Stage'e ek boss gelebilir.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Stage indeksi 1..4 | VAR | `Core/GameFlow/SectionManager.cs` |
| Stage 2-3 rastgele 2 farklı Themed | VAR (Fisher-Yates) | `Core/GameFlow/EnvironmentManager.cs` |
| Seçimin kahraman seçiminden önce açıklanması | YOK (roll GameScene'de, lobide gösterim yok) — VARSAYIM: roll zamanı kontrol edilmeli | `EnvironmentManager.cs` |
| Vending → boss çağırma | KISMİ (eşik event'i var, dinleyen yok) | `Economy/VendingMachine.cs:108` |
| Boss sırasında horde durması | YOK | — |
| Ölü sonraki Stage'de full HP diriliş | VAR (tetikleyen çağrı yok) | `SectionManager.cs:121` |
| Glitch Form / Pixel Point revive | YOK | — |
| Final: oylama | ÇELİŞKİLİ (kod en DÜŞÜK HP tie-break, Defender = HP'siz Spirit) | `Finale/VotingManager.cs`, `Documentation/Finale_Mimari_Review.md` §6 |
| Escape timer, kat konverjansı | VAR (sahnede değil) | `Finale/*` |
