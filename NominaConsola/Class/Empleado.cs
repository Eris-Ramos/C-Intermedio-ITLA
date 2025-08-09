

namespace NominaConsola
{

    abstract class Empleado
    {  
       public  string Nombre { get; set; }
    
    
     public abstract decimal 
            CalcularPago();
     public abstract string 
            ObtenerDetalles();

    }


}   