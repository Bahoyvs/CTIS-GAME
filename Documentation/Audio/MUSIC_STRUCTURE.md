# CTIS GAME — Müzik Yapısı (AI ile üretim için)

Bu doküman oyundaki müzik sisteminin (MusicDirector) beklediği parça yapısını ve AI müzik aracına verilecek prompt'ları anlatır. Kurallara uymayan bir parça oyunda ritimden kayar, loop'ta "tık" yapar ya da geçişte kötü kesilir.

## 1. Sistem nasıl çalışıyor (kısaca)

Her biyom (stage) için **4 parçalık bir set** var (`MusicClipSetSO`):

| # | Rol | Ne zaman çalar | Tekrar |
|---|---|---|---|
| 1 | **Explore Loop** | Yakında düşman yokken | Sonsuz loop |
| 2 | **Combat Transition** | Keşif → savaş geçişinde, **bir kez** | Tek sefer |
| 3 | **Combat Loop** | Düşman 12 m içindeyken veya boss hayattayken | Sonsuz loop |
| 4 | **Combat End** | Savaş → keşif geçişinde, **bir kez** (4 sn sakinlikten sonra) | Tek sefer |

Akış: `Explore Loop ⟳ → Combat Transition → Combat Loop ⟳ → Combat End → Explore Loop ⟳`

Önemli davranışlar:
- Parçalar crossfade **edilmez**: bir sonraki parça tam bir **ölçü başında (bar boundary)** sert kesmeyle başlar.
- Geçiş loop'un sonunu beklemez. Explore ya da Combat loop'u **herhangi bir ölçü başında** kesilip stinger'a geçilebilir.
- Stinger'lar (2 ve 4) asla yarıda kesilmez, sonuna kadar çalar ve bitince otomatik olarak loop'a bağlanır.
- Biyom değişince yeni setin Explore Loop'una yine ölçü başında sert kesmeyle geçilir.
- Boss savaşı şu an aynı setin **Combat Loop**'unu kullanıyor (ayrı boss müziği için bkz. §6).

## 2. Teknik kurallar (zorunlu)

1. **Aynı tempo ve ölçü:** Bir setin 4 parçası **aynı BPM** ve **4/4** olmalı. Tempo değişimi, rubato ya da yavaşlayan bir final olmamalı.
2. **Aynı ton:** 4 parça aynı tonda (veya uyumlu ton/mod) olmalı. Sert kesmede dissonans olmasın.
3. **Tam ölçü uzunluğu:** Her dosya **tam sayıda ölçü** olmalı.
   - 120 BPM 4/4'te 1 ölçü = 2,0 sn. Formül: `ölçü süresi = 240 / BPM` saniye.
   - Sistem birkaç ms'lik sapmayı tolere eder ve uzunluğu en yakın tam ölçüye yuvarlar. Yine de editörde 20 ms'den büyük sapma uyarı verir.
4. **Downbeat ile başla:** Dosya ilk vuruşla (1. ölçü, 1. zaman) başlamalı, başta sessizlik olmamalı. Sessizlik varsa süresini saniye olarak yaz, assettaki `LeadIn` alanına girilecek.
5. **Fade yok:** Ne fade-in ne fade-out. Sonda sessizlik ya da kuyruk olmamalı.
6. **Loop'lar dikişsiz olmalı:** Explore ve Combat Loop'un sonu başına kusursuz bağlanmalı. Reverb/delay kuyruğu bir sonraki tura taşmaz (kesilir). Kuyruğun parçanın **başına** gömülü olması gerekir ("loop-ready" export).
7. **Her ölçüden kesilebilir olmalı:** Loop'lar herhangi bir ölçü başında kesilebilir. Bu yüzden ölçü çizgisini aşan uzun, tek başına duyulan notalardan (uzun lead notası, uzun vokal) kaçın. Pad/drone olur, çünkü kesilmesi sorun yaratmaz.
8. **Stinger başlangıcı bağımsız olmalı:** Combat Transition, Explore'un herhangi bir ölçüsünden sonra gelebilir. İlk vuruşu güçlü ve kendi başına anlamlı olmalı (vurmalı bir hit, riser'ın patladığı an vb.).
9. **Stinger bitişleri:**
   - Combat Transition'ın son ölçüsü, Combat Loop'un 1. ölçüsüne doğal biçimde akmalı (build-up → drop).
   - Combat End'in son ölçüsü, Explore Loop'un 1. ölçüsüne akmalı (sakinleşen, çözülen bir kapanış).
