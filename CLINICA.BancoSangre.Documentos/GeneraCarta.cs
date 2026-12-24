using DocumentFormat.OpenXml.Packaging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using CLINICA.BancoSangre.Utilitarios;
using CLINICA.BancoSangre.Entidades;

namespace CLINICA.BancoSangre.Documentos
{
    public static class GeneraCarta
    {
        private static string plantillaWordOriginal = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla"), "plantillaWord.docx");
        private static string plantillaWordResultadoTam = Util.Get<string>("BS.Plantilla.Tamizaje");  //Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla"), "plantillaCartaResultadoTam.docx");
        private static string plantillaWordDescansoMedico = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla"), "plantillaCartaDescansoMedico.docx");
        private static string destinationFile = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla"), "DocumentoWord.docx");
        private static string fileExport = HttpContext.Current.ApplicationInstance.Server.MapPath("~/Content/tmp");
        public static byte[] GenerarWord(string nombreCompletoDonante, string dniDonante, string nombreCompletoReceptor)
        {
            string plantillaXmlWord = null;
            System.IO.File.Copy(plantillaWordOriginal, destinationFile, true);
            Dictionary<string, string> llaves = new Dictionary<string, string>();
            var fecha = DateTime.Now;
            var fechaLarga = string.Format("{0} DE {1} {2}", fecha.ToString("dd"), fecha.ToString("MMMM"), fecha.ToString("yyyy"));
            llaves.Add("FLAG_DONANTE", nombreCompletoDonante.ToUpper());
            llaves.Add("FLAG_RECEPTOR", nombreCompletoReceptor.ToUpper());
            llaves.Add("FLAG_DENI_DONNATE", dniDonante);
            llaves.Add("FLAG_FECHA", fechaLarga.ToUpper());

            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(destinationFile, true))
            {
                plantillaXmlWord = null;
                using (System.IO.StreamReader sr = new System.IO.StreamReader(wordDoc.MainDocumentPart.GetStream()))
                {
                    plantillaXmlWord = sr.ReadToEnd();
                }

                foreach (KeyValuePair<string, string> item in llaves)
                {
                    System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex(item.Key);
                    plantillaXmlWord = reg.Replace(plantillaXmlWord, item.Value);
                }

                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(wordDoc.MainDocumentPart.GetStream(FileMode.Create)))
                {
                    sw.Write(plantillaXmlWord);
                }
            }
            var archivoBytes = File.ReadAllBytes(destinationFile);
            File.Delete(destinationFile);
            using (MemoryStream documentStream = new MemoryStream())
            {
                documentStream.Write(archivoBytes, 0, archivoBytes.Length);
                documentStream.Position = 0;
                documentStream.ToArray();
                return documentStream.ToArray();
            }
        }
        public static string GenerarFileWord(string nombreCompletoDonante, string dniDonante, string nombreCompletoReceptor)
        {

            string plantillaXmlWord = null;
            System.IO.File.Copy(plantillaWordOriginal, destinationFile, true);
            Dictionary<string, string> llaves = new Dictionary<string, string>();
            var fecha = DateTime.Now;
            var fechaLarga = string.Format("{0} DE {1} {2}", fecha.ToString("dd"), fecha.ToString("MMMM"), fecha.ToString("yyyy"));
            llaves.Add("FLAG_DONANTE", nombreCompletoDonante.ToUpper());
            llaves.Add("FLAG_RECEPTOR", nombreCompletoReceptor.ToUpper());
            llaves.Add("FLAG_DENI_DONNATE", dniDonante);
            llaves.Add("FLAG_FECHA", fechaLarga.ToUpper());



            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(destinationFile, true))
            {
                plantillaXmlWord = null;
                using (System.IO.StreamReader sr = new System.IO.StreamReader(wordDoc.MainDocumentPart.GetStream()))
                {
                    plantillaXmlWord = sr.ReadToEnd();
                }

                foreach (KeyValuePair<string, string> item in llaves)
                {
                    System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex(item.Key);
                    plantillaXmlWord = reg.Replace(plantillaXmlWord, item.Value);
                }

                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(wordDoc.MainDocumentPart.GetStream(FileMode.Create)))
                {
                    sw.Write(plantillaXmlWord);
                }
            }
            var archivoBytes = File.ReadAllBytes(destinationFile);
            File.Delete(destinationFile);
            using (MemoryStream documentStream = new MemoryStream())
            {
                documentStream.Write(archivoBytes, 0, archivoBytes.Length);
                documentStream.Position = 0;
                documentStream.ToArray();
                var fileName = string.Format("DocumentoGenerado_{0}.docx", dniDonante);
                fileExport = string.Format(@"{0}\{1}", fileExport, fileName);
                File.WriteAllBytes(fileExport, documentStream.ToArray());
                return fileName;
            }             
        }

        public static byte[] GenerarWordResultadoTamizaje(ResultadoTamizaje Data)
        {
            string plantillaXmlWord = null;
            System.IO.File.Copy(plantillaWordResultadoTam, destinationFile, true);
            Dictionary<string, string> llaves = new Dictionary<string, string>();
            var fecha = DateTime.Now;
            var fechaLarga = string.Format("{0} DE {1} {2}", fecha.ToString("dd"), fecha.ToString("MMMM"), fecha.ToString("yyyy"));
            llaves.Add("FLAG_DONANTE", Data.NombrePostulante.ToUpper());
            llaves.Add("FLAG_DENI_DONNATE", Data.NumeroDocumento);
            llaves.Add("FLAG_HIV", Data.TamizajeAntiVIHStr);
            llaves.Add("RESULT_HIV", Data.TamizajeAntiVIHStr == "REACTIVO" ? Data.ResultHIV : "");
            llaves.Add("FLAG_HTLV", Data.TamizajeAntiHTLVStr);
            llaves.Add("RESULT_HTLV", Data.TamizajeAntiHTLVStr == "REACTIVO" ? Data.ResultHTLV : "");
            llaves.Add("FLAG_CHAGAS", Data.TamizajeAntiChagasStr);
            llaves.Add("RESULT_CHAGAS", Data.TamizajeAntiChagasStr == "REACTIVO" ? Data.ResultChagas : "");
            llaves.Add("FLAG_SIFILIS", Data.TamizajeSifilisStr);
            llaves.Add("RESULT_SIFILIS", Data.TamizajeSifilisStr == "REACTIVO" ? Data.ResultSifilis : "");
            llaves.Add("FLAG_HEPATITIS", Data.TamizajeAntiVHCStr);
            llaves.Add("RESULT_HEPATITIS", Data.TamizajeAntiVHCStr == "REACTIVO" ? Data.ResultVHC : "");
            llaves.Add("FLAG_ANTICORE", Data.TamizajeAntiCoreVHBStr);
            llaves.Add("RESULT_ANTICORE", Data.TamizajeAntiCoreVHBStr == "REACTIVO" ? Data.ResultCoreVHB : "");
            llaves.Add("FLAG_HBSAG", Data.TamizajeHBSAgStr);
            llaves.Add("RESULT_HBSAG", Data.TamizajeHBSAgStr == "REACTIVO" ? Data.ResultHBSAg : "");
            llaves.Add("FLAG_FECHA", fechaLarga.ToUpper());

            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(destinationFile, true))
            {
                plantillaXmlWord = null;
                using (System.IO.StreamReader sr = new System.IO.StreamReader(wordDoc.MainDocumentPart.GetStream()))
                {
                    plantillaXmlWord = sr.ReadToEnd();
                }

                foreach (KeyValuePair<string, string> item in llaves)
                {
                    System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex(item.Key);
                    plantillaXmlWord = reg.Replace(plantillaXmlWord, item.Value);
                }

                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(wordDoc.MainDocumentPart.GetStream(FileMode.Create)))
                {
                    sw.Write(plantillaXmlWord);
                }
            }
            var archivoBytes = File.ReadAllBytes(destinationFile);
            File.Delete(destinationFile);
            using (MemoryStream documentStream = new MemoryStream())
            {
                documentStream.Write(archivoBytes, 0, archivoBytes.Length);
                documentStream.Position = 0;
                documentStream.ToArray();
                return documentStream.ToArray();
            }
        }

        public static byte[] GenerarWordDescansoMedico(string nombreCompletoDonante, string dniDonante, int nroHoras)
        {
            string plantillaXmlWord = null;
            System.IO.File.Copy(plantillaWordDescansoMedico, destinationFile, true);
            Dictionary<string, string> llaves = new Dictionary<string, string>();
            var fecha = DateTime.Now;
            var fechaLarga = string.Format("{0} DE {1} {2}", fecha.ToString("dd"), fecha.ToString("MMMM"), fecha.ToString("yyyy"));
            llaves.Add("FLAG_DONANTE", nombreCompletoDonante.ToUpper());
            llaves.Add("FLAG_DENI_DONNATE", dniDonante);
            llaves.Add("FLAG_HORA_LETRA", Util.EnLetras(nroHoras.ToString()));
            llaves.Add("FLAG_HORA", nroHoras.ToString());
            llaves.Add("FLAG_FECHA", fechaLarga.ToUpper());

            using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(destinationFile, true))
            {
                plantillaXmlWord = null;
                using (System.IO.StreamReader sr = new System.IO.StreamReader(wordDoc.MainDocumentPart.GetStream()))
                {
                    plantillaXmlWord = sr.ReadToEnd();
                }

                foreach (KeyValuePair<string, string> item in llaves)
                {
                    System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex(item.Key);
                    plantillaXmlWord = reg.Replace(plantillaXmlWord, item.Value);
                }

                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(wordDoc.MainDocumentPart.GetStream(FileMode.Create)))
                {
                    sw.Write(plantillaXmlWord);
                }
            }
            var archivoBytes = File.ReadAllBytes(destinationFile);
            File.Delete(destinationFile);
            using (MemoryStream documentStream = new MemoryStream())
            {
                documentStream.Write(archivoBytes, 0, archivoBytes.Length);
                documentStream.Position = 0;
                documentStream.ToArray();
                return documentStream.ToArray();
            }
        }
    }
}
