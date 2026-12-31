using System;

namespace Utility.ProjeGlobal
{
    public static class ProjeConstants
    {
        //Programlar
        public const string TBYS = "TBYS";
        public const string MTS = "MTS";
        public const string NBYS = "NBYS";
        public const string FTKS = "FTKS";
        public const string TYS = "TYS";
        public const string PORTAL = "Portal";
        public const string IKYS = "IKYS";
        //moduller MTS
        public const string MTS_FAALIYET = "Faaliyet";
        public const string MTS_KISI = "Kişi";
        public const string MTS_ARAMAGORUSME = "Arama/Görüşme";
        public const string MTS_ANIOBJESIDAGITIM = "Anı Objesi Dağıtım";
        public const string MTS_ANIOBJESITANIM = "Anı Objesi Tanım";
        public const string MTS_DEPOTANIM = "Depo Tanım";
        public const string MTS_KAYNAKTANIM = "Kaynak Tanım";
        public const string MTS_ANIOBJESI = "Anı Objesi";
        public const string MTS_FAALIYETKATILIM = "Faaliyet Katılım";
        public const string MTS_ANIOBJESISTOKLU = "Stoklu";
        public const string MTS_ANIOBJESISTOKSUZ = "Stoksuz";
        public const string MTS_KURUMGOREV = "MTS Kurum Görev";
        public const string MTS_KURUMTANIM = "MTS Kurum Tanım";
        public const string MTS_GOREVTANIM = "MTS Görev Tanım";
        public const string MTS_UNVANTANIM = "MTS Ünvan Tanım";
        public const string MTSGOREVDURUMU_GOREVDE = "Görevde";
        public const string MTSGOREVDURUMU_AYRILDI = "Ayrıldı";
        public const string MTSAYRILMASEBEBI_BOS = "";
        public const string MTSTAKVIMDAVETIYESI_GONDERILMEDI = "";
        public const string MTSTAKVIMDAVETIYESI_GONDERILDI = "Davet Gönderildi";
        //moduller IKYS
        public const string IKYS_AILE = "Aile";        
        public const string IKYS_BIRIMTANIM = "Birim Tanım";
        public const string IKYS_BULUNMAMASEBEBI = "Bulunmama Sebebi";
        public const string IKYS_EGITIM = "Eğitim";
        public const string IKYS_EGITIMSEVIYESI = "Eğitim Seviyesi";
        public const string IKYS_GOREVONAY = "Görev Onayı";
        public const string IKYS_GOREVTANIM = "Görev Tanım";
        public const string IKYS_ESKIPERSONELGOREVTANIM = "Eski Görev Tanım";
        public const string IKYS_ILETISIMBILGILERI = "İletişim Bilgileri";
        public const string IKYS_ISBILGILERI = "İş Bilgileri";
        public const string IKYS_ISTECRUBE = "İş Tecrübesi";
        public const string IKYS_IZINDONEM = "İzin Dönemleri";
        public const string IKYS_IZINHAREKET = "İzin Hareket";
        public const string IKYS_IZINTALEP = "İzin Talep";
        public const string IKYS_IZINTANIM = "İzin Tanım";
        public const string IKYS_KIMLIK = "Kimlik";
        public const string IKYS_KURS = "Kurs";
        public const string IKYS_MAHSUP = "Mahsup";
        public const string IKYS_MESLEK = "Meslek";
        public const string IKYS_PERSONEL = "Personel";
        public const string IKYS_RESMITATIL = "Resmi Tatil";
        public const string IKYS_TAHSILTANIM = "Tahsil";
        public const string IKYS_UNVANTANIM = "Ünvan Tanım";
        public const string IKYS_YABANCIDIL = "Yabancı Dil";
        public const string IKYS_YOKLAMA = "Yoklama";
        public const string IKYS_HARCIRAH= "Harcırah";
        public const string IKYS_MAASARTISI= "Maaş Artışı";
        //moduller  NBYS
        public const string NBYS_ARMAGAN = "Armağan";
        public const string NBYS_ARMAGANTANIM = "Armağan Tanım";
        public const string NBYS_BANKATANIM = "Banka Tanım";
        public const string NBYS_EKSTREAKTARMA = "Ekstre Aktarma";
        public const string NBYS_FTK = "FTK";
        public const string NBYS_FTKISLEM = "FTK İşlem";
        public const string NBYS_FTKKISI = "FTK Kişi";
        public const string NBYS_NAKITBAGISCI = "Nakit Bağışçı";
        public const string NBYS_DUZENLINAKITBAGISCI = "Düzenli Nakit Bağışçı";
        public const string NBYS_NAKITBAGISHAREKET = "Nakit Bağış Hareket";
        public const string NBYS_NBYSPARAMETRE = "NBYS Parametre";
        public const string NBYS_SMSAYLIKBAGIS = "SMS Aylık Bağış";

        public const string NBYS_BOLGE_NAKITBAGISCILISTESI = "BolgeNakitBagisciListesi";
        //moduller  TBYS
        public const string TBYS_BAGIMSIZBOLUM = "Bağımsız Bölüm";
        public const string TBYS_BAGIS = "Bağış";
        public const string TBYS_BAGISCIBAGIS = "Bağışçı Bağış";
        public const string TBYS_BAGISCITALEPLERI = "Bağışçı Talepleri";
        public const string TBYS_BAGISCIYAKINLARI = "Bağışçı Yakınları";
        public const string TBYS_GECIKMEZAMMI = "Gecikme Zammı";
        public const string TBYS_HUKUKITAKIP = "Hukuki Takip";
        public const string TBYS_KIRACI = "Kiracı";
        public const string TBYS_KIRAEKSTREAKTARMA = "Kira Ekstre Aktarma";
        public const string TBYS_KIRASOZLESME = "Kira Sözleşme";
        public const string TBYS_KIRABORCUTAKIP = "Kira Borcu Takip";
        public const string TBYS_ODEME = "Ödeme";
        public const string TBYS_ODEMEAYRINTI = "Ödeme Ayrıntı";
        public const string TBYS_ODEMEAYRISTIRMA = "Ödeme Ayrıştırma";
        public const string TBYS_ODEMEPLANI = "Ödeme Planı";
        public const string TBYS_ODEMESEBEBITANIM = "Ödeme Sebebi Tanım";
        public const string TBYS_ONARIM = "Onarım";
        public const string TBYS_SIGORTA = "Sigorta";
        public const string TBYS_SOZLESMETASINMAZ = "Sözleşme Taşınmaz";
        public const string TBYS_TASINMAZ = "Taşınmaz";
        public const string TBYS_TASINMAZBAGISCI = "Taşınmaz Bağışçı";
        public const string TBYS_TASINMAZTAAHHUT = "Taşınmaz Taahhüt";
        public const string TBYS_TEMINATISLEM = "Teminat İşlem";
        public const string TBYS_VASIYETCI = "Vasiyetçi";
        public const string TBYS_VASIYETEKONUVARLIK = "Vasiyete Konu Varlık";
        public const string TBYS_YASALFAIZ = "Yasal Faiz";
        //moduller  TYS
        // Hukuk
        public const string HUKUK_DAVA_DURUMU_DEVAM = "Devam Ediyor";
        public const string HUKUK_DAVA_DURUMU_KARARACIKTI = "Karara Çıktı";
        public const string HUKUK_DAVA_DURUMU_ARSIV = "Arşiv";
        //moduller  Portal
        public const string PORTAL_TOPLANTI = "Toplantı";
        public const string PORTAL_TOPLANTIKATILIM = "Toplantı Katılım";
        public const string PORTAL_TOPLANTIPARAMETRE = "Toplantı Parametre";

        #region Resimler
        public const string IMAGE_PATH = "Resimler/";
        public const string RESIMLER_PERSONEL = "PersonelResimleri";
        public const string RESIMLER_BAGISCI = "BagisciResimleri";
        public const string RESIMLER_TASINMAZ = "TasinmazResimleri";
        public const string RESIMLER_DUYURU = "DuyuruResimleri";
        public const string RESIMLER_ORTAK = "OrtakResimler";
        public const string RESIMLER_TBYS = "TBYSResimleri";
        public const string RESIMLER_FTKKISI = "FtkKisiResimleri";

        public const string TBYSBELGELERI_LIB = "TBYSBelgeleri";
        public const string TBYSBELGELERI_TEMP = "TBYSBelgeleriTemp";
        public const string NBYSBELGELERI_LIB = "NBYSBelgeleri";
        public const string IKYSBELGELERI_LIB = "IKYSBelgeleri";

        public const string PATH_TBYS_URL = "/YonetimBirimleri/InsaatVeEmlakYonetimiSubesi";
        public const string PATH_HUKUK_URL = "/YonetimBirimleri/HukukMusavirligi";
        public const string PATH_TURKISHTXT_URL = "/OrtakBelgeler/Turkish.txt";

        public const int RESIM_VESIKALIK_EN = 142;
        public const int RESIM_VESIKALIK_BOY = 190;
        public const int RESIM_DIGER_EN = 1000;
        public const int RESIM_DIGER_BOY = 1200;
        #endregion
        #region Paths
        //paths
        public const string PATH_RESIMLER_BAGISCI = "/YonetimBirimleri/InsaatVeEmlakYonetimiSubesi/BagisciResimleri/";
        public const string PATH_RESIMLER_PERSONEL = "/YonetimBirimleri/PersonelVeIdariIslerSubesi/PersonelResimleri/";
        public const string PATH_RESIMLER_DUYURU = "/YonetimBirimleri/PersonelVeIdariIslerSubesi/DuyuruResimleri/";
        #endregion

        #region Sabitler
        //sabitler
        public const string CULTUREINFO = "tr-TR";
        public const string HEPSI = "Hepsi";
        public const int HEPSI_INT = 0;
        public const string BOS = "";
        public const int BOS_INT = 0;
        public const string DATE_TR = "dd.MM.yyyy";
        public static DateTime REFERANS_TARIHI = new DateTime(1987, 01, 01);
        public static DateTime NULL_TARIH = new DateTime(1900, 01, 01);
        public static DateTime SINIRLIKIRAARTISI_BASLAMATARIHI = new DateTime(2022, 07, 01);
        public static DateTime SINIRLIKIRAARTISI_BITISTARIHI = new DateTime(2024, 07, 01);
        public static decimal SINIRLIKIRAARTISI_ORANI = 25.0M;
        public static string SINIRLIKIRAARTISI_UYGULANACAKTASINMAZCINSI = "Mesken";

        public const string YENI = "Yeni";
        public const string KAYDET = "Kaydet";
        public const string GUNCELLE = "Güncelle";
        public const string SIL = "Sil";
        public const string BILGI = "Bilgi";

        public const string GOREV_GENELMUDUR = "Genel Müdür";
        public const int GOREV_GENELMUDUR_INT = 1;
        
        public const int GENELMUDUR_PERSONELID = 1184;

        public const string GIZLI_STRING = "GİZLİ";
        //MTS
        //IKYS
        public static readonly bool AMIRONAYIETKINMI = true;
        //NBYS
        //TBYS
        //TYS
        
        //PORTAL


        public const char DELIMITER = ';';

        //Birimler
        public const string BIRIM_INSAATEMLAK = "Emlak Direktörlüğü";
        public const string BIRIM_HUKUK = "Hukuk Müşavirliği";
        public const string BIRIM_BOLGETEMSILCILIGI = "Bölge Temsilciliği";

        #endregion

