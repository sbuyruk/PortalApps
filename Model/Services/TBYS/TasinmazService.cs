using DAO.Repositories.TBYS;
using DAO.Ortak;
using DAO.Repositories.Ortak;
using Microsoft.SharePoint;
using System.Globalization;
using Model.Ortak;
using Model.TBYS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using Utility.HelperClasses;
using Utility.ProjeGlobal;
using Utility.Logging;

namespace Model.Services.TBYS
{
    public class TasinmazService
    {
        private readonly TasinmazRepository repository;
        private readonly PortalLogContext context;
        private readonly BagisRepository donationRepository;
        private readonly TasinmazBagisciRepository donorRepository;
        private readonly BagimsizBolumRepository sectionRepository;
        private readonly SozlesmeTasinmazRepository contractRepository;
        private readonly OnarimRepository repairRepository;
        private readonly SigortaService insuranceService;
        private readonly SigortaRepository insuranceRepository;
        private readonly BagimsizBolumService sectionService;

        public TasinmazService() : this(new TasinmazRepository()) { }

        public TasinmazService(PortalLogContext context) : this(new TasinmazRepository(context))
        {
            this.context = context;
            donationRepository = new BagisRepository(context);
            donorRepository = new TasinmazBagisciRepository(context);
            sectionRepository = new BagimsizBolumRepository(context);
            contractRepository = new SozlesmeTasinmazRepository(context);
            repairRepository = new OnarimRepository(context);
            insuranceRepository = new SigortaRepository(context);
            insuranceService = new SigortaService(context);
            sectionService = new BagimsizBolumService(context);
        }

        public TasinmazService(TasinmazRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;
        }

