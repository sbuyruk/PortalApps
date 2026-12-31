using System;
using System.Collections.Generic;
using System.Linq;
using static Utility.ProjeGlobal.ProjeConstants;

namespace Model.TBYS
{
    public sealed class TasinmazEdinmeKurali
    {
        public sealed class EdinmeSecenegi
        {
            public string EdinmeSekli { get; }
            public string Kosul { get; }

            internal EdinmeSecenegi(string edinmeSekli, string kosul = null)
            {
                EdinmeSekli = edinmeSekli;
                Kosul = kosul;
            }
        }

        public string CikarmaSebebi { get; }
        public IReadOnlyList<EdinmeSecenegi> Secenekler { get; }
        public bool YalnizTekKopya => CikarmaSebebi == ENVANTERDEN_CIKARMA_INTIFA_HT;
        public bool HedefSecilebilir => Secenekler.Count > 0;
        public bool TekHedef => YalnizTekKopya || CikarmaSebebi == ENVANTERDEN_CIKARMA_TEVHIT;
        public bool HedefEklenebilir(int kayitliHedefSayisi) => HedefSecilebilir && (!TekHedef || kayitliHedefSayisi == 0);
        public static IReadOnlyList<string> EdinmeSekilleri { get; } = Array.AsReadOnly(new[]
        {
            EDINMESEKLI_BAGIS,
            EDINMESEKLI_VASIYETIN_TENFIZI,
            EDINMESEKLI_MAHKEME_KARARI,
            EDINMESEKLI_SATIN_ALMA,
            EDINMESEKLI_TASHIH_CINS_TASHIHI,
            EDINMESEKLI_IMAR_UYGULAMASI,
            EDINMESEKLI_KADASTRO_YENILEME,
            EDINMESEKLI_TRAMPA_TAKAS,
            EDINMESEKLI_IFRAZ,
            EDINMESEKLI_TOPLULASTIRMA,
            EDINMESEKLI_TEVHIT,
            EDINMESEKLI_KATMULKIYETI,
            EDINMESEKLI_KAMULASTIRMA_TUMU,
            EDINMESEKLI_KAMULASTIRMA_KISMI,
            EDINMESEKLI_TURK_KARA_KUVVETI_VAKFI,
            EDINMESEKLI_TURK_DENIZ_KUVVETI_VAKFI,
            EDINMESEKLI_TURK_HAVA_KUVVETI_VAKFI,
            EDINMESEKLI_YENIDEN_INSA,
            EDINMESEKLI_KAT_IRTIFAKI_TESISI,
            EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI,
            EDINMESEKLI_6306_SAYILI_KANUN_GEREGI_TEVHIT,
            EDINMESEKLI_3082_SY_GORE_TOPLULASTIRMA,
            EDINMESEKLI_KENTSEL_DONUSUM,
            EDINMESEKLI_INTIFA_HAKKI_TERKINI,
        });

        public static TasinmazEdinmeKurali Bul(string sebep)
        {
            return Kurallar.FirstOrDefault(kural => kural.CikarmaSebebi == sebep);
        }

        private TasinmazEdinmeKurali(string cikarmaSebebi, params EdinmeSecenegi[] secenekler)
        {
            CikarmaSebebi = cikarmaSebebi;
            Secenekler = Array.AsReadOnly(secenekler);
        }

