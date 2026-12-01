using Model.Ortak;
using System;
using Utility.ProjeGlobal;

namespace Model.NBYS
{
    [Serializable]
    public class SMSAylikBagis : EntityBase
    {
        public int Yil { get; set; }
        public int Ay { get; set; }
        public int TurkcellSMSAdedi { get; set; }
        public int VodafoneSMSAdedi { get; set; }
        public int TurkTelekomSMSAdedi { get; set; }
        public decimal SMSTutari { get; set; }
        public string DovizCinsi { get; set; }
        public DateTime IslemTarihi { get; set; }
        public string Aciklama { get; set; }

        public static decimal GetUnitAmount(DateTime month, decimal? storedAmount = null)
        {
            if (month >= ProjeConstants.SMS_2026_EYLUL) return ProjeConstants.SMS_TUTAR_2026_EYLUL;
            if (storedAmount.HasValue) return storedAmount.Value;
            if (month >= ProjeConstants.SMS_2024) return ProjeConstants.SMS_TUTAR_2024;
            if (month >= ProjeConstants.SMS_2023) return ProjeConstants.SMS_TUTAR_2023;
            return ProjeConstants.SMS_TUTAR_2022;
        }
    }
}
