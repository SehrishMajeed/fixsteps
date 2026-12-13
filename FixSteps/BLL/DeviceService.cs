using System.Data;
using FixSteps.DAL;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public sealed class DeviceService
    {
        private readonly UserSession _user;
        private readonly DeviceRepository _repository = new DeviceRepository();
        public DeviceService(UserSession user) { _user=user; }
        public DataTable Search(string text) { Access.Require(_user,"Admin","Counter","Technician"); return _repository.Search(text??""); }
        public int Save(Device device)
        {
            Access.Require(_user,"Admin","Counter");
            if(device.CustomerID<=0) throw new ValidationException("CustomerID","Select a customer first.");
            device.Brand=Validator.Required(device.Brand,"Brand",40);
            device.Model=Validator.Required(device.Model,"Model",40);
            device.IMEI=(device.IMEI??"").Trim();
            if(!Validator.IsValidImei(device.IMEI)) throw new ValidationException("IMEI","Enter a 15-digit IMEI with a valid Luhn checksum.");
            device.Color=Validator.Optional(device.Color,"Color",20);
            device.AccessoriesLeft=Validator.Optional(device.AccessoriesLeft,"AccessoriesLeft",150);
            device.ConditionNotes=Validator.Optional(device.ConditionNotes,"ConditionNotes",200);
            return _repository.Save(device);
        }
        public void Delete(int id) { Access.Require(_user,"Admin","Counter"); _repository.Delete(id); }
    }
}
