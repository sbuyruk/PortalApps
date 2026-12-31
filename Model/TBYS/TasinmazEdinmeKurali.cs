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
        public bool YalnizTekKopya => CikarmaSebebi == ENVANTERDEN_CIKARMA_INTIFA_HT || CikarmaSebebi == "İntifa Hakkı Terkini";
        public bool HedefSecilebilir => YalnizTekKopya || Secenekler.Count > 0;
        public bool TekHedef => YalnizTekKopya || TevhitMi(CikarmaSebebi);
        public bool HedefEklenebilir(int kayitliHedefSayisi) => HedefSecilebilir && (!TekHedef || kayitliHedefSayisi == 0);

        public static bool TevhitMi(string sebep) =>
            sebep == ENVANTERDEN_CIKARMA_TEVHIT || sebep == ENVANTERDEN_CIKARMA_6306_TEVHIT;

        public static IReadOnlyList<string> EdinmeSekilleri { get; } = Array.AsReadOnly(new[]
        {
            EDINMESEKLI_BAGIS,
            EDINMESEKLI_TURK_KARA_KUVVETI_VAKFI,
            EDINMESEKLI_TURK_HAVA_KUVVETI_VAKFI,
            EDINMESEKLI_TURK_DENIZ_KUVVETI_VAKFI,
            EDINMESEKLI_VASIYETIN_TENFIZI,
            EDINMESEKLI_MAHKEME_KARARI,
            EDINMESEKLI_SATIN_ALMA_TUMU,
            EDINMESEKLI_SATIN_ALMA_HISSE,
            EDINMESEKLI_TASHIH_CINS_TASHIHI,
            EDINMESEKLI_IMAR_UYGULAMASI,
            EDINMESEKLI_KADASTRO_YENILEME,
            EDINMESEKLI_TRAMPA_TAKAS,
            EDINMESEKLI_IFRAZ,
            EDINMESEKLI_TOPLULASTIRMA,
            EDINMESEKLI_TEVHIT,
            EDINMESEKLI_KAMULASTIRMA_TUMU,
            EDINMESEKLI_KAMULASTIRMA_KISMI,
            EDINMESEKLI_YENIDEN_INSA,
            EDINMESEKLI_KAT_IRTIFAKI_TESISI,
            EDINMESEKLI_KATMULKIYETI,
            EDINMESEKLI_KAT_MULKIYETI_TERKINI,
            EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI,
            EDINMESEKLI_6306_SAYILI_KANUN_GEREGI_TEVHIT,
            EDINMESEKLI_6306_KAT_MULKIYETI_TERKINI,
            EDINMESEKLI_3083_TOPLULASTIRMA,
            EDINMESEKLI_YENILEMENIN_TESCILI_22A,
            EDINMESEKLI_KENTSEL_DONUSUM,
            EDINMESEKLI_TASINMAZ_IADESI,
            EDINMESEKLI_TAPU_BILGISI_DEGISIKLIGI,
            EDINMESEKLI_RESMI_YAZI_ILE_DUSUM,
            EDINMESEKLI_IZALEI_SUYU_ILE_SATIS,
            EDINMESEKLI_BEDELSIZ_DEVIR,
            EDINMESEKLI_YOLA_TERK,
            EDINMESEKLI_YESILALANA_TERK,
            EDINMESEKLI_TAPUSU_OLMAYAN_TASINMAZ,
            EDINMESEKLI_YAPI_KAYIT_BELGESI,
            EDINMESEKLI_ISTIMLAK,
            EDINMESEKLI_CINS_DEGISIKLIGI,
            EDINMESEKLI_INTIFA_FERAGAT,
            EDINMESEKLI_KAT_MULKIYETINE_GECIS
        });

        public static TasinmazEdinmeKurali Bul(string sebep)
        {
            return Kurallar.FirstOrDefault(kural => kural.CikarmaSebebi == sebep)
                ?? EskiKurallar.FirstOrDefault(kural => kural.CikarmaSebebi == sebep);
        }

        private TasinmazEdinmeKurali(string cikarmaSebebi, params EdinmeSecenegi[] secenekler)
        {
            CikarmaSebebi = cikarmaSebebi;
            Secenekler = Array.AsReadOnly(secenekler);
        }

        // Yalnızca bu kurallar yeni çıkış menüsünde gösterilir.
        public static IReadOnlyList<TasinmazEdinmeKurali> Kurallar { get; } = Array.AsReadOnly(new[]
        {
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_INTIFA_HT),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_MAHKEME_KARARI,
                new EdinmeSecenegi(EDINMESEKLI_MAHKEME_KARARI, "Aynı karar sonucunda Vakıf adına yeni taşınmaz kaydediliyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_SATIS_TUMU),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_HISSE_SATISI),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TASHIH_CINS_TASHIHI,
                new EdinmeSecenegi(EDINMESEKLI_TASHIH_CINS_TASHIHI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_IMAR_UYGULAMASI,
                new EdinmeSecenegi(EDINMESEKLI_IMAR_UYGULAMASI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KADASTRO_YENILEME,
                new EdinmeSecenegi(EDINMESEKLI_KADASTRO_YENILEME)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TRAMPA_TAKAS,
                new EdinmeSecenegi(EDINMESEKLI_TRAMPA_TAKAS)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_IFRAZ,
                new EdinmeSecenegi(EDINMESEKLI_IFRAZ)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TOPLULASTIRMA,
                new EdinmeSecenegi(EDINMESEKLI_TOPLULASTIRMA),
                new EdinmeSecenegi(EDINMESEKLI_3083_TOPLULASTIRMA, "İşlem belgesinde 3083 sayılı Kanun kapsamında toplulaştırma belirtilmişse.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TEVHIT,
                new EdinmeSecenegi(EDINMESEKLI_TEVHIT),
                new EdinmeSecenegi(EDINMESEKLI_6306_SAYILI_KANUN_GEREGI_TEVHIT, "İşlem belgesinde 6306 sayılı Kanun kapsamında tevhit belirtilmişse.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KAMULASTIRMA_TUMU),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KISMI_KAMULASTIRMA,
                new EdinmeSecenegi(EDINMESEKLI_KAMULASTIRMA_KISMI, "Kısmi kamulaştırmada Vakıfta kalan kısım yeni kayda alınıyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_YENIDEN_INSA,
                new EdinmeSecenegi(EDINMESEKLI_YENIDEN_INSA),
                new EdinmeSecenegi(EDINMESEKLI_KENTSEL_DONUSUM, "İşlem kentsel dönüşüm kapsamındaysa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KAT_IRTIFAKI_TESISI,
                new EdinmeSecenegi(EDINMESEKLI_KAT_IRTIFAKI_TESISI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KATMULKIYETI,
                new EdinmeSecenegi(EDINMESEKLI_KATMULKIYETI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KAT_MULKIYETI_TERKINI),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_MULKIYET_HISSE_ORANI_DUZELTMESI,
                new EdinmeSecenegi(EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_6306_TEVHIT,
                new EdinmeSecenegi(EDINMESEKLI_6306_SAYILI_KANUN_GEREGI_TEVHIT)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_6306_KAT_MULKIYETI_TERKINI,
                new EdinmeSecenegi(EDINMESEKLI_6306_KAT_MULKIYETI_TERKINI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_3083_TOPLULASTIRMA,
                new EdinmeSecenegi(EDINMESEKLI_3083_TOPLULASTIRMA)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_YENILEMENIN_TESCILI_22A,
                new EdinmeSecenegi(EDINMESEKLI_KADASTRO_YENILEME)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KENTSEL_DONUSUM,
                new EdinmeSecenegi(EDINMESEKLI_KENTSEL_DONUSUM)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TASINMAZ_IADESI),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TAPU_BILGISI_DEGISIKLIGI,
                new EdinmeSecenegi(EDINMESEKLI_TASHIH_CINS_TASHIHI, "Tapu tashihi sonucunda eski kayıt kapatılıp yeni kayıt açılıyorsa."),
                new EdinmeSecenegi(EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI, "Hisse oranı düzeltmesi sonucunda eski kayıt kapatılıp yeni kayıt açılıyorsa.")),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_RESMI_YAZI_ILE_DUSUM),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_IZALEI_SUYU_ILE_SATIS,
                new EdinmeSecenegi(EDINMESEKLI_IZALEI_SUYU_ILE_SATIS)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_BEDELSIZ_DEVIR),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_YOLA_TERK,
                new EdinmeSecenegi(EDINMESEKLI_YOLA_TERK)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_YESILALANA_TERK,
                new EdinmeSecenegi(EDINMESEKLI_YESILALANA_TERK)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_TAPUSU_OLMAYAN_TASINMAZ),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_YAPI_KAYIT_BELGESI,
                new EdinmeSecenegi(EDINMESEKLI_YAPI_KAYIT_BELGESI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_ISTIMLAK),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_CINS_DEGISIKLIGI,
                new EdinmeSecenegi(EDINMESEKLI_TASHIH_CINS_TASHIHI)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_INTIFA_FERAGAT,
                new EdinmeSecenegi(EDINMESEKLI_INTIFA_FERAGAT)),
            new TasinmazEdinmeKurali(ENVANTERDEN_CIKARMA_KAT_MULKIYETINE_GECIS,
                new EdinmeSecenegi(EDINMESEKLI_KATMULKIYETI))
        });

        // Geçmiş kartlar kendi çıkış sebebiyle açılabilsin ve mevcut bağlantı kuralları korunsun.
        private static readonly TasinmazEdinmeKurali[] EskiKurallar =
        {
            new TasinmazEdinmeKurali("Satış"),
            new TasinmazEdinmeKurali("Taşınmaz Satın Alma",
                new EdinmeSecenegi(EDINMESEKLI_SATIN_ALMA_TUMU),
                new EdinmeSecenegi(EDINMESEKLI_SATIN_ALMA_HISSE)),
            new TasinmazEdinmeKurali("Trampa",
                new EdinmeSecenegi(EDINMESEKLI_TRAMPA_TAKAS)),
            new TasinmazEdinmeKurali("Takas",
                new EdinmeSecenegi(EDINMESEKLI_TRAMPA_TAKAS)),
            new TasinmazEdinmeKurali("Kat İrtifakından Kat Mülkiyetine Geçiş",
                new EdinmeSecenegi(EDINMESEKLI_KATMULKIYETI)),
            new TasinmazEdinmeKurali("Mahkeme Kararı ile Envanterden Çıkarma",
                new EdinmeSecenegi(EDINMESEKLI_MAHKEME_KARARI)),
            new TasinmazEdinmeKurali("Resmi Kuruma Bedelsiz Devir"),
            new TasinmazEdinmeKurali("Hisse Birleştirme Yoluyla Bağış",
                new EdinmeSecenegi(EDINMESEKLI_BAGIS)),
            new TasinmazEdinmeKurali("Kat Karşılığı İnşaat",
                new EdinmeSecenegi(EDINMESEKLI_KAT_IRTIFAKI_TESISI, "Tapuda kat irtifakı tesis edilmişse."),
                new EdinmeSecenegi(EDINMESEKLI_KATMULKIYETI, "Tapuda kat mülkiyeti tescil edilmişse."),
                new EdinmeSecenegi(EDINMESEKLI_KENTSEL_DONUSUM, "İşlem kentsel dönüşüm kapsamındaysa.")),
            new TasinmazEdinmeKurali("Kamulaştırma"),
            new TasinmazEdinmeKurali("Kısmi Kamulaştırma",
                new EdinmeSecenegi(EDINMESEKLI_KAMULASTIRMA_KISMI)),
            new TasinmazEdinmeKurali("Toplulaştırma İşlemi",
                new EdinmeSecenegi(EDINMESEKLI_TOPLULASTIRMA),
                new EdinmeSecenegi(EDINMESEKLI_3083_TOPLULASTIRMA)),
            new TasinmazEdinmeKurali("Kadastro Uygulaması",
                new EdinmeSecenegi(EDINMESEKLI_KADASTRO_YENILEME)),
            new TasinmazEdinmeKurali("İntifa Hakkı Terkini"),
            new TasinmazEdinmeKurali("Tapu Bilgi Değişikliği",
                new EdinmeSecenegi(EDINMESEKLI_TASHIH_CINS_TASHIHI),
                new EdinmeSecenegi(EDINMESEKLI_MULKIYET_HISSE_ORANI_DUZELTMESI)),
            new TasinmazEdinmeKurali("Plan değişikliği",
                new EdinmeSecenegi(EDINMESEKLI_IMAR_UYGULAMASI)),
            new TasinmazEdinmeKurali("Diğer")
        };
    }
}
