# Tower Defense

Unity 6.5 ve C# ile yapılmış 2B tower defense oyunu. İstanbul Arel Üniversitesi, Oyun Geliştirme dersi (MOGP201) dönem sonu projesi.

![Oynanış](Screenshots/oynanis.png)

## Oyun

Düşmanlar artı şeklindeki haritanın üç kolundan gelir, kavşakta birleşir ve kaleye yürür. Dört köşedeki toplam sekiz yere birim yerleştirip beş dalga boyunca kaleyi koru.

| Birim | Fiyat | Görevi |
|---|---|---|
| Şövalye | 40 | Yakın menzilli saldırı |
| Nişancı | 60 | Uzun menzilli, tek hedef |
| Büyücü | 90 | Alan hasarı |
| Rahip | 70 | Yakınındaki birimlerin saldırısını %40 hızlandırır |

## Kontroller

| Tuş | İşlev |
|---|---|
| 1-4 veya alttaki butonlar | Birim seç |
| Sol tık | Birimi yerleştir |
| Sağ tık veya Esc | Seçimi iptal et |
| Space | Sıradaki dalgayı başlat |

## Ekran görüntüleri

![Birim seçimi](Screenshots/birim-secimi.png)
![Game Over](Screenshots/game-over.png)

## Projeyi açma

1. Depoyu indir ve Unity Hub'dan **Add** ile klasörü ekle.
2. Unity 6000.5.10f1 ile aç.
3. `Assets/Scenes/GameScene` sahnesini açıp Play'e bas.

## Yapım

Harita düzeni, üç yoldan saldırı, birim yerleri ve dört karakter fikri: Serdar Acar.

C# scriptleri, görseller, sesler ve müzik yapay zekâ aracı Claude (Anthropic) ile üretilmiştir.
