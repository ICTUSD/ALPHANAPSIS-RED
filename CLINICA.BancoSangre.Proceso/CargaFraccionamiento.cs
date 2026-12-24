using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Proceso
{
    public class CargaFraccionamiento
    {
        static string programa001 = Util.Get<string>("BS.Programa.001");
        static string programa002 = Util.Get<string>("BS.Programa.002");
        static string programa003 = Util.Get<string>("BS.Programa.003");

        public static void CargarCSVFracc()
        {

            string folderPath = Util.Get<string>("BS.RutaEnvio.CSV");
            string folderProc = Util.Get<string>("BS.RutaProcesado.CSV");

            var registrosCompletos = new List<CSVInterface>();

            string[] csvFiles = Directory.GetFiles(folderPath, "*.csv");

            foreach (string filePath in csvFiles)
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (!string.IsNullOrEmpty(line))
                    {
                        string[] data = line.Split(',');

                        if (Util.EsNumero(data[1], false))
                        {
                            try
                            {
                                string codDonante = data[10].ToString().Substring(4, data[10].Length - 4);
                                if (data[2].ToString().Trim() == programa001)
                                {
                                    registrosCompletos.Add(
                                        new CSVInterface()
                                        {
                                            CodDonante = codDonante,
                                            HemoId = Util.Get<int>("BS.HemoId.PGLOB"),
                                            Volumen = decimal.Parse(data[6]),
                                            Usuario = data[11].ToString().Trim()
                                        });

                                    registrosCompletos.Add(
                                    new CSVInterface()
                                    {
                                        CodDonante = codDonante,
                                        HemoId = Util.Get<int>("BS.HemoId.PLASMA"),
                                        Volumen = decimal.Parse(data[3]),
                                        Usuario = data[11].ToString().Trim()
                                    });

                                }

                                if (data[2].ToString().Trim() == programa002)
                                {
                                    registrosCompletos.Add(
                                    new CSVInterface()
                                    {
                                        CodDonante = codDonante,
                                        HemoId = Util.Get<int>("BS.HemoId.PLT"),
                                        Volumen = decimal.Parse(data[5]),
                                        Usuario = data[11].ToString().Trim()
                                    });

                                }
                                if (data[2].ToString().Trim() == programa003)
                                {
                                    registrosCompletos.Add(
                                    new CSVInterface()
                                    {
                                        CodDonante = codDonante,
                                        HemoId = Util.Get<int>("BS.HemoId.CRIO"),
                                        Volumen = decimal.Parse(data[4]),
                                        Usuario = data[11].ToString().Trim()
                                    });

                                }
                            }
                            catch (Exception ex)
                            {
                                var exm = ex.Message;
                            }
                        }
                      
                    }
                }
                                
                ServiceManager<BSAnalisisSvc>.Provider.CargarFreaccionamientoINT(registrosCompletos);

                var name = DateTime.Now.ToString("yyyyMMdd_HHmmss")+".csv";

                File.Move(filePath, Path.Combine(folderProc, name));

            }
        }
    }
}
