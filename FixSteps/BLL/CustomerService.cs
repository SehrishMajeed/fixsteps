using System.Collections.Generic;
using FixSteps.DAL;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public sealed class CustomerService
    {
        private readonly UserSession _user;
        private readonly CustomerRepository _repository = new CustomerRepository();
        public CustomerService(UserSession user) { _user=user; }
        public List<Customer> Search(string text) { Access.Require(_user,"Admin","Counter","Technician"); return _repository.Search((text??"").Trim()); }
        public int Save(Customer customer)
        {
            Access.Require(_user,"Admin","Counter");
            customer.FullName=Validator.Name(customer.FullName);
            customer.Phone=Validator.Phone(customer.Phone);
            customer.Email=Validator.Email(customer.Email);
            customer.Address=Validator.Optional(customer.Address,"Address",150);
            return _repository.Save(customer);
        }
        public void Delete(int id) { Access.Require(_user,"Admin","Counter"); _repository.Delete(id); }
    }
}
