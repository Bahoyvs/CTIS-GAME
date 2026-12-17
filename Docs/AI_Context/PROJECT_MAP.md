# PROJECT_MAP — CTIS Game / Project C-Building

_Üretim: 2026-12-17 · Kaynak commit: `0e01631` (main) · Sadece okuma ile çıkarıldı; kod/sahne/asset değiştirilmedi._
_Etiketler: **VARSAYIM** = kaynağı olmayan çıkarım. 🔒 = sabit kabul edilen level kuralı (kat dizilimi, 1.55x yatay ölçek, `FloorTransitionZone`); bu dosyada sadece işaretlenir._

---

## 1. Klasör ağacı (derinlik 4; `Library/ Temp/ Logs/ obj/` hariç)

```
CTIS-GAME/
├── README.md                         Portföy README'si (bkz. §5 farklar)
├── CTIS GAME.slnx                    IDE çözüm dosyası
├── .vscode/                          Editör ayarları
├── Documentation/                    Tasarım dokümanları (repo kökü; Unity import etmez)
│   ├── CTIS-GDD/                     ★ GÜNCEL GDD: 19 dosya + README + CTIS-GDD-Full.md (2026-12-17)
│   ├── GDD/                          ESKİ GDD (Tem 2026), SOURCE.md'nin konu bazlı bölünmüş hali, 25 kahraman
│   │   ├── 05_Environments_And_Biomes/  5 biyom dosyası
│   │   ├── 06_Boss_Encounters/          The_Family.md
│   │   └── 07_Hero_Roster/{Barriers,Commanders,Gladiators,Guardians}/
│   ├── Project_C-Building_GDD_SOURCE.md  ESKİ monolitik GDD (2026-07-06)
│   └── Finale_Mimari_Review.md       Final bölüm mimari review'u + Kerem kararları (TR, 2026-07-15)
├── Packages/                         manifest.json (paketler, §2)
├── ProjectSettings/                  Unity proje ayarları (sürüm, build sahneleri, URP asset)
└── Assets/
    ├── _Project/                     ★ CANLI PROJE KÖKÜ (namespace CBuilding.*)
    │   ├── Art/{Materials,Models,Sprites,Textures}   Görsel assetler
    │   ├── Audio/{Music,SFX}         Müzik/SFX klipleri (MusicDirector tüketir)
    │   ├── Data/                     ScriptableObject verileri
    │   │   ├── BasicAttacks/{BounceOrb,RapidNeedle}  Primary Attack arketip SO'ları (Sec1-3)
    │   │   ├── Bosses/               BOŞ
    │   │   ├── Enemies/{Roster,Void,Effects,Desert,Family,Forest,Frozen}  EnemyData + encounter SO'ları (biyom klasörleri BOŞ)
    │   │   ├── Heroes/{Commanders/Bahadir,Guardians/Gobluna,Barriers(boş),Gladiators(boş)}  HeroStats, ability SO, hero prefab
    │   │   ├── Items/                BOŞ
    │   │   └── UI/                   EffectIconCatalog
    │   ├── Docs/                     Uygulama notları (GS-17, EnemyRoster, Lobby, SpawnSystem)
    │   ├── Documentation/            Combat logging rehberleri
    │   ├── LevelDressing/Kat_Zemin/  Zemin katı malzeme/shader/texture (2026-12-17 commit'i)
    │   ├── Prefabs/{Enemies,Environment,Heroes,Items,Level,Skills,UI,VFX}  Prefablar
    │   ├── Scenes/                   MainMenu, LobbyScene, GameScene (+ GameScene/ NavMesh assetleri)
    │   └── Scripts/                  ★ Tüm canlı C# kodu (§3)
    ├── Scripts/                      ESKİ ağaç: 36 adet 1-4 satırlık "MOVED to _Project… Delete" mezar taşı + CTIS.Core.asmdef
    ├── Scenes/SampleScene.unity      Unity şablon artığı (build listesinde!)
    ├── DA_Minimal_Setup/DA_Setup.unity  Amacı belirsiz test sahnesi (VARSAYIM: deneme)
    ├── _Recovery/0.unity             Unity çökme kurtarma sahnesi (artık)
    ├── TutorialInfo/                 URP şablon "Readme" artığı
    ├── TextMesh Pro/                 TMP essentials
    ├── Screenshots/                  Proje ekran görüntüleri (2026-12-15)
    └── Settings/{Build Profiles,PlayMode}  URP/Build profile ayarları
```

