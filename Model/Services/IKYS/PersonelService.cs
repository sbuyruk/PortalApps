using DAO.Repositories.IKYS;
using DAO.Repositories.Ortak;
using DAO.Ortak;
using Model.IKYS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Globalization;
using Model.Ortak;
using Utility.Logging;

namespace Model.Services.IKYS
{
    public class PersonelService
    {
        private readonly PersonelRepository repository;

        public PersonelService() : this(new PersonelRepository())
        {
        }

        public PersonelService(PersonelRepository repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");
            this.repository = repository;
        }

        public Personel GetById(int id)
        {
            return MapSingle(repository.SelectById(id));
        }
        public Personel GetById(int id, PortalLogContext context)
        {
            return MapSingle(repository.SelectById(id, context));
        }
        public Personel GetById(int id, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            if (context == null) throw new ArgumentNullException("context");
            return MapSingle(repository.SelectById(id, transaction, context));
        }

        public List<Personel> GetAll()
        {
            return MapList(repository.SelectAll());
        }

        public Personel GetByUserName(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName)) return null;
            return MapSingle(repository.SelectByUserName(userName));
        }
        public Personel GetByUserName(string userName, PortalLogContext context)
        {
            if (string.IsNullOrWhiteSpace(userName)) return null;
            return MapSingle(repository.SelectByUserName(userName, context));
        }
        public Personel GetByUserName(string userName, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            if (context == null) throw new ArgumentNullException("context");
            if (string.IsNullOrWhiteSpace(userName)) return null;
            return MapSingle(repository.SelectByUserName(userName, transaction, context));
        }
        public bool TryRecordWebPartOpened(PortalLogContext context) { return new PortalLogRepository().TryRecordWebPartOpened(context); }

        public List<Personel> GetActiveEmployees(Personel.PersonelTipi personelTipi)
        {
            return MapList(repository.SelectActiveEmployees((int)personelTipi));
        }
        public List<Personel> GetActiveEmployees(Personel.PersonelTipi personelTipi, PortalLogContext context)
        {
            return MapList(repository.SelectActiveEmployees((int)personelTipi, context));
        }


        public int Save(Personel item, PortalLogContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            if (item == null) throw new ArgumentNullException("item");
            item.OlusturmaTarihi = DateTime.Now; item.Olusturan = UtilityHelper.GetCurrentUserName();
            using (SqlTransactionContext transaction = new SqlTransactionContext())
            {
                item.Id = Save(item, transaction, context);
                transaction.Complete();
            }
            return item.Id;
        }
        public int Save(Personel item, SqlTransactionContext transaction, PortalLogContext context)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            if (context == null) throw new ArgumentNullException("context");
            if (item == null) throw new ArgumentNullException("item");
            item.OlusturmaTarihi = DateTime.Now; item.Olusturan = UtilityHelper.GetCurrentUserName();
            item.Id = repository.Insert(item, transaction, context);
            if (item.Id <= 0) throw new InvalidOperationException("Personel kaydı oluşturulamadı.");
            int auditId = new PortalLogRepository().RecordAudit(context, "INSERT", "Personel", item.Id.ToString(CultureInfo.InvariantCulture), transaction);
            RecordChanges(null, item, auditId, transaction);
            return item.Id;
        }

        public bool Update(Personel item, PortalLogContext context)
        {
            if (context == null) throw new ArgumentNullException("context");
            if (item == null || item.Id <= 0) return false;
            using (SqlTransactionContext transaction = new SqlTransactionContext())
            {
                bool updated = Update(item, transaction, context);
                if (updated) transaction.Complete();
                return updated;
            }
        }
        public bool Update(Personel item, SqlTransactionContext transaction, PortalLogContext context)
        {
            return Update(item, transaction, context, false);
        }

        internal bool UpdateMatchedAccount(Personel item, SqlTransactionContext transaction, PortalLogContext context)
        {
            return Update(item, transaction, context, true);
        }

        private bool Update(Personel item, SqlTransactionContext transaction, PortalLogContext context, bool matching)
        {
            if (transaction == null) throw new ArgumentNullException("transaction");
            if (context == null) throw new ArgumentNullException("context");
            if (item == null || item.Id <= 0) return false;
            Personel old = MapSingle(repository.SelectById(item.Id, transaction, context));
            if (old == null) return false;
            if (!matching && !string.Equals(old.KullaniciAdi, item.KullaniciAdi, StringComparison.Ordinal))
            {
                // The former-personnel form also saves this entity. Only matching owns a managed login.
                if (PersonelAdRepository.IsManaged(item.Id, transaction)) return false;
                var owner = GetByUserName(item.KullaniciAdi, transaction, context);
                if (owner != null && owner.Id != item.Id) return false;
            }
            item.DegistirmeTarihi = DateTime.Now; item.Degistiren = UtilityHelper.GetCurrentUserName();
            if (!repository.Update(item, transaction, context)) return false;
            int auditId = new PortalLogRepository().RecordAudit(context, "UPDATE", "Personel", item.Id.ToString(CultureInfo.InvariantCulture), transaction);
            RecordChanges(old, item, auditId, transaction);
            return true;
        }

        public Personel GetActiveEmployee(int personelId) { return MapSingle(repository.SelectActiveEmployee(personelId)); }
        public DataTable GetActiveEmployeesByUnitReturnDataTable(int birimId, Personel.PersonelTipi type) { return repository.SelectActiveEmployeesByUnit(birimId, (int)type, type == Personel.PersonelTipi.Tumu); }
        public List<Personel> GetActiveEmployeesByUnit(int birimId, Personel.PersonelTipi type) { return MapList(repository.SelectActiveEmployeesByUnit(birimId, (int)type, type == Personel.PersonelTipi.Tumu)); }
        public List<Personel> GetActiveEmployeesByRegion(int bolgeId) { return MapList(repository.SelectActiveEmployeesByRegion(bolgeId)); }
        public DataTable GetActiveEmployeesReturnDataTable(Personel.PersonelTipi type) { return repository.SelectActiveEmployeesReturnDataTable((int)type, type == Personel.PersonelTipi.Tumu); }
        public DataTable GetPersonelReturnDataTable(int personelId) { return repository.SelectPersonelReturnDataTable(personelId); }
        public DataTable GetPersonelReturnDataTable(int personelId, PortalLogContext context)
        { return repository.SelectPersonelReturnDataTable(personelId, context); }
        public DataTable GetCalendarCelebrations(PortalLogContext context) { return repository.SelectCalendarCelebrations((int)Personel.PersonelTipi.Kadrolu, context); }
        public DataTable GetEmployeeListReturnDataTable(Personel.PersonelTipi type) { return repository.SelectEmployeeListReturnDataTable((int)type, type == Personel.PersonelTipi.Tumu); }
        public DataTable GetEmployeeListReturnDataTable(Personel.PersonelTipi type, PortalLogContext context)
        { return repository.SelectEmployeeListReturnDataTable((int)type, type == Personel.PersonelTipi.Tumu, context); }
        public DataTable GetFormerEmployeeListReturnDataTable() { return repository.SelectFormerEmployeeListReturnDataTable(); }
        public DataTable GetFormerEmployeeListReturnDataTable(PortalLogContext context)
        { return repository.SelectFormerEmployeeListReturnDataTable(context); }
        public DataTable GetManagers() { return repository.SelectManagers(); }
        public List<Personel> GetSchemaManagers(PortalLogContext context) { return MapList(repository.SelectSchemaManagers(context)); }
        public List<Personel> GetSchemaActiveManagers(PortalLogContext context) { return MapList(repository.SelectSchemaActiveManagers(context)); }
        public DataTable GetSchemaEmployees(PortalLogContext context) { return repository.SelectSchemaEmployees(context); }
        public DataTable GetActiveEmployeesReturnDT() { return repository.SelectActiveEmployeesReturnDT(); }
        public DataTable GetActiveEmployeesReturnDT(PortalLogContext context)
        { return repository.SelectActiveEmployeesReturnDT(context); }
        public DataTable GetActiveEmployeesByUnitReturnDT(string ids) { return repository.SelectActiveEmployeesByUnitReturnDataTable(ParseIds(ids), IsAllUnits(ids)); }
        public DataTable GetActiveEmployeesByUnitReturnDT(string ids, PortalLogContext context)
        { return repository.SelectActiveEmployeesByUnitReturnDataTable(ParseIds(ids), IsAllUnits(ids), context); }
        public List<Personel> GetActiveEmployeesByUnitReturnList(string ids) { return MapList(repository.SelectActiveEmployeesByUnitReturnList(ParseIds(ids), IsAllUnits(ids))); }
        public List<Personel> GetByBirthday(int gun, int ay) { return MapList(repository.SelectByDogumGunu(gun, ay)); }
        public List<Personel> GetByBirthday(int gun, int ay, PortalLogContext context)
        { return MapList(repository.SelectByDogumGunu(gun, ay, context)); }
        public List<Personel> GetByMarriageDate(int gun, int ay) { return MapList(repository.SelectByEvlilikTarihi(gun, ay)); }
        public List<Personel> GetByMarriageDate(int gun, int ay, PortalLogContext context)
        { return MapList(repository.SelectByEvlilikTarihi(gun, ay, context)); }
        public DataTable GetUnselectedMeetingParticipants(int toplantiId) { return repository.SelectUnselectedMeetingParticipants(toplantiId); }
        public DataTable GetUnselectedMeetingParticipants(int toplantiId, PortalLogContext context)
        { return repository.SelectUnselectedMeetingParticipants(toplantiId, context); }
        public List<Personel> GetMeetingParticipants(int toplantiId, bool bilgiVerildi) { return MapList(repository.SelectMeetingParticipants(toplantiId, bilgiVerildi)); }
        public List<Personel> GetMeetingParticipants(int toplantiId, bool bilgiVerildi, PortalLogContext context)
        { return MapList(repository.SelectMeetingParticipants(toplantiId, bilgiVerildi, context)); }
        private static void RecordChanges(Personel old, Personel current, int auditId, SqlTransactionContext transaction)
        {
            if (auditId == 0) return;
            PortalLogRepository log = new PortalLogRepository();
            AddChange(log, auditId, "PerId", old == null ? null : old.PerId.ToString(CultureInfo.InvariantCulture), current == null ? null : current.PerId.ToString(CultureInfo.InvariantCulture), transaction);
            AddChange(log, auditId, "SicilNo", old == null ? null : old.SicilNo.ToString(CultureInfo.InvariantCulture), current == null ? null : current.SicilNo.ToString(CultureInfo.InvariantCulture), transaction);
            AddChange(log, auditId, "Tahsili", old == null ? null : old.Tahsili.ToString(CultureInfo.InvariantCulture), current == null ? null : current.Tahsili.ToString(CultureInfo.InvariantCulture), transaction);
            AddChange(log, auditId, "Tipi", old == null ? null : old.Tipi.ToString(CultureInfo.InvariantCulture), current == null ? null : current.Tipi.ToString(CultureInfo.InvariantCulture), transaction);
            AddChange(log, auditId, "Adi", old == null ? null : Convert.ToString(old.Adi, CultureInfo.InvariantCulture), current == null ? null : Convert.ToString(current.Adi, CultureInfo.InvariantCulture), transaction);
            AddChange(log, auditId, "Soyadi", old == null ? null : Convert.ToString(old.Soyadi, CultureInfo.InvariantCulture), current == null ? null : Convert.ToString(current.Soyadi, CultureInfo.InvariantCulture), transaction);
            AddChange(log, auditId, "KullaniciAdi", old == null ? null : Convert.ToString(old.KullaniciAdi, CultureInfo.InvariantCulture), current == null ? null : Convert.ToString(current.KullaniciAdi, CultureInfo.InvariantCulture), transaction);
            AddChange(log, auditId, "Asker_sivil", old == null ? null : Convert.ToString(old.Asker_sivil, CultureInfo.InvariantCulture), current == null ? null : Convert.ToString(current.Asker_sivil, CultureInfo.InvariantCulture), transaction);
        }
        private static void AddChange(PortalLogRepository log, int auditId, string field, string oldValue, string newValue, SqlTransactionContext transaction) { if (!string.Equals(oldValue, newValue, StringComparison.Ordinal)) log.RecordAuditChange(auditId, field, oldValue, newValue, transaction); }

        private static Personel MapSingle(DataTable dataTable)
        {
            return MapList(dataTable).FirstOrDefault();
        }

        private static List<Personel> MapList(DataTable dataTable)
        {
            return new Personel().ToList<Personel>(dataTable);
        }

        private static List<int> ParseIds(string value)
        {
            List<int> ids = new List<int>(); if (string.IsNullOrWhiteSpace(value) || value.Trim() == "0") return ids;
            foreach (string part in value.Split(',')) { int id; if (!int.TryParse(part.Trim(), out id)) throw new ArgumentException("Birim ID listesi geçersiz bir değer içeriyor.", "value"); ids.Add(id); }
            return ids;
        }
        private static bool IsAllUnits(string value) { return !string.IsNullOrWhiteSpace(value) && value.Trim() == "0"; }

        public List<Personel> GetAll(PortalLogContext context)
        {
            return MapList(repository.SelectAll(context));
        }

        public Personel GetActiveEmployee(int personelId, PortalLogContext context)
        { return MapSingle(repository.SelectActiveEmployee(personelId, context)); }

        public DataTable GetActiveEmployeesByUnitReturnDataTable(int birimId, Personel.PersonelTipi type, PortalLogContext context)
        { return repository.SelectActiveEmployeesByUnit(birimId, (int)type, type == Personel.PersonelTipi.Tumu, context); }

        public List<Personel> GetActiveEmployeesByUnit(int birimId, Personel.PersonelTipi type, PortalLogContext context)
        { return MapList(repository.SelectActiveEmployeesByUnit(birimId, (int)type, type == Personel.PersonelTipi.Tumu, context)); }

        public List<Personel> GetActiveEmployeesByRegion(int bolgeId, PortalLogContext context)
        { return MapList(repository.SelectActiveEmployeesByRegion(bolgeId, context)); }

        public DataTable GetActiveEmployeesReturnDataTable(Personel.PersonelTipi type, PortalLogContext context)
        { return repository.SelectActiveEmployeesReturnDataTable((int)type, type == Personel.PersonelTipi.Tumu, context); }

        public DataTable GetManagers(PortalLogContext context)
        { return repository.SelectManagers(context); }

        public List<Personel> GetActiveEmployeesByUnitReturnList(string ids, PortalLogContext context)
        { return MapList(repository.SelectActiveEmployeesByUnitReturnList(ParseIds(ids), IsAllUnits(ids), context)); }

    }
}
