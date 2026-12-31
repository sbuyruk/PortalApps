# TBYS taşınmaz nedenleri geçişi

[SQL scripti](20261231_TasinmazNedenleri.sql) yalnızca neden metinlerini değiştirir. Kart oluşturmaz, bağışları, tarihleri, envanter durumlarını ve kaynak-hedef ilişkilerini değiştirmez. Bağlantı üzerinde tutulan çıkış sebebine de aynı çıkış sözlüğünü uygular.

## Beklenen etki

Sayılar paylaşılan kullanım sorgusuna aittir. Aynı kart iki sütunda da sayılabilir. Bağlantı satırları bu sayılara dahil değildir.

| Alan | Adı değişecek | Adı aynı | Karar bekleyen | Toplam |
| --- | ---: | ---: | ---: | ---: |
| Edinme nedeni | 1.377 | 102 | 87 | 1.566 |
| Envanterden çıkış | 209 | 76 | 175 | 460 |

Paylaşılan önizlemeye göre ayrıca 5 bağlantı satırı güncellenecek. Böylece toplam 1.591 alan değişecek. 3402 kapsamındaki 4 çıkış ve 5 bağlantı kaydında “Gereğince” zaten doğru yazılmış.

## Uygulama sırası

1. Önce test veritabanında, açık bir transaction olmayan bir oturumda scriptin tamamını varsayılan `@Islem = 'ONIZLE'` ile çalıştırın. İlk sonuç değişiklik ve inceleme sayılarını, ikinci sonuç korunacak değerlerin kart ve kayıt kimliklerini, üçüncü sonuç gerekiyorsa sütun genişletmelerini gösterir. Önizleme yalnızca tablo değişkenlerine yazar.
2. Değişiklikleri uygulamadan önce yedek alın ve taşınmaz düzenlemelerini durdurun. Utility, DAO, Model ve TBYS_WebParts projelerini birlikte yayımlayın. Scripti `@Islem = 'UYGULA'` ile çalıştırın ve sonuçtaki işlem kimliğini saklayın. Script, 56 karakter için yetersiz değişken uzunluklu metin sütunlarını `nvarchar(255)` yapar. Eski ve yeni değerleri `dbo.TBYS_TasinmazNedenYedek_20261231` tablosunda saklar. Yedek ve güncellemeler tek transaction içindedir.
3. `ONIZLE` ile tekrar kontrol edin. Otomatik güncellenecek satır kalmamalıdır. Karar bekleyen satırlar listelenmeye devam eder. Bağış raporunu, bir eski kartı, yeni kartı, tek kopyayı ve iki tevhit seçeneğini kontrol edin.
4. Geri almak için düzenlemeleri durdurun. `@Islem = 'GERI_AL'` ve `@GeriAlId` için kaydedilen işlem kimliğini tek tırnak içinde verin. Script, işlemden sonra ilgili alan değişmişse veya satır silinmişse tüm geri alma işlemini iptal eder. Genişleyen sütunları daraltmaz. Sonradan eklenen kartlara dokunmaz.

## Eski ve yeni değerler

Tablolar eski koddaki seçenekleri ve sorguda görülen ek yazımları kapsar. Kullanımı 0 olan adlar paylaşılan sonuçta yoktur. **Koru** işaretli değerler kartta kalır. Yeni kayıtlarda eski adlar sunulmaz. Boş alanlar doldurulmaz. Tanınmayan dolu değerler önizlemede ayrıca görünür.

### Edinme nedeni

