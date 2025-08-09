
using NominaConsola;

class empleadoFijoVendedor : Empleado
    {
        private decimal sueldoBase;
        private int cantidadVendida;
        private decimal precioProducto;
        private decimal porcentajeComision;
        public empleadoFijoVendedor(decimal sueldoBase, int cantidadVendida, decimal precioProducto, decimal porcentajeComision)
        {
            this.sueldoBase = sueldoBase;
            this.cantidadVendida = cantidadVendida;
            this.precioProducto = precioProducto;
            this.porcentajeComision = porcentajeComision;
        }
        public override decimal CalcularPago()
        {
            decimal ventasTotales = cantidadVendida * precioProducto;
            decimal comision = ventasTotales * (porcentajeComision);
            decimal bonificacion = sueldoBase * 0.10m; // Bonificación del 10% del sueldo base
            return sueldoBase + comision + bonificacion;
        }
        public override string ObtenerDetalles()
        {
            return $"{Nombre}: su pago semanal es {CalcularPago():C} como empleado fijo y vendedor (incluye pago de comision por venta y bonificacion de empleado fijo).";
        }
    }

