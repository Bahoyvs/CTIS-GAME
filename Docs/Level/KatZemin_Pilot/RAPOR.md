# Kat_Zemin pilotu: optimizasyon + GDD görsel dili

_17.12.2026 · Yalnızca Kat_Zemin. Diğer katlara dokunulmadı. Proje geneline yayılan 3 ayar aşağıda işaretli (⚠)._

## Özet
- Değişmezler korundu. Duvar, döşeme, trigger, SpawnPoint ve merdivenlerden oluşan 351 transform ile collider'ları yedek sahneyle tek tek karşılaştırıldı ve fark 0 çıktı. Kat kökleri Scale (1,1,1) ve Y=0'da duruyor (Bodrum -250, Zemin 0, Kat_1 250).
- 4 çakışma kontrolü her fazdan sonra 0 çıktı. 48 kapının hepsinden Test_Hero geçiyor (EditMode testi) ve NavMesh ajanı da 48 kapının 48'inden geçiyor. 6 FloorTransitionZone'un hepsi sağlam.
- Kazancın büyük kısmı gölge ve ışıktan geliyor. Görüş başına gölge atan renderer sayısı 700–2179'dan 125–337'ye, görüşe giren realtime nokta ışık sayısı 10–16'dan 0'a indi. Duvar ve döşemeden oluşan 200 renderer 40 chunk renderer'a indirildi.
- Batches hedefi (<150) henüz tutmuyor. Draw call'ların çoğu `Detaylandirma`'dan geliyor: 6279 renderer ve 37 dokulu materyal. Bu kısım görev kapsamı dışında bırakıldı (bkz. __SORU__ 5).

## ÖNCE vs SONRA