        #region Sayfalar PAGE
        //Sayfalar
        //Portal
        public const string PAGE_DUYURU_GIRIS = "DuyuruGirisi.aspx";
        public const string PAGE_DUYURU_LIST = "DuyuruListesi.aspx";
        //NBYS
        public const string PAGE_HOME = "Home.aspx";
        public const string PAGE_BERATBELGESI_VIEWER = "BeratBelgesiViewer.aspx";
        public const string PAGE_BERATBELGESITEK_VIEWER = "BeratBelgesiTekViewer.aspx";
        public const string PAGE_BERATETIKET_VIEWER = "BeratEtiketViewer.aspx";
        public const string PAGE_ARMAGANLISTESI_VIEWER = "ArmaganListesiViewer.aspx";
        public const string PAGE_ARMAGANETIKET_VIEWER = "ArmaganEtiketViewer.aspx";
        public const string PAGE_TESEKKURBELGESI_VIEWER = "TesekkurBelgesiViewer.aspx";
        public const string PAGE_TESEKKURBELGESITEK_VIEWER = "TesekkurBelgesiTekViewer.aspx";

        public const string PAGE_EKSTRE_LIST = "EkstreListesi.aspx";
        //public const string PAGE_EKSTRE_LIST = "EkstreListesiYeni.aspx";
        public const string PAGE_SMS_LIST = "SMSBagisListesi.aspx";
        public const string PAGE_EKSTRE_DOSYAYUKLEME = "EkstreDosyaYukleme.aspx";
        public const string PAGE_BANKA_DOSYAYUKLEME = "BankaDosyasiYukleme.aspx";
        public const string PAGE_EKSTRE_AKTARMAEDIT = "EkstreAktarmaEdit.aspx";
        public const string PAGE_NAKITBAGISCI_LIST = "NakitBagisciListesi.aspx";
        public const string PAGE_NAKITBAGISCI_EDIT = "NakitBagisciEdit.aspx";
        public const string PAGE_BAGISHAREKET_LIST = "BagisHareketListesi.aspx";
        public const string PAGE_BAGISIADE = "BagisIadesi.aspx";
        public const string PAGE_BAGISSIL = "NakitBagisHareketSilme.aspx";
        public const string PAGE_ARMAGAN_LIST = "ArmaganListesi.aspx";
        public const string PAGE_ARMAGAN_EDIT = "ArmaganEdit.aspx";
        public const string PAGE_TASINMAZBAGISCI_KARTI = "TasinmazBagisciKarti.aspx";
        public const string PAGE_NAKITBAGIS_SILME = "NakitBagiscSilme.aspx";
        public const string PAGE_BAGISCI_BIRLESTIRME = "NakitBagisciBirlestirme.aspx";
        public const string PAGE_NAKITBAGISCI_BULMA = "NakitBagisciBulma.aspx";
        public const string PAGE_NAKITBAGISCI_ESLESTIR = "NakitBagisciEslestir.aspx";
        public const string PAGE_NAKITBAGISCI_ADRESLIST = "NakitBagisciAdresListesi.aspx";
        public const string PAGE_BERAT_BASIMI = "BeratBasimi.aspx";
        public const string PAGE_SMS_DOSYAYUKLEME = "SMSDosyaYukleme.aspx";
        public const string PAGE_SMSAYLIKCIZELGE = "SMSAylikBagisCizelgesi.aspx";
        public const string PAGE_KIRACI_ESLESTIR = "KiraciEslestir.aspx";
        public const string PAGE_ODEMEYI_KIRA_TEMINAT_AYRISTIR = "OdemeAyristirma.aspx";
        public const string PAGE_COKDEFABAGISYAPAN_LIST = "CokDefaBagisYapanBagisciListesi.aspx";
        public const string PAGE_ARMAGANOLUSTURMA = "ArmaganOlusturma.aspx";
        public const string PAGE_DUZENLIBAGISCI_YUKLEME = "DuzenliBagisciDosyaYukleme.aspx";
        public const string PAGE_DUZENLIBAGISCI_LIST = "DuzenliNakitBagisciListesi.aspx";
        public const string PAGE_BAGISAVESILE_GIRIS = "BagisaVesileOlanTesekkurGirisi.aspx";
        public const string PAGE_BAGISAVESILE_LIST = "BagisaVesileOlanTesekkurListesi.aspx";
        //IKYS
        public const string PAGE_PERSONEL_LIST = "PersonelListesi.aspx";
        public const string PAGE_ESKIPERSONEL_LIST = "EskiPersonelListesi.aspx";
        public const string PAGE_PERSONEL_EDIT = "PersonelGirisi.aspx";
        public const string PAGE_ESKIPERSONEL_EDIT = "EskiPersonel.aspx";
        public const string PAGE_KISISELSAYFA = "KisiselSayfa.aspx";
        public const string PAGE_KISISELSAYFA_LIST = "KisiselSayfaListesi.aspx";
        public const string PAGE_AILE_EDIT = "AileGirisi.aspx";
        public const string PAGE_EGITIM_EDIT = "EgitimGirisi.aspx";
        public const string PAGE_IZINTALEP_GIRIS = "IzinTalebiGiris.aspx";
        public const string PAGE_PERSONEL_KARTI = "PersonelKarti.aspx";

        public const string PAGE_IZINTALEP_LIST = "IzinTalepListesi.aspx";
        public const string PAGE_MAZERETIZINTALEP_LIST = "MazeretIzinTalepListesi.aspx";
        public const string PAGE_MAZERETEMAHSUP = "MazereteMahsup.aspx";
        public const string PAGE_UCRETLIMAHSUP = "UcretliMahsup.aspx";
        public const string PAGE_IZINHAREKET_LIST = "IzinHareketListesi.aspx";
        public const string PAGE_IZINHAREKET_EDIT = "IzinHareketEdit.aspx";
        public const string PAGE_BIRIM_LIST = "BirimListesi.aspx";
        public const string PAGE_BIRIM_EDIT = "BirimTanimEdit.aspx";
        public const string PAGE_BIRIM_SEMA = "BirimSemasi.aspx";
        public const string PAGE_GOREVTANIM_LIST = "GorevTanimListesi.aspx";
        public const string PAGE_GOREVTANIM_EDIT = "GorevTanimEdit.aspx";
        public const string PAGE_RESMITATIL_LIST = "ResmiTatilListesi.aspx";
        public const string PAGE_RESMITATIL_GIRIS = "ResmiTatilGirisi.aspx";
        public const string PAGE_YOKLAMA_GIRIS = "YoklamaGirisi.aspx";
        public const string PAGE_YOKLAMA_LIST = "YoklamaListesi.aspx";
        public const string PAGE_GOREVONAY_GIRIS = "GorevOnayiGirisi.aspx";
        public const string PAGE_GOREVONAY_LIST = "GorevOnayListesi.aspx";
        public const string PAGE_MAAS_TABLOLARI = "MaasTablolari.aspx";
        public const string PAGE_MAAS_ARTISI = "MaasArtisi.aspx";
        public const string PAGE_MAAS_OLUSTURMA = "MaasOlusturma.aspx";
        public const string PAGE_HARCIRAH_GIRIS = "HarcirahGiris.aspx";
        public const string PAGE_BEKLEYENISLEMLER = "BekleyenIslemler.aspx";
        //Bolge
        public const string PAGE_BOLGETASINMAZ_LIST = "BolgeTasinmazListesi.aspx";
        public const string PAGE_BOLGETASINMAZ_KARTI = "BolgeTasinmazKarti.aspx";
        public const string PAGE_BOLGEBAGISCI_LIST = "BolgeBagisciListesi.aspx";
        public const string PAGE_BOLGETASINMAZBAGISCI_KARTI = "BolgeBagisciKarti.aspx";
        public const string PAGE_BOLGEKIRACI_LIST = "BolgeKiraciListesi.aspx";
        public const string PAGE_BOLGEKIRA_KARTI = "BolgeKiraKarti.aspx";
        public const string PAGE_BOLGEILLEREGORE_FTK_DAGILIMI = "BolgeIllereGoreFTKRaporu.aspx";

        //TBYS,
        public const string PAGE_TASINMAZ_GIRIS = "TasinmazGirisi.aspx";
        public const string PAGE_TASINMAZ_LIST = "TasinmazListesi.aspx";
        public const string PAGE_TASINMAZ_KARTI = "TasinmazKarti.aspx";
        public const string PAGE_TASINMAZBAGISCI_GIRIS = "TasinmazBagisciGirisi.aspx";
        public const string PAGE_TASINMAZARMAGAN_DUZENLE = "TasinmazArmagan.aspx";
        public const string PAGE_TASINMAZARMAGAN_LIST = "TasinmazArmaganListesi.aspx";
        public const string PAGE_TASINMAZBAGISCI_LIST = "TasinmazBagisciListesi.aspx";
        public const string PAGE_TASINMAZBAGISCI_YAKINLARI = "BagisciYakinlari.aspx";
        public const string PAGE_TASINMAZBAGISCI_TALEPLERI = "BagisciTalepleri.aspx";
        public const string PAGE_TASINMAZBAGISCI_TAAHHUTLERI = "BagisciTaahhutleri.aspx";
        public const string PAGE_TASINMAZBAGISCI_BAGISLARI = "BagisciBagislari.aspx";

        public const string PAGE_ENVANTERDENCIKANTASINMAZ_LIST = "EnvanterdenCikanTasinmazListesi.aspx";
        public const string PAGE_TASINMAZ_ENVANTERDEN_CIKARMA = "EnvanterdenCikarma.aspx";

        public const string PAGE_MULKIYETIOLMAYANTASINMAZ_GIRIS = "MulkiyetiOlmayanTasinmazGirisi.aspx";
        public const string PAGE_PAGE_MULKIYETIOLMAYANTASINMAZ_LIST = "MulkiyetiOlmayanTasinmazListesi.aspx";