10. **Ses seviyesi:** Setin 4 parçası aynı algılanan loudness'ta olmalı: yaklaşık **-14 LUFS** integrated, true peak **≤ -1 dBTP**. Combat kulağa daha "dolu" gelebilir ama ses seviyesinde zıplama olmamalı.
11. **Format:** WAV, 44.1 kHz, 24-bit, stereo. Unity'de import ayarı: Load Type = **Streaming** (loop'lar) veya Compressed In Memory, Preload Audio Data açık.

## 3. Önerilen uzunluklar

| Rol | Önerilen | Aralık | Mevcut Forest (120 BPM) |
|---|---|---|---|
| Explore Loop | 16 ölçü | 8–32 | 14 ölçü (28 sn) |
| Combat Transition | 4 ölçü | 2–4 | 4 ölçü (8 sn) |
| Combat Loop | 16–24 ölçü | 16–32 | 24 ölçü (48 sn) |
| Combat End | 4 ölçü | 2–6 | 6 ölçü (12 sn) |

Notlar:
- Stinger'lar kısa olmalı (2–4 ölçü). Uzun stinger, savaşın müziğe geç yansıması demek.
- Loop'lar 8'in katı (8/16/24/32 ölçü) olursa frazlar daha doğal oturur. Kısa loop'lar (8 ölçü) çabuk sıkar.

## 4. AI ile üretim akışı

AI araçları (Suno, Udio, Stable Audio vb.) tam ölçü uzunluğunu ve dikişsiz loop'u **güvenilir biçimde tutturamaz**. Pratik akış şöyle:

1. **Tek oturumda tek tema:** Her biyom için önce bir "ana tema" üret (savaş versiyonu), sonra aynı tempo/ton/enstrümanla keşif varyasyonunu üret. Aracın "extend/remix/cover" özelliğiyle aynı şarkıdan türetmek tonu ve tempoyu tutarlı yapar.
2. **Prompt'a BPM ve tonu yaz** (aşağıdaki şablonlarda var). Çıkan parçanın gerçek BPM'ini DAW'da kontrol et.
3. **Uzun üret, DAW'da kes:** Her parçayı gerekenden uzun üret, DAW'da (Reaper, Audacity, FL, Ableton) grid'i BPM'e kilitleyip **tam ölçü sınırlarında** kes:
   - Explore/Combat Loop: döngü bölgesini seç, loop'u dinle, sonu-başı oturana kadar ayarla. Kuyruğu başa crossfade ile göm.
   - Transition: bir build-up anını al, drop'tan **hemen önce** bitir. Drop, Combat Loop'un ilk vuruşu olur.
   - End: savaş temasının çözüldüğü/söndüğü bir anı al, son ölçüyü kısa bir hit veya sakin bir akorla bitir (fade yok).
4. **Normalize et:** -14 LUFS, -1 dBTP.
5. **Adlandır:** `<Biyom>_ExploreLoop.wav`, `<Biyom>_CombatTransition.wav`, `<Biyom>_CombatLoop.wav`, `<Biyom>_CombatEnd.wav`
6. **Teslim:** WAV'ları `Assets/_Project/Audio/Music/<Biyom>/` altına koy ve BPM'i yaz. Bunlarla `MCS_<Biyom>` assetini ben oluştururum.

İpucu: Araç stem (drums/bass/melodi) veriyorsa, Explore'u Combat'ın stem'lerinden üretmek (davulu çıkar, bası sadeleştir) en tutarlı sonucu verir.

## 5. Biyom başına öneri ve hazır prompt'lar

Oyun teması: üniversitenin C Binası "corruption" ile bozulmuş. Her stage farklı bir dünyaya dönüşüyor. 4 kişilik co-op, izometrik aksiyon roguelite.

