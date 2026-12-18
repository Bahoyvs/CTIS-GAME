# Chapter 1 (Stage 1 – Regular Stage) Durum Analizi ve Tamamlama Planı

_17.12.2026 · Salt okunur inceleme. Hiçbir script, prefab, sahne, materyal, shader ya da ayar değiştirilmedi. Bake yapılmadı. Kaynak dal: `claude/project-thread-q3lmv7` (son commit `3b1fbd0`). Sahne açık editörden (MCP for Unity, TCP 6402, `execute_code` ile salt okunur sorgular) okundu._

**Etiketler:** `DOĞRULANDI` = dosya ya da canlı sahne sorgusuyla görüldü · `DOĞRULANMADI` = çalışma zamanında (Play Mode / çok oyunculu) test edilmedi, kod okumasından çıkarım · `__SORU__` = karar bekliyor.

**Terim:** GDD'de "Chapter" yok. Run 4 **Stage**'den oluşur ve ilki her zaman **Regular Stage**'dir [`Documentation/CTIS-GDD/01-stages.md:5-17`]. Bu raporda **Chapter 1 = Stage 1 (Regular Stage)** kabul edildi (bkz. __SORU__ S-01). Kodda karşılığı "Section 1"dir (`SectionManager`).

---

## 1. Yönetici Özeti

**Gerçek mesafe:** Chapter 1 bugün **baştan sona oynanamıyor ve kazanılamıyor.** Savaşın kendisi (2 kahraman, 26 düşman tipi, spawn director, Pixel Point düşürme, kat geçişi) çalışır durumda. Ancak Stage'i bitiren zincirin dört halkasının hiçbiri yok: Vending'e para yatırma, boss çağırma, boss, Stage tamamlama. Kaybetme koşulu da yok. Tahminen **3 P0 fazı** (altyapı/test → ekonomi+boss döngüsü → ölüm/kayıp+kat sağlamlaştırma) sonunda 2–4 kişilik oynanabilir dilim çıkar. Kaba tahmin: tek geliştiriciyle 3–5 hafta (VARSAYIM; en büyük kalem Wall Weaver).

**En büyük 5 bloklayıcı**
1. **Stage döngüsü dört yerden kopuk.**
   - Vending'e para yatıran kod yok. `VendingMachine.DepositLocal` hiçbir yerden çağrılmıyor (grep = 0).
   - Sahnedeki tek Vending Machine `(0.5, 0.95, 0.5)` noktasında, binanın köşesinde. Oyuncu spawn'ından NavMesh yolu `PathPartial`, yani erişilemiyor.
   - `OnBossThresholdReached` olayını dinleyen yok.
   - `Scripts/Bosses/` klasörü boş.
   - `SectionManager.ServerCompleteCurrentSection` hiçbir yerden çağrılmıyor.
2. **Kaybetme koşulu ve Glitch Form yok.** Bütün takım ölünce hiçbir şey olmuyor. Ölen kahramanın girdisi tamamen kesiliyor (`HeroController.cs:227`). GDD'deki Glitch Form'da ise ölü kahraman hareket edebilmeli.
3. **3 ve 4 oyuncu lobiden geçemiyor; tek oyuncu da başlatamıyor.**
   - Katalogda 2 kahraman var, ama seçim benzersiz olmak zorunda (`LobbyNetworkManager.cs:189`). Ready olmak için de seçim şart (`:204`). Sonuç: 3. oyuncu hiç ready olamaz ve `StartGame` hep reddedilir.
   - `MinPlayers = 2` olduğu için tek kişilik test lobiden başlatılamıyor (`NetworkGameManager.cs:25`).
   - GameScene'de NetworkManager yok, bu yüzden sahne doğrudan Play'e alınamıyor.
4. **Bodrum ve Kat_1'de düşman AI'ı için zemin hazır değil.**
   - Bu iki katın NavMesh'i duvarları içermiyor (`collect=Children`, yalnız `Zemin_Doseme`). Hesaplanan yol 11–12 duvar collider'ının içinden geçiyor.
   - Tüm sahnede 1 SpawnNode var, o da Kat_Zemin'de. Bodrum ve Kat_1'de hiç yok.
5. **Kat geçişi düşman tarafıyla bağlanmamış.**
   - Eski kattaki düşmanlar threat bütçesini ve `maxAliveEnemies` sayacını işgal etmeye devam ediyor. Threat'i olan düşman 250 m ötedeki hedefi kovalıyor.
   - Kat_1'de yan yana iki zon arasında 0.1 m boşluk var; ikisi aynı anda tetiklenebilir.
   - Kat_2 ve Yangın merdiveni sahnede yok. Kat_1'de "Hedef_Kat_2" ve "Hedef_Yangin" adlı 4 zon, kat içinde başka bir merdivene ışınlıyor (placeholder).

