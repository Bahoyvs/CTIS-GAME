# CTIS Game — tek sayfa özet

## Oyun
4 oyunculu co-op, izometrik aksiyon rogue-lite / horde shooter. Mekân, CTIS bölümünün C Binası'nın kâbusa dönmüş hâli [`CTIS-GDD/00-overview.md` §Overview]. Bir run 4 Stage'den oluşur:
1. Regular Stage (boss: Wall Weaver).
2. ve 3. Stage: Themed havuzundan 2 farklı stage (Family, Desert, Frozen, Void, Forest).
4. Final: Portal Core [`01-stages.md`].

Döngü: düşman öldür → Pixel Points topla → Vending Machine'de harca → Stage Boss'u çağır ve yen → Boss Reward [`01-stages.md §Stage 1`].

- **Roster:** 29 kahraman ve 4 rol: Gladiator 8, Barrier 8, Commander 6, Guardian 7 [`03-2…03-5`].
- **Kahraman kiti:** Primary Attack (9 arketip), Passive, Skill 1, Skill 2, Ultimate, Feature, Final Passive.
- **Meta:** Label'lar (13 Origin, 10 Class), item (Teacher-Office Artifact, en fazla 3), elmas Skill Tree (~20 seviye) [`04`, `05`, `06`].

## Mimari
- **Motor ve paketler:** Unity 6000.5.2f1, URP 17.5, Netcode for GameObjects 2.13.
- **Ağ:** direkt IP, port 7777, 2–4 oyuncu [`PROJECT_MAP.md`].
- **Otorite:** hareket owner-authoritative (`ClientNetworkTransform`), savaş server-authoritative.
- **Kod yeri:** tüm canlı kod `Assets/_Project/Scripts` altında, Assembly-CSharp'ta. `Assets/Scripts/` yalnızca "MOVED" mezar taşı dosyaları.
- **Yetenekler:** `AbilityDeliverySO` × `AbilityEffectSO` ile birleştirilir. Hasar `DamageModifierPipeline`'dan geçer. Statüler `StatusEffectController` ile replike edilir.
- **Spawn:** `SpawnDirector` (Threat Capacity, frustum, Attention).
- **Sahneler:** MainMenu → LobbyScene → GameScene. Biyomu GameScene'de `EnvironmentManager` seçer.

## Durum
- 2 oynanabilir kahraman var (Bahadır, Gobluna), ikisi de eski GDD'ye göre yapılmış.
- 26/27 Regular düşman hazır. Boss, Themed düşman, item, Label ve Skill Tree yok.
- **Bir run Stage 1'i bitiremiyor:** Vending → boss → Stage tamamlama zinciri bağlanmamış.
- Ayrıntı: [`GAP_MATRIX.md`](GAP_MATRIX.md).

## En önemli 10 kural
1. **Kaynak önceliği:** `Documentation/CTIS-GDD/` güncel GDD'dir. `Project_C-Building_GDD_SOURCE.md` ve `Documentation/GDD/**` ESKİ. Kod tasarım kaynağı değildir [`GDD_INDEX.md`].
2. **🔒 Sabitler:** kat düzeni, 1.55x yatay ölçek ve `FloorTransitionZone` sistemi değiştirilmez.
3. **Terim:** GDD "Stage", kod "Section" der: aynı şey [`GLOSSARY.md`].
4. **Roll:** 1 charge, 8 s CD (Commander 5 s). Block yalnız Barrier'da (sağ tık), 1.5 s CD, başarılı Block'ta yarıya iner [`00-overview.md:25,112`].
5. **Guardian Feature:** Space ile müttefike teleport [`03-hero-system.md §Feature`].
6. **Ölüm = Glitch Form:** düşmana görünmez, yalnız hareket eder. Sonraki Stage'de ya da PP ile revive edilince geri gelir [`01-stages.md`].
7. **Boss dövüşü:** horde spawn'ı durur. Boss Reward tüm takıma, run sonuna kadar geçerlidir [`01-stages.md`].
8. **Item:** karakter başına en fazla 3, tek kullanımlık, 1/2/3 tuşları. Glitched oyuncu item alamaz ve kullanamaz [`05-items.md`].
9. **Final henüz karara bağlanmadı:** GDD ile kod/FMR Defender, tie-break ve kaybetme koşulunda çelişiyor. Karar olmadan Final'e dokunma [`CONFLICTS.md` C-01…C-04].
10. **Uydurma yok:** belirsiz değer TBD/AÇIK_SORU kalır. Yeni bilgiyi kaynak etiketiyle bu klasöre işle [`README.md`].
