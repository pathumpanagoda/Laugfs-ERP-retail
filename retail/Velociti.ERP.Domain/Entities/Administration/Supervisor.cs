namespace Retail.ERP.Domain.Entities.Administration
{
    public class Supervisor
    {
        public int SupervisorId { get; set; }
        public string SupervisorName { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
    }
}
