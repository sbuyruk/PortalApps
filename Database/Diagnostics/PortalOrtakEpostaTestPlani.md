# Ortak e-posta kuyruğu kabul planı

Bu planı yalnızca Test sunucusunda, izole bir uygulama veritabanında, sentetik kullanıcılar ve gruplarla uygulayın. Dağıtım adımları ve izinler [kurulum yönergesinde](PortalToplantiOutboxKurulum.txt) yer alır.

## Gönderimden önce

- Dış dünyaya ileti aktarmayan, yanıtı geciktirebilen ve belirli SMTP kodları döndürebilen bir yakalayıcı kullanın. Timer sunucularında yalnız bu hedefe SMTP çıkışına izin verin. Yedek sunucuya ve gerçek posta sistemine erişimi ağ düzeyinde engelleyin. Test veritabanındaki **SMTP Adresi** değerini yakalayıcıya yönlendirin. Önce bu kısıtları doğrulayın. Gerçek personel, dizin grubu ve üretim yedeğinden alınmış gönderilebilir içerik kullanmayın.
- Eski iş, varsa betik ve JENGA yazımları kapalı olmalı. Yeni job da yalnızca kontrollü gönderim aşamasında açılmalı. Her aşamada [tanılama sorgusunu](PortalToplantiOutboxKontrol.sql) ve yakalayıcıdaki adetleri karşılaştırın. Kayda yalnızca sentetik kimlikleri, UTC zamanlarını, sayıları ve sonucu alın.
- PortalApps `TSKGV_Connection` ile JENGA `DefaultConnection` hedefini kontrol edin. Önce ayrı bir şema kopyasında eksik tablo, uyumsuz sütun, farklı teslim anahtarı ve eksik kısıt durumlarını deneyin. Yeni geçişin açıklayıcı hata ile durduğunu ve değişiklik bırakmadığını doğrulayın.

## Eski veriler ve yeniden çalıştırma

1. İki tablonun da olmadığı test veritabanında [ilk geçişi](../Migrations/20261026_PortalToplantiOutbox.sql) uygulayın. Mevcut eski şema varsa bu adımı atlayın. Eski sürümle oluşturulmuş örneklerde Pending, Processing, Sent, Failed, planlı ve plansız toplantı ile kısmi teslim bulunsun. Yedek alın.
2. Yazımlar durmuşken aşağıdaki ilk bloğu açtığınız SSMS oturumunda çalıştırın. Geçici kopyalar yalnızca bu oturumda kullanılacak. Aynı bağlantıda [ortak geçişi](../Migrations/20261223_PortalOrtakEposta.sql) tek başına çalıştırın. Ardından ikinci bloğu çalıştırın. Ortak geçişi bir kez daha çalıştırıp ikinci bloğu tekrarlayın. Her defasında üç fark sayısı da sıfır olmalı. Sonra oturumu kapatın.

```sql
SELECT Id,MeetingId,CONVERT(varbinary(max),Payload) AS Govde,
       CONVERT(varbinary(max),DeliveryPlan) AS PlanBaytlari,
       CreatedUtc,NextAttemptUtc,Status,AttemptCount,LeaseId,LeaseUntilUtc,SentUtc,
       LastError,UserLogin,WebPart,PagePath,OperationId
INTO #Once FROM dbo.PortalToplantiOutbox_Table;
SELECT OutboxId,CONVERT(varbinary(640),Recipient) AS Adres,SentUtc
INTO #TeslimOnce FROM dbo.PortalToplantiDelivery_Table;
```

```sql
SELECT COUNT_BIG(*) AS KayipVeyaDegisen FROM (
    SELECT * FROM #Once EXCEPT
    SELECT Id,MeetingId,CONVERT(varbinary(max),Payload),CONVERT(varbinary(max),DeliveryPlan),
           CreatedUtc,NextAttemptUtc,Status,AttemptCount,LeaseId,LeaseUntilUtc,SentUtc,
           LastError,UserLogin,WebPart,PagePath,OperationId
    FROM dbo.PortalToplantiOutbox_Table
) F;
SELECT COUNT_BIG(*) AS YeniVeyaHatali FROM dbo.PortalToplantiOutbox_Table Q
WHERE NOT EXISTS (SELECT 1 FROM #Once O WHERE O.Id=Q.Id)
   OR SourceApp<>'PortalApps' OR MessageKind<>'Meeting' OR StopRequested<>0
   OR UpdatedUtc<>COALESCE(SentUtc,CreatedUtc);
SELECT COUNT_BIG(*) AS TeslimFarki FROM #TeslimOnce O
FULL JOIN dbo.PortalToplantiDelivery_Table D ON D.OutboxId=O.OutboxId
    AND CONVERT(varbinary(640),D.Recipient)=O.Adres AND D.SentUtc=O.SentUtc
WHERE O.OutboxId IS NULL OR D.OutboxId IS NULL;
```