        // Seçenekler çıkarma sebebine göre önerilen edinme şekilleridir.
        public static IReadOnlyList<TasinmazEdinmeKurali> Kurallar { get; } = Array.AsReadOnly(new[]
        {
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_SATIS),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TASINMAZIADESI),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TASINMAZSATINALMA,
                new EdinmeSecenegi(EDINMESEKLI_SATIN_ALMA, "Satın alınan taşınmaz eski kaydın yerine açılıyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_IZALEYISUYUILESATIS,
                new EdinmeSecenegi(EDINMESEKLI_SATIN_ALMA, "Vakıf alıcıysa ve eski hisse kaydının yerine yeni kayıt açılıyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TRAMPA,
                new EdinmeSecenegi(EDINMESEKLI_TRAMPA_TAKAS)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TAKAS,
                new EdinmeSecenegi(EDINMESEKLI_TRAMPA_TAKAS)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KATIRIFAKINDANKATMULKIYETINEGECIS,
                new EdinmeSecenegi(EDINMESEKLI_KATMULKIYETI)),
            // Terkin sonrası yeni kayıt için mevcut edinme şekillerinde onaylı bir karşılık yok.
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KATMULKIYETITERKINI),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_MAHKEMEKARARIILEENVANTERDENCIKARMA,
                new EdinmeSecenegi(EDINMESEKLI_MAHKEME_KARARI, "Aynı karar sonucunda Vakıf adına yeni taşınmaz kaydediliyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_RESMIKURUMABEDELSIZDEVIR),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_HISSEBIRLESTIRMEYOLUILEBAGIS,
                new EdinmeSecenegi(EDINMESEKLI_BAGIS, "Vakıf bağışı alıyorsa ve birleşen hisseler için yeni kayıt açılıyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KAT_KI,
                new EdinmeSecenegi(EDINMESEKLI_KAT_IRTIFAKI_TESISI, "Tapuda kat irtifakı tesis edilmişse."),
                new EdinmeSecenegi(EDINMESEKLI_KATMULKIYETI, "Tapuda kat mülkiyeti tescil edilmişse."),
                new EdinmeSecenegi(EDINMESEKLI_KENTSEL_DONUSUM, "İşlem kentsel dönüşüm kapsamındaysa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KAMU),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KISMI_KAMULASTIRMA,
                new EdinmeSecenegi(EDINMESEKLI_KAMULASTIRMA_KISMI, "Kısmi kamulaştırmada Vakıfta kalan kısım yeni kayda alınıyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_IMARUYGULAMASI,
                new EdinmeSecenegi(EDINMESEKLI_IMAR_UYGULAMASI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_IFRAZ,
                new EdinmeSecenegi(EDINMESEKLI_IFRAZ)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TEVHIT,
                new EdinmeSecenegi(EDINMESEKLI_TEVHIT),
                new EdinmeSecenegi(EDINMESEKLI_6306_SAYILI_KANUN_GEREGI_TEVHIT, "İşlem belgesinde 6306 sayılı Kanun kapsamında tevhit belirtilmişse.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_RESMIKURUMDANYAZIILEDUSUM),
            new TasinmazEdinmeKurali(ENVANTERDEN_TOPLULASTIRMAISLEMI,
                new EdinmeSecenegi(EDINMESEKLI_TOPLULASTIRMA),
                new EdinmeSecenegi(EDINMESEKLI_3082_SY_GORE_TOPLULASTIRMA, "İşlem belgesinde 3082 sayılı Kanun kapsamında toplulaştırma belirtilmişse.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_YENIDENINSA,
                new EdinmeSecenegi(EDINMESEKLI_YENIDEN_INSA),
                new EdinmeSecenegi(EDINMESEKLI_KENTSEL_DONUSUM, "İşlem kentsel dönüşüm kapsamındaysa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_TAPUSUOLMAYANTASINMAZ),
            new TasinmazEdinmeKurali(ENVANTERDEN_KADASTROUYGULAMASI,
                new EdinmeSecenegi(EDINMESEKLI_KADASTRO_YENILEME, "Kadastro yenilemesi sonucunda yeni parsel kaydı açılıyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_YENILEMENIN_TESCILI_22A,
                new EdinmeSecenegi(EDINMESEKLI_KADASTRO_YENILEME)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_INTIFA_HT,
                new EdinmeSecenegi(EDINMESEKLI_INTIFA_HAKKI_TERKINI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TAPU_BD,
                new EdinmeSecenegi(EDINMESEKLI_TASHIH_CINS_TASHIHI, "Tapu tashihi sonucunda eski kayıt kapatılıp yeni kayıt açılıyorsa."),
                new EdinmeSecenegi(EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI, "Hisse oranı düzeltmesi sonucunda eski kayıt kapatılıp yeni kayıt açılıyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_CINS,
                new EdinmeSecenegi(EDINMESEKLI_TASHIH_CINS_TASHIHI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_PLAN_DEG,
                new EdinmeSecenegi(EDINMESEKLI_IMAR_UYGULAMASI, "Plan değişikliğinin ardından imar uygulamasıyla yeni parsel oluşmuşsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_DIGER)
        });
    }
}
