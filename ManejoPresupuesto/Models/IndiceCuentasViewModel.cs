namespace ManejoPresupuesto.Models
{
    public class IndiceCuentasViewModel
    {
        public string TipoCuenta { get; set; }
        public IEnumerable<Cuenta> Cuentas { get; set; } // que son los IEnumerable en realidad?
        public decimal Balance => Cuentas.Sum(x => x.Balance);
    }
}
