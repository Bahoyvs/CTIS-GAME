# ROADMAP_SUGGESTION — Yol haritası önerisi

_**Bu dosyanın tamamı ÖNERİ'dir, karar değildir.** Kurallar (`README.md` §Proje kuralları): GDD esastır; TBD'ler ilgili kısım eklenirken doldurulur; MVP'de 8 kahraman olacak; Final ve Void en son gelecek. İş büyüklükleri VARSAYIM'dır._

## 1. Stage 1 döngüsünü kapatmak
```
Boss çatısı + Wall Weaver ──► Vending→boss bağlantısı ──► Boss ölümü→ServerCompleteCurrentSection ──► Stage 2
```
Vending eşik olayı (`OnBossThresholdReached`) ve `SectionManager.ServerCompleteCurrentSection` kodda hazır, ancak boss olmadığı için henüz kimse çağırmıyor. Wall Weaver eklenince Stage 1 baştan sona oynanabilir hâle gelir.

## 2. MVP minimumu (önerilen sıra)
| # | İş | Büyüklük |
|---|---|---|
| 1 | Boss çatısı + Wall Weaver (+ Vending bağlantısı, boss sırasında horde'u durdurma). Wall Weaver sayıları GDD'de TBD, implement ederken doldurulur | L |
| 2 | Kodu GDD'ye çevirmek: Roll CD (C-13), rol enum'u (C-48, onaydan sonra), Guardian teleport (C-18), Bahadır ve Gobluna değerleri (C-14, C-19) | S–M |
| 3 | MVP'nin 8 kahramanı: Bahadır ve Gobluna var; Kerem ve AP'de Primary Attack hazır; geri kalanlar seçime bağlı. Seçimde Barrier varsa Block da gerekir | M/kahraman |
| 4 | Glitch Form + revive (bedel TBD) | M |
| 5 | Stun Safety / Stagger | M |
| 6 | Pegasus | S |
| 7 | README düzeltmesi (C-11, C-43, C-45) | S |

## 3. Sonra
1. Themed Stage'ler, her biri kendi düşmanları, hazard'ları ve boss'uyla birlikte. Boss'u GDD'de yazılı olanlar: Family ve Frozen. Void son sıralarda.
2. Meta: Item'lar, Label'lar, Skill Tree.
3. Final: en son. `Scripts/Finale/*` GDD'ye çevrilir (C-01…C-04).

## 4. Riskler
- Core ↔ Heroes ↔ Enemies arasında döngüsel bağımlılık var (Assembly-CSharp). `Scripts/Bosses` yeni bir döngü eklememeli; yalnız Core'a bağlanmalı (ÖNERİ).
- `FinaleManager.cs:18` yorumu tie-break'i "en yüksek HP" diye anlatıyor; GDD de böyle diyor, ama `VotingManager` en düşük HP'yi uyguluyor. Final'de düzeltilecek.
