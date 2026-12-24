using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace CLINICA.BancoSangre.Proceso
{
    public partial class ProcesoService : ServiceBase
    {
        Timer _TEMPORIZADOR = new Timer();
        public ProcesoService()
        {
            InitializeComponent();
            _TEMPORIZADOR = new Timer();
            _TEMPORIZADOR.Interval = (Convert.ToDouble(Util.Get<string>("PeriodoTimerMilisecs")));
            _TEMPORIZADOR.Elapsed += new ElapsedEventHandler(OnElapsedTime);
        }

        protected override void OnStart(string[] args)
        {
            _TEMPORIZADOR.Start();
            // TODO: Add code here to start your service.
        }

        protected override void OnStop()
        {
            _TEMPORIZADOR.Stop();
            // TODO: Add code here to perform any tear-down necessary to stop your service.
        }

        private void OnElapsedTime(object sender, ElapsedEventArgs e)
        {
            EjecutarCargaCSV(e);
        }
        public void EjecutarCargaCSV(ElapsedEventArgs e)
        {
            try
            {

                ProcesarCargaCSV();
            }
            catch (Exception ex)
            {
                
                _TEMPORIZADOR.Enabled = true;
            }

            
        }

        public void ProcesarCargaCSV()
        {
            _TEMPORIZADOR.Enabled = false;

            //new NotificacionesCore().ProcesarEnvioNotificaciones();            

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

            _TEMPORIZADOR.Enabled = true;

        }
    }
}
