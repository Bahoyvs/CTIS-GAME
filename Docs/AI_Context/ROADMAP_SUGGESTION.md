# ROADMAP_SUGGESTION — Yol haritası önerisi

_**Bu dosyanın tamamı ÖNERİ'dir.** Bir karar değildir. `GAP_MATRIX.md` ve `CONFLICTS.md` üzerine kuruludur. İş büyüklükleri VARSAYIM'dır._

## 0. Önce kararlar (kod yazmadan)
Bu kararlar alınmadan ilgili iş başlarsa iki kez yapılır:
1. **Final modeli (C-01…C-04):** Defender, bombayı koruyan ölümlü oyuncu mu (GDD), HP'siz Spirit mi (FMR + kod)? Tie-break, kaybetme koşulu ve escape geometrisi buna bağlı.
2. **Vending bedeli ve revive bedeli (C-46):** Ekonomi dengesi ve Glitch Form bunlara bağlı.
3. **Rol enum'u:** Tank/DPS/Controller/Support → Gladiator/Barrier/Commander/Guardian. Label ve Block buna bağlı.
4. **Themed Stage'in açıklanma zamanı (C-07):** Lobi akışını etkiler.

## 1. Bloker zinciri
```
Boss çatısı ──► Vending→boss bağlantısı ──► Boss ölümü→ServerCompleteCurrentSection
     │                                              │
     ▼                                              ▼
Stun Safety/Stagger                     Stage 2–3 geçişi ──► ServerBeginFinale ──► Final sahnesi
```
- **Bugün bir run Stage 1'den çıkamıyor.** `OnBossThresholdReached` olayını dinleyen yok, `ServerCompleteCurrentSection` ve `ServerBeginFinale` hiç çağrılmıyor [`PROJECT_MAP.md` §Teknik borç].
- Bu yüzden ilk iş **boss çatısı + Wall Weaver**: hem bir içerik parçası, hem de tüm döngüyü açan anahtar.

## 2. Vertical slice minimumu
Hedef: 4 oyuncu, Stage 1 (Regular) baştan sona: horde → PP → Vending → Wall Weaver → Stage tamamlandı ekranı.

| # | İş | Neden | Büyüklük |
|---|---|---|---|
| 1 | Boss çatısı + Wall Weaver + Vending bağlantısı + horde durdurma | Döngüyü kapatır | L |
| 2 | Roll CD (8 s / 5 s) + Stun Safety | Global kurallar; ucuz, her kahramana dokunur | S + M |
| 3 | 4 rolden birer oynanabilir kahraman: Bahadır (Commander) ✓, Gobluna (Guardian) ✓, Kerem veya AP (Gladiator, PA hazır), **bir Barrier** (Block ile) | GDD'nin rol fikrini test eder | M ×2 + Block M |
| 4 | Bahadır/Gobluna'yı yeni GDD değerlerine çekmek (C-14, C-18, C-19) | Eski tasarımı test etmemek için | S |
| 5 | Glitch Form + PP ile revive | Co-op ölüm döngüsü | M |
| 6 | Pegasus | Regular havuzunu tamamlar | S |
| 7 | README düzeltmesi (C-11, C-43, C-45) | Yeni gelen herkes yanlış başlıyor | S |

Slice dışı: Item, Label, Skill Tree, Themed Stage'ler, Final.

## 3. Sonraki fazlar (sıra önerisi)
1. **Themed Stage #1 = Frozen.** Tek tasarlanmış boss'u olan Themed stage olarak The Frost Chanteuse ile birlikte gelir. Family'nin de boss'u tasarlı, ama 5 üyeli boss ve Room Lock/Looping Halls level maliyeti daha yüksek (VARSAYIM).
2. **Meta katman:** önce Item'lar (ofisler zaten "her Stage'de" isteniyor), sonra Label, sonra Skill Tree (XP kaynağı tasarımı eksik).
3. **Final:** 0. maddedeki karar sonrası mevcut `Scripts/Finale/*` sahneye bağlanır.
4. **Kalan Themed Stage'ler:** Desert, Forest ve Void boss'ları önce tasarlanmalı.
5. **Roster genişletme:** dalga başına rol başına bir kahraman.

## 4. Riskler
- Bahadır ve Gobluna eski GDD'ye göre denge testinden geçti (VARSAYIM). Yeni değerlere çekmek, mevcut test sonuçlarını geçersiz kılar.
- Assembly-CSharp'ta Core ↔ Heroes ↔ Enemies döngüsel bağımlılığı var. Boss çatısı yeni bir döngü eklememeli: `Scripts/Bosses` yalnız Core'a bağlansın.
- `FinaleManager.cs:18` yorumu tie-break'i "en yüksek HP" diye anlatıyor, `VotingManager` ise en düşük HP'yi uyguluyor: yorum eskimiş.