Prompt'lar İngilizce (AI araçları en iyi bununla çalışıyor). `[EXPLORE]` ve `[COMBAT]` iki ayrı üretim. Transition ve End, Combat parçasından DAW'da kesilir (gerekirse aynı prompt'a "short build-up stinger" veya "short ending stinger" ekleyip ayrıca üret).

Her prompt'un sonuna şu ortak eki koy:
> `instrumental, no vocals, video game soundtrack, 4/4, steady tempo, no fade in, no fade out, loopable`

### Regular (Stage 1 — C Binası, boss: Wall Weaver)
- **BPM 128, D minor**
- `[EXPLORE]` `Dark synthwave ambient, glitchy textures, low pulsing bass, distant digital arpeggios, tense but restrained, corrupted university building at night, 128 BPM, D minor`
- `[COMBAT]` `Aggressive darksynth / cyberpunk action, driving four-on-the-floor drums, distorted saw bass, glitch stutters, urgent arpeggiated lead, 128 BPM, D minor`

### Forest (mevcut set, 120 BPM)
- **BPM 120, A minor** (mevcutla uyumlu)
- `[EXPLORE]` `Mystical tribal ambient, wooden percussion, soft flutes, hand drums, organic textures, overgrown jungle temple, 120 BPM, A minor`
- `[COMBAT]` `Tribal war drums, aggressive taiko and toms, primal chants as instruments only, fast hand percussion, tense flute motif, 120 BPM, A minor`

### Void (yörüngede ikiye bölünmüş bina)
- **BPM 110, C# minor**
- `[EXPLORE]` `Cold space ambient, zero gravity, sparse plucked synths, deep sub drones, eerie radio static, floating, 110 BPM, C# minor`
- `[COMBAT]` `Sci-fi action, pulsing analog bass, heavy cinematic drums, laser-like synth stabs, rising tension, 110 BPM, C# minor`

### Frozen (kristal buz kalesi)
- **BPM 100, E minor**
- `[EXPLORE]` `Icy crystalline ambient, music box and celesta, glassy pads, slow shimmering bells, cold and fragile, 100 BPM, E minor`
- `[COMBAT]` `Epic winter battle, fast staccato strings, heavy war drums, icy bell hits, choir pads without lyrics, 100 BPM, E minor`

### Desert (kuma gömülmüş karakol)
- **BPM 115, D Phrygian dominant**
- `[EXPLORE]` `Middle Eastern desert ambient, oud, ney flute, soft frame drum, warm wind texture, mysterious mirage, 115 BPM, D phrygian dominant`
- `[COMBAT]` `Middle Eastern action, darbuka and heavy percussion, aggressive oud riffs, distorted bass, fast tension, 115 BPM, D phrygian dominant`

### Family (sıcak ev, karanlık aile)
- **BPM 96, F minor**
- `[EXPLORE]` `Creepy lullaby, out-of-tune piano and music box, warm but unsettling, ticking clock, faded vintage home, 96 BPM, F minor`
- `[COMBAT]` `Horror action, dissonant strings, pounding piano clusters, heavy percussion, twisted lullaby motif, 96 BPM, F minor`

## 6. Şu an sistemde olmayanlar (üretilirse kod gerekir)

Bunları üretmek istersen haber ver, sisteme bağlamak küçük bir kod değişikliği:

| Parça | Durum | Yapı önerisi |
|---|---|---|
| **Ana menü müziği** | Menüde müzik çalan bir sistem yok | Tek dikişsiz loop, 16–32 ölçü. Oyunun ana teması, sakin versiyon. Kurallar 2'deki gibi. |
| **Lobi müziği** | Yok | Tek loop. Menü müziğinin hafif ritimli versiyonu olabilir. |
| **Boss müziği** | Boss şu an biyomun Combat Loop'unu çalıyor | Kendi 4'lü seti (Explore yerine "Boss Intro" loop'u). Ya da en basiti: tek **Boss Loop** (24–32 ölçü) + **Boss Victory** stinger'ı (4 ölçü). |
| **Zafer / Game Over** | Run bitince müzik susuyor | Kısa stinger'lar (2–4 ölçü), loop değil. |

Boss için öneri (Regular / Wall Weaver):
`Heavy industrial boss battle, crushing distorted drums, grinding bass, earthquake-like low hits, epic dark synth choir pads, relentless, 140 BPM, D minor` + ortak ek.

## 7. Teslim kontrol listesi

- [ ] 4 dosya, aynı BPM, aynı ton, 4/4
- [ ] Her dosya tam ölçü uzunluğunda (süre = ölçü sayısı × 240 / BPM)
- [ ] İlk vuruşta başlıyor (değilse LeadIn süresi not edildi)
- [ ] Fade yok, sonda sessizlik yok
- [ ] Loop'lar kendi içinde dikişsiz
- [ ] Transition → Combat Loop ve End → Explore Loop geçişleri dinlendi
- [ ] -14 LUFS, ≤ -1 dBTP, WAV 44.1 kHz 24-bit stereo
- [ ] Dosya adları kurala uygun, BPM yazıldı