        public const string PAGE_TASINMAZONARIM_LIST = "TasinmazOnarimListesi.aspx";
        public const string PAGE_TASINMAZONARIM_GIRIS = "TasinmazOnarim.aspx";
        public const string PAGE_TASINMAZSIGORTA_LIST = "TasinmazSigortaListesi.aspx";
        public const string PAGE_TASINMAZSIGORTA_GIRIS = "TasinmazSigortaGirisi.aspx";
        public const string PAGE_TASINMAZSIGORTA_EKLESIL = "SigortaEkleSil.aspx";
        public const string PAGE_KIRACI_GIRIS = "KiraciGirisi.aspx";
        public const string PAGE_KIRACI_LIST = "KiraciListesi.aspx";
        public const string PAGE_ODEMEPLANI = "OdemePlani.aspx";
        public const string PAGE_ODEME_GIRIS = "OdemeGirisi.aspx";
        public const string PAGE_ARAMAGORUSME_GIRIS = "AramaGorusmeGirisi.aspx";
        public const string PAGE_ARAMAGORUSME_LIST = "AramaGorusmeListesi.aspx";
        public const string PAGE_ODEMEPLANI_LIST = "OdemePlaniListesi.aspx";
        public const string PAGE_KIRASOZLESMESI = "KiraSozlesmesi.aspx";
        public const string PAGE_KIRASOZLESME_LIST = "KiraSozlesmeListesi.aspx";
        public const string PAGE_BITENKIRASOZLESMESI = "KiraSozlesmesi.aspx";
        public const string PAGE_BITENKIRASOZLESME_LIST = "BitenKiraSozlesmeListesi.aspx";
        public const string PAGE_KIRASOZLESME_TASINMAZ = "SozlesmeTasinmaz.aspx";
        public const string PAGE_KIRAKARTI = "KiraKarti.aspx";
        public const string PAGE_TASINMAZ_SORGU = "TasinmazSorgu.aspx";
        public const string PAGE_TASINMAZ_BAGIMSIZBOLUM = "BagimsizBolum.aspx";
        public const string PAGE_TASINMAZ_RESIMLER = "TasinmazResimleri.aspx";
        public const string PAGE_TASINMAZ_RESIMLER_BOLGE = "BolgeTasinmazResimleri.aspx";
        public const string PAGE_YASALFAIZ = "YasalFaiz.aspx";
        public const string PAGE_GECIKMEZAMMI = "GecikmeZammi.aspx";
        public const string PAGE_KIRACI_AYLIKODEME = "KiraciAylikOdeme.aspx";
        public const string PAGE_BORCLUKIRACIBYBOLGE = "BorcluKiracilarByBolge.aspx";
        public const string PAGE_BORCLUKIRACI_LIST = "BorcluKiracilar.aspx";
        public const string PAGE_MEVCUTKIRACI_LIST = "MevcutKiracilar.aspx";
        public const string PAGE_KIRA_BAKIYEDEVRI = "KiraBakiyeDevri.aspx";
        public const string PAGE_KIRAEKSTRE_LIST = "KiraBankaEkstreListesi.aspx";
        public const string PAGE_KIRAODEME_DOSYAYUKLEME = "KiraOdemeDosyasiYukleme.aspx";
        public const string PAGE_BORCLUKIRACITAKIPISLEMLERI = "BorcluKiraciIslemleri.aspx";
        public const string PAGE_BORCLUKIRACITAKIBI = "BorcluKiraciTakibiByBolge.aspx";
        //Vasiyetci
        public const string PAGE_VASIYETCI_GIRISI = "VasiyetciGirisi.aspx";
        public const string PAGE_VASIYETCI_LISTESI = "VasiyetciListesi.aspx";
        //Teminat
        public const string PAGE_TEMINAT_ISLEMLERI = "TeminatIslemleri.aspx";
        public const string PAGE_TEMINAT_LIST = "TeminatListesi.aspx";
        //MTS
        public const string PAGE_KISI_GIRIS = "KisiGirisi.aspx";
        public const string PAGE_KISI_KARTI = "KisiKarti.aspx";
        public const string PAGE_KISI_LIST = "KisiListesi.aspx";
        public const string PAGE_FAALIYET_GIRIS = "FaaliyetGirisi.aspx";
        public const string PAGE_FAALIYET_LIST = "FaaliyetListesi.aspx";
        public const string PAGE_ACIKTARIHLIFAALIYET_LIST = "AcikTarihliFaaliyetListesi.aspx";
        public const string PAGE_FAALIYET_TAKVIM = "FaaliyetViewer.aspx";
        public const string PAGE_FAALIYET_TAKVIM_RO = "FaaliyetROViewer.aspx";
        public const string PAGE_FAALIYET_TAKVIM_CUSTOM = "FaaliyetViewerCustom.aspx";
        public const string PAGE_FAALIYET_KARTI = "FaaliyetKarti.aspx";

        //FTK
        public const string PAGE_FTKISLEMLERI = "FtkIslemleri.aspx";
        public const string PAGE_FTK_LIST = "FTKListesi.aspx";
        public const string PAGE_FTKKISI_GIRISI = "FtkKisiGirisi.aspx";
        public const string PAGE_FTKKISI_LIST = "FtkKisiListesi.aspx";
        public const string PAGE_FTKFAHRIBASKAN_LIST = "FTKFahriBaskanListesi.aspx";
        public const string PAGE_BOLGELEREGORE_FTK_DAGILIMI = "BolgelereGoreFTKRaporu.aspx";
        public const string PAGE_FTKKURULU_OLMAYAN_ILILCE_LIST = "FTKKuruluOlmayanIlIlceListesi.aspx";
        public const string PAGE_FTK_YAZILARI = "FTKYazilari.aspx";

        //Toplanti Sabit Degerler
        public const string PAGE_TOPLANTI_GIRIS = "ToplantiGirisi.aspx";
        public const string PAGE_TOPLANTI_LIST = "ToplantiListesi.aspx";
        public const string PAGE_TOPLANTI_TAKVIM = "ToplantiViewer.aspx";
        public const string PAGE_TOPLANTI_PARAMETRE_GIRIS = "ToplantiParametreGirisi.aspx";
        public const string PAGE_TOPLANTI_KATILIMTUTANAGI = "ToplantiKatilimTutanagi.aspx";

        #endregion

        //Yetkililer
        public const string TBYS_YETKILI_BIRIM = "IEYS";
        public const string MTS_YETKILI_BIRIM = "GMOK";
        public const string NBYS_YETKILI_BIRIM = "BTHI";
        public const string IKYS_YETKILI_BIRIM = "IKYS";

        //TBYS Sabit degerler
        //Tasinmaz


        public const decimal YASAL_FAIZ_ORANI = 1.4M;
        
        public const string SIGORTA_YOK = "Yok";
        public const string SIGORTA_DASK = "DASK";
        public const string SIGORTA_DEPREM_IHTIYARI = "Deprem+İhtiyari";
        public const bool ALTBOLUM_VAR = true;
        public const bool ALTBOLUM_YOK = false;

        public const bool KAT_MULKIYETI_VAR = true;
        public const bool KAT_MULKIYETI_YOK = false;

        public const string TAPUTIPI_KATMULKIYETI = "Kat Mülkiyeti";
        public const string TAPUTIPI_KATIRTIFAKI = "Kat İrtifakı";
        public const string TAPUTIPI_YOK = "Yok";
        public const string TAPUTIPI_DIGER= "Diğer";

        public static string SERH = "Şerh";
        public static string BEYAN = "Beyan";
        public static string IRTIFAK = "İrtifak";
        // TBYS edinme nedenleri (ekrandaki sırayla)
        public const string EDINMESEKLI_BAGIS = "Bağış Alma";
        public const string EDINMESEKLI_TURK_KARA_KUVVETI_VAKFI = "KKK Güç.Vak.Devir";
        public const string EDINMESEKLI_TURK_HAVA_KUVVETI_VAKFI = "Hv.K.Güç.Vak.Devir";
        public const string EDINMESEKLI_TURK_DENIZ_KUVVETI_VAKFI = "Dz.K.Güç.Vak.Devir";
        public const string EDINMESEKLI_VASIYETIN_TENFIZI = "Vasiyetin Tenfizi";
        public const string EDINMESEKLI_MAHKEME_KARARI = "Mahkeme Kararıyla Edinme";
        public const string EDINMESEKLI_SATIN_ALMA_TUMU = "Satın Alma Tümü";
        public const string EDINMESEKLI_SATIN_ALMA_HISSE = "Satın Alma (Hisse Değişikliği)";
        public const string EDINMESEKLI_TASHIH_CINS_TASHIHI = "Tashih/Cins Tashihi";
        public const string EDINMESEKLI_IMAR_UYGULAMASI = "İmar Uygulaması";
        public const string EDINMESEKLI_KADASTRO_YENILEME = "Kadastro Yenileme";
        public const string EDINMESEKLI_TRAMPA_TAKAS = "Trampa/Takas";
        public const string EDINMESEKLI_IFRAZ = "İfraz";
        public const string EDINMESEKLI_TOPLULASTIRMA = "Toplulaştırma";
        public const string EDINMESEKLI_TEVHIT = "Tevhit";
        public const string EDINMESEKLI_KAMULASTIRMA_TUMU = "Kamulaştırma Tümü";
        public const string EDINMESEKLI_KAMULASTIRMA_KISMI = "Kamulaştırma Kısmi";
        public const string EDINMESEKLI_YENIDEN_INSA = "Yeniden İnşa";
        public const string EDINMESEKLI_KAT_IRTIFAKI_TESISI = "Kat İrtifakı Tesisi";
        public const string EDINMESEKLI_KATMULKIYETI = "Kat Mülkiyeti Tesisi";
        public const string EDINMESEKLI_KAT_MULKIYETI_TERKINI = "Kat Mülkiyeti Terkini";
        public const string EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI = "Mülkiyet Hisse Oranlarının Düzeltilmesi";
        public const string EDINMESEKLI_6306_SAYILI_KANUN_GEREGI_TEVHIT = "6306 Sayılı Kanun Gereği Tevhit İşlemi";
        public const string EDINMESEKLI_6306_KAT_MULKIYETI_TERKINI = "6306 sayılı Kanun Gereği Kat Mülkiyeti Terkini ve Beyanı";
        public const string EDINMESEKLI_3083_TOPLULASTIRMA = "3083 Sayılı Kanun Gereği Toplulaştırma";
        public const string EDINMESEKLI_YENILEMENIN_TESCILI_22A = "3402 S.Y.nın 22/A Md.Gereğince Yenilemenin Tescili";
        public const string EDINMESEKLI_KENTSEL_DONUSUM = "Kentsel Dönüşüm";
        public const string EDINMESEKLI_TASINMAZ_IADESI = "Taşınmaz İadesi";
        public const string EDINMESEKLI_TAPU_BILGISI_DEGISIKLIGI = "Tapu Bilgisi Değişikliği";
        public const string EDINMESEKLI_RESMI_YAZI_ILE_DUSUM = "Resmi Kurumdan Gelen Yazı ile Düşülmesi";
        public const string EDINMESEKLI_IZALEI_SUYU_ILE_SATIS = "İzale-i Şuyu ile Satış";
        public const string EDINMESEKLI_BEDELSIZ_DEVIR = "Bedelsiz Devir";
        public const string EDINMESEKLI_YOLA_TERK = "Yola Terk";
        public const string EDINMESEKLI_YESILALANA_TERK = "Yeşilalana Terk";
        public const string EDINMESEKLI_TAPUSU_OLMAYAN_TASINMAZ = "Tapusu Olmayan Taşınmaz";
        public const string EDINMESEKLI_YAPI_KAYIT_BELGESI = "Yapı Kayıt Belgesi Olan Taşınmaz";
        public const string EDINMESEKLI_ISTIMLAK = "İstimlak";
        public const string EDINMESEKLI_CINS_DEGISIKLIGI = "Cins Değişikliği";
        public const string EDINMESEKLI_INTIFA_FERAGAT = "İntifa Hakkından Feragat Edilmesi";
        public const string EDINMESEKLI_KAT_MULKIYETINE_GECIS = "Kat İrtifakından Kat Mülkiyetine Geçiş İşlemi";

        //Kira Sözlesme Ödeme plani
        public const string KIRA_ODMSEKLI_AYLIK = "Aylık";
        public const string KIRA_ODMSEKLI_YILLIK = "Yıllık";
        //KiraSozleme durumu
        public const string KIRASOZLESME_DURUMU_DEVAM = "Devam Ediyor";
        public const string KIRASOZLESME_DURUMU_YENILENDI = "Yenilendi";
        public const string KIRASOZLESME_DURUMU_BITTI = "Bitti";
        public const string KIRASOZLESME_DURUMU_TAKIP = "Takip Listesine Eklendi";
        public const string KIRASOZLESME_DURUMU_FESIH = "Feshedildi";
        public const string KIRASOZLESME_DURUMU_ILERITARIHLI = "İleri Tarihli";
        public const string KIRASOZLESME_DURUMU_TAKIPSONUCLANDI = "Takip Sonuçlandı";

