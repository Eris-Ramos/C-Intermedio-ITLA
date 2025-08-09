using NominaConsola;
class empleadoVenta : Empleado
{
    private int cantidadVendida;
        private decimal precioProducto;
        private decimal porcentajeComision;

        public empleadoVenta(int cantidadVendida, decimal precioProducto, decimal porcentajeComision)
        {
            this.cantidadVendida = cantidadVendida;
            this.precioProducto = precioProducto;
            this.porcentajeComision = porcentajeComision;
        }

        public override decimal CalcularPago()
        {
            decimal ventasTotales = cantidadVendida * precioProducto;
            return ventasTotales * porcentajeComision;
            
        }
        public override string ObtenerDetalles()
        {
            return $"{Nombre}: su pago semanal por venta es {CalcularPago():C}.";
        }
   }