### Kat sayımları
| | ÖNCE | SONRA |
|---|---|---|
| GameObject | 7547 | 7621 (+chunk, probe, huzme) |
| Renderer (toplam / çizilen) | 6576 / 6570 | 6622 / 6416 |
| Duvar + döşeme renderer | 200 | 40 (25 chunk) |
| Gölge atan renderer | 6504 | 2018 |
| Static flag'li renderer | 0 | 6402 |
| Realtime/Mixed nokta ışık (kat) | 55 (7'si gölgeli) | 0 (55 bake) |
| Lightmap / Light probe / Occlusion | yok / yok / yok | 2 lightmap / 3372 probe / 214 KB |
| Kamera far clip | 1000 | 60 |
| URP gölge mesafesi / kaskad ⚠ | 50 m / 4 | 40 m / 2 |
| Kat_Zemin NavMesh | **yok** (veri boştu) | collider'dan bake edildi |
| Mesh belleği (çizilen) | 0.39 MB | 0.88 MB |

### 4 noktada görüş başına maliyet (izometrik kamera, ortho 8)
Frustum'dan hesaplanan deterministik tahmin (`KatZeminPilot.EstimateVisible`). Occlusion ve batching hesaba katılmadı.

| Nokta | Draw (Ö→S) | Tris (Ö→S) | Görünür materyal (Ö→S) | Gölge atan, menzilde (Ö→S) | Realtime nokta ışık (Ö→S) |
|---|---|---|---|---|---|
| Ana galeri | 89 → 90 | 2.3k → 2.8k | 14 → 21 | 2179 → 337 | 16 → 0 |
| Dar koridor | 163 → 155 | 2.6k → 3.1k | 17 → 25 | 1189 → 258 | 10 → 0 |
| WC bloğu | 135 → 123 | 1.6k → 2.0k | 17 → 23 | 1411 → 308 | 13 → 0 |
| Güney giriş tüpü | 123 → 127 | 1.5k → 1.6k | 9 → 12 | 700 → 125 | 11 → 0 |

Editör Game View Stats (Faz 1 ve Faz 4 sonrası, gölge ve ek geçişler dahil): Batches 628/1031/835/787 → 312/455/378/376, SetPass 54/53/61/62 → 58/51/56/56. Bu okumalarda Unity bazen bir frame'de Game View'ı iki kez çizip değeri 2 katına çıkarıyor. Bu yüzden kesin değil, yön gösterici.
**FPS, CPU ve GPU süresi nokta bazında ölçülemedi.** Editör arka plandayken Game View render etmiyor. Play'de genel görünümde editör ~80 FPS, GPU ~4 ms gösterdi. Hedef donanımda oyunun içinden Stats ile teyit edilmeli (__SORU__ 9).

### Ekran görüntüleri
`screens/ONCE_*.jpg` ve `screens/SONRA_*.jpg` (4 nokta). Cutaway testi: `screens/CUTAWAY_karsilastirma.jpg` (sol: kapalı, kahraman duvar arkasında görünmüyor; sağ: açık, dither'lı delik).

## Faz notları
1. **Denetim.** URP 17.5 (PC_RPAsset, SRP Batcher açık), Unity 6000.5.2f1, Linear renk uzayı. Main Camera ortografik, size 8, far 1000 ve CinemachineFollow ofseti (-10,14,-10). 1 Directional (Realtime, Soft) + 55 Realtime point ışık vardı, 7'si gölgeliydi. Fog kapalıydı. Lightmap, probe ve occlusion yoktu. Global Volume'da Tonemapping, Bloom ve Vignette vardı. Görsel sorunlar: tüm zeminler aynı terrazzo dokusundaydı, koridor, oda ve WC ayırt edilemiyordu. Duvar üstleri yan yüzlerden ayrışmıyordu. Güneye bakan duvarlar arkadaki oyuncuyu kapatıyordu. Mevcut geometride görünür bir z-fighting bulunmadı. Tek eş düzlemli bindirme D_Dis_KB_Giris_Esigi ile D_Dis_SolKanat_Kose arasındaki 0.155 m'lik köşe birleşimi; ikisi aynı materyalde olduğu için görünmüyor.
2. **Palet.** `CTIS/LevelLowPoly` shader'ı dokusuz ve SRP Batcher uyumlu. Yanında 9 materyal var (`Art/Materials/Level/Palette`): dış duvar, iç bölme, WC bölmesi, koridor/oda/WC/merdiven zemini, kapı kasası ve aksan. Zeminler duvarlardan koyu tutuldu. Değer sırası koridor < oda < WC. Duvar üst yüzü (normal.y > 0.9) ×1.3–1.55 açık, duvar tabanı ilk 0.45 m'de %35–40 koyu. Zemin materyallerinde depth offset (1,1) var, böylece üstündeki eş düzlemli objeler kazanıyor. Birleştirmede aşağı bakan yüzler atıldı. Kapı kasaları (yalnız söve ve lento) koyu bordoya çekildi. Merdiven renk kodu ve `Gorsel_Merdivenler` materyallerine dokunulmadı.
3. **Cutaway.** `LevelCutawayFeeder` Main Camera'da. Yalnızca yerelde, en fazla 4 kahramanın pozisyonunu `_CTIS_PlayerPos[4]` global'ine yazıyor. Ağ trafiği yok, per-object veri yok. Kameraya oyuncudan daha yakın olan duvar pikselleri 2.2 m yarıçapta Bayer dither ile deliniyor (%90). Duvarın tabandaki ilk 12 cm'i kontur olarak kalıyor. Depth ve DepthNormals geçişleri de aynı kesimi yapıyor.
4. **Render.** Duvar ve döşeme 28 m'lik hücrelere ve materyale göre birleştirildi: `Optimize_Gorsel/Chunk_XX_YY/{Duvarlar,Doseme}`. Mesh'ler `Generated/Level/Kat_Zemin/` altında; 32-bit index ve lightmap UV'si var. Orijinallerde yalnız MeshRenderer kapandı, collider'lar duruyor. Chunk'larda Contribute GI, Occluder, Occludee ve Reflection Probe flag'leri var. Detay objeleri Occludee, Batching ve Reflection Probe static yapıldı, ışığı probe'dan alıyorlar. Küçük, yassı ya da tavandaki 4311 detay objesinde gölge kapandı. Döşeme gölge atmıyor. Far clip 60 (Main Camera + MainIsoCam lens). Occlusion bake edildi. Diğer katlardan frustum'a giren renderer 4 noktada da 0.
5. **Işık.** Directional Mixed (Baked Indirect, realtime yumuşak gölge). 55 nokta ışığın hepsi Baked; koridor floresanlarının soğuk yeşil/camgöbeği tonu korundu. GPU lightmapper 4 texel/m ile bake süresi 1 dakikanın altında kaldı. 3372 light probe var (2.5 m grid, iki yükseklik). Linear fog 22–55 m. Yeni volume'da ⚠ Bloom 0.3, Vignette 0.28, Color Adjustments (doygunluk -25, kontrast +10) ve Neutral tonemap var. 6 dış kapıda additive, collider'sız sahte ışık huzmesi var. SSAO veya yeni Renderer Feature eklenmedi.
6. **NavMesh.** `Kat_Zemin/Zemin_Doseme` üstündeki NavMeshSurface'in verisi boştu. Ayrıca sadece döşemelerin render mesh'lerini topluyordu, duvarları görmüyordu. Physics Colliders ile kat hacmine sınırlı olarak yeniden bake edildi (Humanoid, r 0.5; 1.705 ≥ 2×0.5). Statik duvarlarda NavMeshObstacle yok. AI ve oyun scriptlerine dokunulmadı.

## Doğrulama
- `slabOverlaps=0 parallelWallOverlaps=0 wallHits=0 trigOverlaps=0` (her fazdan sonra).
- `CBuilding.Tests.Level.KatZeminDoorPassageTests`: 48 kapı bulundu, hepsi geçilebilir (Passed).
- NavMesh kapı yolu: 48/48, her biri kapının iki tarafında 1.2 m'den düz geçiyor.
- FloorTransitionZone ×6: bileşen açık, Rigidbody kinematic, BoxCollider trigger ve açık, NetworkObject var, 4/4 hedef SpawnPoint dolu ve zeminde.
- Engelleyici_Merd ×6: MeshRenderer kapalı, BoxCollider açık. Gorsel_Merdivenler altındaki tek collider'lar bu 6 Engelleyici.

## Geri alma
- Görsel: Unity menüsünde `CTIS > Kat_Zemin Pilot > Gorseli Geri Al`. Orijinal 200 MeshRenderer açılır, `Optimize_Gorsel` kapanır. Kontroller için `CTIS > Kat_Zemin Pilot > Cakisma Kontrolleri`.
- Tamamı: `git checkout main -- Assets/_Project/Scenes/GameScene.unity Assets/Settings/PC_RPAsset.asset`. Sahnenin kopyası `Backups/GameScene_pre_KatZemin_20261217.unity` olarak da duruyor (git dışı).

## Eklenen dosyalar
`Art/Shaders/Level/CTIS_LevelLowPoly.shader` + `CTIS_LevelInput.hlsl`, `Scripts/Level/LevelCutawayFeeder.cs`, `Editor/Level/KatZeminPilot.cs`, `Tests/Editor/KatZeminDoorPassageTests.cs` (+asmdef), `Art/Materials/Level/Palette/*.mat`, `Art/Rendering/Level/*` (lighting ayarları, volume, huzme), `Generated/Level/Kat_Zemin/*.asset`, `Scenes/GameScene/{LightingData, Lightmap-0/1, OcclusionCullingData, NavMesh-Zemin_Doseme 2}`.

## __SORU__
1. 4 kontrolün orijinal kodu repoda yok. Tanımları ben yazdım (`RunChecks` içinde). Paralel duvar kontrolü, aynı hat üzerinde yarım kalınlığa kadar olan köşe bindirmesini sayıyor ve hata saymıyor, aksi hâlde ÖNCE değeri 1 çıkıyordu. Eski tanım farklıysa söyleyin, ona göre uyarlarım.
2. Shader Graph istendi. Ben elle yazılmış bir URP shader yaptım (SimpleLit geçişleri üzerine). Bu yol SRP Batcher uyumluluğunu ve cutaway'in depth geçişlerini kesin kontrol etmemi sağladı. Shader Graph şartsa aynı mantıkla taşıyabilirim.
3. Oda ve koridor zemin ayrımı: döşeme blokları oda ile koridoru tek parça kapsıyor (ör. KuzeyBlok_UstKoridor 72×29 m). Blokları bölmeden yalnızca blok bazında renk verebildim. Oda bazında ton için zemin üstüne overlay quad önerebilirim; onay verirseniz yaparım.
4. "Merdiven çekirdeği" rengi yalnızca merdiven döşemelerine uygulandı. `Merdiven_Cekirdekleri` görselleri renk kodu nedeniyle olduğu gibi bırakıldı.
5. `Detaylandirma` (6279 renderer, 37 dokulu Lit materyal) dokulu kaldı ve birleştirilmedi. Batches <150 hedefi için sıradaki adım bunu paletlemek ve birleştirmek. Kapsama alayım mı?
6. Sahnede `Kat_2` yok; yalnız Kat_Bodrum, Kat_Zemin ve Kat_1 var.
7. ⚠ Proje ve sahne geneli: URP gölge mesafesi ve kaskad (PC_RPAsset), fog ve Global Volume profili bütün katları etkiler. Pilot dışı katlarda da bu ayar uygun mu?
8. Sahnede Kat_Zemin'in NavMeshSurface'i boş veriyle duruyordu. Klasörde döşeme başına eski NavMesh asset'leri var ama sahneye bağlı değiller. Yani bu katta düşman yol bulması büyük ihtimalle çalışmıyordu; artık çalışıyor. Bilinçli bir tercihse söyleyin.
9. FPS, CPU ve GPU süresi için oyunu 2 oyuncuyla başlatıp 4 noktada Stats'a bakmak gerekiyor; editör arka plandayken bunu ölçemedim.
10. Lightmap 4 texel/m ile başladı. Görüntü onaylanırsa 8–10'a çıkarılabilir.