        public const int KIRASOZLESME_AKTIF_INT = 1;
        public const string KIRASOZLESME_AKTIF = "Aktif Sözleşmesi Olan Kiracılar";
        public const bool KIRASOZLESME_AKTIFBOOL = true;

        public const int KIRASOZLESME_AKTIF_DEGIL_INT = 0;
        public const string KIRASOZLESME_AKTIF_DEGIL = "Eski Kiracılar";
        public const bool KIRASOZLESME_AKTIFDEGILBOOL = false;
        
        public const int KIRASOZLESME_AKTIF_HEPSI_INT = 2;
        public const string KIRASOZLESME_AKTIF_HEPSI = "Hepsi";

        // gecikme zammi
        public const string KIRASOZLESME_GECIKMEZAMMI_AYLIK = "Aylık";
        public const string KIRASOZLESME_GECIKMEZAMMI_GUNLUK = "Günlük";
        //KiraDurumu
        public static string KULLANIMDURUMU_KIRADA = "Kiralandı";
        public static string KULLANIMDURUMU_KDBOS = "Kirada Değil - Boş";
        //public static string KULLANIMDURUMU_KDBAGKUL = "Kirada Değil - Bağışçı Kullanıyor";
        public static string KULLANIMDURUMU_KDCM = "Kirada Değil - Çıplak Mülkiyet";
        public static string KULLANIMDURUMU_KDTAAH = "Kirada Değil - Taahhütname Verilen";
        public static string KULLANIMDURUMU_KDCOKHIS = "Kirada Değil - Hisseli";
        public static string KULLANIMDURUMU_KDHUKSOR = "Kirada Değil - Hukuki Sorun";
        //public static string KULLANIMDURUMU_KDKIRAC = "Kirada Değil - Kiracı";
        public static string KULLANIMDURUMU_KDVAKKUL = "Kirada Değil - Vakıf Kullanımında";
        public static string KULLANIMDURUMU_KDKIRAKABYOK = "Kirada Değil - Kiralanma Talebi Olmayan";
        public static string KULLANIMDURUMU_YENIDENINSA = "Kirada Değil - Yeniden İnşa";
        //public static string KULLANIMDURUMU_RISKLIYAPI_KENTSELDONUSUM = "Kirada Değil - Riskli Yapi-Kentsel Dönüsüm";
        //public static string KULLANIMDURUMU_KATKARSILIGI_YENIYAPI = "Kirada Değil - Kat Karsiligi-Yeni Yapi Insasi";
        //public static string KULLANIMDURUMU_DIGER = "Kirada Değil - Metruk-Tahditli vb.";
        //KirayaUygunluk
        public static string KIRADURUMU_KIRAYAUYGUN = "Kiraya Uygun";
        public static string KIRADURUMU_KIRAYAUYGUNDEGIL = "Kiraya Uygun Değil";
        //MulkiyetSekli
        public static string MULKIYETSEKLI_TM = "TM";
        public static string MULKIYETSEKLI_CM = "ÇM";
        public static string MULKIYETSEKLI_HEPSI = string.Empty;
        //KullanimSekli
        public const string KULLANIMSEKLI_ISHANI = "İşhani";
        public const string KULLANIMSEKLI_APT = "Apt.";
        public const string KULLANIMSEKLI_ARSA = "Arsa";
        public const string KULLANIMSEKLI_BAZISTASYONU = "Bis";
        public const string KULLANIMSEKLI_ISYERI = "İşyeri";
        public const string KULLANIMSEKLI_MEV = "M.Ev";
        public const string KULLANIMSEKLI_MESKEN = "Mesken";
        public const string KULLANIMSEKLI_TARLA = "Tarla";
        public const string KULLANIMSEKLI_TESIS = "Tesis";

        //KiralamaAmaci
        public const string KIRALAMAAMACI_ARSA = "Arsa";
        public const string KIRALAMAAMACI_BAZISTASYONU = "Bis";
        public const string KIRALAMAAMACI_ISYERI = "İşyeri";
        public const string KIRALAMAAMACI_MESKEN = "Mesken";
        public const string KIRALAMAAMACI_TARLA = "Tarla";
        public const string KIRALAMAAMACI_TESIS = "Tesis";

        // TBYS çıkış sebepleri. İki listede aynı yazılan adlar tek yerde tanımlanır.
        public const string ENVANTERDEN_CIKARMA_INTIFA_HT = "İntifa hakkı terkini";
        public const string ENVANTERDEN_CIKARMA_MAHKEME_KARARI = "Mahkeme kararıyla elden çıkarma";
        public const string ENVANTERDEN_CIKARMA_SATIS_TUMU = "Satış Tümü";
        public const string ENVANTERDEN_CIKARMA_HISSE_SATISI = "Hisse Satışı";
        public const string ENVANTERDEN_CIKARMA_TASHIH_CINS_TASHIHI = EDINMESEKLI_TASHIH_CINS_TASHIHI;
        public const string ENVANTERDEN_CIKARMA_IMAR_UYGULAMASI = EDINMESEKLI_IMAR_UYGULAMASI;
        public const string ENVANTERDEN_CIKARMA_KADASTRO_YENILEME = EDINMESEKLI_KADASTRO_YENILEME;
        public const string ENVANTERDEN_CIKARMA_TRAMPA_TAKAS = EDINMESEKLI_TRAMPA_TAKAS;
        public const string ENVANTERDEN_CIKARMA_IFRAZ = EDINMESEKLI_IFRAZ;
        public const string ENVANTERDEN_CIKARMA_TOPLULASTIRMA = EDINMESEKLI_TOPLULASTIRMA;
        public const string ENVANTERDEN_CIKARMA_TEVHIT = EDINMESEKLI_TEVHIT;
        public const string ENVANTERDEN_CIKARMA_KAMULASTIRMA_TUMU = EDINMESEKLI_KAMULASTIRMA_TUMU;
        public const string ENVANTERDEN_CIKARMA_KISMI_KAMULASTIRMA = EDINMESEKLI_KAMULASTIRMA_KISMI;
        public const string ENVANTERDEN_CIKARMA_YENIDEN_INSA = EDINMESEKLI_YENIDEN_INSA;
        public const string ENVANTERDEN_CIKARMA_KAT_IRTIFAKI_TESISI = EDINMESEKLI_KAT_IRTIFAKI_TESISI;
        public const string ENVANTERDEN_CIKARMA_KATMULKIYETI = EDINMESEKLI_KATMULKIYETI;
        public const string ENVANTERDEN_CIKARMA_KAT_MULKIYETI_TERKINI = EDINMESEKLI_KAT_MULKIYETI_TERKINI;
        public const string ENVANTERDEN_CIKARMA_MULKIYET_HISSE_ORANI_DUZELTMESI = EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI;
        public const string ENVANTERDEN_CIKARMA_6306_TEVHIT = EDINMESEKLI_6306_SAYILI_KANUN_GEREGI_TEVHIT;
        public const string ENVANTERDEN_CIKARMA_6306_KAT_MULKIYETI_TERKINI = EDINMESEKLI_6306_KAT_MULKIYETI_TERKINI;
        public const string ENVANTERDEN_CIKARMA_3083_TOPLULASTIRMA = EDINMESEKLI_3083_TOPLULASTIRMA;
        public const string ENVANTERDEN_CIKARMA_YENILEMENIN_TESCILI_22A = EDINMESEKLI_YENILEMENIN_TESCILI_22A;
        public const string ENVANTERDEN_CIKARMA_KENTSEL_DONUSUM = EDINMESEKLI_KENTSEL_DONUSUM;
        public const string ENVANTERDEN_CIKARMA_TASINMAZ_IADESI = EDINMESEKLI_TASINMAZ_IADESI;
        public const string ENVANTERDEN_CIKARMA_TAPU_BILGISI_DEGISIKLIGI = EDINMESEKLI_TAPU_BILGISI_DEGISIKLIGI;
        public const string ENVANTERDEN_CIKARMA_RESMI_YAZI_ILE_DUSUM = EDINMESEKLI_RESMI_YAZI_ILE_DUSUM;
        public const string ENVANTERDEN_CIKARMA_IZALEI_SUYU_ILE_SATIS = EDINMESEKLI_IZALEI_SUYU_ILE_SATIS;
        public const string ENVANTERDEN_CIKARMA_BEDELSIZ_DEVIR = EDINMESEKLI_BEDELSIZ_DEVIR;
        public const string ENVANTERDEN_CIKARMA_YOLA_TERK = EDINMESEKLI_YOLA_TERK;
        public const string ENVANTERDEN_CIKARMA_YESILALANA_TERK = EDINMESEKLI_YESILALANA_TERK;
        public const string ENVANTERDEN_CIKARMA_TAPUSU_OLMAYAN_TASINMAZ = EDINMESEKLI_TAPUSU_OLMAYAN_TASINMAZ;
        public const string ENVANTERDEN_CIKARMA_YAPI_KAYIT_BELGESI = EDINMESEKLI_YAPI_KAYIT_BELGESI;
        public const string ENVANTERDEN_CIKARMA_ISTIMLAK = EDINMESEKLI_ISTIMLAK;
        public const string ENVANTERDEN_CIKARMA_CINS_DEGISIKLIGI = EDINMESEKLI_CINS_DEGISIKLIGI;
        public const string ENVANTERDEN_CIKARMA_INTIFA_FERAGAT = EDINMESEKLI_INTIFA_FERAGAT;
        public const string ENVANTERDEN_CIKARMA_KAT_MULKIYETINE_GECIS = EDINMESEKLI_KAT_MULKIYETINE_GECIS;

        public static int TASINMAZ_ENVANTERDE = 1;
        public static int TASINMAZ_ENVANTERDEN_CIKTI = 0;
        public static int MULKIYETTE_OLMAYAN_TASINMAZ = 2;


        public static bool ENVANTERDE = true;
        public static bool ENVANTERDEN_CIKTI = false;

        public static string BAGISCI_SAG = "Sağ";
        public static string BAGISCI_VEFAT = "Vefat";
        public static string BAGISCI_BILINMIYOR = "Bilinmiyor";
        public static string BAGISCI_MULGA = "Mülga";
        public static string BAGISCI_KURULUS = "Kuruluş";
        public static string BAGISCI_TASFIYE = "Tasfiye";
        public static string BAGISCI_LAGV = "Lağv";
        
        public static string BAGIS_SORGU_BASTAR = "01.01.2005";
        

        public static string BAGISCI_SAG_INT = "1";
        public static string BAGISCI_VEFAT_INT = "2";
        public static string BAGISCI_BILINMIYOR_INT = "3";
        public static string BAGISCI_MULGA_INT = "4";
        public static string BAGISCI_KURULUS_INT = "5";
        public static string BAGISCI_TASFIYE_INT = "6";
        public static string BAGISCI_LAGV_INT = "7";

        //Onarim
        public const string HARCAMAUSULU_PIYASADANALIM = "Piyasadan Alım";
        public const string HARCAMAUSULU_YONETIMEKATILMA = "Yönetime Katılma";
        //Bolgeler
        public const string BOLGE_ANKARA = "Ankara";
        public const string BOLGE_ISTANBUL = "İstanbul";
        public const string BOLGE_IZMIR = "İzmir";
        public const string BOLGE_MERSIN = "Mersin";
        public const string BOLGE_ERZURUM = "Erzurum";
        public const string BOLGE_YURTDISI = "Yurtdışı";
        public const string BOLGE_HEPSI = "Hepsi";
        public const string BOLGE_GENELMUDURLUK = "Genel Md.lük";
        public const string BOLGE_TEMSILCILIGI = "Bölge Temsilciliği";

