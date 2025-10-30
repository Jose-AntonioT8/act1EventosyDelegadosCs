using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act1EventosyDelegadods
{

    public class VentaEventArgs : EventArgs
    {
        public string Producto { get; }
        public decimal Precio { get; }

        public VentaEventArgs(string producto, decimal precio)
        {
            Producto = producto;
            Precio = precio;
        }
    }

    public class RegistroVentas
    {
        public event EventHandler<VentaEventArgs> VentaRealizada;

        public void ProcesarVenta(string producto, decimal precio)
        {
            Console.WriteLine($"\nVenta Iniciada: {producto} precio: ${precio:N2}");
            OnVentaRealizada(new VentaEventArgs(producto, precio));
        }

        protected virtual void OnVentaRealizada(VentaEventArgs e)
        {
            VentaRealizada?.Invoke(this, e);
        }
    }

    public class ServicioRegistro
    {
        public void RegistrarVenta(object sender, VentaEventArgs e)
        {
            Console.WriteLine($"Venta registrada. Producto: {e.Producto}, Precio: ${e.Precio:N2}");
        }
    }

    public class ServicioNotificacion
    {
        public void EnviarNotificacionVenta(object sender, VentaEventArgs e)
        {
            Console.WriteLine($"Notificación enviada: {e.Producto}.");
        }
    }

    public class Program
    {
        public static void Main()
        {
            RegistroVentas registro = new RegistroVentas();
            ServicioRegistro servicioRegistro = new ServicioRegistro();
            ServicioNotificacion servicioNotificacion = new ServicioNotificacion();
            registro.VentaRealizada += servicioRegistro.RegistrarVenta;
            registro.VentaRealizada += servicioNotificacion.EnviarNotificacionVenta;
            registro.ProcesarVenta("Paco", 1250.99m);
            registro.ProcesarVenta("Cordobe", 49.50m);
            registro.VentaRealizada -= servicioNotificacion.EnviarNotificacionVenta;
        }
    }
}
