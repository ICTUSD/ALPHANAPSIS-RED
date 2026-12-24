using System;
using System.Windows.Forms;
namespace CLINICA.Conector.Service
{
    public class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.Run(new frmInterfazMaglumi2000());
        }
    }
}