        public const int BOLGE_HEPSI_INT = 0;
        public const int BOLGE_ANKARA_INT = 1;
        public const int BOLGE_ISTANBUL_INT = 2;
        public const int BOLGE_IZMIR_INT = 3;
        public const int BOLGE_MERSIN_INT = 4;
        public const int BOLGE_YURTDISI_INT = 5;
        public const int BOLGE_ERZURUM_INT = 6;
        public const int BOLGE_GENELMUDURLUK_INT = 8;

        
        //Vasiyet Durumu
        public static string VASIYETIN_DURUMU_GECERLI = "Geçerli";
        public static string VASIYETIN_DURUMU_GERCEKLESTI = "Gerçekleşti";
        public static string VASIYETIN_DURUMU_IPTAL = "İptal";
        public static string VASIYETIN_DURUMU_RUCU = "Rücu";
        public static string VASIYETIN_DURUMU_HUKUKI = "Hukuki İşlem";
        public static string VASIYETIN_DURUMU_BILGIEKSIK = "Bilgi Eksikliği";
        public static string VASIYETIN_DURUMU_SAGLIGINDABAGIS = "Vasiyetçi Sağlığında Taşınmazları Vakfa Bağışlamış";
        public static string VASIYETIN_DURUMU_MAHKEMEKARARI = "Mahkeme Kararı ile İptal";
        public static string VASIYETIN_DURUMU_MALVARLIGIYOK = "Mal Varlığı Kalmamış";
        public static string VASIYETIN_DURUMU_MALVARLIGIVAKFAGECTI = "Mal Varlığı Vakfa Geçti";

        //Vasiyet Konusu
        public static string VASIYETIN_KONUSU_TUM_TASINMAZLAR = "Tüm Taşınmazlar";
        public static string VASIYETIN_KONUSU_TUM_MENKULVARLIKLAR = "Tüm Menkul Varlıklar";
        public static string VASIYETIN_KONUSU_TASINMAZ = "Taşınmaz";
        public static string VASIYETIN_KONUSU_MENKULBAGISLAR = "Menkul Bağışlar";
        public static string VASIYETIN_KONUSU_EVESYASI = "Ev Eşyası";
        public static string VASIYETIN_KONUSU_KAPALIVASIYET = "Kapalı Vasiyet";
        public static string VASIYETIN_KONUSU_BILGIEKSIK = "Bilgi Eksikliği";
        public static string VASIYETIN_KONUSU_DIGER = "Diğer Bağışlar";

        public const string TEMINAT_ODEMESI = "Teminat Ödemesi";
        public const string TEMINAT_GECICITEMINATODEMESI = " Geçici Teminat Ödemesi";
        public const string TEMINAT_KIRACIYAIADE = "Kiracıya İade";
        public const string TEMINAT_KIRAYAMAHSUP = "Kiraya Mahsup";
        public const string TEMINAT_HASARAMAHSUP = "Hasara Mahsup";
        public const string TEMINAT_AIDATAMAHSUP = "Aidata Mahsup";
        public const string TEMINAT_VAKFABAGIS = "Vakfa Bağış";
        public const string TEMINAT_MUHASEBEDENAKTARILACAK = "Muhasebeden Aktarılacak Tutar";
        //Odeme Sebebi
        public const string ODEMESEBEBI_KIRA = "Kira";
        public const string ODEMESEBEBI_KESINTEMINAT = "Kesin Teminat";
        public const string ODEMESEBEBI_GECICITEMINAT = "Geçici Teminat";
        public const string ODEMESEBEBI_AIDAT = "Aidat";
        public const string ODEMESEBEBI_SIGORTA = "Sigorta";
        public const string ODEMESEBEBI_AVUKATLIKUCRETI = "Avukatlık Ücreti";
        public const string ODEMESEBEBI_YARGILAMAUCRETI = "Yargılama Ücreti";
        public const string ODEMESEBEBI_AVANSIADESI = "Avans İade";
        public const string ODEMESEBEBI_SATIS = "Satış";
        public const string ODEMESEBEBI_KIRA_TEMINAT = "Kira/Teminat";
        public const string ODEMESEBEBI_BATCH_YATAN = "Batch Yatan";
        public const string ODEMESEBEBI_BATCH_KOMISYONU = "Batch Komisyonu";
        public const string ODEMESEBEBI_OTOMATIK_SUPURME = "Otomatik Süpürme İşlemleri Virman";
        public const string ODEMESEBEBI_VALOR_CEK_YATIR = "Valor İşlemi İçin Para Çek ve Yatır";
        public const string ODEMESEBEBI_YATIRIM_FONU_SATIS = "Yatırım Fonu Satış";
        
        
        public const string ODEMESEBEBI_DIGER = "Diğer";
        public const string ODEME_SEBEBI_DEFAULT = ODEMESEBEBI_DIGER;        
        
        public const int ODEMESEBEBI_KIRA_INT = 1;
        public const int ODEMESEBEBI_KESINTEMINAT_INT = 2;
        public const int ODEMESEBEBI_GECICITEMINAT_INT = 3;
        public const int ODEMESEBEBI_AIDAT_INT = 4;
        public const int ODEMESEBEBI_SIGORTA_INT = 5;
        public const int ODEMESEBEBI_AVUKATLIKUCRETI_INT = 6;
        public const int ODEMESEBEBI_YARGILAMAUCRETI_INT = 7;
        public const int ODEMESEBEBI_AVANSIADESI_INT = 8;
        public const int ODEMESEBEBI_SATIS_INT = 9;
        public const int ODEMESEBEBI_KIRA_TEMINAT_INT = 10;

        public const int ODEMESEBEBI_BATCH_YATAN_INT = 11;
        public const int ODEMESEBEBI_BATCH_KOMISYONU_INT = 12;
        public const int ODEMESEBEBI_OTOMATIK_SUPURME_INT = 13;
        public const int ODEMESEBEBI_VALOR_CEK_YATIR_INT = 14;
        public const int ODEMESEBEBI_YATIRIM_FONU_SATIS_INT = 15;

        public const int ODEMESEBEBI_DIGER_INT = 99;
        public const int ODEME_SEBEBI_DEFAULT_INT = ODEMESEBEBI_DIGER_INT;
        //Teminat Cinsi
        public const string TEMINATCINSI_NAKIT_TL = "TL";
        public const string TEMINATCINSI_NAKIT_USD = "USD";
        public const string TEMINATCINSI_NAKIT_EURO = "Euro";
        public const string TEMINATCINSI_BANKATEMINATMEKTUBU = "Banka Teminat Mektubu";
        public const string TEMINATCINSI_IPOTEK = "İpotek";

        #region Bankalar
        //Bos
        public const string BANKA_BOS = "";
        public const string BANKA_BOS_INT = "8";
        //Akbank
        public const string BANKA_AKBANK = "Akbank";
        public const string BANKA_AKBANKEKSTRE = "Akbank (Ekstre)";

        public const int BANKA_AKBANKEKSTRE_ILKKACSATIRHARIC = 8;
        public const int BANKA_AKBANKEKSTRE_SONKACSATIRHARIC = 4;
        public const string IMAGE_PATH_AKBANK = "/" + IMAGE_PATH + "/akbank.png";
        public const string IMAGE_PATH_AKBANKOK = "/" + IMAGE_PATH + "/akbankok.png";
        public const string IMAGE_PATH_AKBANKNOTOK = "/" + IMAGE_PATH + "/akbanknotok.png";
        //Albaraka 
        public const string BANKA_ALBARAKA = "Albaraka";
        public const int BANKA_ALBARAKA_ILKKACSATIRHARIC = 7;
        public const int BANKA_ALBARAKA_SONKACSATIRHARIC = 0;

        //Finansbank
        public const string BANKA_FINANSBANK = "Finansbank";
        public const string BANKA_FINANSBANKEKSTRE = "Finansbank (Ekstre)";

        public const int BANKA_FINANSBANKEKSTRE_ILKKACSATIRHARIC = 12;
        public const int BANKA_FINANSBANKEKSTRE_SONKACSATIRHARIC = 4;
        public const string IMAGE_PATH_FINANSBANK = "/" + IMAGE_PATH + "/finansbank.png";
        //Garanti
        public const string BANKA_GARANTI = "Garanti Bankası";
        public const string BANKA_GARANTIEKSTRE = "Garanti Bankası (Ekstre)";

        public const int BANKA_GARANTIEKSTRE_ILKKACSATIRHARIC = 15;
        public const int BANKA_GARANTIEKSTRE_SONKACSATIRHARIC = 0;
        public const string IMAGE_PATH_GARANTI = "/" + IMAGE_PATH + "/garanti.png";

        //Halkbank
        public const string BANKA_HALKBANK = "HalkBank";
        public const string IMAGE_PATH_HALKBANK = "/" + IMAGE_PATH + "/halkbank.png";
        public const string BANKA_HALKBANK2 = "HalkBank2";
        public const string BANKA_BANKA_HALKBANK2_BASLIKILKHUCRE = "İşlem Tarihi";
        public const int BANKA_HALKBANK2_ILKKACSATIRHARIC = 24;
        public const int BANKA_HALKBANK2_SONKACSATIRHARIC = 2;

        //Isbank
        public const string BANKA_ISBANK = "İş Bankası";
        public const string BANKA_ISBANKEKSTRE = "İş Bankası (Ekstre)";
        public const string BANKA_ISBANKEKSTRE_BASLIKILKHUCRE = "Tarih/Saat";
        public const int BANKA_ISBANKEKSTRE_ILKKACSATIRHARIC = 15;
        public const int BANKA_ISBANKEKSTRE_SONKACSATIRHARIC = 7;
        public const string IMAGE_PATH_ISBANK = "/" + IMAGE_PATH + "/isbank.png";
        //YKB
        public const string BANKA_YKBEKSTRE = "Yapı Kredi Bankası (Ekstre)";
        public const string BANKA_YKBEKSTRE_KISA = "YKB (Ekstre)";
        public const int BANKA_YKBEKSTRE_ILKKACSATIRHARIC = 11;
        public const int BANKA_YKBEKSTRE_SONKACSATIRHARIC = 0;
        //Vakifbank
        public const string BANKA_VAKIF = "VakıfBank";
        public const string BANKA_VAKIF_BASLIKILKHUCRE = "HESAP NO";
        public const int BANKA_VAKIF_ILKKACSATIRHARIC = 6;
        public const int BANKA_VAKIF_SONKACSATIRHARIC = 4;
        public const string IMAGE_PATH_VAKIF = "/" + IMAGE_PATH + "/vakifbank.png";
        //public const string BANKA_VAKIFGUNLUK = "VakıfBank (Günlük)";