3. JENGA deposundaki `docs/sql/2026-12-23-EmailQueue.sql` kontrolü başarı vermeli. Eski INSERT sütun listesiyle yeni bir toplantı yazın. Kaynak, tür, durdurma ve UTC varsayılanlarını doğrulayın. Geçersiz durum, negatif deneme, olmayan üst kimlik ve bağlı üst kaydı silme işlemleri ayrı test işlemlerinde reddedilmeli. Test işlemlerini geri alın.
4. Aşağıdaki örnekte dolu bir `BatchId` ile aynı anahtarı ikinci defa, alıcının harf büyüklüğünü değiştirerek deneyin. Yalnızca biri kabul edilmeli. Farklı konu grubu veya alıcı kabul edilmeli. `BatchId=NULL` ile iki bağımsız kayıt kabul edilmeli. JENGA satırları da varken geçişi tekrarlayın. Durumlar, gövdeler, teslimler ve `UpdatedUtc` değişmemeli.

## İzole testte örnek HTML

Aşağıdaki blok bir test satırı ekler. Job açılınca gönderilebilir. Önce ağ kısıtlarını doğrulayın. Aynı bloğu çalıştırmadan önce test veritabanı adını açıkça yazın.

```sql
DECLARE @TestDb sysname = NULL; -- İzole test veritabanı adını girin.
IF @TestDb IS NULL OR DB_NAME()<>@TestDb THROW 50020,N'Test veritabanı doğrulanmadı.',1;
DECLARE @now datetime2(3)=SYSUTCDATETIME();
INSERT dbo.PortalToplantiOutbox_Table
    (SourceApp,MessageKind,Topic,BatchId,Recipient,RecipientName,Subject,Payload,
     UserLogin,WebPart,PagePath,OperationId,CreatedUtc,UpdatedUtc,NextAttemptUtc,Status,AttemptCount)
OUTPUT inserted.Id,inserted.OperationId
VALUES ('JENGA','HtmlEmail',N'General',NULL,N'kontrol@example.invalid',N'Örnek',
        N'İzin ve görev – Çağrı',N'<p>İğüşöç &amp; <strong>Örnek</strong></p>',
        N'Test',N'General',N'',NEWID(),@now,@now,@now,'Pending',0);
```

## Gönderim ve yarış durumları

Visual Studio 2026 ile aynı kaynaktan çözümü derleyip WSP paketini dağıtın. Timer hizmetlerini yenileyin. Tek iş, bir dakika, doğru web uygulaması ve ULS sürüm işaretini doğrulayın. Bir bağımlılığın ara durumunu incelemek için izole testte zamanlamayı kapatıp aynı dispatcher'ı tek kayıt sınırıyla çağırabilirsiniz. Testteki tüm SMTP hedefleri yakalayıcı ile sınırlı kalmalı.