| Eski değer | Kullanım | Yeni değer veya karar |
| --- | ---: | --- |
| Bağış | 1244 | Bağış Alma |
| Vasiyetin Tenfizi | 94 | Aynı |
| Mahkeme Kararı | 1 | Mahkeme Kararıyla Edinme |
| Satın Alma | 29 | **Koru** — Satın Alma Tümü veya Satın Alma (Hisse Değişikliği) |
| Tashih/Cins Tashihi | 1 | Aynı |
| İmar Uygulaması | 2 | Aynı |
| Kadastro (Yenileme) | 5 | Kadastro Yenileme |
| Trampa/Takas | 0 | Aynı |
| Ifraz | 0 | İfraz |
| Toplulaştırma | 0 | Aynı |
| Tevhit | 0 | Aynı |
| Kat Mülkiyeti | 56 | **Koru** — Kat Mülkiyeti Tesisi veya Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi |
| Kamulaştırma (Tümü) | 0 | Kamulaştırma Tümü |
| Kamulaştırma (Kısmi) | 0 | Kamulaştırma Kısmi |
| TÜRK KARA KUV.GÜÇ.VAKFI | 34 | KKK Güç.Vak.Devir |
| TÜRK DENIZ KUV.GÜÇ.VAKFI | 19 | Dz.K.Güç.Vak.Devir |
| TÜRK HAVA KUV.GÜÇ.VAKFI | 70 | Hv.K.Güç.Vak.Devir |
| Yeniden İnşa | 4 | Aynı |
| Kat İrtifakı Tesisi | 1 | Aynı |
| Mülkiyet Hisse Oranı Düzeltmesi | 0 | Mülkiyet Hisse Oranlarının Düzeltilmesi |
| 6306 Sayılı Kanun Gereği Tevhit | 0 | 6306 Sayılı Kanun Gereği Tevhit İşlemi |
| 3082 S.Y. Göre Toplulaştırma | 0 | **Koru** — 3082 ile 3083 farklı. Belgeye göre karar verin. |
| Kentsel Dönüşüm | 0 | Aynı |
| İntifa Hakkı Terkini | 2 | **Koru** — Yeni edinme listesinde yok. Feragat ile birleştirilmez. |
| TÜRK DENİZ KUV.GÜÇ.VAKFI | 4 | Dz.K.Güç.Vak.Devir |

### Envanterden çıkış

| Eski değer | Kullanım | Yeni değer veya karar |
| --- | ---: | --- |
| Satış | 121 | **Koru** — Satış Tümü veya Hisse Satışı |
| Taşınmaz İadesi | 1 | Aynı |
| Taşınmaz Satın Alma | 0 | **Koru** — Yeni çıkış listesinde karşılığı yok. |
| İzale-i Şuyu ile Satış | 18 | Aynı |
| Trampa | 0 | Trampa/Takas |
| Takas | 1 | Trampa/Takas |
| Kat İrtifakından Kat Mülkiyetine Geçiş | 5 | Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi |
| Kat Mülkiyeti Terkini | 5 | Aynı |
| Mahkeme Kararı ile Envanterden Çıkarma | 2 | Mahkeme kararıyla elden çıkarma |
| Resmi Kuruma Bedelsiz Devir | 3 | Bedelsiz Devir |
| Hisse Birleştirme Yoluyla Bağış | 0 | **Koru** — Yeni çıkış listesinde karşılığı yok. |
| Kat Karşılığı İnşaat | 18 | **Koru** — Kat irtifakı, kat mülkiyeti veya başka bir işlem olabilir. |
| Kamulaştırma | 30 | **Koru** — Kamulaştırma Tümü veya Kamulaştırma Kısmi |
| Kısmi Kamulaştırma | 0 | Kamulaştırma Kısmi |
| İmar Uygulaması | 13 | Aynı |
| İfraz | 2 | Aynı |
| Tevhit | 21 | Aynı |
| Resmi Kurumdan Gelen Yazı ile Düşülmesi | 1 | Aynı |
| Toplulaştırma İşlemi | 18 | Toplulaştırma |
| Yeniden İnşa | 8 | Aynı |
| Tapusu Olmayan Taşınmaz | 1 | Aynı |
| Kadastro Uygulaması | 0 | **Koru** — Yenileme türünü belgeyle doğrulayın. |
| 3402 S.Y.nın 22/A Md.Gereğince Yenilemenin Tescili | 4 | Aynı |
| İntifa Hakkı Terkini | 111 | İntifa hakkı terkini |
| Tapu Bilgi Değişikliği | 69 | Tapu Bilgisi Değişikliği |
| Cins Değişikliği | 2 | Aynı |
| Plan değişikliği | 0 | **Koru** — Yeni çıkış listesinde karşılığı yok. |
| Diğer | 6 | **Koru** — Kartın açıklamasını ve işlem belgesini inceleyin. |

## Yeni menüler

Sütunlar birbirinden bağımsızdır. Boş hücreler çıkış menüsünde seçenek oluşturmaz. Yazımlar ve sıra onaylanan listedeki gibidir.