        public const string BANKA_VAKIF2 = "VakıfBank2";
        public const string BANKA_VAKIF2_BASLIKILKHUCRE = "HESAP NO";
        public const int BANKA_VAKIF2_ILKKACSATIRHARIC = 5;
        public const int BANKA_VAKIF2_SONKACSATIRHARIC = 4;
        public const string IMAGE_PATH_VAKIF2 = "/" + IMAGE_PATH + "/vakifbank.png";
        //SMS Vakif
        public const string BANKA_SMSVAKIF = "SMS Vakıfbank";
        public const string BANKA_SMSVAKIF_BASLIKILKHUCRE = "HESAP NO";
        public const int BANKA_SMSVAKIF_ILKKACSATIRHARIC = 5;
        public const int BANKA_SMSVAKIF_SONKACSATIRHARIC = 4;
        public const string IMAGE_PATH_BANKA_SMSVAKIF = "/" + IMAGE_PATH + "/vakifbank.png";
        //Ziraat
        public const string BANKA_ZIRAAT = "Ziraat Bankası";
        public const string IMAGE_PATH_ZIRAAT = "/" + IMAGE_PATH + "/ziraat.png";
        public const string BANKA_ZIRAATMT940 = "Ziraat Bankası (MT940)";
        public const string BANKA_ZIRAATEKSTRE = "Ziraat Bankası (Ekstre)";
        public const string BANKA_ZIRAATEKSTRE_BASLIKILKHUCRE = "Tarih";
        public const int BANKA_ZIRAAT_ILKKACSATIRHARIC = 6;
        public const int BANKA_ZIRAAT_SONKACSATIRHARIC = 4;
        public const int BANKA_ZIRAATEKSTRE_ILKKACSATIRHARIC = 12;
        public const int BANKA_ZIRAATEKSTRE_SONKACSATIRHARIC = 8;
        //Kiosk
        public const string BANKA_KIOSK = "Kiosk";
        public const string BANKA_KIOSK_BASLIKILKHUCRE = "HESAP NO";
        //Kart ile
        public const string BANKA_KARTILEBAGIS = "Kart ile Bağış";
        public const int BANKA_KARTILE_ILKKACSATIRHARIC = 0;//hastitle true o yüzden 0
        public const int BANKA_KARTILE_SONKACSATIRHARIC = 0;
        //EDevlet
        public const string BANKA_EDEVLETBAGIS = "EDevlet ile Bağış";
        public const int BANKA_EDEVLETBAGIS_INT = 22;
        public const int BANKA_EDEVLET_ILKKACSATIRHARIC = 0;//hastitle true o yüzden 0
        public const int BANKA_EDEVLET_SONKACSATIRHARIC = 0;
        //Düzenli bagis
        public const int DUZENLIBAGISCI_ILKKACSATIRHARIC = 0;//hastitle true o yüzden 0
        public const int DUZENLIBAGISCI_SONKACSATIRHARIC = 0;
        //Teb
        public const string BANKA_TEB = "TEB";

        //Şekerbank
        public const string BANKA_SEKER = "ŞekerBank";

        //Vakıf Katılım
        public const string BANKA_VAKIF_KATILIM = "Vakıf Katılım";
        public const string BANKA_VAKIF_KATILIM_BASLIKILKHUCRE = "Tarih";
        public const int BANKA_VAKIFKATILIM_ILKKACSATIRHARIC = 4;
        public const int BANKA_VAKIFKATILIM_SONKACSATIRHARIC = 0;

        //Ziraat Katılım
        public const string BANKA_ZIRAAT_KATILIM = "Ziraat Katılım";
        public const string BANKA_ZIRAAT_KATILIM_BASLIKILKHUCRE = "Tarih";
        public const int BANKA_ZIRAATKATILIM_ILKKACSATIRHARIC = 20; //Ziraat Katılım bankası ekstre formatında ilk 20 satırda işlem bilgisi bulunmamakta, bu nedenle 20 olarak belirlenmiştir.
        public const int BANKA_ZIRAATKATILIM_SONKACSATIRHARIC = 0;
        //SMS Operatörleri
        public const string SMS_TURKCELL = "Turkcell";
        public const string SMS_VODAFONE = "Vodafone";
        public const string SMS_TURKTELEKOM = "TurkTelekom";



        #endregion 
        //armagan durumu
        public const string DURUM_BOS = "";
        public const string DURUM_GONDERILMEDI = "Gönderilmedi";
        public const string DURUM_GONDERILDI = "Gönderildi";
        //public const string DURUM_IADE = "Iade Edildi";
        public const string DURUM_BELGE_ISTEMIYOR = "Belge İstemiyor";
        public const string DURUM_LIMIT_ALTI = "Limit Altı";
        public const string DURUM_ILETISIM_YOK = "İletişim Bilgisi Yok";
        public const string DURUM_ULASILAMADI = "Ulaşılamadı";
        public const string DURUM_ERTELENDI = "Ertelendi";
        public const string DURUM_KONTROLEDILDI = "Kontrol Edildi";
        public const string DURUM_ERKENGONDERILDI = "Erken Gönderildi";
        public const string DURUM_DAHAONCEIADE = "Belgesi İade Edildi";
        public const string DURUM_PARAIADE = "Parası İade Edildi";
        public const string DURUM_AFETNEDENIYLE_GONDERILMEDI = "Afet Nedeniyle Gönderilmedi";
        public const string DURUM_EDEVLETTENBELGEGONDERILDI = "E-Devletten Belge Gönderildi";
        public const string DURUM_BELGEOLUSTURULMADI = "Belge Oluşturulmadı";

        //Armaganlar
        public const int ARMAGAN_ALTINID = 4;
        public const int ARMAGAN_GUMUSID = 3;
        public const int ARMAGAN_BRONZID = 2;
        public const int ARMAGAN_TESEKKURID = 1;
        public const int ARMAGAN_YOKID = 5;
        public const int ARMAGAN_SUKRANBELGESIID = 6;
        public const int ARMAGAN_TESEKKURMEKTUBUID = 7;
        public const int ARMAGAN_SILTID = 8;
        public const int ARMAGAN_DUZENLIBAGISCIBELGESIID = 9;
        public const int DUZENLIBAGISBASLANGICYILI = 2023;

        public const string ARMAGAN_ALTIN = "Altın";
        public const string ARMAGAN_GUMUS = "Gümüş";
        public const string ARMAGAN_BRONZ = "Bronz";

        //Armagan Periyodu
        public const string ARMAGANPERIODU_AYLIK = "Aylık";
        public const string ARMAGANPERIODU_15GUNDEBIR = "15 Günde bir";
        public const string ARMAGANPERIODU_10GUNDEBIR = "10 Günde bir";

        //Doviz cinsi
        public const string DOVIZ_TL = "TL";
        public const string DOVIZ_ESKITL = "ETL";
        public const string DOVIZ_EURO = "Euro";
        public const string DOVIZ_USD = "USD";
        public const string DOVIZ_GBP = "GBP";

        public const string BAGIS_BIRLESTIRME = "Bağış Birleştirme";
        //Yönerge Parametre
        public const string PARAM_NBYSYONERGE = "NBYS Yönergeleri";
        public const string PARAM_FTKYONERGE = "FTK Yönergeleri";
        public const string PARAM_IKYSYONERGE = "IKYS Yönergeleri";

        public const string PARAM_YETKI_FTK = "FTK";
        public const string PARAM_YETKI_ADMIN = "Admin";

        public const string PARAM_FTKYAZI = "FTK Yazı Parametreleri";

        public const string PARAM_FTKYAZI_IRTIBAT = "İrtibat";
        public const string PARAM_FTKYAZI_IMZAADSOYAD = "İmza (Adı Soyadı)";
        public const string PARAM_FTKYAZI_IMZAUNVAN = "İmza (Ünvan)";
        public const string PARAM_FTKYAZI_IMZAMAKAM = "İmza (Makam)";
        //TBYS
        public const string PARAM_TASINMAZ_TASINMAZFOTO = "TasinmazFoto";
        public const string PARAM_TASINMAZ_TASINMAZFOTO1 = "TasinmazFoto1";
        public const string PARAM_TASINMAZ_TASINMAZFOTO2 = "TasinmazFoto2";
        public const string PARAM_TASINMAZ_TASINMAZFOTO3 = "TasinmazFoto3";
        public const string PARAM_TASINMAZ_TASINMAZFOTO4 = "TasinmazFoto4";
        public const string PARAM_TASINMAZ_TAHKIKATFOTO = "TahkikatFoto";
        public const string PARAM_TASINMAZ_KROKIFOTO = "KrokiFoto";
        public const string PARAM_TASINMAZ_TAPUFOTO = "TapuFoto";
        //SSRS raporlari
        public const string RAPOR_SUNUCU_SAYFASI = "/BeratBelgesiViewer.aspx";
        public const string RAPOR_BERATBELGESI_URL = "/Reports/BeratBelgesi.rdl";
        public const string RAPOR_BERATBOLGE_URL = "/Reports/BeratBelgesiByBolge.rdl";
        public const string RAPOR_TASINMAZARMAGANBELGESI_URL = "/TasinmazBeratBelgesiViewer.aspx";
        public const string RAPOR_ETIKET_URL = "/Reports/ArmaganEtiket.rdl";
        public const string RAPOR_ETIKETBYBOLGE_URL = "/Reports/EtiketByBolge.rdl";
        public const string RAPOR_TESEKKURBELGESI_URL = "/Reports/TesekkurBelgesi_v4.rdl";
        public const string RAPOR_NAKITBAGISCI = "/Reports/NakitBagisciListesi.rdl";
        public const string RAPOR_ARMAGANLISTESI = "/Reports/ArmaganListesi.rdl";


        //IKYS
        public const string RAPOR_IZINBELGESI_URL = "/KullaniciUygulamalari/Sayfalar/UcretlIzinBelgesiViewer.aspx";//"/RaporlarTest/Raporlar/UcretliIzinBelgesi.rdl";
        public const string RAPOR_UCRETLIIZINBELGESI_URL = "UcretlIzinBelgesiViewer.aspx";
        public const string RAPOR_MAZERETIZINBELGESI_URL = "/KullaniciUygulamalari/Sayfalar/MazeretIzinBelgesiViewer.aspx"; //d"/RaporlarTest/Raporlar/MazeretIzinBelgesi.rdl";
        public const string RAPOR_IZINBELGESI = "UcretlIzinBelgesiViewer.aspx";//"/RaporlarTest/Raporlar/UcretliIzinBelgesi.rdl";
        public const string RAPOR_MAZERETIZINBELGESI = "MazeretIzinBelgesiViewer.aspx"; //d"/RaporlarTest/Raporlar/MazeretIzinBelgesi.rdl";
        public const string RAPOR_MAZERETEMAHSUPDILEKCE = "/KullaniciUygulamalari/Sayfalar/MazereteMahsupDilekceViewer.aspx";
        public const string RAPOR_UCRETLIMAHSUPDILEKCE = "/KullaniciUygulamalari/Sayfalar/UcretliMahsupDilekceViewer.aspx";
        public const string RAPOR_GOREVONAYBELGESI_URL = "GorevOnayBelgesiViewer.aspx";
        public const string RAPOR_GOREVONAYTOPLUBELGESI_URL = "GorevOnayBelgesiTopluViewer.aspx";
        public const string RAPOR_SEHIRICIGOREVFORMU_URL = "SehirIciGorevFormuViewer.aspx";
        public const string RAPOR_UCRETLIIZINIPTALDILEKCE = "UcretliIzinIptalDilekceViewer.aspx";
        public const string RAPOR_UCRETLIIZINDEGISIKLIKDILEKCE = "UcretliIzinDegisiklikDilekceViewer.aspx";
        //IL ILÇE vs Default Values
        public const int DEFAULT_ILID = 6;
        public const string DEFAULT_ILADI = "Ankara";
        public const int IL_HEPSI = 0;
        public const int IL_BOS = 0;
        public const int ILCE_BOS = 0;
        public const string VALILIK = "Valilik";
        public const int VALILIK_INT = -1;
        public const string SADECE_ILCELER = "İlçeler";
        public const int SADECE_ILCELER_INT = -2;
        public const string ILCE_MERKEZ = "Merkez";
        public const int ILCE_MERKEZ_INT = 0;

