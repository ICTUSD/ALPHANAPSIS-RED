using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Proceso
{
    [RunInstaller(true)]
    public partial class Installer1 : System.Configuration.Install.Installer
    {
        private ServiceProcessInstaller process;
        private ServiceInstaller service;

        public Installer1()
        {
            process = new ServiceProcessInstaller();
            process.Account = ServiceAccount.LocalSystem;

            service = new ServiceInstaller();
            service.ServiceName = "USD LAB EjecucionProcesos";
            service.DisplayName = "USD LAB - Ejecucion de Procesos Carga Fracc.";
            service.Description = "USD LAB - Ejecucion de Procesos Carga Fracc.";

            service.StartType = ServiceStartMode.Automatic;

            this.Installers.Add(process);
            this.Installers.Add(service);

            InitializeComponent();
        }

        public override void Uninstall(System.Collections.IDictionary savedState)
        {
            base.Uninstall(savedState);
        }

        public override void Rollback(System.Collections.IDictionary savedState)
        {
            base.Rollback(savedState);
        }
    }
}
