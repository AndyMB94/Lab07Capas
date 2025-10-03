using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using Data;

namespace Business
{
    public class BInvoice
    {
        public List<Invoice> Read()
        {
            var data = new DInvoice();
            return data.Read();
        }

        public void Create(Invoice invoice)
        {
            var data = new DInvoice();
            data.Create(invoice);
        }

        public void Update(Invoice invoice)
        {
            var data = new DInvoice();
            data.Update(invoice);
        }

        public void Delete(int invoiceId)
        {
            var data = new DInvoice();
            data.Delete(invoiceId);
        }
    }
}