        public const string FTK_GRUPLAMA_YOK = "Tam Liste Göster";
        public const int FTK_GRUPLAMA_YOK_INT = 0;
        public const string FTK_GRUPLAMA_ILLERE_GORE = "İl ve ilçeye Göre Grupla";
        public const int FTK_GRUPLAMA_IL_ILCEYE_GORE_INT = 1;

        //Mesaj
        public const string MESAJ_HATA = "alert-danger";
        public const string MESAJ_BASARILI = "alert-success";
        public const string MESAJ_BILGI = "alert-info";

        public const string NAKITBAGISCI_BILINMEYEN = "BİLİNMEYEN";

        //personel
        public static string PER_YAKINLIKDERECESI_ES = "Eş";
        public const int PER_YAKINLIKDERECESI_ES_INT = 1;
        public static string PER_YAKINLIKDERECESI_COCUK = "Çocuk";
        public const int PER_YAKINLIKDERECESI_COCUK_INT = 2;
        public static string PER_EVLI = "Evli";
        public static string PER_BEKAR = "Bekar";
        public static int PER_IZINTALEBI_ISLEMBEKLIYOR = 0;
        public static int PER_IZINTALEBI_KONTROLEDILDI_INT = 1;
        public static int PER_IZINTALEBI_KAYITLARAISLENDI_INT = 2;
        public static string PER_IZINTALEBI_KAYITLARAISLENDI = "Kayıtlara İşlendi";
        public static string PER_IZINTALEBI_KONTROLEDILDI = "Kontrol Edildi";
        public static int PER_IZINTALEBI_DILEKCEBEKLIYOR = 5;
        public static int PER_IZINTALEBI_REDDEDILDI = 3;
        public static int PER_IZINTALEBI_IPTALEDILDI = 4;
        public static string PER_CINSIYET_ERKEK = "Erkek";
        public static string PER_CINSIYET_KADIN = "Kadın";
        public static string PER_ASKERSIVIL = "(E)Asker/Sivil";
        public static string PER_ASKER = "(E)Asker";
        public static int PER_ASKER_INT = 1;
        public static string PER_SIVIL = "Sivil";
        public static int PER_SIVIL_INT = 0;
        public static int PER_CALISIYOR_INT = 1;
        public static string PER_CALISIYOR = "Çalışıyor";
        public static int PER_AYRILDI_INT = 0;
        public static string PER_AYRILDI = "Ayrıldı";
        public static string PER_SUBE = "Personel ve İdari İşler Direktörlüğü";
        public static int PER_SUBE_INT = 5;

        public static string UNVAN_UZMAN = "Uzman";
        public static string UNVAN_KIDEMLIUZMAN = "Kıdemli Uzman";
        public static string UNVAN_BASUZMAN = "Başuzman";
        public static string UNVAN_DIREKTOR = "Direktör";
        public static int GOREV_IKUZMANI = 124;

        public static int BULUNMAMASEBEBI_RAPORLU_INT = 1;// "Raporlu";
        public static int BULUNMAMASEBEBI_HASTANE_INT = 2;//"Hastane";
        public static int BULUNMAMASEBEBI_GOREVLI_INT = 3;//"Görevli";
        public static string BULUNMAMASEBEBI_GOREVLI_UZAKTANCALISMA = "Uzaktan Çalışma";

        //izin süreleri
        public static int IZIN_SURESI_ASKER = 26;
        public static int IZIN_SURESI_0 = 0;
        public static int IZIN_SURESI_1_5 = 14;
        public static int IZIN_SURESI_6_15 = 20;
        public static int IZIN_SURESI_16PLUS = 26;
        public static TimeSpan IZIN_SURESI_MAZERET = new TimeSpan(27, 00, 00);
        public static TimeSpan BIRGUN_MAZERET_SAAT_TS = new TimeSpan(9, 00, 00);
        public static int BIRGUN_MAZERET_SAAT_INT = 9;
        public static int BIRGUN_MAZERETEMAHSUP = 1;
        //Is Saatleri
        public static TimeSpan MESAI_BASLAMA_SAATI = new TimeSpan(0, 8, 0, 0);//sabah 8:00
        public static TimeSpan MESAI_BITIS_SAATI = new TimeSpan(0, 17, 0, 0);//Aksam 1700
        public static TimeSpan MAZERETIZNI_SAAT_ARALIGI = new TimeSpan(0, 5, 0);//new TimeSpan(0, 17, 0, 0);//Aksam 1700

        public static TimeSpan GUN_BASLAMA_SAATI = new TimeSpan(0, 0, 0, 0);//gece 1200
        public static TimeSpan GUN_BITIS_SAATI = new TimeSpan(0, 23, 59, 59);//gece 1200
        public static int MESAI_GUNLUKSURE_SAAT = 8;
        //izin tipleri
        /*
            Id	Adi
            1	Ücretli
            2	Mazeret
            3	Ücretsiz
            4	Evlenme
            5	Dogum
            6	Babalik
            7	Ölüm
            8   Süt Izni
            */
        public static int IZINTIPI_HEPSI_INT = 0;
        public static int IZINTIPI_UCRETLI_INT = 1;
        public static int IZINTIPI_MAZERET_INT = 2;
        public static int IZINTIPI_UCRETSIZ_INT = 3;
        public static int IZINTIPI_EVLENME_INT = 4;
        public static int IZINTIPI_DOGUM_INT = 5;
        public static int IZINTIPI_BABALIK_INT = 6;
        public static int IZINTIPI_OLUM_INT = 7;
        public static int IZINTIPI_SUTIZNI_INT = 8;
        public static string IZINTIPI_HEPSI = "Hepsi";
        public static string IZINTIPI_UCRETLI = "Ücretli";
        public static string IZINTIPI_MAZERET = "Mazeret";
        public static string IZINTIPI_UCRETSIZ = "Ücretsiz";
        public static string IZINTIPI_EVLENME = "Evlenme";
        public static string IZINTIPI_DOGUM = "Doğum";
        public static string IZINTIPI_BABALIK = "Babalık";
        public static string IZINTIPI_OLUM = "Ölüm";
        public static string IZINTIPI_SUTIZNI = "Süt İzni";

        public static int IZINSURESI_BABALIK= 10;
        public static int IZINSURESI_DOGUMEVLENMEOLUM= 3;

        //Izin Birimleri
        public const string IZIN_BIRIMI_GUN = "Gün";
        public const string IZIN_BIRIMI_SAAT = "Saat";
        //ONAY Tanimlari
        public static int ONAYDURUMU_ISLEM_INT = 0;
        public static int ONAYDURUMU_KONTROL_INT = 1;
        public static int ONAYDURUMU_KAYIT_INT = 2;
        public static int ONAYDURUMU_RED_INT = 3;
        public static int ONAYDURUMU_IPTAL_INT = 4;
        public static int ONAYDURUMU_DILEKCE_INT = 5;
        public static string ONAYDURUMU_ISLEM = "İşlem Bekliyor";
        public static string ONAYDURUMU_KONTROL = "Kontrol Edildi";
        public static string ONAYDURUMU_KAYIT = "Kayıtlara İşlendi";
        public static string ONAYDURUMU_RED = "Reddedildi";
        public static string ONAYDURUMU_IPTAL = "İptal Edildi";
        public static string ONAYDURUMU_DILEKCE = "Dilekçe Bekleniyor";
        //IKYS permisions
        public static readonly int IZINDUZENLEMESURESI_GUN = 30;

        public const string ULASIMARACI_BOS = "";
        public const string ULASIMARACI_UCAK = "Uçak";
        public const string ULASIMARACI_OTOBUS = "Otobüs";
        public const string ULASIMARACI_TREN = "Tren";
        public const string ULASIMARACI_VAKIFARACI = "Vakıf Aracı";

        //Portal
        public const string DUYURU_TEKRAR_YOK = "Tekrar Yok";
        public const string DUYURU_TEKRARLA_GUN = "Gün";
        public const string DUYURU_TEKRARLA_HAFTA = "Hafta";
        public const string DUYURU_TEKRARLA_AY = "Ay";
        public const string DUYURU_TEKRARLA_YIL = "Yıl";

        public const int TRUE_INT = 1;
        public const int FALSE_INT = 0;

        public static bool DERGI_GONDERILMESIN = true;
        public static bool DERGI_GONDERILSIN = false;

        public static DateTime TL_GECIS_TARIHI = new DateTime(2005, 1, 1);
        public static readonly DateTime SMS_2026_EYLUL = new DateTime(2026, 9, 1);
        public static DateTime SMS_2024 = new DateTime(2024, 1, 1);
        public static DateTime SMS_2023 = new DateTime(2023, 1, 1);
        public static DateTime SMS_2022 = new DateTime(2022, 1, 1);
        public static decimal SMS_TUTAR_2022 = 10;
        public static decimal SMS_TUTAR_2023 = 20;
        public static decimal SMS_TUTAR_2024= 100;
        public const decimal SMS_TUTAR_2026_EYLUL = 200m;
        //yazilar
        public const string KIRABORCU_DOSYA = "Kira-Borcu";
        public const string KIRAARTIS_DOSYA = "Kira-Artis";
        public const string ADRESETIKETI_DOSYA = "Adres-Etiketi";
        public const string TESEKKUR_DOSYA = "TesekkurBelgesi";
        //kira borcu takip
        public const string KIRABORCU_UYARI = "Uyarı";
        public const string KIRABORCU_YAZILIIHTAR = "Yazılı İhtar";
        public const string KIRABORCU_ICRATAKIBI = "İcra Takibi";


        //MTS
        public const string FAALIYET_ACIKTARIHLI_DEGIL = "false";
        public const string FAALIYET_ACIKTARIHLI = "true";

        public static string RANDEVU_VERILEN = "Verilen Randevu";
        public static string RANDEVU_ALINAN = "Alınan Randevu";
        public static string RANDEVU_DIGER = "Diğer";

        public const string FAALIYET_AMACI_TOPLANTI = "Toplantı";
        public const string FAALIYET_AMACI_ZIYARET = "Ziyaret";
        public const string FAALIYET_AMACI_DAVET = "Davet";
        public const string FAALIYET_AMACI_YILDONUMU = "Yıldönümü";
        public const string FAALIYET_AMACI_DOGUMGUNU = "Doğum Günü";
        public const string FAALIYET_AMACI_OZELCALISMA = "Özel Çalışma";
        public const string FAALIYET_AMACI_IZIN = "İzin";
        public const string FAALIYET_AMACI_RESMITATIL = "Resmi Tatil";
        public const string FAALIYET_AMACI_SEYAHAT = "Seyahat";
        public const string FAALIYET_AMACI_GORUSME = "Görüşme";
        public const string FAALIYET_AMACI_BILGI = "Bilgi";
        public const string FAALIYET_AMACI_VAKIF_TOPLANISI = "Vakıf Toplantısı";

