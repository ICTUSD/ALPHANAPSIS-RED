using DocumentFormat.OpenXml.Packaging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace CLINICA.BancoSangre.Utilitarios.Documentos
{
    public static class GeneraCarta
    {
        private static string plantillaWordOriginal = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla"), "plantillaWord.docx");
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
    }
}
