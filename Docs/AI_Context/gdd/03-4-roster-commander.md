# 03-4-roster-commander.md — Commander roster (6)

Kaynak: `Documentation/CTIS-GDD/03-4-roster-commander.md` (241 satır). Kısaltma: `[COM § kahraman]`.

## Amaç ve kapsam
Savaş alanı kontrolcüsü 6 Commander. Feature = Roll modifikasyonu (Roll CD 5 s) [COM giriş; HS §Roll]. Bahadır (hack/Spyware), OK (okçu, Bond), Barış (yerçekimi saati, upgrade puanları), Scha (makas), Anaporta (portal), Locada (Relic'ler).

## Kahraman özeti
| Kahraman | Range | Zorluk | Label | PA | Feature (Roll) |
|---|---|---|---|---|---|
| Bahadır | Ranged | 4 | Techno, CTIS · Enchanter | Pierce Bolt | Infiltration: görünmezlik, hız, %100 Ghost, içinden geçtiğini Stun (boss hariç) |
| OK | Ranged | 3 | Ebonwood · Captain | Flak Shot | Instinct Trigger: skill sonrası + roll sırasında PA (Bonded'lar da) |
| Barış | Ranged | 3 | Techno, CTIS · Engineer | Pierce Bolt | Phase Step: kısa teleport + X Trace |
| Scha | Melee | 5 | Swordsman · Fracturer | TBD | **TBD (eksik)** |
| Anaporta | Melee | 4.5 | Anomaly (geçici) · TBD | Recycler Claws | ghost jump (teleport), 2 charge |
| Locada | Melee | 4 | Ancient · Warrior | Duelist's Advance | Tactical Backflip (skill sonrası, Roll'u harcamaz) |

## Anahtar kararlar ve kurallar (seçme)
- Bahadır Skill 1 Form 0 (Stun + Bugged) ↔ Form 1 (bıçak + Slow; Spyware taşıyanlara toplu); Skill 2 4 charge Spyware (artan hasar + chip), ölümde döner ve **2 s** CDR, 3 s havada bekler → Stun'a otomatik yüklenir; Ult Rootkit: spawn zone (Spyware'li doğarlar, iade/CDR yok) **veya Stage Boss** (Hacked: sonraki 2 cast iptal + hasar); elit/boss Bodyguard olamaz [COM §Bahadır].
- OK: Suppression her 5 s, ≤%20 HP düşmanlar saldıramaz + %99 Slow ~2 s; Ult 5 s ok yağmuru, 3 s'de mevcut HP'nin %80'ine kadar, elit max %30, boss sabit; Ult CD diğerlerinden kısa [COM §OK].
- Barış: Stage başında ve her boss öncesi 3 seçenekli Improvement; 2 upgrade puanı = 1 seviye, her Ult 1 puan; Upgrade 2 dash/leap/teleport'ta 2–3 s yenilmezlik [COM §Barış].
- Scha: Bump = şarj eden düşmana PA → geri sek + Stun + çarpma iptali; Skill 2 3 adımlı kombo; Ult 6 stack [COM §Scha].
- Anaporta: Skill 1 portal parry 0.6 s, boşsa %40 CD iade; Energy Bar ~2500 (2500 = 2.5 s, 3000 = 3 s, cap ~5 s); Skill 2 Stun'lıyken kullanılabilir; Ult 2 s kara delik, 4 s pocket dimension [COM §Anaporta].
- Locada: Harmony = Destruction ≈ Creation (2–3 fark); Skill 1 3 × 1.5 s dönüş, tam Block; Skill 2 düşmanı execute (elit %50 maxHP), koni %50 HP'ye çekme; Ult 12 koşula bağlı Relic, sabit öncelik, ikon canlı önizleme [COM §Locada].

## Sayısal değerler
| Kahraman | Değer | Kaynak |
|---|---|---|
| Bahadır | Skill 2: 4 charge, CDR 2 s, havada 3 s; Rootkit Hacked: 2 cast iptali | COM §Bahadır |
| OK | Suppression 5 s / ≤%20 HP / %99 Slow / ~2 s; Skill 1 sonraki 4 PA Stun, ilk 3'lü atış; Ult 5 s, %80 (elit %30) | COM §OK |
| Barış | 2 puan = 1 seviye; Ult +1 puan; yenilmezlik 2–3 s | COM §Barış |
| Scha | Skill 2 Step 1 devam penceresi 4 s; Ult 6 stack | COM §Scha |
| Anaporta | parry 0.6 s; iade %40; bar ~2500; overcharge cap ~5 s; Skill 2 2 charge; Ult 2 s + 4 s | COM §Anaporta |
| Locada | Skill 1 3 × 1.5 s = 4.5 s; Skill 2 elit %50 maxHP, koni %50'ye 3 s; Relic koşulları: <%40 HP, 5+ melee düşman, ally ≤%20, 8+ projectile, vb.; Purifying 3 s CC bağışıklığı; Vortex 3 s | COM §Locada |

## Bağımlılıklar
Spawn zone görünürlüğü + hack (level/SpawnDirector); Stage Boss Hacked durumu (boss sistemi); Cleanse; Label'lar (CTIS Ult CDR, Captain Aura, Engineer trace süresi); Stage Completion / boss öncesi tetik (Barış).

## Net olmayan / TBD
Bahadır: Bodyguard limiti, Form 1 menzili, Infiltration süresi, Rootkit süreleri, Hacked süresi/hasar. OK: yarıçaplar, Bonded ok yağmuru konumu, Ult zamanlaması (5 s vs 3 s), boss sabit hasarı. Barış: puan hangi skill'e, diğer puan kaynakları, Improvement seçenekleri. Scha: Feature, PA, Skill 2 pencere/mark, Ult süresi. Anaporta: Class, Amalgam düşme/cap/ömür, Laser Array girdisi, Ult yarıçapı. Locada: backflip penceresi, Relic öncelik sırası, koşul ölçümü, hiçbir koşul yoksa ne olacağı [OV §Open Questions].

## Kod karşılığı
| Kahraman | Durum | Yol |
|---|---|---|
| Bahadır | KISMİ/ÇELİŞKİLİ — tüm kit kodlu; GDD'ye çekilecek farklar: Skill 2 maxCharges 2 (GDD 4), Feature CD 14 s + kanal 4 s (GDD: Commander Roll 5 s), Ult sadece spawn node hack (boss hack yok), Passive "yakında müttefik/Spyware dönüşü" hız darbesi | `Heroes/Commanders/Bahadir/*`, `Data/Heroes/Commanders/Bahadir/Abilities/*.asset` |
| OK, Barış, Scha, Anaporta, Locada | YOK | — |