        public const string FAALIYET_AMACI_TOPLANTI_INT = "1";
        public const string FAALIYET_AMACI_ZIYARET_INT = "2";
        public const string FAALIYET_AMACI_DAVET_INT = "3";
        public const string FAALIYET_AMACI_YILDONUMU_INT = "4";
        public const string FAALIYET_AMACI_DOGUMGUNU_INT = "5";
        public const string FAALIYET_AMACI_OZELCALISMA_INT = "6";        
        public const string FAALIYET_AMACI_IZIN_INT = "7";
        public const string FAALIYET_AMACI_RESMITATIL_INT = "8";
        public const string FAALIYET_AMACI_GORUSME_INT = "9";
        public const string FAALIYET_AMACI_SEYAHAT_INT = "10";
        public const string FAALIYET_AMACI_BILGI_INT = "11";
        public const string FAALIYET_AMACI_VAKIF_TOPLANISI_INT = "12";
        //public enum RandevuAmaciEnum { Diger, Toplanti, Ziyaret, Davet, Yildönümü, ÖzelÇalisma, Izin }

        public static string FAALIYET_DURUMU_PLANLANDI = "Planlandı";
        public static string FAALIYET_DURUMU_ONAYLANDI = "Onaylandı";
        public static string FAALIYET_DURUMU_IPTALEDILDI = "İptal Edildi";

        public const int FAALIYET_DURUMU_PLANLANDI_INT = 1;
        public const int FAALIYET_DURUMU_ONAYLANDI_INT = 2;        
        public const int FAALIYET_DURUMU_IPTALEDILDI_INT = 3;

        public const string FAALIYET_YERI_MAKAM = "Makam";
        public const string FAALIYET_YERI_ZEHRAURGA = "Zehra Urga";
        public const string FAALIYET_YERI_ILHANBASAR = "İlhan Başar";
        public const string FAALIYET_YERI_MAKAMTOPLANTIODASI = "Makam Toplantı Odası";
        public const string FAALIYET_YERI_ASELSAN = "ASELSAN";
        public const string FAALIYET_YERI_TUSAS = "TUSAŞ";
        public const string FAALIYET_YERI_HAVELSAN = "HAVELSAN";
        public const string FAALIYET_YERI_ROKETSAN = "ROKETSAN";
        public const string FAALIYET_YERI_ASPILSAN = "ASPİLSAN";
        public const string FAALIYET_YERI_ISBIR = "İŞBIR";
        public const string FAALIYET_YERI_DIGER = "Diğer";

        public const string FAALIYET_YERI_MAKAM_INT = "1";
        public const string FAALIYET_YERI_ZEHRAURGA_INT = "2";
        public const string FAALIYET_YERI_ILHANBASAR_INT = "3";

        public const int FAALIYET_KATILIMCI_IC_INT = 1;
        public const int FAALIYET_KATILIMCI_DIS_INT = 2;
        public const int FAALIYET_KATILIMCI_NAKITBAGISCI_INT = 3;
        public const int FAALIYET_KATILIMCI_TASINMAZBAGISCI_INT = 4;
        public const int NAKITBAGISCI_SORGUBAGISTUTARI = 2000;

        public const string FAALIYET_KATILIMCI_IC = "Vakıf Personeli";
        public const string FAALIYET_KATILIMCI_DIS = "Vakıf Dışı";
        public const string FAALIYET_KATILIMCI_NAKITBAGISCI = "Nakit Bağışçı";
        public const string FAALIYET_KATILIMCI_TASINMAZBAGISCI = "Taşınmaz Bağışçı";

        public const string PARAM_RANDEVUYERI = "Randevu Yeri";
        public const string PARAM_ANIOBJESI = "Anı Objesi";

        public const string PARAM_RANDEVUAMACI = "Randevu Amacı";
        public const string PARAM_RANDEVUTIPI = "Randevu Tipi";
        public const string PARAM_RANDEVUDURUMU = "Randevu Durumu";
        public const string PARAM_ARAMAGORUSMESEKLI = "Arama/Görüşme Şekli";

        public static string ARAMAGORUSME_GELENTELEFON = "Gelen Telefon Araması";
        public static string ARAMAGORUSME_GIDENTELEFON = "Giden Telefon Araması";
        public static string ARAMAGORUSME_YUZYUZEGORUSME = "Yüzyüze Görüşme";
        public static string ARAMAGORUSME_YONETICIDIREKTIFI = "Yönetici Direktifi";

        public static string ANIOBJESI_VERILEN = "Verilen Anı Objesi";
        public static int ANIOBJESI_VERILEN_INT = 0;
        public static string ANIOBJESI_GETIRILEN = "Getirilen Anı Objesi";
        public static int ANIOBJESI_GETIRILEN_INT = 1;        
        public static string ANIOBJESI_VERILENGETIRILEN = "Hepsi";
        public static int ANIOBJESI_VERILENGETIRILEN_INT = 2;
        public static int GETIRILEN_ANIOBJESIID_INT = 9999; //Id


        //FTK
        public static bool FTK_AKTIF = true;
        public static bool FTK_AKTIF_DEGIL = false;
        public static string FTK_UYELIK_DURUMU_AKTIF = "Aktif";
        public static string FTK_UYELIK_DURUMU_AKTIF_DEGIL = "Aktif Değil";
        public static string FTK_UYELIK_DURUMU_BILINMIYOR = "Bilinmiyor";

        public const string FTK_GOREVI_FAHRIBASKAN = "Fahri Başkan";
        public const string FTK_GOREVI_BASKAN = "Başkan";
        public const string FTK_GOREVI_GENELSEKRETER = "Genel Sekreter";
        public const string FTK_GOREVI_UYE = "Üye";

        public const int FTK_GOREVI_FAHRIBASKAN_INT = 1;
        public const int FTK_GOREVI_BASKAN_INT = 2;
        public const int FTK_GOREVI_GENELSEKRETER_INT = 3;
        public const int FTK_GOREVI_UYE_INT = 4;

        #region Yazi Template
        //TBYS
        public static string TBYS_KIRAARTIS_TEMPLATE = "TemplateKiraArtis.docx";
        public static string TBYS_KIRAARTIS_5YIL_TEMPLATE = "TemplateKiraArtis5.docx";
        public static string TBYS_KIRAARTIS_10YIL_TEMPLATE = "TemplateKiraArtis10.docx";
        
        //FTK
        public static string FTK_IL_GUNCELLEME_YAZI_TEMPLATE = "TemplateFTKIlGuncellemeYazisi.docx";
        public static string FTK_ILCE_KURLUMANAYAZI_TEMPLATE = "TemplateFTKIlceAnaYazisi.docx";
        public static string FTK_ILCE_KURULUMGMYAZI_TEMPLATE = "TemplateFTKIlceGMYazisi.docx";
        public static string FTK_ILCE_GUNCELLEME_YAZI_TEMPLATE = "TemplateIlceFTKGuncellemeAnaYazisi.docx";
        public static string FTK_ILCE_GUNCELLEMEGMYAZI_TEMPLATE = "TemplateIlceFTKGuncellemeGMYazisi.docx";

        public static string NBYS_TASINMAZBAGISCI_ADRESETIKETI_TEMPLATE = "AdresEtiketiTemplate.docx";

        #endregion

        #region Ortak Parametreler 
        public const string PARAM_SMTP_ADRESI_LBL= "SMTP Adresi";
        public const string PARAM_ALTERNATIVE_SMTP_IP_ADRESI= "10.150.8.15";
        public const string PARAM_INTERNET_SMTP_IP_ADRESI= "10.150.8.12";
        public const string PARAM_TOPLANTI_MAILGRUBU = "ToplantiMailGrubu";//"ToplantiMailTestGrubu";//
        public const string PARAM_BILGISISTEM_MAILGRUBU = "BilgiSistemMailGrubu";
        public const string PARAM_IKRAM_MAILGRUBU = "IkramMailGrubu";
        public const string PARAM_OZELKALEMMAILADRESI = "ozelkalem@tskgv.org.tr";//
        public const string PARAM_MTSMAILADRESI = "Makam Takip Sistemi <mts@tskgv.org.tr>";

        #endregion
        //TOPLANTI
        public const string PARAM_DIGER = "Diğer";
        public const int PARAM_DIGER_INT = 3;
        public const string PARAM_TOPLANTIYERI = "Toplantı Yeri";
        public const string PARAM_TOPLANTIYERI_INT = "1";

        public static TimeSpan TOPLANTI_BASLAMAZAMANI = new TimeSpan(6, 0, 0);
        public static TimeSpan TOPLANTI_BITISZAMANI = new TimeSpan(23, 45, 0);
        public static TimeSpan TOPLANTI_MINUMUMSURESI = new TimeSpan(0, 5, 0);

        public const int TOPLANTI_KATILIMCI_IC_INT = 1;
        public const int TOPLANTI_KATILIMCI_DIS_INT = 2;

        public static string TOPLANTI_AKTIF = "Aktif Toplantılar";
        public static string TOPLANTI_PASIF = "Pasif Toplantılar";
        public static bool TOPLANTI_PASIF_BOOL = true;

        public const string TOPLANTI_ACIKTARIHLI_DEGIL = "false";

        public static string DOSYA_BAGISBILGIVETALEP_FORMU = "BagisBilgiVeTalepFormu";
        public static string DOSYA_TAAHHUT_FORMU = "TaahhutFormu";
        public static string DOSYA_VASIYET = "Vasiyet";
        public static string DOSYA_KIRASOZLESMESI = "KiraSozlesmesi";
        public static string DOSYA_SIGORTAPOLICESI_DASK = "SigortaPolicesiDask";
        public const string DOSYA_TAPU_SENEDI = "TapuSenedi";
        public const string DOSYA_VAKIFLAR_TASINMAZ_BILDIRIMI = "VakiflarTasinmazBildirimi";
        public static string DOSYA_EMLAKBEYAN_FORMU = "EmlakBeyanFormu";
        public static string DOSYA_YAPIKAYIT_BELGESI = "YapiKayitBelgesi";
        public static string DOSYA_TAPUKAYIT_BELGESI = "TapuKayitBelgesi";
        public static string DOSYA_IMARDURUMU_BELGESI = "ImarDurumu";
        public static string DOSYA_TASINMAZ_RAPORU = "TasinmazRaporu";


        public static string COKBAGISYAPAN_BASLAMATARIHI = "01.01.2018";
        public static int COKBAGISYAPAN_SONBAGISI_KAC_AY_ONCE_YAPTI = -12;

        public static string YABANCIDIL_INGILIZCE = "İngilizce";
        public static string YABANCIDIL_ALMANCA = "Almanca";
        public static string YABANCIDIL_FRANSIZCA = "Fransızca";
        public static string YABANCIDIL_RUSCA = "Rusça";
        public static string YABANCIDIL_CINCE = "Çince";
        public static string YABANCIDIL_ISPANYOLCA = "İspanyolca";
        public static string YABANCIDIL_ITALYANCA = "İtalyanca";
        public static string YABANCIDIL_YUNANCA = "Yunanca";
        public static string YABANCIDIL_ARAPCA = "Arapça";

        public static string TURKIYE { get; set; } = "Türkiye";
        public static string AVRUPA { get; set; } = "Avrupa";
        public static string INGILTERE { get; set; } = "İngiltere";
        public static string AVRUPA_HARICI { get; set; } = "Avrupa Harici";
        //Transfer
        public static string TOPLUTASIMA { get; set; }="Toplu Taşıma";
        public static string TAKSI { get; set; }= "Taksi";
        public static string VAKIFARACI { get; set; }= "Vakıf Aracı";
        public static string DIGER { get; set; }= "Diğer";
        public static string KONAKLAMALIMIT_ASIMI { get; set; } = "Limit Aşımı";
        public static string KONAKLAMALIMIT_DAHILINDE { get; set; } = "Limit Dahilinde";
    }
}