        public Tasinmaz GetById(int id)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => id, () =>
            {
                return Map(repository.SelectById(id));
            });
        }
        public void GetAdjacentIds(int id, out int? previousId, out int? nextId)
        {
            DataRow row = repository.SelectAdjacentIds(id).Rows[0];
            previousId = row.Field<int?>("PreviousId");
            nextId = row.Field<int?>("NextId");
        }

        public Tasinmaz GetById(int id, PortalLogContext context)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => id, () =>
            {
                return Map(new TasinmazRepository(context).SelectById(id));
            });
        }
        public string GetAddressByBolumId(int tasinmazId, int bolumId)
        {
            DataTable table = repository.SelectAddressByBolumId(tasinmazId, bolumId);
            if (table == null || table.Rows.Count == 0) return string.Empty;
            DataRow row = table.Rows[0];
            return row["Adres"].ReturnEmptyIfNull() + " " + row["BolumNo"].ReturnEmptyIfNull() + " " + row["Ilcesi"].ReturnEmptyIfNull() + "/" + row["Ili"].ReturnEmptyIfNull();
        }
        public DataTable GetByBolge(int bolgeId)
        {
            return repository.SelectByBolge(bolgeId, ProjeConstants.HEPSI_INT, ProjeConstants.BOLGE_GENELMUDURLUK_INT);
        }
        public DataTable GetWithoutDonor(string[] exitReasons)
        {
            return repository.SelectWithoutDonor(exitReasons);
        }
        public string GetSectionNumbersAsJson(int inventoryState, string rentalEligibility)
        {
            return new Tasinmaz().ToJSON(repository.SelectSectionNumbers(inventoryState, rentalEligibility));
        }
        public int GetCountBySigorta(int bolgeId, string countColumn, string propertyColumn, string propertyValue, string sigortaValue, bool includeOutOfInventory)
        {
            DataTable table = repository.SelectCountBySigorta(bolgeId, countColumn, propertyColumn, propertyValue, sigortaValue, includeOutOfInventory, ProjeConstants.HEPSI_INT, ProjeConstants.BOLGE_GENELMUDURLUK_INT);
            return table != null && table.Rows.Count > 0 ? table.Rows[0]["Adet"].ToString().ConvertToInt() : 0;
        }
        public DataTable GetSectionsByTasinmazId(int tasinmazId) { return repository.SelectSectionsByTasinmazId(tasinmazId); }
        public DataTable GetTotalByOwnership() { return repository.SelectTotalByOwnership(); }
        public DataTable GetRentalEligibleTotals() { return repository.SelectRentalEligibleTotals(); }
        public string GetOutOfInventoryListAsJson() { return new Tasinmaz().ToJSON(repository.SelectOutOfInventoryList(false)); }
        public DataTable GetOutOfInventoryList() { return repository.SelectOutOfInventoryList(true); }
        public DataTable GetAllInventoryReport() { return repository.SelectAllInventoryReport(); }
        public DataTable GetInventoryListExcelReport() { return repository.SelectAllInventoryReport(includeDonationAndRegistryDates: true); }
        public DataTable GetAllOutOfInventoryReport() { return repository.SelectAllOutOfInventoryReport(); }
        public DataTable GetSalesList() { return repository.SelectSalesList(); }

        public Tasinmaz GetInventoryById(int id)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => id, () =>
            {
                return Map(repository.SelectInventoryById(id));
            });
        }

        public List<Tasinmaz> GetInventory()
        {
            return new Tasinmaz().ToList<Tasinmaz>(repository.SelectInventory());
        }
        public List<Tasinmaz> GetInventoryByIlAdi(string ilAdi) { return new Tasinmaz().ToList<Tasinmaz>(repository.SelectInventoryByIlAdi(ilAdi)); }
        public Tasinmaz GetOutOfInventoryById(int id)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => id, () =>
            {
                return Map(repository.SelectOutOfInventoryById(id));
            });
        }
        public decimal GetInventoryValueTotal(string column, int bolgeId) { DataTable table = repository.SelectInventoryValueTotal(column, bolgeId, ProjeConstants.HEPSI_INT, ProjeConstants.BOLGE_GENELMUDURLUK_INT); return table != null && table.Rows.Count > 0 ? table.Rows[0]["Toplam"].ToString().ConvertToDecimal() : 0; }
        public decimal GetTahminiRayicToplami(int bolgeId) { return GetInventoryValueTotal("TahminiRayicDegeri", bolgeId); }
        public decimal GetEmlakBeyanDegeriToplami(int bolgeId) { return GetInventoryValueTotal("EmlakBeyanDegeri", bolgeId); }
        public decimal GetMuhasebeyeKayitliDegerToplami(int bolgeId) { return GetInventoryValueTotal("MuhasebeyeKayitliDeger", bolgeId); }
        public decimal GetYaklasikPiyasaToplami(int bolgeId) { return GetInventoryValueTotal("YaklasikPiyasaDegeri", bolgeId); }
        public decimal GetFilteredValueTotal(string column, string filterColumn, string value) { DataTable table = repository.SelectFilteredValueTotal(column, filterColumn, value); return table != null && table.Rows.Count > 0 ? table.Rows[0]["Toplam"].ToString().ConvertToDecimal() : 0; }
        public decimal GetEmlakBeyanBySigorta(string value) { return GetFilteredValueTotal("EmlakBeyanDegeri", "SigortaDurumu", value); }
        public decimal GetTahminiRayicBySigorta(string value) { return GetFilteredValueTotal("TahminiRayicDegeri", "SigortaDurumu", value); }
        public decimal GetTahminiRayicByKirayaUygunluk(string value) { return GetFilteredValueTotal("TahminiRayicDegeri", "KirayaUygunluk", value); }
        public decimal GetEmlakBeyanByKirayaUygunluk(string value) { return GetFilteredValueTotal("EmlakBeyanDegeri", "KirayaUygunluk", value); }
        public int GetCountByIl(string countColumn, string ilAdi, string mulkiyetSekli, string value, string valueColumn)
        {
            DataTable table = repository.SelectCountByIl(countColumn, ilAdi, mulkiyetSekli, value, valueColumn);
            return table != null && table.Rows.Count > 0 ? table.Rows[0]["Adet"].ToString().ConvertToInt() : 0;
        }
        public int GetCountByIlKullanim(string ilAdi, string mulkiyetSekli, string kullanimSekli) { return GetCountByIl("KullanimSekli", ilAdi, mulkiyetSekli, kullanimSekli, "KullanimSekli"); }
        public int GetCountByIlCinsi(string ilAdi, string mulkiyetSekli, string cinsi) { return GetCountByIl("Cinsi", ilAdi, mulkiyetSekli, cinsi, "Cinsi"); }
        public int GetCountByBolgeMulkiyet(int bolgeId, string mulkiyetSekli)
        {
            DataTable table = repository.SelectCountByBolge("MulkiyetSekli", bolgeId, mulkiyetSekli, "MulkiyetSekli", ProjeConstants.HEPSI_INT, ProjeConstants.BOLGE_GENELMUDURLUK_INT);
            return table != null && table.Rows.Count > 0 ? table.Rows[0]["Adet"].ToString().ConvertToInt() : 0;
        }
        public int GetCountByBolgeFilters(string countColumn, string primaryColumn, string primaryValue, string kiraDurumu, string mulkiyetSekli, string kirayaUygunluk, int bolgeId)
        {
            DataTable table = repository.SelectCountByBolgeFilters(countColumn, primaryColumn, primaryValue, kiraDurumu, mulkiyetSekli, kirayaUygunluk, bolgeId, ProjeConstants.HEPSI_INT, ProjeConstants.BOLGE_GENELMUDURLUK_INT);
            return table != null && table.Rows.Count > 0 ? table.Rows[0]["Adet"].ToString().ConvertToInt() : 0;
        }
        public Tasinmaz GetNext(int id) { return Map(repository.SelectNext(id)) ?? GetMin(); }
        public Tasinmaz GetPrev(int id) { return Map(repository.SelectPrev(id)) ?? GetMax(); }
        public Tasinmaz GetMax() { return GetExtreme(true); }
        public Tasinmaz GetMin() { return GetExtreme(false); }
        private Tasinmaz GetExtreme(bool max) { DataTable table = repository.SelectExtreme(max); if (table == null || table.Rows.Count == 0) return null; return GetById(Convert.ToInt32(table.Rows[0]["Id"])); }

        // Legacy report operations are exposed here while their Model wrappers are removed.
        public decimal SelectTahminiRayicToplami(int bolgeId) { return GetTahminiRayicToplami(bolgeId); }
        public decimal SelectEmlakBeyanDegeriToplami(int bolgeId) { return GetEmlakBeyanDegeriToplami(bolgeId); }
        public decimal SelectMuhasebeyeKayitliDegerToplami(int bolgeId) { return GetMuhasebeyeKayitliDegerToplami(bolgeId); }
        public decimal SelectYaklasikPiyasaToplami(int bolgeId) { return GetYaklasikPiyasaToplami(bolgeId); }
        public decimal SelectEmlakBeyanDegeriToplamiBySigorta(string sigorta) { return GetEmlakBeyanBySigorta(sigorta); }
        public decimal SelectTahminiRayicToplamiBySigorta(string sigorta) { return GetTahminiRayicBySigorta(sigorta); }
        public decimal SelectTahminiRayicToplamiByKirayaUygunluk(string kirayaUygunluk) { return GetTahminiRayicByKirayaUygunluk(kirayaUygunluk); }
        public decimal SelectEmlakBeyanToplamiByKirayaUygunluk(string kirayaUygunluk) { return GetEmlakBeyanByKirayaUygunluk(kirayaUygunluk); }
        public int SelectTasinmazAdetByBolgeMulkiyetSekli(int bolgeId, string mulkiyetSekli) { return GetCountByBolgeMulkiyet(bolgeId, mulkiyetSekli); }
        public int SelectTasinmazAdetByBolgeKullanimSekliKiraDurumu(int bolgeId, string kullanimSekli, string kiraDurumu, string mulkiyetSekli, string kirayaUygunluk = null) { return GetCountByBolgeFilters("KullanimSekli", "KullanimSekli", kullanimSekli, kiraDurumu, mulkiyetSekli, kirayaUygunluk, bolgeId); }
        public int SelectTasinmazAdetByBolgeCinsiKiraDurumu(int bolgeId, string cinsi, string kiraDurumu, string mulkiyetSekli, string kirayaUygunluk = null) { return GetCountByBolgeFilters("KullanimSekli", "Cinsi", cinsi, kiraDurumu, mulkiyetSekli, kirayaUygunluk, bolgeId); }
        public int SelectTasinmazAdetByBolgeKullanimSekliKirayaUygunluk(int bolgeId, string kullanimSekli, string kirayaUygunluk, string mulkiyetSekli) { return GetCountByBolgeFilters("KullanimSekli", "KullanimSekli", kullanimSekli, null, mulkiyetSekli, kirayaUygunluk, bolgeId); }
        public int SelectTasinmazAdetByBolgeCinsiKirayaUygunluk(int bolgeId, string cinsi, string kirayaUygunluk, string mulkiyetSekli) { return GetCountByBolgeFilters("Cinsi", "Cinsi", cinsi, null, mulkiyetSekli, kirayaUygunluk, bolgeId); }
        public int SelectTasinmazAdetByBolgeKirayaUygunluk(int bolgeId, string kirayaUygunluk, string mulkiyetSekli) { return GetCountByBolgeFilters("KullanimSekli", null, null, null, mulkiyetSekli, kirayaUygunluk, bolgeId); }
        public int SelectTasinmazAdetByBolgeKirayaUygunlukCinsi(int bolgeId, string kirayaUygunluk, string mulkiyetSekli) { return GetCountByBolgeFilters("Cinsi", null, null, null, mulkiyetSekli, kirayaUygunluk, bolgeId); }
        public int SelectTasinmazAdetByIliMulkiyetSekliKullanimSekli(string ilAdi, string mulkiyetSekli, string kullanimSekli) { return GetCountByIlKullanim(ilAdi, mulkiyetSekli, kullanimSekli); }
        public int SelectTasinmazAdetByIliMulkiyetSekliCinsi(string ilAdi, string mulkiyetSekli, string cinsi) { return GetCountByIlCinsi(ilAdi, mulkiyetSekli, cinsi); }
        public int SelectTasinmazAdetByBolgeMulkiyetSekliSigorta(int bolgeId, string mulkiyetSekli, string sigorta) { return GetCountBySigorta(bolgeId, "MulkiyetSekli", "MulkiyetSekli", mulkiyetSekli, sigorta, false); }
        public int SelectTasinmazAdetByBolgeKullanimSekliSigorta(int bolgeId, string kullanimSekli, string sigorta) { return GetCountBySigorta(bolgeId, "KullanimSekli", "KullanimSekli", kullanimSekli, sigorta, false); }
        public int SelectTasinmazAdetByBolgeKullanimSekliSigortaYeni(int bolgeId, string kullanimSekli, string sigorta) { return GetCountBySigorta(bolgeId, "KullanimSekli", "KullanimSekli", kullanimSekli, sigorta, true); }
        public DataTable SelectByBolgeReturnJson(int bolgeId) { return GetByBolge(bolgeId); }
        public string SelectByIdBolumId(int tasinmazId, int bolumId) { return GetAddressByBolumId(tasinmazId, bolumId); }
        public DataTable SelectBagiscisiOlmayanTasinmazlarByBagsciIdReturnDT() { return GetWithoutDonor(Tasinmaz.SatisVsDahilEnvanterdenCikmaSebepleri); }
        public string SelectTasinmazBolumNoReturnJson(int envanterde, string kirayaUygunluk) { return GetSectionNumbersAsJson(envanterde, kirayaUygunluk); }
        public string SelectEnvanterdeOlmayanTasinmazReturnJson() { return GetOutOfInventoryListAsJson(); }
        public DataTable SelectEnvanterdeOlmayanTasinmazReturnDataTable() { return GetOutOfInventoryList(); }
        public DataTable SelectAllReturnDataTable() { return GetAllInventoryReport(); }
        public DataTable SelectAllEnvanterdenCikanReturnDataTable() { return GetAllOutOfInventoryReport(); }
        public DataTable SelectBolumByTasinmazId(int tasinmazId) { return GetSectionsByTasinmazId(tasinmazId); }
        public Tasinmaz Select(int id) { return GetById(id); }
        public Tasinmaz Select(int id, PortalLogContext context) { return GetById(id, context); }
        public Tasinmaz SelectById(int id) { return GetById(id); }
        public Tasinmaz SelectEnvanterdenCikanTasinmaz(int id) { return GetOutOfInventoryById(id); }
        public List<Tasinmaz> SelectByIlAdi(string ilAdi) { return GetInventoryByIlAdi(ilAdi); }
        public Tasinmaz SelectNext(int id) { return GetNext(id); }
        public Tasinmaz SelectPrev(int id) { return GetPrev(id); }
        public Tasinmaz SelectMax() { return GetMax(); }
        public Tasinmaz SelectMin() { return GetMin(); }

        public int Save(Tasinmaz item)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => item == null ? 0 : item.Id, () =>
            {
                if (context == null) throw new InvalidOperationException("Bu işlem için TBYS log bağlamı gereklidir.");
                using (SqlTransactionContext transaction = new SqlTransactionContext())
                {
                    int id = Save(item, transaction);
                    transaction.Complete();
                    return id;
                }
            });
        }

        public bool Update(Tasinmaz item)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => item == null ? 0 : item.Id, () =>
            {
                if (context == null) throw new InvalidOperationException("Bu işlem için TBYS log bağlamı gereklidir.");
                using (SqlTransactionContext transaction = new SqlTransactionContext())
                {
                    bool updated = Update(item, transaction);
                    if (updated) transaction.Complete();
                    return updated;
                }
            });
        }

        public bool Delete(Tasinmaz item)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => item == null ? 0 : item.Id, () =>
            {
                if (context == null) throw new InvalidOperationException("Bu işlem için TBYS log bağlamı gereklidir.");
                using (SqlTransactionContext transaction = new SqlTransactionContext())
                {
                    bool deleted = Delete(item, transaction);
                    if (deleted) transaction.Complete();
                    return deleted;
                }
            });
        }

        public DataTable GetReplacementLinks(int sourceId)
        {
            return repository.SelectReplacementLinks(sourceId);
        }

        public void DetachReplacementTarget(int sourceId, int targetId, int linkId)
        {
            if (sourceId <= 0 || targetId <= 0 || linkId <= 0 || sourceId == targetId)
                throw new ValidationException("Geçerli bir hedef bağlantısı seçiniz.");

            int? regionId = GetMergeRegionId();
            using (var transaction = new SqlTransactionContext())
            {
                RequireTransaction(transaction);
                // A new link between the same two cards must not be removed by an old confirmation.
                var before = repository.SelectReplacementLinkForDetach(linkId, sourceId, targetId, regionId, transaction, context);
                if (before == null || before.Rows.Count != 1)
                    throw new ValidationException("Bağlantı değişmiş veya bu bağlantıyı ayırma yetkiniz yok. Kartı yeniden açınız.");

                if (!repository.DeleteReplacementLink(linkId, sourceId, targetId, transaction, context))
                    throw new InvalidOperationException("Hedef bağlantısı kaldırılamadı.");
                var after = repository.SelectReplacementLinkById(linkId, transaction, context);
                RecordRelationAudit("DELETE", "TasinmazKaynakHedef", linkId, before, after,
                    new[] { "KaynakTasinmazId", "HedefTasinmazId", "HedefSiraNo", "CikarmaSebebi" }, transaction);
                transaction.Complete();
            }
        }

        public DataTable GetReplacementSources(int targetId)
        {
            return repository.SelectReplacementSources(targetId);
        }

        public DataTable GetOutOfInventoryReplacementLinks()
        {
            return repository.SelectOutOfInventoryReplacementLinks();
        }

        public DataTable GetPropertyLineage(int propertyId)
        {
            return repository.SelectPropertyLineage(propertyId);
        }

        public DataTable GetMergeTargets(int sourceId)
        {
            return repository.SelectMergeTargets(sourceId, GetMergeRegionId());
        }

        public DataTable GetReplacementTargets(int sourceId, bool includeExited)
        {
            return repository.SelectReplacementTargets(sourceId, GetMergeRegionId(), includeExited);
        }

        public DataTable GetMergeSources(int sourceId, int inventoryState, string reason = ProjeConstants.ENVANTERDEN_CIKARMA_TEVHIT)
        {
            return repository.SelectMergeSources(sourceId, inventoryState, GetMergeRegionId(), reason);
        }

        private int? GetMergeRegionId()
        {
            int regionId = IKYSOrtak.BolgeGetirByUserName(UtilityHelper.GetCurrentUserLoginName(), context).Id;
            return regionId == ProjeConstants.BOLGE_GENELMUDURLUK_INT ? (int?)null : regionId;
        }

        public void LinkExistingMergeTarget(int sourceId, int targetId)
        {
            int? regionId = GetMergeRegionId();
            using (SqlTransactionContext transaction = new SqlTransactionContext())
            {
                LinkExistingMergeTarget(sourceId, targetId, regionId, transaction);
                transaction.Complete();
            }
        }

        private void LinkExistingMergeTarget(int sourceId, int targetId, int? regionId, SqlTransactionContext transaction)
        {
            RequireTransaction(transaction);
            Tasinmaz source = Map(repository.SelectById(sourceId, transaction, context));
            if (source == null || source.EnvanterdeMi != ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI ||
                !TasinmazEdinmeKurali.TevhitMi(source.EnvanterdenCikmaSebebi))
                throw new InvalidOperationException("Mevcut bir hedef yalnızca tevhit nedeniyle envanterden çıkan taşınmaza bağlanabilir.");

            if (!repository.IsActiveMergeTarget(sourceId, targetId, regionId, transaction, context))
                throw new InvalidOperationException("Tevhit hedefi olarak envanterdeki başka bir taşınmazı seçiniz.");

            DataTable links = repository.SelectReplacementLinks(sourceId, transaction, context);
            if (links != null)
            {
                if (links.Rows.Count == 1 && Convert.ToInt32(links.Rows[0]["HedefTasinmazId"]) == targetId) return;
                throw new InvalidOperationException("Bu taşınmaza daha önce başka bir hedef bağlanmış.");
            }

            CheckReplacementCycle(sourceId, targetId, transaction);
            SaveReplacementLink(sourceId, targetId, 1, source.EnvanterdenCikmaSebebi, transaction);
        }

        private void CheckReplacementCycle(int sourceId, int targetId, SqlTransactionContext transaction)
        {
            if (repository.WouldCreateReplacementCycle(sourceId, targetId, transaction, context))
                throw new ValidationException("#" + targetId + " numaralı taşınmazı bağlamak dönüşüm geçmişinde döngü oluşturur.");
        }

        private void SaveReplacementLink(int sourceId, int targetId, int order, string exitReason, SqlTransactionContext transaction)
        {
            int id = repository.InsertReplacementLink(sourceId, targetId, order, exitReason ?? string.Empty, transaction, context);
            if (id <= 0) throw new InvalidOperationException("Kaynak ve hedef taşınmaz ilişkisi kaydedilemedi.");
            DataTable saved = repository.SelectReplacementLinkById(id, transaction, context);
            RecordRelationAudit("INSERT", "TasinmazKaynakHedef", id, null, saved,
                new[] { "KaynakTasinmazId", "HedefTasinmazId", "HedefSiraNo", "CikarmaSebebi" }, transaction);
        }

        public void SaveInventoryExit(int sourceId, bool alreadyExited, string reason, DateTime date, decimal amount, string description,
            IReadOnlyList<TasinmazHedefSecimi> targets)
        {
            SaveInventoryExit(sourceId, alreadyExited, reason, date, amount, description, targets, new Dictionary<int, decimal>());
        }

        public void SaveInventoryExit(int sourceId, bool alreadyExited, string reason, DateTime date, decimal amount, string description,
            IReadOnlyList<TasinmazHedefSecimi> targets, IReadOnlyDictionary<int, decimal> extraSources)
        {
            SaveInventoryExit(sourceId, alreadyExited, reason, date, amount, description, targets, extraSources, 0);
        }

        public void SaveInventoryExit(int sourceId, bool alreadyExited, string reason, DateTime date, decimal amount, string description,
            IReadOnlyList<TasinmazHedefSecimi> targets, IReadOnlyDictionary<int, decimal> extraSources, int expectedTargetCount)
        {
            SaveInventoryExit(sourceId, alreadyExited, reason, date, amount, description, targets, extraSources, expectedTargetCount, null);
        }

        public void SaveInventoryExit(int sourceId, bool alreadyExited, string reason, DateTime date, decimal amount, string description,
            IReadOnlyList<TasinmazHedefSecimi> targets, IReadOnlyDictionary<int, decimal> extraSources, int expectedTargetCount,
            string expectedReason)
        {
            var rule = TasinmazEdinmeKurali.Bul(reason);
            if (rule == null) throw new ValidationException("Geçerli bir çıkarma sebebi seçiniz.");
            if (alreadyExited && extraSources.Count > 0 && targets.Count == 0)
                throw new ValidationException("Seçilen kaynakları bağlamak için bir tevhit hedefi seçiniz.");
            int? regionId = extraSources.Count > 0 || targets.Any(t => t.MevcutHedefId > 0) ? GetMergeRegionId() : null;
            int state = alreadyExited ? ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI : ProjeConstants.TASINMAZ_ENVANTERDE;
            using (var transaction = new SqlTransactionContext())
            {
                var sources = LockSources(sourceId, extraSources.Keys, reason, state, regionId, transaction);
                var source = Map(sources[sourceId]);
                if (!TasinmazEdinmeKurali.Kurallar.Contains(rule) && (!alreadyExited || source.EnvanterdenCikmaSebebi != reason))
                    throw new ValidationException("Yeni işlemler için güncel listeden bir çıkarma sebebi seçiniz.");
                if (alreadyExited && expectedReason != null && (source.EnvanterdenCikmaSebebi ?? string.Empty) != expectedReason)
                    throw new ValidationException("Çıkarma sebebi başka bir işlemde değişmiş. Kaydı yeniden açınız.");
                if (alreadyExited && source.EnvanterdenCikmaSebebi != reason)
                    UpdateReplacementReasons(sourceId, rule, expectedTargetCount, transaction);
                foreach (var item in sources)
                {
                    int id = item.Key;
                    if (alreadyExited && id != sourceId) continue;
                    decimal exitAmount = id == sourceId ? amount : extraSources[id];
                    string exitDescription = id == sourceId ? description : item.Value.Rows[0].Field<string>("Aciklama");
                    if (!repository.UpdateInventoryExit(id, state, ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI,
                        reason, date, exitAmount, exitDescription, transaction, context))
                        throw new InvalidOperationException("Taşınmazın çıkış bilgileri kaydedilemedi.");
                    var saved = repository.SelectById(id, transaction, context);
                    if (saved == null) throw new InvalidOperationException("Kaydedilen taşınmaz okunamadı.");
                    if (id == sourceId) source = Map(saved);
                    RecordAudit("UPDATE", id, item.Value, saved, transaction);
                    if (!alreadyExited) MarkDonationsOutOfInventory(id, transaction);
                }
                if (targets.Count > 0) SaveSelectedTargets(source, sources.Keys, rule, targets, regionId, alreadyExited, expectedTargetCount, transaction);
                transaction.Complete();
            }
        }

        private void UpdateReplacementReasons(int sourceId, TasinmazEdinmeKurali rule, int expectedTargetCount,
            SqlTransactionContext transaction)
        {
            var links = repository.SelectReplacementLinks(sourceId, transaction, context);
            int count = links?.Rows.Count ?? 0;
            if (count != expectedTargetCount)
                throw new ValidationException("Bağlı hedefler değişmiş. Kartı yeniden açınız.");
            if (count == 0) return;
            if (!rule.HedefSecilebilir)
                throw new ValidationException("Seçilen çıkarma sebebi hedef bağlantısına izin vermiyor. Bağlı hedeflere uygun bir sebep seçiniz.");
            if (rule.TekHedef && count > 1)
                throw new ValidationException("Bu taşınmaza birden fazla hedef bağlı. Seçilen çıkarma sebebi yalnızca bir hedefe izin veriyor.");
            if (TasinmazEdinmeKurali.TevhitMi(rule.CikarmaSebebi) && Convert.ToInt32(links.Rows[0]["HedefSiraNo"]) != 1)
                throw new ValidationException("Tevhit için bağlı hedefin sıra numarası 1 olmalıdır.");

            foreach (DataRow link in links.Rows)
            {
                if (Convert.ToString(link["CikarmaSebebi"]) == rule.CikarmaSebebi) continue;
                int id = Convert.ToInt32(link["Id"]);
                if (!repository.UpdateReplacementLinkReason(id, sourceId, rule.CikarmaSebebi, transaction, context))
                    throw new ValidationException("Hedef bağlantısı değişmiş. Kartı yeniden açınız.");
                var saved = repository.SelectReplacementLinkById(id, transaction, context);
                RecordRelationAudit("UPDATE", "TasinmazKaynakHedef", id, SingleRow(link), saved,
                    new[] { "CikarmaSebebi" }, transaction);
            }
        }

        private SortedDictionary<int, DataTable> LockSources(int sourceId, IEnumerable<int> additionalIds, string reason,
            int state, int? regionId, SqlTransactionContext transaction)
        {
            RequireTransaction(transaction);
            var ids = additionalIds.Concat(new[] { sourceId }).OrderBy(id => id).ToList();
            bool multiple = ids.Count > 1;
            if (multiple && !TasinmazEdinmeKurali.TevhitMi(reason))
                throw new ValidationException("Birden fazla kaynak yalnızca tevhit için seçilebilir.");
            var sources = new SortedDictionary<int, DataTable>();
            foreach (int id in ids)
            {
                if (sources.ContainsKey(id)) throw new ValidationException("Aynı kaynak birden fazla kez seçilemez.");
                var row = repository.SelectById(id, transaction, context);
                if (row == null || row.Rows[0].IsNull("EnvanterdeMi") || Convert.ToInt32(row.Rows[0]["EnvanterdeMi"]) != state)
                    throw new ValidationException("Kaynak taşınmazın envanter durumu değişmiş. Listeyi yenileyiniz.");
                if (multiple && !repository.IsEligibleMergeSource(id, state, regionId, transaction, context, reason))
                    throw new ValidationException(id + " numaralı taşınmaz bu tevhit işlemi için uygun değil. Kaynakları yeniden seçiniz.");
                sources.Add(id, row);
            }
            return sources;
        }

        private void MarkDonationsOutOfInventory(int sourceId, SqlTransactionContext transaction)
        {
            var donations = donationRepository.SelectInventoryDonations(sourceId, transaction, context);
            if (donations == null) return;
            foreach (DataRow row in donations.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);
                if (!donationRepository.MarkOutOfInventory(id, sourceId, transaction, context))
                    throw new InvalidOperationException("Bağış kaydının envanter durumu güncellenemedi.");
                var saved = donationRepository.SelectById(id, transaction, context);
                RecordRelationAudit("UPDATE", "Bagis", id, SingleRow(row), saved, new[] { "Envanterde" }, transaction);
            }
        }

        public void RestoreInventory(int propertyId, DateTime expectedModifiedAt)
        {
            using (var transaction = new SqlTransactionContext())
            {
                RequireTransaction(transaction);
                var before = repository.SelectById(propertyId, transaction, context);
                var property = Map(before);
                if (property == null || property.EnvanterdeMi != ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI ||
                    property.DegistirmeTarihi != expectedModifiedAt)
                    throw new ValidationException("Taşınmazın bilgileri değişmiş. Kaydı yeniden açınız.");

                // Only outgoing links prevent restoration. Preserve the original card and incoming links.
                if (!repository.RestoreInventory(propertyId, transaction, context))
                    throw new ValidationException("Bağlı hedefi olan taşınmaz yeniden envantere alınamaz.");
                var saved = repository.SelectById(propertyId, transaction, context);
                if (saved == null || saved.Rows.Count != 1 || Convert.ToInt32(saved.Rows[0]["EnvanterdeMi"]) != ProjeConstants.TASINMAZ_ENVANTERDE)
                    throw new InvalidOperationException("Taşınmazın güncel envanter durumu doğrulanamadı.");
                RecordAudit("UPDATE", propertyId, before, saved, transaction);

                var donations = donationRepository.SelectExitedDonations(propertyId, transaction, context);
                if (donations != null)
                {
                    foreach (DataRow row in donations.Rows)
                    {
                        int id = Convert.ToInt32(row["Id"]);
                        if (!donationRepository.MarkInInventory(id, propertyId, transaction, context))
                            throw new InvalidOperationException("Bağış kaydı yeniden envantere alınamadı.");
                        var donation = donationRepository.SelectById(id, transaction, context);
                        RecordRelationAudit("UPDATE", "Bagis", id, SingleRow(row), donation, new[] { "Envanterde" }, transaction);
                    }
                }
                transaction.Complete();
            }
        }

        public void SetTargetsAfterExit(int sourceId, string expectedReason, IReadOnlyList<TasinmazHedefSecimi> targets)
        {
            SetTargetsAfterExit(sourceId, expectedReason, targets, new int[0]);
        }

        public void SetTargetsAfterExit(int sourceId, string expectedReason, IReadOnlyList<TasinmazHedefSecimi> targets,
            IReadOnlyCollection<int> additionalIds)
        {
            SetTargetsAfterExit(sourceId, expectedReason, targets, additionalIds, 0);
        }

        public void SetTargetsAfterExit(int sourceId, string expectedReason, IReadOnlyList<TasinmazHedefSecimi> targets,
            IReadOnlyCollection<int> additionalIds, int expectedTargetCount)
        {
            if (targets.Count == 0) throw new ValidationException("En az bir hedef seçiniz.");
            int? regionId = additionalIds.Count > 0 || targets.Any(t => t.MevcutHedefId > 0) ? GetMergeRegionId() : null;
            using (var transaction = new SqlTransactionContext())
            {
                var sources = LockSources(sourceId, additionalIds, expectedReason,
                    ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI, regionId, transaction);
                Tasinmaz source = Map(sources[sourceId]);
                if (source.EnvanterdenCikmaSebebi != expectedReason)
                    throw new ValidationException("Taşınmazın çıkış bilgileri değişmiş. Kartı yeniden açınız.");
                SaveSelectedTargets(source, sources.Keys, TasinmazEdinmeKurali.Bul(expectedReason), targets, regionId, true, expectedTargetCount, transaction);
                transaction.Complete();
            }
        }

        private void SaveSelectedTargets(Tasinmaz source, ICollection<int> sourceIds, TasinmazEdinmeKurali rule,
            IReadOnlyList<TasinmazHedefSecimi> targets, int? regionId, bool alreadyExited, int expectedTargetCount, SqlTransactionContext transaction)
        {
            var links = repository.SelectReplacementLinks(source.Id, transaction, context);
            int savedCount = links?.Rows.Count ?? 0;
            if (savedCount != expectedTargetCount || (!alreadyExited && savedCount > 0))
                throw new ValidationException("Bağlı hedefler değişmiş. Kartı yeniden açınız.");
            if (rule == null || !rule.HedefSecilebilir)
                throw new ValidationException("Bu çıkarma sebebi için hedef taşınmaz oluşturulamaz.");
            if (rule.TekHedef && (savedCount != 0 || targets.Count != 1))
                throw new ValidationException("Bu çıkarma sebebi için yalnızca bir hedef bağlanabilir.");
            if (rule.YalnizTekKopya && targets[0].MevcutHedefId == 0 && !targets[0].KaynaktanKopyala)
                throw new ValidationException("İntifa Hakkı Terkini için kaynak taşınmazın yalnızca bir kopyası oluşturulabilir.");
            bool merge = TasinmazEdinmeKurali.TevhitMi(rule.CikarmaSebebi);
            var linkedIds = new HashSet<int>();
            int order = 0;
            if (links != null)
                foreach (DataRow link in links.Rows)
                {
                    linkedIds.Add((int)link["HedefTasinmazId"]);
                    order = Math.Max(order, (int)link["HedefSiraNo"]);
                }

            for (int i = 0; i < targets.Count; i++)
            {
                TasinmazHedefSecimi selection = targets[i];
                int id = selection.MevcutHedefId;
                if (id != 0)
                {
                    if (sourceIds.Contains(id)) throw new ValidationException("Kaynak taşınmaz hedef olarak seçilemez.");
                    if (!linkedIds.Add(id)) throw new ValidationException("#" + id + " numaralı hedef zaten bağlı veya birden fazla seçilmiş.");
                    if ((!alreadyExited && !merge) || !repository.IsEligibleReplacementTarget(source.Id, id, regionId, alreadyExited, transaction, context))
                        throw new ValidationException("Seçilen hedef bu işlem için uygun değil. Hedef listesini yenileyiniz.");
                    foreach (int sourceId in sourceIds) CheckReplacementCycle(sourceId, id, transaction);
                }
                else
                {
                    if (!TasinmazEdinmeKurali.EdinmeSekilleri.Contains(selection.EdinmeSekli))
                        throw new ValidationException("Her yeni taşınmaz için listeden bir edinme şekli seçiniz.");
                    var target = selection.KaynaktanKopyala ? CopyPropertyCard(source) : new Tasinmaz();
                    target.EnvanterdeMi = ProjeConstants.TASINMAZ_ENVANTERDE;
                    target.EdinmeSekli = selection.EdinmeSekli;
                    target.EnvantereGirisTarihi = source.EnvanterdenCikmaTarihi;
                    target.AdaNo = selection.AdaNo;
                    target.ParselNo = selection.ParselNo;
                    target.BagimsizBolumNo = selection.BagimsizBolumNo;
                    target.Yuzolcumu = selection.Yuzolcumu;
                    target.VakifHissesi = selection.VakifHissesi;
                    target.Aciklama = selection.Tanim;
                    target.Adres = selection.Adres;
                    if (selection.KaynaktanKopyala && string.Equals(selection.Ili, (source.Ili ?? "").Trim()) &&
                        string.Equals(selection.Ilcesi, (source.Ilcesi ?? "").Trim()))
                    {
                        target.Ili = source.Ili;
                        target.IlId = source.IlId;
                        target.Ilcesi = source.Ilcesi;
                        target.IlceId = source.IlceId;
                        target.SorumluBolge = source.SorumluBolge;
                        if (selection.Adres == (source.Adres ?? "").Trim())
                        {
                            target.Mahalle = source.Mahalle;
                            target.Koy = source.Koy;
                            target.Cadde = source.Cadde;
                            target.Sokak = source.Sokak;
                            target.Mevki = source.Mevki;
                        }
                    }
                    else if (!string.IsNullOrEmpty(selection.Ili) || !string.IsNullOrEmpty(selection.Ilcesi))
                    {
                        DataTable location = repository.SelectTargetLocation(selection.Ili, selection.Ilcesi, transaction, context);
                        if (location == null || location.Rows.Count != 1)
                            throw new ValidationException((i + 1) + ". hedef için il ve ilçe bilgilerini kontrol ediniz.");
                        DataRow row = location.Rows[0];
                        target.IlId = Convert.ToInt32(row["IlId"]);
                        target.Ili = Convert.ToString(row["IlAdi"]);
                        target.IlceId = row.IsNull("IlceId") ? 0 : Convert.ToInt32(row["IlceId"]);
                        target.Ilcesi = Convert.ToString(row["IlceAdi"]);
                        target.SorumluBolge = Convert.ToString(row["KisaAdi"]);
                    }
                    id = Save(target, transaction);
                }
                foreach (int sourceId in sourceIds)
                    SaveReplacementLink(sourceId, id, order + i + 1, rule.CikarmaSebebi, transaction);
            }
        }

        private static Tasinmaz CopyPropertyCard(Tasinmaz source)
        {
            // Copy the card itself. Inventory history, audit, donors, photos and related records belong to the source.
            return new Tasinmaz
            {
                Cinsi = source.Cinsi, Nitelik = source.Nitelik, MulkiyetSekli = source.MulkiyetSekli,
                KullanimSekli = source.KullanimSekli, KirayaUygunluk = source.KirayaUygunluk,
                PaftaNo = source.PaftaNo, CiltNo = source.CiltNo, SahifeNo = source.SahifeNo,
                YevmiyeNo = source.YevmiyeNo, TapuTasinmazNo = source.TapuTasinmazNo, EmlakSicilNo = source.EmlakSicilNo,
                TapuTarihi = source.TapuTarihi, TapuIslemTarihi = source.TapuIslemTarihi, TapuKayitTarihi = source.TapuKayitTarihi,
                ArsaPayi = source.ArsaPayi, TamHisse = source.TamHisse, HisseMiktariPay = source.HisseMiktariPay,
                HisseMiktariPayda = source.HisseMiktariPayda, MalikSayisi = source.MalikSayisi,
                BulunduguKat = source.BulunduguKat, ToplamKatSayisi = source.ToplamKatSayisi, Blok = source.Blok, Giris = source.Giris,
                KatMulkiyeti = source.KatMulkiyeti, KatIrtifaki = source.KatIrtifaki, AltBolum = source.AltBolum,
                BagimsizBolumSayisi = source.BagimsizBolumSayisi, BBNitelik = source.BBNitelik, AnaTasinmazNitelik = source.AnaTasinmazNitelik,
                BBBrutAlan = source.BBBrutAlan, BBNetAlan = source.BBNetAlan, Metrekare = source.Metrekare,
                ToplamMetrekare = source.ToplamMetrekare, ProjeM2 = source.ProjeM2, ZeminTipi = source.ZeminTipi,
                ZeminHisse = source.ZeminHisse, InsaYili = source.InsaYili, YapiTarzi = source.YapiTarzi,
                InsaatinSinifi = source.InsaatinSinifi, ArazininCinsi = source.ArazininCinsi
            };
        }

        public int CopyOutOfInventory(int sourceId)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => sourceId, () =>
            {
                using (SPSite site = new SPSite(UtilityHelper.TbysURLGetir()))
                using (SPWeb web = site.OpenWeb())
                {
                    SPFolder folder = web.Lists[ProjeConstants.TBYSBELGELERI_LIB].RootFolder;
                    var copies = new List<SPFile>();
                    int targetId = 0;
                    bool commitRequested = false;
                    try
                    {
                        using (SqlTransactionContext transaction = new SqlTransactionContext())
                        {
                            targetId = CopyOutOfInventory(sourceId, transaction,
                                id => CopyPropertyDocuments(web, folder, sourceId, id, copies));
                            transaction.Complete();
                            commitRequested = true;
                        }
                        return targetId;
                    }
                    catch (Exception error)
                    {
                        // Dispose commits SQL. A lost acknowledgement must not cause a second copy on retry.
                        if (commitRequested)
                        {
                            try
                            {
                                if (repository.SelectById(targetId) != null)
                                {
                                    PortalTechnicalLog.WriteError(context, "TBYS.TasinmazService.CopyCommit", error);
                                    return targetId;
                                }
                            }
                            catch (Exception verificationError)
                            {
                                PortalTechnicalLog.WriteError(context, "TBYS.TasinmazService.CopyCommit", error);
                                throw new InvalidOperationException("Kopyalama sonucu doğrulanamadı. Taşınmaz numarası: " + targetId, verificationError);
                            }
                        }
                        RecycleDocumentCopies(copies);
                        throw;
                    }
                }
            });
        }

        private static void CopyPropertyDocuments(SPWeb web, SPFolder folder, int sourceId, int targetId, List<SPFile> copies)
        {
            string[] prefixes =
            {
                ProjeConstants.DOSYA_TAPU_SENEDI, ProjeConstants.DOSYA_EMLAKBEYAN_FORMU,
                ProjeConstants.DOSYA_YAPIKAYIT_BELGESI, ProjeConstants.DOSYA_TAPUKAYIT_BELGESI,
                ProjeConstants.DOSYA_IMARDURUMU_BELGESI, ProjeConstants.DOSYA_TASINMAZ_RAPORU,
                ProjeConstants.DOSYA_VAKIFLAR_TASINMAZ_BILDIRIMI
            };
            foreach (string prefix in prefixes)
            {
                string path = folder.ServerRelativeUrl + "/" + prefix;
                SPFile source = web.GetFile(path + sourceId + ".pdf");
                if (source == null || !source.Exists) continue;

                using (var stream = source.OpenBinaryStream())
                {
                    SPFile copy = web.Files.Add(path + targetId + ".pdf", stream, false);
                    copies.Add(copy);
                }
            }
        }

        private void RecycleDocumentCopies(List<SPFile> copies)
        {
            foreach (SPFile copy in copies)
            {
                try
                {
                    copy.Recycle();
                }
                catch (Exception error)
                {
                    PortalTechnicalLog.WriteError(context, "TBYS.TasinmazService.RecycleDocumentCopies",
                        new InvalidOperationException("Kopyalanan belge geri dönüşüm kutusuna taşınamadı: " + copy.Name, error));
                }
            }
        }

        public int CopyOutOfInventory(int sourceId, SqlTransactionContext transaction)
        {
            return CopyOutOfInventory(sourceId, transaction, null);
        }

        private int CopyOutOfInventory(int sourceId, SqlTransactionContext transaction, Action<int> copyDocuments)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => sourceId, () =>
            {
                RequireTransaction(transaction);
                Tasinmaz target = Map(repository.SelectById(sourceId, transaction, context));
                if (target == null || target.EnvanterdeMi != ProjeConstants.TASINMAZ_ENVANTERDEN_CIKTI)
                    throw new InvalidOperationException("Kopyalanacak envanter dışı taşınmaz bulunamadı.");

                // SelectById holds the source row until commit, including when no link exists yet.
                DataTable links = repository.SelectReplacementLinks(sourceId, transaction, context);
                if (links != null)
                {
                    if (links.Rows.Count == 1) return Convert.ToInt32(links.Rows[0]["HedefTasinmazId"]);
                    throw new InvalidOperationException("Bu taşınmazın hedef kayıtları daha önce oluşturulmuş.");
                }
                string exitReason = target.EnvanterdenCikmaSebebi;
                if (exitReason == ProjeConstants.ENVANTERDEN_CIKARMA_KAMULASTIRMA_TUMU || exitReason == "Kamulaştırma")
                    throw new ValidationException("Kamulaştırma nedeniyle çıkarılan taşınmazdan yeni bir hedef oluşturulamaz.");

                // Read and lock the entire transfer set before creating the new property.
                DataTable sourceSections = sectionRepository.SelectAllByTasinmazId(sourceId, transaction, context);
                DataTable sourceEntries = new SerhBeyanIrtifakRepository(context).SelectAllByTasinmazId(sourceId, transaction, context);
                DataTable sourcePledges = new TasinmazTaahhutRepository(context).SelectAllByTasinmazId(sourceId, transaction, context);
                DataTable sourceDonation = donationRepository.SelectByTasinmazId(sourceId, transaction, context);
                DataTable sourceInsurance = insuranceRepository.SelectLatestByTasinmazId(sourceId, transaction, context);
                DataTable sourceRepairs = repairRepository.SelectAllByTasinmazId(sourceId, transaction, context);
                DataTable sourceContracts = contractRepository.SelectAllByTasinmazId(sourceId, transaction, context);

                Bagis oldDonation = new Bagis().ToList<Bagis>(sourceDonation).FirstOrDefault();
                if (oldDonation != null)
                {
                    TasinmazBagisci donor = new TasinmazBagisci().ToList<TasinmazBagisci>(
                        donorRepository.SelectById(oldDonation.BagisciId, transaction, context)).FirstOrDefault();
                    if (donor == null) throw new InvalidOperationException("Taşınmazın ilişkili bağışçısı bulunamadı.");
                    target.BagisciId = donor.Id;
                    target.Bagisci = donor.Adi + ' ' + donor.Soyadi;
                }
                target.Id = 0;
                target.EnvanterdeMi = ProjeConstants.TASINMAZ_ENVANTERDE;
                target.EnvanterdenCikmaSebebi = string.Empty;
                target.EnvanterdenCikmaBedeli = 0;
                target.EnvanterdenCikmaTarihi = DateTime.MinValue;
                target.Degistiren = null;
                target.DegistirmeTarihi = DateTime.MinValue;
                int targetId = Save(target, transaction);

                Dictionary<int, int> sectionIds = new Dictionary<int, int>();
                if (sourceSections != null)
                {
                    foreach (DataRow row in sourceSections.Rows)
                    {
                        BagimsizBolum section = new BagimsizBolum().ToList<BagimsizBolum>(SingleRow(row)).First();
                        int oldId = section.Id;
                        section.Id = 0;
                        section.TasinmazId = targetId;
                        section.Degistiren = null;
                        section.DegistirmeTarihi = DateTime.MinValue;
                        sectionIds.Add(oldId, sectionService.Save(section, transaction));
                    }
                }
                CopyRegistryEntriesAndPledges(sourceEntries, sourcePledges, targetId, transaction);
                if (oldDonation != null) CopyDonation(oldDonation, targetId, transaction);
                if (sourceInsurance != null)
                {
                    int insuranceId = Convert.ToInt32(sourceInsurance.Rows[0]["Id"]);
                    object sectionId = RemapSection(sourceInsurance.Rows[0]["BolumId"], sectionIds);
                    insuranceRepository.MoveToTasinmaz(insuranceId, sourceId, targetId, sectionId,
                        DateTime.Now, UtilityHelper.GetCurrentUserName(), transaction, context);
                    DataTable saved = insuranceRepository.SelectById(insuranceId, transaction, context);
                    RecordRelationAudit("UPDATE", "Sigorta", insuranceId, sourceInsurance, saved,
                        new[] { "TasinmazId", "BolumId" }, transaction);
                }
                if (sourceRepairs != null)
                {
                    foreach (DataRow row in sourceRepairs.Rows)
                    {
                        int id = Convert.ToInt32(row["Id"]);
                        repairRepository.MoveToTasinmaz(id, sourceId, targetId,
                            DateTime.Now, UtilityHelper.GetCurrentUserName(), transaction, context);
                        DataTable saved = repairRepository.SelectById(id, transaction, context);
                        RecordRelationAudit("UPDATE", "Onarim", id, SingleRow(row), saved,
                            new[] { "TasinmazId" }, transaction);
                    }
                }
                if (sourceContracts != null)
                {
                    foreach (DataRow row in sourceContracts.Rows)
                    {
                        int id = Convert.ToInt32(row["Id"]);
                        object sectionId = RemapSection(row["BolumId"], sectionIds);
                        contractRepository.MoveToTasinmaz(id, sourceId, targetId, sectionId,
                            DateTime.Now, UtilityHelper.GetCurrentUserName(), transaction, context);
                        DataTable saved = contractRepository.SelectById(id, transaction, context);
                        RecordRelationAudit("UPDATE", "SozlesmeTasinmaz", id, SingleRow(row), saved,
                            new[] { "SozlesmeId", "TasinmazId", "BolumId" }, transaction);
                    }
                }
                SaveReplacementLink(sourceId, targetId, 1, exitReason, transaction);
                if (copyDocuments != null) copyDocuments(targetId);
                return targetId;
            });
        }

        private void CopyRegistryEntriesAndPledges(DataTable entries, DataTable pledges, int targetId, SqlTransactionContext transaction)
        {
            var entryService = new SerhBeyanIrtifakService(context);
            foreach (SerhBeyanIrtifak entry in new SerhBeyanIrtifak().ToList<SerhBeyanIrtifak>(entries))
            {
                entry.Id = 0;
                entry.TasinmazId = targetId;
                entry.Degistiren = null;
                entry.DegistirmeTarihi = DateTime.MinValue;
                if (entryService.Save(entry, transaction, context) <= 0)
                    throw new InvalidOperationException("Şerh, beyan veya irtifak kaydı kopyalanamadı.");
            }

            var pledgeService = new TasinmazTaahhutService(context);
            foreach (TasinmazTaahhut pledge in new TasinmazTaahhut().ToList<TasinmazTaahhut>(pledges))
            {
                pledge.Id = 0;
                pledge.TasinmazId = targetId;
                pledge.Degistiren = null;
                pledge.DegistirmeTarihi = DateTime.MinValue;
                pledgeService.Save(pledge, transaction);
            }
        }

        private void CopyDonation(Bagis source, int targetId, SqlTransactionContext transaction)
        {
            RequireTransaction(transaction);
            Bagis donation = new Bagis
            {
                BagisciId = source.BagisciId, TasinmazId = targetId,
                BagisTarihi = source.BagisTarihi, BagisYili = source.BagisYili,
                Envanterde = ProjeConstants.ENVANTERDE,
                OlusturmaTarihi = DateTime.Now, Olusturan = UtilityHelper.GetCurrentUserName()
            };
            int id = donationRepository.Insert(donation, transaction, context);
            if (id <= 0) throw new InvalidOperationException("Kopyalanan taşınmazın bağış kaydı oluşturulamadı.");
            DataTable saved = donationRepository.SelectById(id, transaction, context);
            RecordRelationAudit("INSERT", "Bagis", id, null, saved,
                new[] { "BagisciId", "TasinmazId", "BagisTarihi", "BagisYili", "Envanterde" }, transaction);
        }

        private void RecordRelationAudit(string operation, string entityName, int id, DataTable oldValues,
            DataTable current, string[] fields, SqlTransactionContext transaction)
        {
            RequireTransaction(transaction);
            bool verified = operation == "DELETE"
                ? oldValues?.Rows.Count == 1 && current == null
                : current?.Rows.Count == 1;
            if (!verified)
                throw new InvalidOperationException("İlişkili kaydın işlem sonucu doğrulanamadı.");
            PortalLogRepository log = new PortalLogRepository();
            int auditId = log.RecordAudit(context, operation, entityName, id.ToString(CultureInfo.InvariantCulture), transaction);
            if (auditId == 0) return;
            if (auditId <= 0) return;
            foreach (string field in fields)
            {
                string oldValue = AuditValue(oldValues, field);
                string newValue = AuditValue(current, field);
                if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
                    log.RecordAuditChange(auditId, field, oldValue, newValue, transaction);
            }
        }

        private static object RemapSection(object value, Dictionary<int, int> sectionIds)
        {
            if (value == DBNull.Value) return DBNull.Value;
            int sourceId = Convert.ToInt32(value);
            if (sourceId == 0) return 0;
            int targetId;
            if (!sectionIds.TryGetValue(sourceId, out targetId))
                throw new InvalidOperationException("İlişkili bağımsız bölüm kaynak taşınmaza ait değil; kopyalama tamamlanamadı.");
            return targetId;
        }

        private static DataTable SingleRow(DataRow row)
        {
            DataTable table = row.Table.Clone();
            table.ImportRow(row);
            return table;
        }

        public int SaveWithRelations(Tasinmaz item, bool synchronizeDonor)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => item == null ? 0 : item.Id, () =>
            {
                using (SqlTransactionContext transaction = new SqlTransactionContext())
                {
                    int id = Save(item, transaction);
                    if (synchronizeDonor && SynchronizeDonor(item, transaction) && !Update(item, transaction))
                        throw new InvalidOperationException("Taşınmazın bağışçı bilgisi güncellenemedi.");
                    SynchronizeInsurance(item, transaction);
                    transaction.Complete();
                    return id;
                }
            });
        }

        public bool UpdateWithRelations(Tasinmaz item, bool synchronizeDonor, bool synchronizeInsurance)
        {
            return UpdateWithRelations(item, synchronizeDonor, synchronizeInsurance, null, null, null);
        }

        public bool UpdateWithRelations(Tasinmaz item, bool synchronizeDonor, bool synchronizeInsurance,
            int? expectedDonationId, DateTime? originalDonationDate, DateTime? donationDate)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => item == null ? 0 : item.Id, () =>
            {
                using (SqlTransactionContext transaction = new SqlTransactionContext())
                {
                    RequireTransaction(transaction);
                    if (item == null || item.Id <= 0) return false;
                    DataTable property = repository.SelectById(item.Id, transaction, context);
                    if (property == null || property.Rows.Count == 0) return false;
                    if (expectedDonationId.HasValue)
                    {
                        UpdateDonationDate(item.Id, expectedDonationId.Value, originalDonationDate, donationDate, transaction);
                        if (donationDate.HasValue)
                            item.BagisYili = donationDate.Value.Year.ToString(CultureInfo.InvariantCulture);
                        else if (originalDonationDate.HasValue)
                            item.BagisYili = property.Rows[0].IsNull("BagisYili") ? null
                                : Convert.ToString(property.Rows[0]["BagisYili"], CultureInfo.InvariantCulture);
                    }
                    if (synchronizeDonor) SynchronizeDonor(item, transaction);
                    if (!Update(item, transaction)) return false;
                    if (synchronizeInsurance) SynchronizeInsurance(item, transaction);
                    transaction.Complete();
                    return true;
                }
            });
        }

        public int Save(Tasinmaz item, SqlTransactionContext transaction)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => item == null ? 0 : item.Id, () =>
            {
                RequireTransaction(transaction);
                if (item == null) throw new ArgumentNullException("item", "Kaydedilecek taşınmaz gereklidir.");
                item.OlusturmaTarihi = DateTime.Now;
                item.Olusturan = UtilityHelper.GetCurrentUserName();
                item.Id = repository.Insert(item, transaction, context);
                if (item.Id <= 0) throw new InvalidOperationException("Taşınmaz kaydı oluşturulamadı.");
                DataTable saved = repository.SelectById(item.Id, transaction, context);
                if (saved == null) throw new InvalidOperationException("Kaydedilen taşınmaz okunamadı.");
                RecordAudit("INSERT", item.Id, null, saved, transaction);
                return item.Id;
            });
        }

        public bool Update(Tasinmaz item, SqlTransactionContext transaction)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => item == null ? 0 : item.Id, () =>
            {
                RequireTransaction(transaction);
                if (item == null || item.Id <= 0) return false;
                DataTable oldValues = repository.SelectById(item.Id, transaction, context);
                Tasinmaz old = Map(oldValues);
                if (old == null) return false;
                item.OlusturmaTarihi = old.OlusturmaTarihi;
                item.Olusturan = old.Olusturan;
                item.DegistirmeTarihi = DateTime.Now;
                item.Degistiren = UtilityHelper.GetCurrentUserName();
                if (!repository.Update(item, transaction, context)) return false;
                DataTable saved = repository.SelectById(item.Id, transaction, context);
                if (saved == null) throw new InvalidOperationException("Güncellenen taşınmaz okunamadı.");
                RecordAudit("UPDATE", item.Id, oldValues, saved, transaction);
                return true;
            });
        }

        public List<string> UpdatePhotos(int id, IDictionary<string, string> photos)
        {
            if (photos.Count == 0) return new List<string>();

            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => id, () =>
            {
                using (SqlTransactionContext transaction = new SqlTransactionContext())
                {
                    RequireTransaction(transaction);
                    DataTable previous = repository.SelectById(id, transaction, context);
                    if (!SavePhotoChanges(id, photos, previous, transaction)) return null;

                    List<string> oldPhotos = photos.Keys
                        .Select(column => AuditValue(previous, column))
                        .Where(photo => !string.IsNullOrWhiteSpace(photo))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    transaction.Complete();
                    return oldPhotos;
                }
            });
        }

        public void RemoveUnusedPhotoFiles(IEnumerable<string> photos, Action<string> removeFile)
        {
            using (SqlTransactionContext transaction = new SqlTransactionContext())
            {
                RequireTransaction(transaction);
                foreach (string photo in photos)
                    if (repository.CanRemovePhotoFile(photo, transaction, context))
                        removeFile(photo);
                transaction.Complete();
            }
        }

        public bool RemovePhoto(int id, string column, string expectedPhoto, Action<string> removeFile)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => id, () =>
            {
                using (SqlTransactionContext transaction = new SqlTransactionContext())
                {
                    RequireTransaction(transaction);
                    DataTable previous = repository.SelectById(id, transaction, context);
                    if (!string.Equals(AuditValue(previous, column), expectedPhoto, StringComparison.Ordinal))
                        return false;

                    Dictionary<string, string> photos = new Dictionary<string, string> { { column, column } };
                    if (!SavePhotoChanges(id, photos, previous, transaction)) return false;

                    // Copies of a property can share the same file.
                    if (repository.CanRemovePhotoFile(expectedPhoto, transaction, context))
                        removeFile(expectedPhoto);

                    transaction.Complete();
                    return true;
                }
            });
        }

        private bool SavePhotoChanges(int id, IDictionary<string, string> photos, DataTable previous, SqlTransactionContext transaction)
        {
            if (previous == null || previous.Rows.Count == 0) return false;
            if (!repository.UpdatePhotos(id, photos, DateTime.Now, UtilityHelper.GetCurrentUserName(), transaction, context)) return false;

            DataTable saved = repository.SelectById(id, transaction, context);
            if (saved == null) throw new InvalidOperationException("Güncellenen taşınmaz okunamadı.");
            RecordAudit("UPDATE", id, previous, saved, transaction);
            return true;
        }

        public bool Delete(Tasinmaz item, SqlTransactionContext transaction)
        {
            return PortalLogContext.ExecuteForEntity(context, "Tasinmaz", () => item == null ? 0 : item.Id, () =>
            {
                RequireTransaction(transaction);
                if (item == null || item.Id <= 0) return false;
                DataTable oldValues = repository.SelectById(item.Id, transaction, context);
                if (oldValues == null) return false;
                // Hold dependency locks until the delete and its audit commit together.
                if (sectionRepository.SelectByTasinmazId(item.Id, transaction, context) != null ||
                    donationRepository.SelectByTasinmazId(item.Id, transaction, context) != null ||
                    contractRepository.SelectByTasinmazId(item.Id, transaction, context) != null ||
                    repairRepository.SelectByTasinmazId(item.Id, transaction, context) != null ||
                    insuranceService.GetLatestByTasinmazId(item.Id, transaction, context) != null) return false;
                if (!repository.Delete(item.Id, transaction, context)) return false;
                RecordAudit("DELETE", item.Id, oldValues, null, transaction);
                return true;
            });
        }

        private void UpdateDonationDate(int propertyId, int donationId, DateTime? originalDate, DateTime? newDate,
            SqlTransactionContext transaction)
        {
            DataTable previous = donationRepository.SelectByTasinmazId(propertyId, transaction, context);
            DataRow row = previous == null || previous.Rows.Count == 0 ? null : previous.Rows[0];
            if (row == null && donationId == 0 && !newDate.HasValue) return;
            if (row == null || Convert.ToInt32(row["Id"]) != donationId || row.Field<DateTime?>("BagisTarihi") != originalDate)
                throw new DBConcurrencyException("Bağış kaydı değişti. Sayfayı yenileyip tekrar deneyiniz.");

            if (newDate == originalDate?.Date)
            {
                if (!newDate.HasValue || Convert.ToString(row["BagisYili"], CultureInfo.InvariantCulture)
                    == newDate.Value.Year.ToString(CultureInfo.InvariantCulture)) return;
                newDate = originalDate; // Preserve the time when only the stored year needs correction.
            }

            if (!donationRepository.UpdateDonationDate(donationId, propertyId, newDate, DateTime.Now,
                UtilityHelper.GetCurrentUserName(), transaction, context))
                throw new InvalidOperationException("Bağış tarihi güncellenemedi.");

            DataTable saved = donationRepository.SelectById(donationId, transaction, context);
            RecordRelationAudit("UPDATE", "Bagis", donationId, previous, saved, new[] { "BagisTarihi", "BagisYili" }, transaction);
        }

        private bool SynchronizeDonor(Tasinmaz item, SqlTransactionContext transaction)
        {
            RequireTransaction(transaction);
            Bagis donation = new Bagis().ToList<Bagis>(donationRepository.SelectByTasinmazId(item.Id, transaction, context)).FirstOrDefault();
            if (donation == null) return false;
            TasinmazBagisci donor = new TasinmazBagisci().ToList<TasinmazBagisci>(donorRepository.SelectById(donation.BagisciId, transaction, context)).FirstOrDefault();
            if (donor == null) return false;
            string name = donor.Adi + ' ' + donor.Soyadi;
            bool changed = item.BagisciId != donor.Id || !string.Equals(item.Bagisci, name, StringComparison.Ordinal);
            item.BagisciId = donor.Id;
            item.Bagisci = name;
            return changed;
        }

        private void SynchronizeInsurance(Tasinmaz item, SqlTransactionContext transaction)
        {
            RequireTransaction(transaction);
            Sigorta insurance = insuranceService.GetLatestByTasinmazId(item.Id, transaction, context);
            if (insurance == null)
            {
                insurance = new Sigorta { TasinmazId = item.Id, SigortaCinsi = item.SigortaDurumu };
                insuranceService.Save(insurance, transaction, context);
            }
            else if (!string.Equals(insurance.SigortaCinsi, item.SigortaDurumu, StringComparison.Ordinal))
            {
                insurance.SigortaCinsi = item.SigortaDurumu;
                if (!insuranceService.Update(insurance, transaction, context))
                    throw new InvalidOperationException("Taşınmazın sigorta bilgisi güncellenemedi.");
            }
        }

        private void RequireTransaction(SqlTransactionContext transaction)
        {
            if (transaction == null) throw new ArgumentNullException("transaction", "Veritabanı işlem bağlamı gereklidir.");
            if (context == null) throw new InvalidOperationException("Bu işlem için TBYS log bağlamı gereklidir.");
        }

        private void RecordAudit(string operation, int entityId, DataTable oldValues, DataTable current, SqlTransactionContext transaction)
        {
            RequireTransaction(transaction);
            PortalLogRepository log = new PortalLogRepository();
            int auditId = log.RecordAudit(context, operation, "Tasinmaz", entityId.ToString(CultureInfo.InvariantCulture), transaction);
            if (auditId == 0) return;
            if (auditId <= 0) return;
            // Keep personal names, addresses, document references and free text out of audit detail.
            foreach (string field in new[] { "IlId", "IlceId", "SigortaDurumu", "MulkiyetSekli", "KiraDurumu", "EdinmeSekli",
                "MuhasebeyeKayitliDeger", "TahminiRayicDegeri", "EmlakBeyanDegeri", "YaklasikPiyasaDegeri", "TapuTarihi",
                "KullanimSekli", "EnvanterdeMi", "EnvantereGirisTarihi", "EnvanterdenCikmaSebebi", "EnvanterdenCikmaTarihi",
                "EnvanterdenCikmaBedeli", "BagisciId", "BagisYili", "Metrekare", "KirayaUygunluk", "KatMulkiyeti", "KatIrtifaki", "AltBolum",
                "ToplamMetrekare", "ZeminHisse", "BBBrutAlan", "BBNetAlan", "TapuIslemTarihi", "TapuKayitTarihi", "BagimsizBolumSayisi", "MalikSayisi", "SatisPlani" })
            {
                string oldValue = AuditValue(oldValues, field);
                string newValue = AuditValue(current, field);
                if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
                    log.RecordAuditChange(auditId, field, oldValue, newValue, transaction);
            }
        }

        private static string AuditValue(DataTable table, string field)
        {
            if (table == null || table.Rows.Count == 0 || table.Rows[0][field] == DBNull.Value) return null;
            object value = table.Rows[0][field];
            if (value is DateTime) return ((DateTime)value).ToString("o", CultureInfo.InvariantCulture);
            return value is decimal ? ((decimal)value).ToString("G29", CultureInfo.InvariantCulture)
                : Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private static Tasinmaz Map(DataTable table)
        {
            return new Tasinmaz().ToList<Tasinmaz>(table).FirstOrDefault();
        }
    }
}
