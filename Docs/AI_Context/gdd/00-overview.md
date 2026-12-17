# 00-overview.md — Master GDD (Genel Bakış, Kurallar, Sözlük)

Kaynak: `Documentation/CTIS-GDD/00-overview.md` (388 satır). Kısaltma: `[OV § bölüm]`.

## Amaç ve kapsam
Oyunun giriş noktası ve master dokümanı. Çalışma başlığı "CTIS Game" (planlanan "C.T.I.S.", C = Corruption/Corrupted), tür 4 oyunculu co-op izometrik action rogue-lite / horde shooter [OV §Project Overview]. Tüm dokümanların indeksi, standart terimler sözlüğü, oyun geneli dövüş kuralları, açık sorular listesi ve 2026-10-22…10-29 changelog'unu içerir. Durum satırı "Pre-production … development not started" diyor [OV §Project Overview].

## Anahtar kararlar ve kurallar
- Kampüs (CTIS bölümü, C Binası) temalı; 4 eskalasyonlu Stage; Pixel Points → Vending Machine → Stage Boss; Teacher-Office Artifacts; final bölümde bir kahramanın fedakârlığıyla Portal Core'un yıkılması [OV §Project Overview].
- Her oyun-ilgili ses ipucunun görsel karşılığı olmalı [OV §Design Principles].
- Label bar/stack'leri karakterin üstünde küçük halkalar olarak gösterilir, HUD köşesinde değil [OV §Design Principles].
- Stun Safety Rule: TBD s pencerede TBD s Stun biriken oyuncu kurtulur + 2 s Stun bağışıklığı; istisna Frozen/Ice Shell ve Sinking Sands [OV §Global Combat Rules].
- Primary Attack Stun'ları Stage Boss'u etkilemez, küçük bonus hasar verir; elitlerde azalan getiri [OV §Global Combat Rules].
- Boss Stagger: Stun'lar Stagger barını doldurur; dolunca TBD s Stun bağışıklığı [OV §Global Combat Rules].
- Stage Boss'lar execute'lara bağışık; %HP etkileri boss'a sabit hasar olur; zorla hareket (pull/drag/forced walk) boss'a işlemez (skill aksi belirtmedikçe) [OV §Global Combat Rules].
- Roll: 1 charge, 8 s CD (Commander 5 s). Block (Barrier): sağ tık anlık parry, 1.5 s CD, başarılı Block'ta yarıya iner [OV §Global Combat Rules].
- Friendly fire yok (yalnızca belirli skill'ler) [OV §Global Combat Rules].
- Glitch Form: ölü kahraman düşmana görünmez piksel hayalet, sadece hareket; sonraki Stage veya revive'a kadar [OV §Glossary/Heroes].
- "Basic Attack" yalnızca düşman/boss için; kahramanlarda "Primary Attack" [OV §Glossary/Heroes].

## Sayısal değerler
| Değer | Miktar | Kaynak |
|---|---|---|
| Roll | 1 charge, 8 s CD; Commander 5 s | OV §Global Combat Rules |
| Block CD | 1.5 s (başarılıda yarı) | OV §Global Combat Rules |
| Stun Safety bağışıklık | 2 s (eşik/pencere TBD; öneri ~4 s / ~6 s) | OV §Global Combat Rules, §Open Questions |
| Kahraman Label sayısı | 2–3 | OV §Glossary/Heroes |
| Label tier | a/b/c = 2/3/4 sahip | OV §Glossary/Heroes |
| Item taşıma | max 3, tuş 1/2/3 | OV §Glossary/Resources |
| Seviye | ~20 / run | OV §Glossary/Resources |
| Vacuum Rupture | 90 s'de bir | OV §Glossary/Stage-Specific |
| Gravity Well | 12 s sonra patlar; 4.5 s+ içerde kalan diğer Hull'a | OV §Glossary/Stage-Specific |
| Sunburn decay | 10 s skill kullanılmazsa | OV §Glossary/Stage-Specific |
| Sandstorm / Blizzard | stage başına 2 kez, 30–45 s | OV §Glossary/Stage-Specific |
| Item rarity respawn | Highest: run'da 1; High: Stage'de 1; High-Normal: TBD; Normal 120 s; Normal-Low 90 s; Low 60 s | OV §Glossary/Resources |
| Roster | 29 kahraman | OV §Index |

## Bağımlılıklar
Tüm dosyaların üst dokümanı. Sözlük; stage, hero, label, item, skill tree dosyalarının terimlerini özetler.

## Net olmayan / TBD
- Açık sorular listesi 58 madde [OV §Open Questions]; öne çıkanlar: Stun Safety değerleri, Boss Stagger dolum/süre, Glitch revive yöntemi ve Pixel Point bedeli, Attention sistemi nedir, çok katlı haritalar (zıplama kalktı, katlar arası nasıl geçilir?), Forest/Void/Desert boss'ları tasarlanmadı, Final Passive ↔ Defender ilişkisi, Skill Tree XP kaynakları ve node listesi.
- Tanımı TBD olan statüler: Stun, Taunt, Slow, Root, Silence, Burn, Bleed, Invisibility, Attention, Fortification Points [OV §Glossary/Status Effects].
- Durum satırı ("development not started") repo gerçeğiyle uyuşmuyor.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Global Combat Rules (Stun Safety, Stagger, boss immunities) | YOK | — |
| Roll 8 s/5 s CD | KISMİ (Roll var, CD yok) | `Heroes/Base/HeroController.cs:324` |
| Block (Barrier) | YOK | — |
| Glitch Form | YOK (ölüde "MVP: leave the body") | `Heroes/Base/BaseHero.cs:140` |
| Attention | KISMİ (SpawnDirector'da sayaç) | `Enemies/Spawning/SpawnDirector.cs:85,290` |
| Label halka HUD | YOK | — |
