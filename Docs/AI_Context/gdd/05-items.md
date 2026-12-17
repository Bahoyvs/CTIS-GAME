# 05-items.md — Items (Teacher-Office Artifacts)

Kaynak: `Documentation/CTIS-GDD/05-items.md` (70 satır). Kısaltma: `[ITM § bölüm]`.

## Amaç ve kapsam
CTIS hocalarını temsil eden, hocanın ofisinde bulunan tek kullanımlık güçlü item'lar. Taşıma kuralları, nadirlik→yeniden doğma tablosu ve ilk item listesi (5 tanımlı + 8 placeholder) [ITM giriş]. Oyunun "ekonomi"sinin Pixel Points dışındaki tek parçası.

## Anahtar kararlar ve kurallar
- Karakter başı max 3, tuş 1/2/3 [ITM §Core Rules].
- Ofislerde bulunur; şimdilik her Stage'de ofis var; ofis konamazsa item başka yerde [ITM §Core Rules].
- Tek kullanımlık; alınınca nadirliğe göre ofiste yeniden doğar [ITM §Core Rules].
- Herkes yere bırakabilir/alabilir; Glitched oyuncu alamaz/kullanamaz [ITM §Core Rules].
- Bazı nadir item'ların oyun boyunca sınırlı kullanımı var [ITM §Core Rules].
- Get Together Poster: Stage 3 sonunda bir oyuncuya verilir, yalnızca Final Stage başında kullanılabilir, herkesi kullanana çeker (sinematik) [ITM §Erkan].
- Debugger: tüm Glitched müttefikleri %50 HP ile diriltir; ölü yoksa kullanılamaz [ITM §Serpil].
- Cookies: fırlatıcı Deployment, düşmanca yok edilemez; her kurabiye atıldığı an en düşük HP'li müttefike [ITM §Hatice].
- Perfume: dumandan saldırmak görünmezliği bozmaz; boss da içini göremez [ITM §Ceren].

## Sayısal değerler
| Item | Nadirlik | Respawn | Etki değerleri | Kaynak |
|---|---|---|---|---|
| Erkan Hoca — Get Together Poster | Highest | run'da 1 | — | ITM §Erkan |
| Serpil Hoca — Debugger | High | Stage'de 1 | %50 HP revive | ITM §Serpil |
| Duygu Hoca — Social Distance Mask | High-Normal | TBD | 2 s'de bir itme, ~15 s | ITM §Duygu |
| Hatice Hoca — Cookies | Low | 60 s | 12 kurabiye, "büyük" heal | ITM §Hatice |
| Ceren Hoca — Perfume | Normal | 120 s | ~10 s görünmezlik | ITM §Ceren |
| Leyla Hoca | Normal-Low | 90 s | TBD | ITM §Leyla |
| Seyid, Oumout, Serkan, Cüneyt, Hamdi | High-Normal | TBD | TBD | ITM §Placeholder |
| Neşe, Burcu | Normal | 120 s | TBD | ITM §Placeholder |

## Bağımlılıklar
Level: her Stage'de ofis odaları (`LEVEL_INPUTS.md`); Glitch Form; Desert (Bandit çalma, Sandstorm kilidi); Final Stage (Poster); Deployment kavramı.

## Net olmayan / TBD
High-Normal respawn; Poster 3 slottan birini kaplar mı ve kime verilir; 8 hocanın item etkisi; Mask itme yarıçapı; kurabiye heal miktarı ve atış aralığı; parfüm duman yarıçapı [OV §Open Questions]. Önerilen Bilkent harf notu isimlendirmesi (AA…CC) beklemede.

## Kod karşılığı
| Özellik | Durum | Yol |
|---|---|---|
| Item veri şeması | KISMİ (sadece stat modifier listesi; aktif efekt/nadirlik/respawn alanı yok) | `Data/ItemData.cs` |
| Envanter, 1/2/3, ofis spawner, drop/pickup | YOK | `Scripts/Items/`, `Data/Items/` boş |
