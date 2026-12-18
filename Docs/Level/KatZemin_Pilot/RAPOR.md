# Kat_Zemin pilotu v2: orijinal dokular, tek global ışık, Detaylandirma optimizasyonu

_17.12.2026 · Yalnızca Kat_Zemin. v1 raporu: `RAPOR_v1.md`. Sahne ve proje geneline yayılan ayarlar ⚠ ile işaretli._

## Özet
- Görünüm orijinal dokulara döndü: cilalı benekli terrazzo tüm döşemelerde tek tip, duvarlar alt adaçayı yeşili (#8A9990) ve üst kırık beyaz (#F2F2F0). v1'in dokusuz paleti, zemin ton farkları ve duvar dibi karartması tamamen kaldırıldı. Duvar ve döşeme chunk'ları artık orijinal materyallerle birleştiriliyor.
- Aydınlatma tek Realtime Directional Light ve Trilight ambiyanstan oluşuyor. 55 nokta ışık kapalı, lightmap, light probe ve fog yok. Sahnede açık ışık sayısı 1 (Directional) + 0 (Point).
- Dither cutaway kaldırıldı. Yerine duvar arkasındaki kahramanı gösteren camgöbeği X-Ray silüeti geldi.
- `Detaylandirma` 6279 renderer ve 37 materyalden 162 renderer ve 11 materyale indi. Görüş başına tahmini draw sayısı 89–163'ten 12–40'a, menzildeki gölge atan sayısı 700–2179'dan 9–39'a düştü.
- Değişmezler korundu: duvar, döşeme, kapı boşluğu, FloorTransitionZone, SpawnPoint ve Engelleyici_Merd objelerinden oluşan 246 transform ve collider yedek sahneyle karşılaştırıldı, fark 0 çıktı. 4 çakışma kontrolü her fazdan sonra 0. 48 kapı testi geçti (EditMode), NavMesh 48/48. Kamera far clip 60, occlusion yeniden bake edildi.

## ÖNCE vs SONRA

ÖNCE = pilot öncesi orijinal sahne. SONRA = v2.

### Kat sayımları (Kat_Zemin)
| | ÖNCE | SONRA v2 |
|---|---|---|
| Çizilen renderer (kat) | 6570 | 293 |
| Detaylandirma çizilen renderer | 6279 | 162 (88 chunk + 74 TMP yazı) |
| Duvar + döşeme renderer | 200 | 40 (25 hücre) |
| Detaylandirma materyali | 37 | 11 (9 chunk materyali + 2 TMP) |
| Kat geneli çizilen materyal | ~40 (37 detay + duvar/döşeme) | 13 |
| Gölge atan renderer (kat) | 6504 | 132 (duvar chunk'ları, merdivenler, banko ve otomat setleri) |
| Açık ışık | 1 Directional + 55 Point (7'si gölgeli) | 1 Directional + 0 Point |
| Lightmap / light probe / fog | yok / yok / kapalı | yok / yok / kapalı |
| Aktif collider (kat) | 666 | 639 |
| Detaylandirma aktif collider | 432 | 405 (27 mobilya grubu tek BoxCollider'a indi) |
| Pano, tablo, tabela, lamba collider'ı | 0 | 0 (doğrulandı) |
| Kamera far clip | 1000 | 60 |

### 4 noktada görüş başına maliyet (izometrik kamera, ortho 8)
Frustum'dan hesaplanan deterministik tahmin (`KatZeminPilot.EstimateVisible`). Occlusion ve SRP Batcher hesaba katılmadı, gerçek değer bunun altında kalır.

| Nokta | Draw (Ö→S) | Görünür materyal (Ö→S) | Gölge atan, menzilde (Ö→S) | Realtime nokta ışık (Ö→S) | Tris (Ö→S) |
|---|---|---|---|---|---|
| Ana galeri | 89 → 40 | 14 → 7 | 2179 → 39 | 16 → 0 | 2.3k → 29k |
| Dar koridor | 163 → 25 | 17 → 8 | 1189 → 24 | 10 → 0 | 2.6k → 13k |
| WC bloğu | 135 → 26 | 17 → 7 | 1411 → 25 | 13 → 0 | 1.6k → 20k |
| Güney giriş tüpü | 123 → 12 | 9 → 4 | 700 → 9 | 11 → 0 | 1.5k → 5k |

Tahmini Batches = ana geçiş draw'ları + 2 kaskadda gölge draw'ları. ÖNCE yüzlerce ile birkaç bin arasındaydı. SONRA her noktada 150'nin altında kalıyor (en kötü ana galeride yaklaşık 40 + 2×39).
Tris artışı beklenen bir sonuç: 28 m'lik chunk frustum'a girince tamamı çiziliyor. Yine de en kötü nokta 29k tris ile 400k hedefinin çok altında.
SetPass: SRP Batcher açık. Görüşte en çok 8 materyal ve 4 shader var (TwoToneWall, Terrazzo, URP Lit, TMP).
**FPS, CPU ve GPU süresi ölçülmedi.** Editör Stats penceresi Game View görünmezken güncellenmiyor. Oyunun içinden Stats ile teyit edilmeli.

### Ekran görüntüleri
- `screens/SONRA_v2_DarKoridor.jpg`, `screens/SONRA_v2_AnaGaleri.jpg` (+ WC_Blogu, GuneyGirisTupu). Karşılaştırma için `screens/ONCE_*.jpg`.
- Ortalama parlaklık (0–255): ÖNCE dar koridor 75 ve ana galeri 72. SONRA v2 ise 90 ve 86. v1'de bu değerler 46 civarındaydı.
- `screens/SILUET_karsilastirma.jpg`: Test_Hero duvarın 0.6 m arkasında. Solda X-Ray kapalı, sağda açık.

## Faz notları
1. **Orijinal dokular.** v1 palet materyalleri (`M_Lvl_*`) ve `CTIS/LevelLowPoly` shader'ı silindi. 144 kapı kasası parçasının (söve ve lento) materyali yedek sahneden geri yüklendi (`Mat_Bordo_KapiKasasi`). Duvar ve döşeme chunk'ları `Mat_Duvar_IkiRenkli`, `Mat_Duvar_Parapet_Yesil` ve `Mat_Zemin_Terrazzo` ile kuruldu. Bu shader'lar UV yerine dünya koordinatı kullandığı için birleştirince doku ve iki ton çizgisi aynı kalıyor. 25 döşemenin hepsi aynı terrazzo materyalinde. Yapay taban karartması yok; duvar dibindeki ince süpürgelik orijinal shader'ın kendi süpürgeliği.
2. **Işık.** 55 nokta ışık `Kat_Zemin/Detaylandirma/_DevreDisi_Isiklar` altına taşındı, bu obje SetActive(false). Işıklar silinmedi. Sahte kapı ışık huzmeleri (`Optimize_Gorsel/Isik_Huzmeleri`) kapalı. Light probe grubu silindi. Lightmap-0/1, LightingData ve ReflectionProbe-0 temizlendi, Lighting ayarlarında Baked GI ve Realtime GI kapalı.
   ⚠ Directional Light (sahne kökü, bütün katlar): Realtime, Soft gölge, #F5F7FA, şiddet 1.1, shadow strength 0.5, açı aynı (50, 330).
   ⚠ Environment Lighting (sahne geneli): Trilight, Sky #C8D4DC, Equator #A0ABB2, Ground #6E757C. Fog kapalı.
   ⚠ Global Volume (`Art/Rendering/Level/GameScene_Atmosphere_Volume.asset`, bütün katlar): Saturation 0, Contrast +3, Vignette 0.10, Bloom 0.12 (threshold 1), Neutral tonemap. Ek olarak Post Exposure −1 EV. Bu ayar istenmemişti. Ekledim çünkü tek güneş ve bu ambiyans renkleriyle görüntü ÖNCE'den %60 parlak çıkıyordu (ortalama 122). −1 EV ile 86–90'a, yani ÖNCE'ye yakın bir seviyeye indi. İstenirse 0'a çekilebilir.
   ⚠ PC_RPAsset: v1'deki gölge mesafesi 40 m ve 2 kaskad ayarı aynen duruyor (ÖNCE 50 m / 4).
3. **Cutaway yerine X-Ray.** `LevelCutawayFeeder` kameradan kaldırıldı, script ve shader silindi. Yeni `Scripts/Level/HeroXRaySilhouette.cs` Main Camera'da duruyor. Bu script yalnızca yerelde çalışır: 0.5 sn'de bir sahnedeki `BaseHero`'ları bulur ve her kahraman sprite'ına `CTIS/XRaySilhouette` materyalli bir ikiz SpriteRenderer ekler. Shader'da ZTest Greater, ZWrite Off ve alfa karışımı var; renk camgöbeği (0.30, 1.0, 0.85, α 0.45). Layer, Renderer Feature ya da oyun kodu değişmedi. İleride gelecek oyuncular da `BaseHero` olduğu için otomatik kapsanıyor. Zemin altına sarkan sprite pikselleri silüet çizmiyor (`_MinWorldY` 0.03).
4. **Detaylandirma.** Araç: `Editor/Level/LevelFloorOptimizer.cs`.
   a) Materyal: dokusuz ve opak 27 URP/Lit materyal tek `M_DetayPalet` materyalinde toplandı. Renkler 32×32 point-filtreli bir palet dokusunda; metallic ve smoothness ikinci bir dokuda tutuluyor, böylece çelik ve alüminyumun parlaklığı korunuyor. Kalan materyaller: dokulu olanlar (mantar pano, soyut tablo, Atatürk portresi, 3 otomat), cam, iki tonlu duvar ve TMP. Hepsi SRP Batcher uyumlu.
   b) Mesh: renderer'lar 28 m hücre ve materyale göre `Kat_Zemin/Optimize_Gorsel/Detay_Chunks/Chunk_XX_YY_<Mat>` altında birleştirildi (32-bit index, `Generated/Level/Kat_Zemin/Detay_*.asset`). Orijinallerde yalnızca MeshRenderer kapalı. TMP yazıları (66 + 8 alt mesh) çalışma zamanında üretildiği için birleştirilmedi.
   c) Collider: `Sinif_Mobilyalari` altında birden fazla parça collider'ı olan 27 grubun (çalışma masaları, paravanlar vb.) 54 parça collider'ı kapatıldı. Her gruba `_SadeCollider` adlı tek bir BoxCollider eklendi. Kutu, mesh'e değil eski collider'ların birleşimine oturtuldu, böylece yürünebilir alan neredeyse hiç değişmedi. Tek collider'lı sıralar olduğu gibi kaldı. Pano, tablo, tabela ve lambalarda collider yok, araç bunu her çalışmada doğruluyor.
   d) Gölge: Detaylandirma'da yalnızca banko ve otomat setlerinin chunk'ları gölge atıyor. Diğer bütün prop'lar ve yazılar Cast Shadows Off.
   e) Diğer katlar: Unity menüsünde `CTIS > Level Optimizer > Secili Kati Optimize Et`. Hierarchy'de katın içinden bir obje seçip çalıştırmak yeterli; `Secili Katta Geri Al` ile geri alınır. Kat_Bodrum (247 renderer, 1 materyal) ve Kat_1 (259 renderer, 1 materyal) yalnızca duvar ve döşemeden oluşuyor, Detaylandirma yok. Bu katlarda yalnız yapı chunk'ı kazanç sağlar (yaklaşık 250 → 40 renderer). Sahnede Kat_2 yok.
