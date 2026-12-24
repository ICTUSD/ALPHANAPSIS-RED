using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Proceso
{
    class Program
    {
        static void Main(string[] args)
        {
            if (Util.Get<int>("Servicio.Debug") == 1)
            {
               
                try
                {
                    var horaIni = Util.Get<string>("Hora.Inicio");
                    var horaFin = Util.Get<string>("Hora.Fin");

                    var fec = DateTime.Now;

                    var fecIni = Convert.ToDateTime(DateTime.Now.ToShortDateString() + " " + horaIni);
                    var fecFin = Convert.ToDateTime(DateTime.Now.ToShortDateString() + " " + horaFin);

                    CargaFraccionamiento.CargarCSVFracc();
                    
                }
                catch (Exception ex)
                {
                    
                }
            }
            else
            {
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                            {
                                new ProcesoService()
                            };
                ServiceBase.Run(ServicesToRun);
            }
        }
    }
}
