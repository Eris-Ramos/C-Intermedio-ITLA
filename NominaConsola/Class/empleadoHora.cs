
using NominaConsola;

class empleadoHora : Empleado
    {
        private decimal tarifaHora;
        private int horasTrabajadas;

        public empleadoHora (decimal tarifaHora, int horasTrabajadas)
        {
            this.tarifaHora = tarifaHora;
            this.horasTrabajadas = horasTrabajadas;
        }

        public override decimal CalcularPago()
        {
            decimal pago = 0;
            if (horasTrabajadas > 40)
            {
                int horasExtra = horasTrabajadas - 40;
                pago = (40 * tarifaHora) + (horasExtra * (tarifaHora * 1.5m));
            }
            else
            {
                pago = horasTrabajadas * tarifaHora;
            }
            return pago;
        
        }
        public override string ObtenerDetalles()
        {
            return $"{Nombre}: su pago semanal es {CalcularPago:C} como empleado por hora.";
        }
    }