5. **NavMesh ve occlusion.** Collider değiştiği için NavMesh yeniden bake edildi (yöntem v1 ile aynı). Kapı yolu 48/48. Eski occlusion verisi silinen renderer'lara bağlı olduğu için occlusion yeniden bake edildi.

## Doğrulama
- `slabOverlaps=0 parallelWallOverlaps=0 wallHits=0 trigOverlaps=0`: Faz 1, 2, 4 sonunda ve final.
- `KatZeminDoorPassageTests.KatZemin_Has48Doors_AllPassableByTestHero`: Passed.
- NavMesh kapı yolu 48/48.
- Yedek sahneyle karşılaştırma: 246 transform/collider (duvar, döşeme, Kat_Gecis_Noktalari, Engelleyici_Merd) → fark 0. Engelleyici_Merd ×6: MeshRenderer kapalı, collider açık. FloorTransitionZone ×6: açık ve trigger.
- Main Camera konumu ve CinemachineBrain v1 öncesiyle aynı, far 60.

## Geri alma
- Görsel ve collider: `CTIS > Kat_Zemin Pilot > Gorseli Geri Al`. Duvar, döşeme ve detay renderer'ları açılır, `_SadeCollider`'lar silinir, parça collider'lar açılır, `Optimize_Gorsel` kapanır. Gölge ayarları bununla geri gelmez.
- Işıklar: `_DevreDisi_Isiklar` objesini açmak 55 ışığı geri getirir.
- Tamamı: `git checkout main -- Assets/_Project/Scenes/GameScene.unity Assets/Settings/PC_RPAsset.asset`. Yedek kopya `Backups/GameScene_pre_KatZemin_20261217.unity` olarak da duruyor (git dışında).

## __SORU__
1. Post Exposure −1 EV'yi bırakayım mı? Bırakmazsam görüntü ÖNCE'den belirgin biçimde parlak kalıyor (bkz. Faz 2).
2. Banko setindeki cam ve portre parçaları da banko chunk'ı içinde gölge atıyor. Gölgeyi yalnız opak gövdeyle sınırlamamı ister misiniz?
3. Silüet testinde Test_Hero sprite'ının alt yarısı zeminin altında kaldı (pivot ortada, kök y 0.226). Bu durum X-Ray'den bağımsız, mevcut kahraman kurulumundan geliyor ve oyunda bacakların görünmemesine yol açabilir. Kontrol edilmesi gerekebilir.
4. v1'deki 4 kontrol tanımı ve diğer açık sorular `RAPOR_v1.md` içinde geçerliliğini koruyor.