**İyi haberler (DOĞRULANDI)**
- `FloorTransitionZone` sunucu otoritesi, yeniden doğrulama, ölüleri de taşıma ve fade/teleport sırası sağlam kurulmuş.
- Zon objelerinde kinematic Rigidbody var. Bu sayede uzak oyuncunun kahramanı (sunucuda CharacterController'ı kapalı) da trigger'a yakalanıyor.
- Savaş, hasar, AI ve status sunucu otoritesinde.
- Düşmanlar için NGO uyumlu havuz (`NetworkEnemyPool`) var.
- Kat_Zemin performans pilotu tamamlandı: 6570 → 293 renderer.

---

## 2. GDD vs. Codebase Kapsam Tablosu (Chapter 1)

Kaynak: güncel GDD `Documentation/CTIS-GDD/` (proje kuralı: GDD esastır). `CTIS-GDD-Full.md` ile 19 ayrı dosya tutarlı; her dosyanın gövdesi Full içinde birebir bulundu. `Docs/AI_Context/` bunun özetidir.

| # | GDD gereksinimi (Stage 1) | GDD kaynağı | Durum | Kanıt |
|---|---|---|---|---|
| 1 | Stage 1 her zaman Regular Stage | `01-stages.md:8` | Tamamlandı | `EnvironmentManager` Section 1 = "Intact C-Building" |
| 2 | Düşman havuzu: Regular Enemies (27) | `01-stage-regular.md:3`, `07-enemies.md` | Kısmen Hazır | 26 prefab (`Prefabs/Enemies/Roster/Zmb_*`), Pegasus yok. `Enc_Sec1.asset` yalnız 9 tip kullanıyor |
| 3 | Düşman öldür → Pixel Points | `01-stages.md:15` | Tamamlandı | `EnemyLootDropper` (5–15 PP), `PixelPointPickup`, `PlayerEconomy` |
| 4 | Vending'de PP harca → Stage Boss çağır | `01-stages.md:16` | **Eksik / Bozuk** | `DepositLocal` çağrısız, makine erişilemez (PathPartial), havuz makine başına (`VendingMachine.cs:40`) |
| 5 | Stage Boss: Wall Weaver (7 yetenek) | `01-stage-regular.md:5-49` | **Eksik** | `Scripts/Bosses/`, `Data/Bosses/` boş |
| 6 | Boss dövüşünde horde durur | `01-stages.md:26` | Eksik | `SpawnDirector`'da pause API yok |
| 7 | Boss Reward: Monolith Shard (run boyu) | `01-stage-regular.md:51-53`, `01-stages.md:27` | Eksik | — |
| 8 | Boss ölümü → sonraki Stage | `01-stages.md:5,19` | Kısmen Hazır | `SectionManager.ServerCompleteCurrentSection` (`:121`) var, çağrılmıyor |
| 9 | Ölü kahraman: Glitch Form (görünmez, yalnız hareket) | `01-stages.md:31` | Eksik | `BaseHero.DiedClientRpc` "MVP: leave the body" (`BaseHero.cs:140`). Düşman hedeflemesi ölüleri zaten atlıyor (`BaseEnemy.cs:327`) |
| 10 | PP ile revive (yöntem/bedel TBD) | `01-stages.md:32` | Eksik + GDD'de TBD | Yalnız Section geçişinde tam HP revive var (`SectionManager.cs:150`) |
| 11 | Ölü, sonraki Stage başında döner | `01-stages.md:30` | Kısmen Hazır | `ReviveAndTeleportAll` var, tetiklenmiyor |
| 12 | Kaybetme koşulu (takım wipe) | **GDD'de tanımsız** | Eksik + __SORU__ | Finale dışında Game Over kodu yok |
| 13 | Roll: 1 charge, 8 s (Commander 5 s) | `00-overview.md:25` | GDD ile Çelişiyor | `HeroController.PerformRoll` (`:324`) CD yok (C-13) |
| 14 | Block (Barrier, sağ tık) | `00-overview.md:26` | Eksik | MVP'de Barrier yoksa gerekmez (input'ta sağ tık yok) |
| 15 | Stun Safety Rule (değerler TBD) | `00-overview.md:19` | Eksik + TBD | Wall Weaver stun zinciri nedeniyle Chapter 1 için önemli |
| 16 | Boss Stagger / boss bağışıklıkları | `00-overview.md:20-24` | Eksik | Boss çatısıyla gelir |
| 17 | Dost ateşi yok | `00-overview.md:27` | Tamamlandı (kod okuması) | `Core/Abilities/Delivery/TeamFilter` |
| 18 | Teacher's Office + item (her Stage'de) | `00-overview.md:91`, `05-items.md` | Eksik | `Scripts/Items/` boş, `ItemData` şeması GDD'ye uymuyor (C-34) |
| 19 | XP / Level (~20/run), Skill Tree | `00-overview.md:93-96`, `06-skill-tree.md` | Eksik (GDD'de "Concept") | Yalnız `SkillNodeData` şeması |
| 20 | Label sinerjileri | `04-labels.md` | Eksik | Chapter 1 dışı tutulabilir |
| 21 | Spawn Zone oyuncuya görünür | `00-overview.md:62` | Kısmen Hazır | `SpawnNode` (hackable) var, sahnede 1 adet |
| 22 | 4 oyuncu co-op | `00-overview.md:5` | **Bozuk / Riskli** | 3–4 oyuncu lobide kilitleniyor (bkz. §3.1) |
| 23 | Stage 2/3 biyomu kahraman seçiminden önce açıklanır | `01-stages.md:10` | GDD ile Çelişiyor (C-07) | Chapter 1'i bloklamaz |
| 24 | Çok katlı harita | GDD'de çelişkili (C-10): `00-overview.md:139` açık soru | __SORU__ | 🔒 Sahnede Kat_Bodrum, Kat_Zemin, Kat_1 var |
| 25 | Ses ipucuna görsel karşılık | `00-overview.md:15` | Eksik | Yalnız 2 script `AudioSource` kullanıyor |

**Kat_2 ve diğer katlar (DOĞRULANDI, canlı sahne)**
- Sahnede aktif kat kökleri: `Kat_Bodrum` (X −250), `Kat_Zemin` (X 0), `Kat_1` (X 250).
- **`Kat_2` ve Yangın kat yok.**
- Ayrıca pasif bir eski düzen duruyor: `Level_Sec01`. İçinde 6 pasif FTZ ve 3 NavMeshSurface var.
- Kat_1'deki şu 4 zon kendi katına ışınlıyor:
  - `TransitionZone_Merd_02/05_…__Hedef_Kat_2`
  - `TransitionZone_Merd_01/06_…__Hedef_Yangin`
- GDD hangi katın hangi Stage'de kullanıldığını söylemiyor. Kat_2'nin Chapter 1'e girip girmediği tasarım kararı (__SORU__ S-03).
- Not: `Docs/AI_Context/LEVEL_INPUTS.md` ve `PROJECT_MAP.md` "5 kat, 15 Vending" diyor. Canlı sahnede ise 3 kat ve 1 Vending var; o dokümanlar eski.

---

## 3. Sistem Bazlı Denetim

### 3.1 Networking ve Multiplayer (NGO 2.13, direkt IP)

**Mevcut**
- **Oturum akışı:** MainMenu (Host/Join, IP+port, varsayılan 7777) → `nm.SceneManager.LoadScene(Lobby)` → Lobby (isim, kahraman, ready) → `StartGame` → GameScene (`LoadSceneMode.Single`).
  - Kaynak: `UI/MainMenu/MainMenuManager.cs:61-94`, `Lobby/LobbyNetworkManager.cs:220-233`.
- **NetworkManager:** yalnız MainMenu sahnesinde (`MainMenu.unity:497`). Ayarlar: TickRate 30, ConnectionApproval açık, `ForceSamePrefabs`, prefab listesi `DefaultNetworkPrefabs.asset`.
- **Bağlantı onayı:** `MainMenuManager.ApproveConnection` (statik).
  - 4 kişi sınırı (`:125`).
  - GameScene aktifken yeni katılıma izin yok (`:133`), yani late-join kapalı.
  - `NetworkGameManager.HandleConnectionApproval` hiç bağlanmamış (ölü kod).
- **Otorite dağılımı (DOĞRULANDI, kod):**

| Alan | Model | Kanıt | Risk |
|---|---|---|---|
| Hareket | Owner-authoritative | `Core/Network/ClientNetworkTransform.cs` | Hız/teleport hilesi mümkün; co-op'ta kabul edilmiş |
| Nişan | Owner, 14 Hz quantize byte | `HeroController.SendAimIfNeeded` | — |
| Ateş/hasar | Server (`AttackServerRpc`, CooldownManager) | `HeroController.cs:460-505` | aimPoint istemciden geliyor, ama hasarı sunucu hesaplıyor |
| Can/ölüm | Server NetworkVariable | `BaseHero.cs:33,110-133` | Legacy `[ClientRpc]` kullanımı (çalışır) |
| Pixel Point cüzdanı | **Owner-write** NetworkVariable | `Economy/PlayerEconomy.cs:32` | İstemci kendi bakiyesini yazar → sınırsız PP hilesi |
| Vending yatırma | Server RPC, ama miktar istemci beyanı | `VendingMachine.cs:97` | Tek çağrıda 500'e kadar sahte yatırma |
| Kat geçişi | Server doğrular, owner'a hedefli teleport RPC | `FloorTransitionZone.cs:251-342` | Bkz. aşağı |
| Düşman AI/spawn | Server | `BaseEnemy.cs:250`, `SpawnDirector.cs:167` | — |

- **`FloorTransitionZone` (DOĞRULANDI: kod + 16 aktif zon)**
  - `_netReady`, `_netAliveInside`, `_netAliveTotal`, `_netConsumed` sunucu-yazar NetworkVariable'lar.
  - `RequestTransitionRpc` gönderen istemcinin canlı olduğunu ve zonun içinde durduğunu yeniden doğruluyor (`:259-268`).
  - Teleport `TeleportLocalHeroRpc` ile owner'a gidiyor. Sırası: CC kapat → konumu yaz → `Physics.SyncTransforms` → CC aç (`:329-342`).
  - Bütün zonlar `oneShot=False`, kinematic Rigidbody var, layer Default.
  - Disconnect anında `_heroesInZone` içindeki despawn edilmiş referanslar budanıyor (`:180`).

**Eksikler ve riskler (1/2/4 oyuncu)**
1. **4 oyuncu imkânsız (DOĞRULANDI, mantık).** Katalogda 2 kahraman var (`HeroCatalog.asset`), seçim benzersiz (`LobbyNetworkManager.cs:189`), ready için seçim şart (`:204`), `StartGame` herkesi ready istiyor. Bu yüzden 3. ve 4. oyuncu oyuna giremez.
2. **Tek oyuncu imkânsız.** `MinPlayers = 2` (`NetworkGameManager.cs:25`, `LobbyNetworkManager.cs:224`). GameScene'de NetworkManager yok; `PlayerSpawner` "No NetworkManager" hatası verir. Hızlı iterasyonu engelliyor.
3. **Oturum düşmesi GameScene'de ele alınmıyor (DOĞRULANMADI, kod okuması).**
   - Disconnect handler'ları yalnız MainMenu ve Lobby nesnelerinde var; `LoadSceneMode.Single` ile bu nesneler yok oluyor.
   - Host çıkarsa istemci ölü bir oturumda GameScene'de kalır.
   - `NetworkSessionManager` hiçbir sahnede yok (ölü kod).
4. **`SessionState` hiç `InRun` olmuyor.** `NetworkGameManager.StartRun()` hiçbir yerden çağrılmıyor (grep = 0). Durumu dinleyen sistemler yanlış veri okur.
5. **Teleportta interpolasyon (DOĞRULANMADI).**
   - Kahramanın `ClientNetworkTransform` ayarı `Interpolate=1`. Teleport ise düz `transform.position` atamasıyla yapılıyor (NGO'nun teleport yolu kullanılmıyor).
   - Uzak peer'lar 250 m'lik bir kayma görebilir. 0.5 s siyah ekran bunu büyük olasılıkla gizler, ama gecikmeli istemcide fade bitince hâlâ kayıyor olabilir.
6. **Kat_1'de çift tetik (DOĞRULANDI: geometri; davranış DOĞRULANMADI).**
   - `…Merd_02…Hedef_Kat_2` (x 315.3, genişlik 2.2) ile `…Merd_03_D_Merkez_Inis…Hedef_Kat_Zemin` (x 317.6, genişlik 2.2) arasında 0.1 m boşluk var. `Merd_05` (384.2) ile `Merd_04` (381.9) arasında da aynı durum.
   - Kahraman kapsülünün çapı 0.36 m, yani iki zona birden girebiliyor. Her zon kendi `InputSystem_Actions` örneğiyle F'yi dinliyor, iki RPC de geçerli. Sonuç: iki ayrı ışınlanma, son gelen kazanır.
   - Çözüm kodda olmalı (global tek-geçiş kilidi). 🔒 Zon kutularına dokunulmamalı.
7. **Ölüler de ışınlanıyor.** Bu, GDD kat kuralına uygun (`:282`). Glitch Form yokken ölü kahraman yeni katta da donmuş durur.
8. **Late-join/reconnect yok.** Bu bilinçli bir tercih (approval). Kopan oyuncu oturuma geri dönemez; takım N−1 ile devam eder.
   - FTZ ve düşman hedeflemesi `ConnectedClientsList` üzerinden döndüğü için kopma sonrası kilitlenme beklenmiyor (DOĞRULANMADI).
9. **Bant genişliği (DOĞRULANDI: ayarlar; sayılar TAHMİN).**
   - Düşman `NetworkTransform` ayarı (`Zmb_Grunt.prefab`): pozisyon, rotasyon ve ölçeğin 9 ekseni senkron, half precision kapalı, `PositionThreshold 0.001`, reliable delta.
   - Sprite'lar billboard ve yön zaten `_netFacing` byte'ıyla gidiyor, yani rotasyon/ölçek senkronu gereksiz.
   - Encounter limiti `maxAliveEnemies 30`. 30 düşman × 30 tick × ~25 B ≈ 22 KB/s/istemci (TAHMİN). 4 oyuncuda host upload ≈ 70 KB/s.
   - 60+ düşmanda ayar optimizasyonu şart; 100+ düşmanda merkezi toplu senkron düşünülmeli.
10. **Paketler.**
    - `services.multiplayer 2.2.4` kurulu ama kullanılmıyor; Relay yok.
    - `unity-mcp` `#main` dalına pinli.
    - MPPM senaryosu (`Assets/Settings/PlayMode/Multiplayer.asset`) boş: local/editor instance tanımı yok. Yine de bir sanal oyuncu klonu (`Library/VP/mppm77f1e8b1`, port 6401) çalışıyor.

### 3.2 Character Systems

**Mevcut**
- **Kahramanlar:** `BaseHero` (abstract NetworkBehaviour: HP, ölüm, heal, revive, speed buff) → `HeroController` (input, iso hareket, aim, Roll, saldırı RPC) + `HeroStatController` + `AbilityController` / `PassiveController` / `StatusEffectController`.
- **Katalogda 2 oynanabilir kahraman:** `Hero_Bahadır.prefab`, `Hero_Gobluna.prefab`.
  - CC değerleri: Height 0.96, Radius 0.17, Slope 45, Step 0.3. Ek olarak trigger olmayan bir `CapsuleCollider` (r 0.18) var, Rigidbody yok, Player layer (7).
  - `Test_Hero.prefab` aynı CC değerlerine sahip, ama katalogda ya da sahnede kullanılmıyor (GUID taraması = 0).
- **Kerem ve AP:** yalnız Primary Attack controller'ları var, prefab yok.
- **Yerel izolasyon (DOĞRULANDI, kod + sahne)**
  - Input: yalnız owner `_input.Player.Enable()` çağırıyor (`HeroController.cs:160`).
  - CC yalnız owner'da açık (`:137`).
  - Kamera: `CameraModeController` yalnız owner'da `MainIsoCam` Follow'unu alıyor. Ortho 8, offset (−10, 14, −10), rotasyon 45/45.
  - HUD: `PlayerHUDController` yalnız `IsOwner` olan kahramana bağlanıyor.
  - Sahnede tek `AudioListener` var (Main Camera), yani her istemcide 1 tane (doğru).
- **Duvar arkası görünürlük:** `LevelCutawayFeeder` kaldırıldı. Yerine `Scripts/Level/HeroXRaySilhouette.cs` (Main Camera'da, yalnız yerel) geldi. 0.5 s'de bir `BaseHero` taraması yapıp camgöbeği ZTest-Greater ikiz sprite ekliyor [`Docs/Level/KatZemin_Pilot/RAPOR.md` §Faz 3].
- **Input bağları (DOĞRULANDI, `Assets/InputSystem_Actions.inputactions`)**
  - Interact = **F** (Hold) ve gamepad North.
  - Skill2 = **E**, Skill1 = Q, Ultimate = X, Roll = Left Shift.
  - Previous = 1, Next = 2.
  - Prompt metni binding'den okunuyor (`TransitionPromptUI.cs:54`). FTZ kod yorumlarındaki "Hold E" eski.

**Eksikler ve riskler**
1. **F/E çakışması yok** (Interact F, Skill2 E). Yine de iki risk var:
   - Vending etkileşimi eklenince de F kullanılacak; FTZ ile aynı anda menzilde olunursa ikisi birden tetiklenir.
   - GDD item tuşları 1/2/3, ama 1 ve 2 şu an Previous/Next'e bağlı.
2. **Gamepad yarım.**
   - Aim'e `<Gamepad>/rightStick` bağlı, ama kod Aim'i mutlak ekran koordinatı olarak okuyor (`HeroController.UpdateAim` → `ScreenPointToRay`). Sağ stick ile nişan bozuk.
   - Roll, Skill1, Skill2 ve Ultimate'in gamepad bağı yok.
   - Roll ile Sprint aynı tuşta (Left Shift).
3. **Ölüm döngüsü yok.**
   - Ölünce input tamamen kesiliyor (`HeroController.cs:227`).
   - Glitch Form (yalnız hareket, düşmana görünmez), izleyici modu, PP revive ve wipe → Game Over yok.
   - `TeammatePanelController` hiçbir sahnede yok, takım durumu HUD'da görünmüyor.
4. **Roll'da cooldown yok** (C-13). Commander 5 s / diğerleri 8 s kuralı yok.
5. **Kahraman sayısı.** GDD MVP muhtemelen 8 kahraman (`Docs/AI_Context/README.md` kural 4). Bugün 2 kahraman var; 4 kişilik test için en az 4 seçilebilir kahraman ya da aynı kahramanı tekrar seçebilme gerekli.
6. **`isoCamera = Camera.main`** (`HeroController.cs:114`). Finale'nin Spirit kamerası gibi ikinci bir kamera eklenirse nişan bozulur. Chapter 1 için düşük risk.
7. **Animasyon, VFX ve ses kancaları:** 8 yön sprite (`IsometricSprite8Dir`), `WeaponVisualController` ve `GameFeelManager` (shake) var. SFX neredeyse yok (2 script `AudioSource` kullanıyor). Müzik var (`MusicDirector`).

### 3.3 Enemy Systems ve Horde/Wave Yönetimi

**Mevcut**
- **Düşmanlar:** 26 Regular düşman (`Data/Enemies/Roster/`, `Prefabs/Enemies/Roster/Zmb_*`) ve 13 davranış bileşeni (`Scripts/Enemies/Roster/`). HP değerleri GDD ile birebir (`Docs/AI_Context/PROJECT_MAP.md` §4.2).
- **`BaseEnemy` (sunucu FSM: Idle / Chase / Attack / Dead):**
  - Retarget aralığıyla hedef seçiyor: mesafe − threat × ağırlık, stealth olanı atlıyor (`BaseEnemy.cs:320-356`).
  - Hitstun ve Stun durumunda beyin duruyor.
  - Ölümde `Despawn(true)` çağrılıyor, havuza dönüyor.
  - Client'ta agent kapalı.
- **`SpawnDirector`:**
  - Threat Capacity bütçesi (`Enc_Sec1`: 14), `maxAliveEnemies` 30, aralık 2–5 s.
  - Mesafe bandı 6–40 m. Attention sayacı ve özel havuz.
  - `useFrustumCheck = False`: ekranda spawn'a izin var, giriş animasyonuyla örtülüyor.
- **`NetworkEnemyPool`:** NGO prefab handler'ı ile ön ısıtma yapıyor (`Scripts/Enemies/Spawning/NetworkEnemyPool.cs`).

**Eksikler ve riskler**
1. **Boss yok.** Wall Weaver, boss çatısı (HP barı, Stagger, bağışıklık kuralları) ve horde pause yok.
2. **NavMesh (DOĞRULANDI, canlı sorgu)**

   | Kat | NavMeshSurface | Toplama | NavMesh köşe sayısı | Durum |
   |---|---|---|---|---|
   | Kat_Zemin | `Kat_Zemin/Zemin_Doseme` | Volume + PhysicsColliders | 2220 | Duvarlar dahil; Merd_01→Merd_06 yolu 190 m / 8 köşe (düz çizgi 166 m) |
   | Kat_Bodrum | `Kat_Bodrum/Zemin_Doseme` | Children + RenderMeshes (yalnız döşeme) | 176 | **Bozuk:** yol 166.5 m, 2 köşe, düz çizgide 12 collider kesiyor |
   | Kat_1 | `Kat_1/Zemin_Doseme` | Children + RenderMeshes | 233 | **Bozuk:** yol 166.8 m, 3 köşe, düz çizgide 11 collider kesiyor |
   | Level_Sec01 (pasif) | 3 adet | — | — | Eski, devre dışı |

   Katlar arasında NavMesh bağlantısı yok. Bu, ışınlanmalı tasarım için doğru; ama düşman katlar arası takip edemez.
3. **Spawn noktaları:** tüm sahnede 1 `SpawnNode` var: `SpawnNode_Wall_1` (102.4, 0.5, −25.0), Kat_Zemin, `nodeType=All`. Bodrum ve Kat_1'de 0. Bu katlara geçen takım hiç düşmanla karşılaşmaz. `FloorSpawnNodeTag` yalnız Finale'de kullanılıyor.
4. **Kat geçişinde eski kat düşmanları (DOĞRULANMADI, kod okuması).**
   - `SweepDeadEntries` (`SpawnDirector.cs:403`) yalnız ölüleri temizliyor. Eski kattaki canlı düşmanlar threat bütçesini ve 30 düşmanlık sınırı işgal ediyor (`:320`).
   - Threat'i olan düşman 250 m ötedeki kahramanı hedef tutuyor (`BaseEnemy.cs:335`). Bağlantısız NavMesh'te her karede `SetDestination` çağırıyor (`:400`): boşa CPU ve kısmi yol.
   - Hazır çözüm aynı dosyada: `SetActiveFloor` → `ServerDespawnAllRegistered` (`SpawnDirector.cs:232-240`). Bugün yalnız Finale bunu çağırıyor.
5. **Oyuncu sayısına göre ölçek yok.** `threatCapacity` 1 ve 4 oyuncuda aynı. GDD bir kural vermiyor (__SORU__ S-10).
6. **Stagger, Stun Safety, elit azalan getiri** yok (GDD değerleri TBD).
7. **Hasar ve vuruş:** sunucu tarafında doğrulanıyor. Melee düşman mesafe kontrolüyle vuruyor, collider'a bakmıyor (`BaseEnemy.cs:408-413`). Bu yüzden uzak kahramanın sunucuda kapalı CC'si sorun yaratmıyor. İstemci isabet hissi için tahmin (prediction) yok; vuruş efektleri `HitReactionClientRpc` ile geliyor, gecikmede ~RTT kadar geç görünür.
8. **Horde performansı:** her düşmanın kendi `Update`'i var. Animator yok (sprite tabanlı). 30 düşmanda sorun beklenmiyor. Ölçüm yok (DOĞRULANMADI).

### 3.4 Level, Akış ve Bölüm Geçişleri

**FTZ eşleşme tablosu (DOĞRULANDI, 16 aktif zon)**

| Kaynak kat | Zon | Hedef |
|---|---|---|
| Zemin | Merd_01 Yangin_KB | Bodrum Merd_01 |
| Zemin | Merd_02 Merkez_Inis | Bodrum Merd_02 Cikis |
| Zemin | Merd_03 Merkez_Cikis | Kat_1 Merd_03 Inis |
| Zemin | Merd_04 Merkez_Inis | Bodrum Merd_04 Cikis |
| Zemin | Merd_05 Merkez_Cikis | Kat_1 Merd_04 Inis |
| Zemin | Merd_06 Yangin_KD | Bodrum Merd_06 |
| Bodrum | Merd_01 / 02 / 04 / 06 | Zemin (karşılık gelen noktalar) |
| Kat_1 | Merd_03 Inis / Merd_04 Inis | Zemin Merd_03 Cikis / Merd_05 Cikis |
| Kat_1 | Merd_02 / Merd_05 "Hedef_Kat_2" | **Kat_1 içinde** birbirine (Kat_2 yok) |
| Kat_1 | Merd_01 / Merd_06 "Hedef_Yangin" | **Kat_1 içinde** birbirine (Yangın yok) |

- **Tek yönlü bağlantı yok.** Zemin ↔ Bodrum ve Zemin ↔ Kat_1 iki yönlü. Kat_1'de Kat_2/Yangın placeholder'ları kat içi döngü.
- **Oyun akışı halkaları**

| Halka | Durum | Kanıt |
|---|---|---|
| Ana menü → Host/Join | Var | `MainMenuManager` |
| Lobi (isim, kahraman, ready) | Var, 3–4 oyuncuda kilit | §3.1 |
| GameScene spawn | Var (2 spawn noktası, Kat_Zemin) | `Player Spawner` (98.2, −39) ve (101.7, −42.7), NavMesh üzerinde |
| Görev/hedef zinciri | **Yok** (GDD de Stage 1 için Vending → boss dışında hedef tanımlamıyor) | — |
| Vending → boss | Yok | §2 #4–5 |
| Stage Clear / Victory | Yok | — |
| Game Over | Yok | — |
| Retry / lobiye dönüş | Yalnız Finale `ResultsManager` (sahnede yok) | `Finale/ResultsManager.cs:70-77` |

- **Save/Checkpoint:** kalıcı save yok. Rogue-lite run için Chapter 1'de gerekmiyor (VARSAYIM). Minimum ihtiyaç: run içi Stage geçişinde PP ve Boss Reward'ın taşınması (henüz bu sistemler yok).
- **Sahne artıkları:** pasif `Level_Sec01` içinde 6 pasif FTZ NetworkObject ve 3 NavMeshSurface var. Ayrıca kökte 3 test `PixelPointDrop` duruyor. `SampleScene` build listesinde.
- **Konsol (canlı):** 1 hata var: `[EnvironmentManager] Biome pool needs at least 2 entries (design: 5).` (`EnvironmentManager.cs:111`). Stage 2/3 biyom seçimi şu an çalışamaz. Chapter 1'i bloklamaz, ama Stage geçişinde sorun çıkarır.

### 3.5 UI, Ses ve Performans

**UI**
- `HUD_Canvas` içinde: Vitals, Infos, AbilityBar, TransitionPromptWidget. Ayrıca `PlayerEconomyUI` ve `FadeCanvas`/`ScreenFadeController` var.
- Eksik: takım paneli, Vending havuz barı ve prompt'u, boss HP barı, Stage Clear / Game Over ekranı, Glitch/revive göstergesi.

**Ses**
- `MusicDirector` (state tabanlı) var. SFX kancaları ve "ses ipucuna görsel karşılık" ilkesi karşılanmıyor.

**Performans**
- Kat_Zemin pilotu tamamlandı:
  - 293 renderer, 13 materyal, 1 Directional, 0 Point ışık.
  - Kamera far 60, occlusion bake edildi, gölge mesafesi 40 m / 2 kaskad.
- Kat_Bodrum ve Kat_1'de `Detaylandirma` yok; yalnız duvar ve döşeme var, yük düşük.
- **FPS, CPU ve GPU hiç ölçülmedi** [`RAPOR.md`]. Chapter 1 öncesi tek kritik perf işi: 4 oyuncu + 30 düşmanla gerçek ölçüm (Profiler + Network Profiler).

**Testler ve test araçları**
- EditMode: `Tests/Editor/KatZeminDoorPassageTests.cs`, tek parametreli test, 48 kapı. Asmdef `CTIS.Tests.Editor` yalnız test runner'a referans veriyor; oyun kodu Assembly-CSharp'ta.
- PlayMode testi yok. Ağ testi yok. MPPM senaryosu boş.
- Oyun kodu asmdef'siz; Core ↔ Heroes ↔ Enemies döngüsel bağımlı. Test asmdef'inin oyun koduna referans vermesi için önce asmdef ayrımı gerekir.

---

## 4. Bağımlılık Sıralı Tamamlama Planı

Efor/Risk: **D** düşük (≤1 gün), **O** orta (2–5 gün), **Y** yüksek (1+ hafta). 🔒 Hiçbir madde kat konumlarını, 1.55x ölçeği, `FloorTransitionZone` bileşen yığınını ya da `Engelleyici_Merd_*` yapısını değiştirmez. Sahneye dokunan işler (★) birbirleriyle paralel yürütülmemeli; aynı `GameScene.unity` dosyasında çakışırlar.

### P0 — Oynanabilir Çekirdek (başla → savaş → kat değiştir → boss → kazan/kaybet, 2–4 kişi)

| ID | Sistem | Görev | Dokunulacak / Eklenecek Dosyalar | Bağımlılık | Risk/Efor | Kabul Kriteri (1 / 2 / 4 oyuncu) |
|---|---|---|---|---|---|---|
| P0-01 | Network | Geliştirici başlatma: GameScene'de NetworkManager yoksa host kuran dev bootstrap; Debug'da `MinPlayers` 1; MPPM senaryosuna 4 instance | `Core/Network/NetworkGameManager.cs`, `Lobby/LobbyNetworkManager.cs`, yeni `Core/Network/DevSessionBootstrap.cs`, `Settings/PlayMode/Multiplayer.asset` | — | D | 1: GameScene'de Play → kahraman doğar. 2/4: MPPM ile tek tıkla bağlanır |
| P0-02 | Network/Lobby | 3–4 oyuncu kilidini aç: kahraman tekrar seçilebilsin (S-09) | `Lobby/LobbyNetworkManager.cs:189`, lobi UI | — | D | 4: dört oyuncu ready olup GameScene'e girer |
| P0-03 | Network | `StartRun()` GameScene açılınca çağrılsın; GameScene'de disconnect handler (istemci → MainMenu, host kapanınca herkes menüye) | `NetworkGameManager.cs`, yeni küçük `GameSessionWatcher` ya da `PlayerSpawner.cs` | P0-01 | D | 2/4: host Alt-F4 → istemci 5 s içinde menüde, hata yok |
| P0-04 ★ | Level/AI | Bodrum ve Kat_1 NavMesh'ini Kat_Zemin gibi Volume + PhysicsColliders ile yeniden bake et (geometriye dokunmadan) | Sahne: `Kat_Bodrum/Zemin_Doseme`, `Kat_1/Zemin_Doseme` NavMeshSurface | — | D | Merd_01→Merd_06 yolu duvar kesmez (raycast kesişimi 0); kapı testleri Bodrum/Kat_1 için de geçer |
| P0-05 ★ | Enemy/Level | Her kata spawn node (öneri 6–10/kat, `FloorSpawnNodeTag` ile); SpawnDirector takımın bulunduğu katı izlesin (FTZ başarılı geçişinde `SetActiveFloor` + eski kat despawn) | Sahne SpawnNode'ları, `FloorTransitionZone.cs` (yalnız sunucu olay yayını; yığın değişmez), `SpawnDirector.cs` | P0-04 | O | 1/2/4: her katta 20 s içinde düşman gelir; geçişten sonra eski katta canlı düşman 0; threat bütçesi sıfırlanır |
| P0-06 | Level/Network | FTZ sağlamlaştırma: global "geçiş sürüyor" kilidi (Kat_1'deki 0.1 m komşu zonlar); teleportta interpolasyonu kesen NGO teleport yolu | `Core/GameFlow/FloorTransitionZone.cs` (yalnız kod), `ClientNetworkTransform.cs` | — | D | 2/4: Kat_1 Merd_02/03 sınırında F → tek hedefe tek geçiş; uzak ekranda kayma görünmez |
| P0-07 ★ | Economy | Vending etkileşimi: F ile yatırma (owner `TrySpend` → `DepositLocal`), tek global havuz (S-06), makineyi erişilebilir yere taşı ve/veya Chapter 1 için sayı belirle, havuz barı + prompt | `Economy/VendingMachine.cs`, `PlayerEconomy.cs`, yeni `Economy/VendingInteractor.cs`, `UI/` prompt, sahne | P0-01 | O | 1/2/4: toplanan PP yatırılır; havuz tüm ekranlarda aynı; eşikte tek sefer olay |
| P0-08 | Boss | Boss çatısı: `BossBase` (HP NetworkVariable, boss HP barı, Stun/forced-move/execute/%HP bağışıklıkları, Stagger iskeleti), `SpawnDirector.SetPaused`, boss spawn noktası | yeni `Scripts/Bosses/BossBase.cs`, `BossSpawner.cs`, `SpawnDirector.cs`, `UI/BossHealthBar` | P0-07 | Y | 1/2/4: boss doğunca horde durur; boss HP barı herkeste aynı |
| P0-09 | Boss | Wall Weaver MVP: Tectonic Slam, Seismic Expanse, Concentric Spikes, Monolith Conjure (+ Demolition basit). Focal Fire ve Siphon Bulwark P1'e | yeni `Scripts/Bosses/WallWeaver/*`, `Data/Bosses/WallWeaver/*`, prefab | P0-08 | Y | 1/2/4: boss en az 3 farklı yetenek kullanır; hedef seçimi canlı oyuncular arasında dönüyor |
| P0-10 | GameFlow | Bağlantı: `OnBossThresholdReached` → `BossSpawner`; boss ölümü → `SectionManager.ServerCompleteCurrentSection` → "Stage 1 Tamamlandı" ekranı (Stage 2 yokken lobiye dönüş, S-05) | `BossSpawner.cs`, `SectionManager.cs`, yeni `UI/StageResultScreen` | P0-08, P0-09 | D | 1/2/4: boss ölünce ölüler tam HP döner, herkes aynı ekranı görür |
| P0-11 | Character | Glitch Form minimum: ölü kahraman hareket edebilir, saldırı/yetenek yok, düşman hedeflemez (zaten), yarı saydam görünüm, FTZ sayımına dahil değil (zaten) | `Heroes/Base/HeroController.cs:227`, `BaseHero.cs`, yeni `GlitchFormPresenter` | — | O | 2/4: ölen oyuncu dolaşır, kat geçişinde takımla gelir |
| P0-12 | GameFlow | Wipe → Game Over → Retry (lobiye `ResetToLobby` + sahne yükleme) (S-04) | yeni `Core/GameFlow/RunOutcomeManager.cs`, UI ekranı | P0-03, P0-11 | O | 1: ölünce Game Over. 2/4: son canlı ölünce herkes aynı ekrana; Retry ile lobiye dönülür |

### P1 — Tam Chapter 1 İçeriği ve Co-op Hissi

| ID | Sistem | Görev | Dosyalar | Bağımlılık | Risk/Efor | Kabul Kriteri |
|---|---|---|---|---|---|---|
| P1-01 | Boss | Wall Weaver'ın kalanı: Focal Fire (stun + aggro kilidi + 3 kaya), Siphon Bulwark (FP barı, kalan FP → kalıcı Shield), Demolition tam | `Scripts/Bosses/WallWeaver/*` | P0-09 | Y | GDD'deki 7 yetenek oynanır; değerler SO'da |
| P1-02 | Combat | Stun Safety Rule + Boss Stagger (değerler GDD TBD → SO'da varsayılan) | `Core/StatusEffects/StatusEffectController.cs`, `BossBase.cs` | P0-08 | O | 4: Wall Weaver zincir stun'ı kuraldaki sınırı aşmaz |
| P1-03 | Boss | Boss Reward: Monolith Shard (knockback hasarı −%25, mesafe −%15, knockback'te küçük Shield), run boyu | yeni `Core/Run/RunModifiers.cs`, `DisplacementEffectSO.cs` | P0-10 | O | Boss sonrası tüm oyuncularda aktif, Stage geçişinde korunur |
| P1-04 | Character | PP ile revive (yöntem ve bedel S-11) | `BaseHero.cs`, `PlayerEconomy.cs`, etkileşim | P0-11, P0-07 | O | 2/4: canlı oyuncu Glitch yanında F tutup PP harcayarak kaldırır |
| P1-05 | Character | Roll CD: 8 s, Commander 5 s (C-13) + HUD göstergesi | `HeroController.cs:324`, `AbilityBarController` | — | D | Roll CD sonrası tekrar kullanılabilir |
| P1-06 | Economy/Net | Sunucu taraflı cüzdan (owner-write NetworkVariable → server-write) ve Vending'in buna karşı doğrulanması | `PlayerEconomy.cs`, `VendingMachine.cs`, `PixelPointPickup` | P0-07 | O | İstemci PP değeri yazamaz; yatırma sunucu bakiyesinden düşer |
| P1-07 | Enemy | Oyuncu sayısına göre `threatCapacity` / `maxAliveEnemies` ölçeği (S-10) ve Enc_Sec1'e 26 tipin kademeli eklenmesi | `SpawnDirector.cs`, `Enc_Sec1.asset` | P0-05 | D | 1p ve 4p arasında belirgin yoğunluk farkı |
| P1-08 | Enemy | Pegasus (Melee Transporter) | `Scripts/Enemies/Roster/`, `Data/Enemies/Roster/` | — | O | 3 düşman taşır, menzilde bırakır |
| P1-09 | UI | Takım paneli HUD'a (`TeammatePanelController` mevcut, sahnede yok), Glitch/revive durumu, boss uyarı bandı | `HUD_Canvas`, `UI/Team/*` | P0-11 | D | 4: üç takım arkadaşının HP ve durumu görünür |
| P1-10 | Input | Gamepad: sağ stick nişanı (yön tabanlı), Roll/Skill/Ult bağları, item 1/2/3 için Previous/Next'in taşınması | `InputSystem_Actions.inputactions`, `HeroController.UpdateAim` | — | O | Gamepad ile tüm kit kullanılır |
| P1-11 | Character | Bahadır/Gobluna GDD uyarlamaları (C-14 Skill 2 4 charge, C-18 Guardian Space teleport, C-19 %40 heal, C-15 Ultimate boss hedefi) | `Data/Heroes/*`, `Heroes/Guardians/Gobluna/*` | P0-08 (C-15) | O | Değerler GDD ile aynı |
| P1-12 | Character | 4 kişilik test için en az 2 kahraman daha (Kerem, AP prefab + kit) ya da MVP seçimi | `Heroes/Gladiators/*`, `HeroCatalog.asset` | MVP kararı | Y | 4 farklı kahraman seçilebilir |
| P1-13 | Test | PlayMode testleri: FTZ 1/2/4 hazır olma, Vending eşiği, boss → section geçişi; Netcode test util ile host+client | yeni `Tests/PlayMode/*`, oyun kodu için asmdef | P0-10 | O | CI'da yeşil |

### P2 — Cila, Optimizasyon ve Kararlılık

| ID | Sistem | Görev | Dosyalar | Bağımlılık | Risk/Efor | Kabul Kriteri |
|---|---|---|---|---|---|---|
| P2-01 | Network | Düşman `NetworkTransform`: rotasyon/ölçek senkronu kapalı, half precision, `PositionThreshold` 0.01–0.05, unreliable delta | Tüm `Zmb_*` prefabları | P0-05 | D | Network Profiler'da düşman başına bayt ≥ %50 düşer |
| P2-02 | Perf | 4 oyuncu + 30/60 düşmanla Profiler ölçümü; hedef FPS doğrulaması (S-15) | — | P0 tamamı | O | Hedef FPS'in altına düşen kare oranı < %1 |
| P2-03 | Audio/VFX | SFX kancaları (vuruş, ölüm, boss telegraph, Vending, kat geçişi) + her ses ipucunun görsel karşılığı | `GameFeelManager`, yeni `SfxRouter` | P0 | O | GDD Design Principles maddesi karşılanır |
| P2-04 | Network | Kopma/yeniden bağlanma testleri; geçiş ortasında kopma; host göçü yok kararı | testler | P1-13 | O | Kopma sonrası kalan oyuncular kilitlenmeden devam eder |
| P2-05 | Level | Kat_Bodrum / Kat_1 için `LevelFloorOptimizer` (Detaylandirma eklenince) | `Editor/Level/LevelFloorOptimizer.cs` | Kullanıcı onayı | O | Kat_Zemin pilotu ölçütleri |
| P2-06 | Tech debt | Artık temizlik (onayla): `Level_Sec01`, test `PixelPointDrop`'ları, `SampleScene` build girdisi, `NetworkSessionManager` ölü kod, kullanılmayan `HandleConnectionApproval` | sahne, `EditorBuildSettings` | Kullanıcı onayı | D | Sahnede pasif eski NetworkObject kalmaz |
| P2-07 | Arch | Asmdef ayrımı (Core / Heroes / Enemies) ve döngüsel bağımlılığın kırılması | `Scripts/**` | P1-13 | Y | Derleme süresi düşer, testler oyun koduna referans verir |
| P2-08 | Meta | Teacher's Office + ilk item, XP/Level (S-14) | `Scripts/Items/*`, `Data/Items/*` | P0 | Y | GDD `05-items.md` kurallarıyla 1 item |

---

## 5. Önerilen İlk Uygulama Adımı (Sprint 1)

**Hedef:** 1–4 kişi aynı anda girip her katta savaşabilsin, kat değiştirebilsin ve Vending'e para yatırabilsin. Boss iskeleti sonraki sprintin başı.

| Sıra | İş | Neden önce | Paralel mi? |
|---|---|---|---|
| 1 | **P0-01 + P0-02 + P0-03** (dev bootstrap, kahraman tekrar seçimi, StartRun ve disconnect) | Sonraki her iş 1/2/4 kişiyle test edilecek; küçük, düşük riskli | Kod hattı A: `Core/Network`, `Lobby` |
| 2 | **P0-06** FTZ kod sağlamlaştırması | 🔒 yığına dokunmadan, yalnız kod; Kat_1 çift tetik riskini kapatır | Kod hattı B: `Core/GameFlow` (A ile çakışmaz) |
| 3 | **P0-04 ★** Bodrum ve Kat_1 NavMesh rebake | Düşman AI'ının iki katta çalışmasının ön şartı; tek bake | Sahne hattı (tek kişi) |
| 4 | **P0-05 ★** kat başı spawn node + `SetActiveFloor` bağlantısı | P0-04'e bağlı; horde'u üç kata yayar | Sahne hattı, P0-04'ten sonra |
| 5 | **P0-07 ★** Vending etkileşimi + global havuz | Boss zincirinin ilk halkası | Kod kısmı paralel; sahne kısmı sahne hattında P0-05'ten sonra |

**Paralel ayrım:**
- **Kod hattı A** (Network/Lobby) ve **kod hattı B** (FTZ) birbirini bloklamaz.
- **Sahne hattı** (P0-04 → P0-05 → P0-07'nin sahne kısmı) tek kişide sırayla yürür.
- P0-07'nin kod kısmı (`VendingInteractor`, global havuz) A/B ile paralel yazılabilir.

---

## 6. GDD Belirsizlikleri ve Açık Sorular (`__SORU__`)

Her sorunun yanında önerilen varsayılan cevap var. Cevap gelene kadar plan bu varsayılanlarla ilerler.

| ID | Soru | Önerilen varsayılan |
|---|---|---|
| S-01 | "Chapter 1" GDD'deki **Stage 1 (Regular Stage)** mi? | Evet; Chapter 1 = Stage 1, bitişi Wall Weaver'ın ölümü |
| S-02 | Chapter 1 hangi katlarda oynanır, bir hedef rotası var mı? (GDD Stage 1 için Vending → boss dışında hedef tanımlamıyor) | Bodrum + Zemin + Kat_1 serbest dolaşım; zorunlu rota yok; Vending'ler ve boss arenası Zemin'de |
| S-03 | Kat_2 ve Yangın merdiveni Chapter 1'de olacak mı? Kat_1'deki "Hedef_Kat_2" / "Hedef_Yangin" zonları kat içi döngü olarak kalsın mı? | Chapter 1'de yok; zonlar şimdilik kat içi döngü kalsın, Kat_2 gelince hedefleri değişir |
| S-04 | Takım tamamen ölürse (wipe) ne olur? GDD tanımsız | Anında Game Over → Retry ile lobiye dönüş |
| S-05 | Dikey dilimde kazanma: Wall Weaver ölünce "Stage Clear" ekranı mı, yoksa Stage 2'ye (Themed) geçiş mi? | Stage 2 içeriği yokken "Stage 1 Tamamlandı" ekranı + lobiye dönüş |
| S-06 | Vending havuzu tek ortak havuz mu, makine başına mı? Chapter 1'de kaç makine olacak, eşik kaç? (kodda 100, GDD TBD) | Tek global havuz; 3–4 makine (her katta en az 1); eşik 100 × oyuncu sayısı/2 |
| S-07 | Boss nerede doğar: çağrılan makinenin yanında mı, sabit arenada mı? Takım arenaya ışınlanır mı? | Sabit arena (Kat_Zemin ana galeri); çağrıda 5 s uyarı, ışınlama yok |
| S-08 | Tek oyunculu oynanış resmi olarak desteklenecek mi? (GDD 4 oyuncu, kod 2–4) | Release'de 1–4 (solo açık), dev'de her zaman 1 |
| S-09 | Aynı kahramanı iki oyuncu seçebilir mi? | MVP kahramanları tamamlanana kadar evet; sonra benzersiz |
| S-10 | Düşman yoğunluğu oyuncu sayısına göre ölçeklenecek mi? | Threat kapasitesi 1p %50, 2p %70, 3p %85, 4p %100 |
| S-11 | Glitch Form'daki oyuncu revive edilirken yöntem ve PP bedeli? (GDD TBD) | Yanında 3 s F tut, 50 PP; boss dövüşünde kapalı |
| S-12 | Glitch Form'da hero type başına küçük yetenek (Kerem'in fikri) Chapter 1'de olacak mı? | Hayır; yalnız hareket |
| S-13 | Kat geçişinde eski kattaki düşmanlar despawn mı olsun, yoksa ışınlanıp takip mi etsin? | Despawn (Finale'deki `SetActiveFloor` davranışı) |
| S-14 | Teacher's Office item'ları ve XP/Skill Tree Chapter 1 dikey diliminde olacak mı? | Hayır; P2'de 1 item ile başlanır |
| S-15 | Hedef FPS ve minimum donanım? | 60 FPS @ 1080p, orta seviye GPU |
| S-16 | Hareketin owner-authoritative kalması (hız/teleport hilesine tolerans) kabul mü? PP cüzdanı sunucuya taşınsın mı? | Hareket owner'da kalsın; PP cüzdanı sunucuya taşınsın (P1-06) |
| S-17 | Late-join ve reconnect Chapter 1'de gerekli mi? | Hayır; kopan oyuncu geri dönemez, takım N−1 devam eder |
| S-18 | Stun Safety eşikleri ve Boss Stagger süresi? (GDD TBD; Wall Weaver'da 0.25 s / 1.5 s / 3 s stun'lar var) | 4 s pencerede 3 s stun → 2 s bağışıklık; Stagger bağışıklığı 6 s |

---

## Ek A — Doğrulama günlüğü (bu raporda kullanılan canlı sorgular)

| Sorgu | Sonuç |
|---|---|
| Aktif sahne ve kök objeler | `GameScene.unity`, kirli değil, Play değil. Kat_Bodrum / Kat_Zemin / Kat_1 aktif, `Level_Sec01` pasif. NetworkManager yok |
| Kat collider sınırları | Bodrum x −250…−52, Zemin x 0…198, Kat_1 x 250…448; z −120…0 |
| Bileşen sayımı | 22 FTZ (16 aktif), 1 VendingMachine, 1 SpawnNode, 6 NavMeshSurface (3 aktif), 31 NetworkObject, eksik script 0 |
| FTZ hedefleri | §3.4 tablosu; tamamı `oneShot=False`, kinematic RB, NetworkRigidbody yok |
| NavMesh yolları | Spawn → Vending `PathPartial`; Spawn → Kat_Zemin Merd_03 `PathComplete` 13 m; Bodrum/Kat_1 düz çizgi yolları 11–12 collider kesiyor |
| Konsol | 1 hata: EnvironmentManager biome pool |
| Kamera | Ortho 8, far 60, occlusion açık, CinemachineFollow offset (−10, 14, −10) |

**Yapılmayanlar:** Play Mode, MPPM çok oyunculu çalıştırma, Profiler ve Network Profiler ölçümü, test koşturma. Bu yüzden ağ davranışına dair maddeler kod okumasına dayanıyor ve DOĞRULANMADI olarak işaretli.
