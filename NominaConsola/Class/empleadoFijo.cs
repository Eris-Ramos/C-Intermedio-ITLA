using NominaConsola;
class empleadoFijo : Empleado
    {
        private decimal sueldoBase;
        public empleadoFijo(decimal sueldoBase)
        {
            this.sueldoBase = sueldoBase;
        }
        public override decimal CalcularPago()
        {
            return sueldoBase;
        }

        public override string ObtenerDetalles()
        {
            return $"{Nombre}: su pago fijo semanal es {CalcularPago():C} como empleado fijo.";
        }


    }