| Deneme | Beklenen sonuç |
| --- | --- |
| Toplantı oluşturma, güncelleme, çıkarma ve silme | Eski planda TextBody olmasa da içerik korunur. Gönderen tys@tskgv.org.tr, UID sabit, SEQUENCE artar. REQUEST, CANCEL, bilgi alıcıları ve Türkçe ayrıntılar kurulum yönergesindeki gibi kalır. Bir alıcıyı reddedin ve grup üyeliğini değiştirin. Tekrarda donmuş plan korunur, başarılı alıcıya ikinci kopya gitmez. |
| Sıra ve adalet | Aynı toplantının ilk kaydını ileri erteleyin. Sonraki aynı toplantı bekler. Başka toplantı ve JENGA kayıtları ilerler. 21 uygun kaydı karışık ekleyin. Bir turda uygunluk zamanı ve Id sırasıyla en fazla 20 sahiplenilir. Gelecekteki Pending, geçerli Processing, Failed, Cancelled ve Sent alınmaz. |
| Örnek HTML | Tek alıcı, UTF-8 konu ve HTML, tek kodlanmış `&amp;` ve özgün etiketler görünür. Ek, imza veya ikinci hitap yoktur. Varsayılan ikys@tskgv.org.tr ve güvenilir ayardaki test adresini ayrı ayrı doğrulayın. Sent, tek teslim, eşit SentUtc, güncel UpdatedUtc, boş gövde ve NULL LastError/kilit beklenir. Konu, alıcı ve adı korunur. İkinci turda yeni teslim olmaz. |
| Hatalı ve bilinmeyen kayıt | Adres listesi, CR/LF içeren konu veya adres, boş gövde, geçersiz adres ve ardından geçerli ileti ekleyin. Hatalılar SMTP'ye ulaşmaz. Sonraki geçerli ileti gider. Bilinmeyen kaynak ve tür gönderilmez, tanılama sorgusunda görünür. |
| Sekiz başarısızlık | 550 5.1.1, 552 5.2.2, 550 5.7.1, 535, DNS, TLS, bağlantı reddi ve zaman aşımını ayrı deneyin. LastError Türkçe olmalı, varsa SMTP kodunu taşımalı. Her denemede sayaç bir artar. NextAttemptUtc ile UpdatedUtc farkları 2, 4, 8, 16, 32, 60, 60 dakikadır. Sekizinci hata Failed bırakır. Gövde korunur, kilit kalkar. ULS'de OutboxId ve OperationId vardır. Ham yanıt, adres, içerik veya bağlantı bilgisi görünmemeli. |
| İki işleyici | Zamanlama kapalıyken iki test sürecinden aynı izole veritabanında ProcessPending çağırın. İlk SMTP yanıtını geciktirin. İkinci süreç aynı satırı veya sonraki aynı toplantıyı almamalı. İptal güncellemesi SMTP yanıtını beklememeli. Eski LeaseId ile sonuç yazma reddedilmeli. |
| Süre dolumu | Sent teslimini taklit eden eşleşen teslim satırıyla ve onsuz, süresi dolmuş Processing hazırlayın. Teslim varsa SMTP olmadan Sent ve eski teslim tarihi beklenir. Teslim yoksa 8. denemede Failed, durdurulmuşsa Cancelled olur. Toplantıda son planın tüm teslimleri varsa Sent, eksikse Failed olur. Dokuzuncu çağrı yapılmaz. |
| Bekleyen iptal | JENGA üzerinden Pending, Waiting ve Failed kayıtlarını iptal edin. Gövde temizlenir, yeniden gönderim olmaz. Processing durumunda SMTP öncesi durdurun. JENGA kilidi değiştirmez. Son kontrol gönderimi önler. |
| Devam eden iptal | Yakalamada son SMTP yanıtını 30 saniyeden kısa süre bekletin. Bu sırada JENGA'dan iptal edin. Kabulde ilk kayıt Sent ve teslim birlikte görünür, tek bağlı Waiting kaydı Pending olur. Ret yanıtında ilk ve bağlı kayıt Cancelled, gövdeler boş ve tekrar yoktur. İptal bildirimi istenmemişse job yeni kayıt oluşturmaz. |
| Bağımlılık | İlk kayıt beklerken alt kayıt gönderilmez. Üst Sent olup teslim yoksa bekler. Eşleşen teslimle Pending yapılır. Üst Failed veya Cancelled ise alt iptal edilir. Farklı kaynak, tür, alıcı, BatchId ve durdurulan alt kaydı ayrı deneyin. Hiçbiri gönderilmez. Geç eklenen Waiting de sonraki turda uzlaşır. |
| Manuel tekrar | JENGA test yayımından sonra görev ve izin örneklerinde teslimi olmayan, durdurulmamış Failed satırını yönetim ekranından açın. Aynı Id, sıfır deneme, Pending ve ardından tek teslim beklenir. Teslimli, durdurulmuş veya toplantı kayıtları bu yoldan açılamaz. Teslim silinmez. |

SMTP kabulü ile SQL kaydı arasındaki kesintide kesin teslim sonucu bilinemez. İzole testte kabulden sonra sonuç yazımını engelleyerek bu durumu gözlemleyin. Yakalama kaydı ile SQL sonucunu karşılaştırın. Tekrarın kopya oluşturabileceğini, durdurulan kayıtta kayıtsız teslim olabileceğini kaydedin. Test bitiminde test işleyicilerini kapatın. Gönderilebilir test verileri varken ağ kısıtlarını kaldırmayın.