| Sıra | Edinme nedeni | Envanterden çıkış |
| ---: | --- | --- |
| 1 | Bağış Alma | İntifa hakkı terkini |
| 2 | KKK Güç.Vak.Devir | — |
| 3 | Hv.K.Güç.Vak.Devir | — |
| 4 | Dz.K.Güç.Vak.Devir | — |
| 5 | Vasiyetin Tenfizi | — |
| 6 | Mahkeme Kararıyla Edinme | Mahkeme kararıyla elden çıkarma |
| 7 | Satın Alma Tümü | Satış Tümü |
| 8 | Satın Alma (Hisse Değişikliği) | Hisse Satışı |
| 9 | Tashih/Cins Tashihi | Tashih/Cins Tashihi |
| 10 | İmar Uygulaması | İmar Uygulaması |
| 11 | Kadastro Yenileme | Kadastro Yenileme |
| 12 | Trampa/Takas | Trampa/Takas |
| 13 | İfraz | İfraz |
| 14 | Toplulaştırma | Toplulaştırma |
| 15 | Tevhit | Tevhit |
| 16 | Kamulaştırma Tümü | Kamulaştırma Tümü |
| 17 | Kamulaştırma Kısmi | Kamulaştırma Kısmi |
| 18 | Yeniden İnşa | Yeniden İnşa |
| 19 | Kat İrtifakı Tesisi | Kat İrtifakı Tesisi |
| 20 | Kat Mülkiyeti Tesisi | Kat Mülkiyeti Tesisi |
| 21 | Kat Mülkiyeti Terkini | Kat Mülkiyeti Terkini |
| 22 | Mülkiyet Hisse Oranlarının Düzeltilmesi | Mülkiyet Hisse Oranlarının Düzeltilmesi |
| 23 | 6306 Sayılı Kanun Gereği Tevhit İşlemi | 6306 Sayılı Kanun Gereği Tevhit İşlemi |
| 24 | 6306 sayılı Kanun Gereği Kat Mülkiyeti Terkini ve Beyanı | 6306 sayılı Kanun Gereği Kat Mülkiyeti Terkini ve Beyanı |
| 25 | 3083 Sayılı Kanun Gereği Toplulaştırma | 3083 Sayılı Kanun Gereği Toplulaştırma |
| 26 | 3402 S.Y.nın 22/A Md.Gereğince Yenilemenin Tescili | 3402 S.Y.nın 22/A Md.Gereğince Yenilemenin Tescili |
| 27 | Kentsel Dönüşüm | Kentsel Dönüşüm |
| 28 | Taşınmaz İadesi | Taşınmaz İadesi |
| 29 | Tapu Bilgisi Değişikliği | Tapu Bilgisi Değişikliği |
| 30 | Resmi Kurumdan Gelen Yazı ile Düşülmesi | Resmi Kurumdan Gelen Yazı ile Düşülmesi |
| 31 | İzale-i Şuyu ile Satış | İzale-i Şuyu ile Satış |
| 32 | Bedelsiz Devir | Bedelsiz Devir |
| 33 | Yola Terk | Yola Terk |
| 34 | Yeşilalana Terk | Yeşilalana Terk |
| 35 | Tapusu Olmayan Taşınmaz | Tapusu Olmayan Taşınmaz |
| 36 | Yapı Kayıt Belgesi Olan Taşınmaz | Yapı Kayıt Belgesi Olan Taşınmaz |
| 37 | İstimlak | İstimlak |
| 38 | Cins Değişikliği | Cins Değişikliği |
| 39 | İntifa Hakkından Feragat Edilmesi | İntifa Hakkından Feragat Edilmesi |
| 40 | Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi | Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi |

## Kopya ve bağlantı kuralları

- “İntifa hakkı terkini” yalnızca çıkış listesinde bulunur. Tek kopya oluşturulurken edinme nedeni elle seçilir. Eski iki edinme kaydı korunur.
- “Tevhit” ve “6306 Sayılı Kanun Gereği Tevhit İşlemi” birden fazla kaynağın tek hedefe bağlanmasına izin verir. Çıkmış kaynaklar seçilen tevhit türüne göre süzülür.
- Önerilen edinme nedeni yeni hedef oluştururken değiştirilebilir. Örneğin “Tapu Bilgisi Değişikliği” için “Tashih/Cins Tashihi”, 3402 kapsamındaki yenileme için “Kadastro Yenileme” önerilir. Mevcut hedef kartının edinme nedeni kaynağın çıkış sebebinden türetilmez.