## 2. Motor, pipeline, paketler, assembly, sahneler

| Konu | Değer | Kaynak |
|---|---|---|
| Unity sürümü | `6000.5.2f1` | `ProjectSettings/ProjectVersion.txt` |
| Render pipeline | URP `17.5.0` (QualitySettings'te customRenderPipeline atanmış) | `Packages/manifest.json`, `ProjectSettings/QualitySettings.asset:50,104` |
| Netcode | `com.unity.netcode.gameobjects` 2.13.0 | manifest |
| Input System | 1.19.0 | manifest |
| Cinemachine | 3.1.7 | manifest |
| Unity MCP | `com.coplaydev.unity-mcp` (git, `#main`, sürüm pinlenmemiş) | manifest |
| Diğer | ai.navigation 2.0.13, multiplayer.playmode 2.0.2, multiplayer.tools 2.2.9, services.multiplayer 2.2.4 (kurulu, kodda **kullanılmıyor**), dedicated-server 2.0.2, probuilder 6.1.2, test-framework 1.7.0, timeline, ugui, visualscripting, 2d.sprite | manifest |

**Assembly definition yapısı:** Tek `.asmdef` var: `Assets/Scripts/Core/CTIS.Core.asmdef` (eski mezar taşı ağaçta). `Assets/_Project/Scripts` asmdef'siz → **tüm canlı kod `Assembly-CSharp` içinde.** Bu yüzden modüller arası döngüsel bağımlılık derleyici tarafından engellenmiyor (bkz. §3.3).

**Build sahneleri** (`ProjectSettings/EditorBuildSettings.asset`): 0 `MainMenu` → 1 `LobbyScene` → 2 `GameScene` → 3 `Assets/Scenes/SampleScene` (şablon artığı, build'de olmamalı — teknik borç).
Akış: MainMenu (Host/Join, IP+port) → LobbyScene (isim, kahraman seçimi, ready) → GameScene (`LoadSceneMode.Single`) [`Scripts/Lobby/LobbyNetworkManager.cs:231`].
GameScene 24 MB; tüm katlar aynı sahnede, X/Z'de ayrık [`FloorTransitionZone.cs` özet yorumu].

## 3. Kod mimarisi (`Assets/_Project/Scripts`, 170 dosya, ~17.3k satır)

### 3.1 Modüller
| Modül (namespace) | İçerik / ana sınıflar | Not |
|---|---|---|
| `Core` | `NetworkGameManager` (SessionState Lobby/InRun/RunComplete, 2–4 oyuncu), `NetworkSessionManager` (direkt IP), `PlayerSpawner`, `ClientNetworkTransform` (owner-authoritative hareket), `CameraModeController`, `CombatLogManager`, `GameFeelManager`, `IDamageable` | |
| `Core/GameFlow` | `SectionManager` (Section 1→4, revive+teleport), `EnvironmentManager` (Sec1 "Intact C-Building", Sec2-3 için 5 biyomdan Fisher-Yates ile 2 farklı), 🔒 `FloorTransitionZone` (kat geçişi: tüm canlılar içerde + "Hold E" → fade+teleport) | |
| `Core/Abilities` (+`Delivery`) | `AbilityController` (NetworkBehaviour, slot/cooldown/charge), `CooldownManager`, `AbilityDataSO`/`AbilityRuntime`, **Composed ability** = `AbilityDeliverySO` (Arc, Area, Bounce, Line, Nearest, Projectile, Self, Zone) × `AbilityEffectSO` (Damage, Heal, ApplyStatus, Displacement), `PassiveController`, `BasicAttackComboTracker` | Veri güdümlü yetenek çekirdeği |
| `Core/StatusEffects` | `StatusEffectController` (replike `ActiveEffectSync`, ServerTime tabanlı), `EffectDataSO`, `GenericStatusEffect`, `StackingMarkEffectSO`, `SpywareMarkEffectSO`, `MeleeInvincibilityEffectSO`, `CooldownReductionEffectSO`, `ControlFlags` | |
| `Core/Combat` | `DamageModifierPipeline` + `IDamageModifier` (öncelik bantlı zincir), `TeamEventBus` (static), `TeamRoster` | |
| `Heroes/Base` | `BaseHero` (HP, ölüm, `ServerReviveFullHealth`), `HeroController` (input, aim, Roll, legacy Skill1 demo), `HeroStatController`, `IBasicAttackBehaviour`, `ComposedBasicAttackBehaviour`, `IRollBehaviour`, `WeaponVisualController` | |
| `Heroes/*` | Bahadır (14 dosya), Gobluna (8), Kerem (1: basic attack), AP (1: basic attack) | §4.1 |
| `Enemies` | `BaseEnemy` (608 satır, NavMesh AI), `RosterEnemy`, `EnemyRegistry`, `Base/` (Cone/Ranged attack, Projectile, HazardZone, Shield, `IDeathInterceptor`), `Roster/` (13 davranış bileşeni) | |
| `Enemies/Spawning` | `SpawnDirector` (Threat Capacity bütçesi, mesafe bandı, kamera frustum filtresi, **Attention** sayacı), `SpawnNode` (`IHackable`), `SectionEncounterSO`, `NetworkEnemyPool` (NGO prefab handler), `EnvironmentalEventManager` (NightPhase/Sandstorm/DebrisShower/Vacuum bayrakları), `FissionOnDeath`, `FloorSpawnNodeTag` | |
| `Economy` | `PlayerEconomy` (oyuncu Pixel Point), `PixelPointPickup`, `EnemyLootDropper` (5–15 puan), `VendingMachine` (paylaşımlı havuz, eşik 100) | |
| `Finale` | `FinaleManager` (Voting→JackIn→Escape→Resolved), `VotingManager`, `EscapeTimerController`, `ConvergenceZone`, `FloorConvergenceTracker`, `FinaleFloorBounds`, `SpiritVisionController`, `SpiritAbilityController`, `ResultsManager` | GameScene'de **yok** |
| `Lobby` | `LobbyNetworkManager` (NetworkList<LobbyPlayerState>), `LobbyUIManager`, `LobbyAvatarSpawner`, slot/roster butonları | |
| `UI` | HUD (`PlayerHUDController`, `AbilityBarController`, `SegmentedHealthBar`, `ShieldBar`, `StatusEffectIconRow`, `PlayerEconomyUI`), Team (`TeammatePanelController`), World (`EnemyWorldUI`, `UIBillboard`), `MainMenuManager`, `TransitionPromptUI`, `ScreenFadeController`, `CombatLogDisplay` | |
| `Audio` | `MusicDirector` (560 satır, state tabanlı), `MusicClipSetSO`, `IThreatStateProvider` | |
| `Data` | `HeroStatsData` (HeroRole: Tank/DPS/Controller/Support), `HeroCatalogSO`, `EnemyData`, `ItemData`, `SkillNodeData`, `StatSystem` | |
| `Combat`, `Utilities` | `AreaOfEffectNetworked`; `IsometricSprite8Dir` (8 yön sprite), `SpriteBillboard` | |

### 3.2 Ağ kullanımı
- **NetworkVariable/NetworkList** olan dosyalar (adet): BaseEnemy 5; GoblunaSkill2Controller 4; FinaleManager 4; FloorTransitionZone 4; StatusEffectController 3; Kerem/AP basic attack, HeroController, BaseHero, SpiritAbility, EscapeTimer, EnemyShield, VendingMachine, EnvironmentManager, AbilityController 2'şer; LobbyNetworkManager, VotingManager, SpawnNode, EnvironmentalEventManager, StealthUntilClose, PlayerEconomy, NetworkGameManager, SectionManager 1'er.
- **RPC** (`[ServerRpc]/[ClientRpc]/[Rpc]`): HeroController 5; FloorTransitionZone 4; LobbyNetworkManager, Kerem, AP, BaseEnemy, AbilityController 3'er; BaseHero, SpiritAbility 2'şer; Gobluna, Voting, Finale, RebirthEgg, VendingMachine, PlayerEconomy, SectionManager, CombatLogManager 1'er.
- **Otorite modeli:** hareket owner-authoritative (`Core/Network/ClientNetworkTransform.cs`), dövüş/AI/status/spawn server-authoritative [`README.md` §Technical Architecture; kodla uyumlu]. Teleport'lar owner'a hedefli RPC ile yapılır [`SectionManager.cs:165`].
- **Bağlantı:** direkt IP, UnityTransport, port 7777 [`Core/Network/NetworkSessionManager.cs:23,102`; `UI/MainMenu/MainMenuManager.cs:106,162`]. Relay/Lobby servisi kodu **yok** (grep `Unity.Services|Relay` = 0).

### 3.3 Singleton ve event sistemleri
- **Singleton (`static Instance`)**: NetworkGameManager, NetworkSessionManager, SectionManager, EnvironmentManager, SpawnDirector, EnvironmentalEventManager, NetworkEnemyPool, CombatLogManager, GameFeelManager, MusicDirector, LobbyNetworkManager, PlayerEconomyUI, FinaleManager, VotingManager, SpiritAbilityController (15).
- **Static event bus'lar**: `SectionManager.OnSectionChanged/OnAllSectionsCompleted`, `TeamEventBus.OnAllyKilledEnemy/OnAllyDealtDamage/OnAllyHealedAlly`, `BaseHero.OnHeroSpawned/Despawned`, `FloorTransitionZone.OnLocalZoneChanged`, `ConvergenceZone.OnAnyOccupancyChanged`, `ApplyStatusEffectSO.OnAnyStatusApplied`, `StackingMarkEffectSO.OnMaxStacksReached`, `SpywareMarkEffectSO.OnMarkedTargetDied`, `GameFeelManager.OnScreenShakeRequested`, `CombatLogManager.OnEntryLogged`, `ScreenFadeController.FadeRequested`.
- **Bağlanmamış event'ler (kritik):** `VendingMachine.OnBossThresholdReached` dinleyicisi yok; `SectionManager.ServerCompleteCurrentSection()` ve `FinaleManager.ServerBeginFinale()` hiçbir yerden (kod/sahne/prefab) çağrılmıyor [grep, 2026-12-17]. → Döngü uçtan uca bağlı değil.

### 3.4 Bağımlılık yönü
`using` taraması: Core → {Abilities, Data, Enemies, Heroes, Lobby, StatusEffects, UI}; Heroes → {Abilities, Core, Data, Enemies, StatusEffects}; Enemies → {Core, Data, Heroes, StatusEffects}; Economy → {Core, Enemies, Heroes, UI}; Finale → {Core, Enemies, Heroes, Network}; UI → {Abilities, Core, Data, Enemies, Heroes, StatusEffects}; Lobby → {Data}; Data → ∅. **Core ↔ Heroes ↔ Enemies döngüsel** (tek assembly olduğu için derleniyor).

```mermaid
graph TD
  Data[Data SOs] 
  Core[Core: Network/GameFlow/Abilities/StatusEffects/Combat]
  Heroes --> Core
  Heroes --> Data
  Enemies --> Core
  Enemies --> Heroes
  Core --> Heroes
  Core --> Enemies
  Core --> UI
  Core --> Lobby
  Economy --> Core
  Economy --> Enemies
  Economy --> UI
  Finale --> Core
  Finale --> Enemies
  Finale --> Heroes
  UI --> Core
  UI --> Heroes
  Lobby --> Data
  Audio --> Core
  Core --> Data
```

## 4. İçerik envanteri

### 4.1 Kahramanlar
| Kahraman | Kod | Data/Prefab | HeroCatalog | Durum |
|---|---|---|---|---|
| Bahadır (Commander) | `Heroes/Commanders/Bahadir/` 14 dosya: Feature (Infiltration roll), Skill1 (Binary 0/1), Skill2 (Spyware), Ultimate (spawn node hack), Passive, Final Passive runtime | `Data/Heroes/Commanders/Bahadir/` stats + 4 ability + `Hero_Bahadır.prefab` | ✓ | Oynanabilir; **eski GDD'ye göre** kodlanmış (§GAP_MATRIX) |
| Gobluna (Guardian) | `Heroes/Guardians/Gobluna/` 8 dosya: Feature (leap+heal circle), Skill2 (Green Fire + bar), Ult mode, Siphoner pasif | stats + 4 ability + `Hero_Gobluna.prefab` | ✓ | Oynanabilir |
| Kerem (Gladiator) | `KeremBasicAttackController.cs` (Show Your Weakness + Seize) | Yok | ✗ | Sadece Primary Attack; hiçbir prefab/sahnede kullanılmıyor |
| AP (Gladiator) | `APBasicAttackController.cs` (Royalty Points, Section chain shots, ult beam) | Yok | ✗ | Sadece Primary Attack; prefab/sahnede kullanılmıyor |
| Diğer 25 (güncel GDD 29) | — | — | — | YOK |

### 4.2 Düşmanlar
- **Regular roster:** 26 `EnemyData` + 26 `Zmb_*` prefab (`Data/Enemies/Roster`, `Prefabs/Enemies/Roster`) + Void Invoker (`Data/Enemies/Void/ED_VoidInvoker.asset`). HP değerleri `07-enemies.md` ile birebir. **Pegasus eksik.** Fission Spawn 3 kademe ayrı asset.
- **Biyoma özel düşmanlar:** `Scripts/Enemies/{Desert,Family,Forest,Frozen,Void}` ve `Data/Enemies/{Desert,Family,Forest,Frozen}` **boş**.
- **Encounter:** `Enc_Sec1..4.asset` (SectionEncounterSO).

### 4.3 Boss
`Scripts/Bosses/` ve `Data/Bosses/` **boş**. Hiçbir Stage Boss (Wall Weaver, The Family, The Frost Chanteuse) yok.

### 4.4 Eşya / loot
- Loot: Pixel Point düşürme/toplama/Vending Machine yatırma VAR (`Economy/`). GameScene'de 15 VendingMachine prefab örneği.
- Item (Teacher-Office Artifact): `ItemData.cs` sadece stat-modifier şeması; `Scripts/Items/` ve `Data/Items/` **boş**. 1/2/3 tuşları, envanter, ofis spawn'ı YOK.

### 4.5 UI/HUD
HUD (HP segmentli bar, shield bar, ability bar + cooldown maskesi, status ikonları, ekonomi), takım paneli, düşman dünya UI'ı, geçiş prompt'u, fade, combat log, ana menü, lobi. Label halkaları, Deck Preview, biyom barları (Sunburn/Frostbite), oylama UI'ı YOK.

### 4.6 Bölüm / kat geçişi
- Section: `SectionManager` (1..4) + `EnvironmentManager` (biyom rolü). Section 1→2→3 geçişi boss ölümüne bağlı ama tetikleyici çağrı yok (§3.3).
- 🔒 Kat: GameScene'de 22 `FloorTransitionZone`; katlar: Bodrum, Zemin, Kat_1, Kat_2, Yangın (merdiven) — isimler `TransitionZone_Merd_0X_..._Hedef_Kat_*`. Kök: `Level_Sec01` (Basement, Ground…). 🔒 1.55x yatay ölçek örnekleri GameScene'de mevcut (`m_LocalScale: {x: 1.55…}`).

### 4.7 Ağ katmanı
Direkt IP (port 7777), NGO, 2–4 oyuncu (`NetworkGameManager.MinPlayers=2, MaxPlayers=4`). İki ayrı bağlantı yolu var: `MainMenuManager` ve `NetworkSessionManager` (çift sorumluluk).

### 4.8 Save / progression
Kalıcı save yok; `PlayerPrefs` yalnızca `LobbyNetworkManager`/`MainMenuManager`'da (VARSAYIM: isim/IP hatırlama). XP/level/skill tree runtime YOK (`SkillNodeData` şeması ve `NetworkGameManager.cs:189` yorumdaki hook dışında).

## 5. Teknik borç taraması ve önceki incelemenin doğrulanması

| İddia | Sonuç | Kanıt |
|---|---|---|
| "25 kahramandan yalnızca 4'ü var" | **KISMEN DOĞRU.** Kodu olan 4 (Bahadır, Gobluna, Kerem, AP); oynanabilir/katalogda olan **2** (Bahadır, Gobluna). Kerem/AP sadece Primary Attack. Ayrıca güncel GDD 25 değil **29** kahraman diyor. | `Data/Heroes/HeroCatalog.asset` (2 girdi); Kerem/AP controller GUID'leri hiçbir prefab/sahnede yok; `00-overview.md` §Index "29 heroes" |
| "Boss klasörü boş (The Family bölüm 1-3 tamamlanamıyor)" | **DOĞRU** ve daha geniş: hiçbir boss yok; ayrıca Vending eşiği→boss spawn ve boss ölümü→section geçişi bağlantısı da yok, yani **hiçbir** section tamamlanamıyor. | `Scripts/Bosses/`, `Data/Bosses/` boş; `OnBossThresholdReached`, `ServerCompleteCurrentSection` çağrısız |
| "Eski kopya kod ve artıklar var" | **DOĞRU, ama "kopya kod" değil mezar taşı.** `Assets/Scripts/` 36 dosya toplam 83 satır, hepsi "MOVED… Delete the Assets/Scripts folder" yorumu (+ gereksiz `CTIS.Core.asmdef`). Diğer artıklar aşağıda. | `Assets/Scripts/**/*.cs` |
| "README 25 kahraman ve Relay iddia ediyor, kod 4 kahraman ve direkt IP" | **DOĞRU.** | `README.md` satır 15, 27 vs `NetworkSessionManager.cs:23,102` |

**Diğer teknik borç / ölü referanslar:**
- `Assets/Scenes/SampleScene.unity` build listesinde; `Assets/_Recovery/0.unity`, `Assets/DA_Minimal_Setup/`, `Assets/TutorialInfo/` şablon/kurtarma artıkları.
- `Data/BasicAttacks/RapidNeedle/CA_RapidNeedle_Sec1 2.asset` — Sec2 CA yok, "Sec1 2" adlı kopya var (VARSAYIM: yanlış adlandırılmış Sec2).
- Test assetleri: `Prefabs/Heroes/Test_Hero.prefab`, `Prefabs/Skills/Test_Skill_Poison.prefab`, `Data/Heroes/Commanders/Bahadir/Ability_SkillTest.asset`, `Data/Effect_TestPoison.asset`, `Data/ZombieData.asset`, `Core/StatusEffects/DebugEfffectTester.cs` (dosya adı yazım hatası).
- `HeroController` içinde "Legacy Module-3 demo" Skill1 yolu (`synergyAoePrefab`) [`Heroes/Base/HeroController.cs:431`].
- İki bağlantı yolu (`MainMenuManager` ve `NetworkSessionManager`).
- `services.multiplayer` paketi kurulu ama kullanılmıyor; `unity-mcp` `#main`'e pinli (tekrarlanabilir değil).
- Finale modülü (10 dosya) hiçbir sahnede yok; `IHackable`, "Defender's Marking" isim kalıntıları [`Documentation/Finale_Mimari_Review.md` §1.5].
- Test yok (test-framework kurulu, test asmdef'i yok).
- README farkları: GDD yolu `Documentation/GDD/` gösteriyor (güncel `Documentation/CTIS-GDD/`); "Section" terimi (GDD'de "Stage"); 25 kahraman; Relay/Lobby; tuş tablosunda Block/Guardian Space/Item 1-2-3 yok; LOC "~19,600 / 209 script" (gerçek: _Project 170 dosya ~17.3k + 36 mezar taşı).
- Döngüsel namespace bağımlılığı (§3.4), asmdef yokluğu.
- Güncel GDD "development not started" diyor [`00-overview.md` §Project Overview] — repo durumu ile çelişir.
