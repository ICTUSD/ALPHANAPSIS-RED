using CLINICA.BancoSangre.Entidades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Extensions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using CLINICA.BancoSangre.Utilitarios;

namespace CLINICA.BancoSangre.Documentos
{
    public class ReportesExcel
    {
        private static EstilosExcel ESTILOS;

        #region Reportes
        public byte[] ReporteListadoDonantes(List<Evaluacion> evaluaciones)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 10D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 12D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 20D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 25D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 15D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 15D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 15D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 20D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 20D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 40D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 8D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 10.2D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 9D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 10D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Donantes", string.Empty, 1);

                var eval = evaluaciones.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {                   
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    evaluaciones.Remove(eval);
                   
                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Completo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Sexo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Fecha Nacimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Estado Civil", string.Empty, ESTILOS.INDICE_CABECERA);
                //OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Ocupación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Tipo Documento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Número Documento", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Condición", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Factor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", k, TipoDato.Cadena, "Grupo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", k, TipoDato.Cadena, "Tipo Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", k, TipoDato.Cadena, "Fecha Donación", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in evaluaciones)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.CodigoPostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.SexoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.FechaNacimientoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.EstadoCivil.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        //cell = new Cell();
                        //cell.DataType = CellValues.String;
                        //cell.CellValue = new CellValue(item.Postulante.Ocupacion);
                        //cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        //newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDocumento.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NumeroDocumento);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.EstadoEvaluacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NumeroLoteDonante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Factor.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Grupo.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDonacion.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteConsultaDonantes(List<QryConsultaDonates> evaluaciones)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 10D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 35D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 10D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 35D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 8D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 15D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 15D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 10D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 10D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 45D, CustomWidth = true };

                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 15D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 15D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 15D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 10D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 30D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 15D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 8D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 9D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 10D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Consulta de Donantes", string.Empty, 1);

                var eval = evaluaciones.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    evaluaciones.Remove(eval);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Fecha", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Paciente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Donante", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Sexo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Tipo Documento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Número Documento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Edad", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "G.S", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Dirección", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", k, TipoDato.Cadena, "Tipo Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", k, TipoDato.Cadena, "Tipo Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", k, TipoDato.Cadena, "Evaluación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "N", k, TipoDato.Cadena, "Fecha Exclusión", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "O", k, TipoDato.Cadena, "Tipo Exclusión", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "P", k, TipoDato.Cadena, "Tamizaje", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "Q", k, TipoDato.Cadena, "Celular", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in evaluaciones)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaEvaluacion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Paciente);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Lote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Donante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Sexo);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        //cell = new Cell();
                        //cell.DataType = CellValues.String;
                        //cell.CellValue = new CellValue(item.Postulante.Ocupacion);
                        //cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        //newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TipoDocumento);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NumeroDocumento);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Edad);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.GS);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Direccion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TipoDonacion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TipoParentesco);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Evaluacion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaExlusion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Exclusion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Tamizaje);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Celular);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteListadoDonantesPorReceptor(List<Evaluacion> evaluaciones)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 10D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 12D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 20D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 20D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 12D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 12D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 17D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 18D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 20D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 40D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 40D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 8D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 10.2D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 9D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Donantes por Receptor", string.Empty, 1);

                var eval = evaluaciones.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    evaluaciones.Remove(eval);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Donante Nombre Completo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Sexo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Fecha Nacimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Estado Civil", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Ocupación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Tipo Documento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Número Documento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Grupo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", k, TipoDato.Cadena, "Factor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", k, TipoDato.Cadena, "Tipo Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", k, TipoDato.Cadena, "Fecha Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "N", k, TipoDato.Cadena, "Receptor Nombre Completo", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in evaluaciones)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.CodigoPostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.SexoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.FechaNacimientoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.EstadoCivil.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Ocupacion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDocumento.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NumeroDocumento);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NumeroLoteDonante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Grupo.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Factor.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDonacion.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Receptor.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);
                        

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }
        public byte[] ReporteHemocomponentes(List<BSFraccionamiento> fraccionamientos)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 10D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 25D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 25D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 15D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 20D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 40D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 17D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 18D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 34D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 34D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 40D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 8D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 10.2D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 9D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Hemocomponentes", string.Empty, 1);

                var fracc = fraccionamientos.FirstOrDefault(o => o.TotalRegistros != null);
                if (fracc != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, fracc.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, fracc.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    fraccionamientos.Remove(fracc);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Abreviatura", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Fecha Fraccionamiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Fecha Vencimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Días Vigencia", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Vigente?", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Estado", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Motivo Eliminación", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in fraccionamientos)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Correlativo.CodigoAutogenerado);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Abreviatura);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaVencimientoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.VigenciaStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.EstadoHemocomponenteStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.EstadoEliminado);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.MotivoEliminacion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }
        public byte[] ReporteStockHemocomponentes(List<AlmacenRegistro> almacenRegistro)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 15D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 15D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 15D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 20D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 12D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 12D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 17D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 18D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 34D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 34D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 40D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 8D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 10.2D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 9D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };               

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Stock Hemocomponentes", string.Empty, 1);

                var alm = almacenRegistro.FirstOrDefault(o => o.TotalRegistros != null);
                if (alm != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, alm.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, alm.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    almacenRegistro.Remove(alm);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Abreviatura", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Factor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Grupo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Fecha Fraccionamiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Fecha Vencimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Stock", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Vigencia", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", k, TipoDato.Cadena, "Estado", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in almacenRegistro)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Correlativo.CodigoAutogenerado);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Abreviatura);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Factor);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Grupo);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaVencimientoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Stock.ToString());
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.VigenciaStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.EstadoHemocomponenteStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);


                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }
        public byte[] ReporteSalidaReceptor(List<ReceptorMovimiento> receptorMovimiento)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 10D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 25D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 25D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 25D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 20D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 12D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 12D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 17D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 18D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 34D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 34D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 40D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 8D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 10.2D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 9D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Transfusiones Receptor", string.Empty, 1);

                var recepm = receptorMovimiento.FirstOrDefault(o => o.TotalRegistros != null);
                if (recepm != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, recepm.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, recepm.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    receptorMovimiento.Remove(recepm);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código Interno", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Receptor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Fecha Transfusión", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Código Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Consultorio", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in receptorMovimiento)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Receptor.CodigoInterno);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Receptor.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaMovimiento);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Correlativo.CodigoAutogenerado);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Consultorio);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }
        public byte[] ReporteDevolucionReceptor(List<ReceptorMovimiento> receptorMovimiento)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 10D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 25D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 25D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 25D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 20D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 12D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 12D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 17D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 18D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 34D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 34D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 40D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 8D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 10.2D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 9D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Reposiciones Receptor", string.Empty, 1);

                var recepm = receptorMovimiento.FirstOrDefault(o => o.TotalRegistros != null);
                if (recepm != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, recepm.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, recepm.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    receptorMovimiento.Remove(recepm);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código Interno", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Receptor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Fecha Reposición", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Nro de Bolsa", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Nombre Postulante", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in receptorMovimiento)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Receptor.CodigoInterno);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Receptor.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaMovimiento);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroBolsa);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombrePostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }
        public byte[] ReporteTrazabilidadTamizaje(List<BSAnalisis> trazabilidadTamizaje)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 18D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 18D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 20D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 15D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 40D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 40D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 40D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 40D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 17D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 18D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 34D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 34D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 40D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 8D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 10.2D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 9D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Trazabilidad Tamizaje", string.Empty, 1);

                var traz = trazabilidadTamizaje.FirstOrDefault(o => o.TotalRegistros != null);
                if (traz != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, traz.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, traz.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    trazabilidadTamizaje.Remove(traz);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Fecha Movimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Fecha Tamizaje", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Fecha Extracción", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Nro Bolsa", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Nombre Responsable", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Resultado Tamizaje", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Nombre Postulante", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Nombre Receptor", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in trazabilidadTamizaje)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaTamizajeStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaExtraccionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.AbreviaturaHemo);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());

                        newRow.AppendChild(cell);
                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroBolsa);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.UsuarioTamizaje.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TamizajeAptoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombrePostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombreReceptor);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);                        

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }
        public byte[] ReporteHemocomponentesTransfundidos(List<BSAnalisis> trazabilidadTamizaje)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 18D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 15D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 20D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 15D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 40D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 40D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 40D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 40D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 40D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 17D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 18D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 34D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 34D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 40D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 8D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 10.2D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 9D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Hemocomponentes Transfundidos", string.Empty, 1);

                var traz = trazabilidadTamizaje.FirstOrDefault(o => o.TotalRegistros != null);
                if (traz != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, traz.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, traz.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    trazabilidadTamizaje.Remove(traz);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Fecha Movimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Fecha Extracción", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Nro Bolsa", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Nombre Postulante", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Consultorio", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Nombre Receptor", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in trazabilidadTamizaje)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaExtraccionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.AbreviaturaHemo);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());

                        newRow.AppendChild(cell);
                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroBolsa);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);                                                

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombrePostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Consultorio.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombreReceptor);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteTrazabilidadHemo(List<BSAnalisis> trazabilidadHemo)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }
                
                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 40D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 18D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 40D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 15D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 15D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 15D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 40D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 15D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 18D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 40D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 15D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 40D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 15D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 40D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 15D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 40D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 15D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 15D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 40D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado de Trazabilidad Hemocomponente", string.Empty, 1);

                var traz = trazabilidadHemo.FirstOrDefault(o => o.TotalRegistros != null);
                if (traz != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, traz.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, traz.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    trazabilidadHemo.Remove(traz);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Postulante", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Resultado Evaluación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Usuario Extracción", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Fecha Extracción", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Nro Bolsa", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Usuario Tamizaje", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Fecha Tamizaje", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Resultado Tamizaje", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", k, TipoDato.Cadena, "Usuario Fracciona", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", k, TipoDato.Cadena, "Fecha Fracciona", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", k, TipoDato.Cadena, "Usuario Almacena", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "N", k, TipoDato.Cadena, "Fecha Almacenado", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "O", k, TipoDato.Cadena, "Usuario Compatibilidad", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "P", k, TipoDato.Cadena, "Fecha Compatibilidad", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "Q", k, TipoDato.Cadena, "Usuario Salida Hemo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "R", k, TipoDato.Cadena, "Fecha Salida Hemo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "S", k, TipoDato.Cadena, "Fecha Movimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "T", k, TipoDato.Cadena, "Nombre Receptor", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in trazabilidadHemo)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.AbreviaturaHemo);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombrePostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Evaluacion.EstadoEvaluacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.UsuarioExtraccion.NombreCompletoAlt);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaExtraccionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);
                        
                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroBolsa);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Evaluacion.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.UsuarioTamizaje.NombreCompletoAlt);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaTamizajeStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TamizajeAptoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.UsuarioFracciona.NombreCompletoAlt);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaFraccionaStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.UsuarioAlmacena.NombreCompletoAlt);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaAlmacenadoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.UsuarioPruebaComp.NombreCompletoAlt);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaPruebaComStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombreUserSalida);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaHemoSalidaStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);                        

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombreReceptor);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteListadoCondicionPostulante(List<Evaluacion> evaluaciones)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 10D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 12D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 20D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 25D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 15D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 15D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 15D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 20D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 20D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 40D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 8D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 10.2D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 9D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 10D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado Condición del Postulante", string.Empty, 1);

                var eval = evaluaciones.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    evaluaciones.Remove(eval);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Completo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Sexo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Fecha Nacimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Estado Civil", string.Empty, ESTILOS.INDICE_CABECERA);
                //OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Ocupación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Tipo Documento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Número Documento", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Condición", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Factor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", k, TipoDato.Cadena, "Grupo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", k, TipoDato.Cadena, "Tipo Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", k, TipoDato.Cadena, "Fecha Donación", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in evaluaciones)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.CodigoPostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.SexoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.FechaNacimientoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.EstadoCivil.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        //cell = new Cell();
                        //cell.DataType = CellValues.String;
                        //cell.CellValue = new CellValue(item.Postulante.Ocupacion);
                        //cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        //newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDocumento.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NumeroDocumento);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.EstadoEvaluacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NumeroLoteDonante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Factor.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Grupo.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDonacion.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteListadoMuestraEvaluada(List<Evaluacion> evaluaciones)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 10D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 12D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 20D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 25D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 15D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 15D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 15D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 20D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 20D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 40D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 8D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 10.2D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 9D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 10D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado Muestras Evaluadas", string.Empty, 1);

                var eval = evaluaciones.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    evaluaciones.Remove(eval);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Completo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Sexo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Fecha Nacimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Estado Civil", string.Empty, ESTILOS.INDICE_CABECERA);
                //OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Ocupación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Tipo Documento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Número Documento", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Condición", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Factor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", k, TipoDato.Cadena, "Grupo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", k, TipoDato.Cadena, "Tipo Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", k, TipoDato.Cadena, "Resultado Muestra Evaluada", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in evaluaciones)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.CodigoPostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.SexoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.FechaNacimientoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.EstadoCivil.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        //cell = new Cell();
                        //cell.DataType = CellValues.String;
                        //cell.CellValue = new CellValue(item.Postulante.Ocupacion);
                        //cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        //newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDocumento.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NumeroDocumento);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.EstadoEvaluacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NumeroLoteDonante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Factor.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Grupo.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDonacion.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TamizajeResultado);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteListadoReactividadMuestra(List<BSAnalisis> bsAnalisis)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 15D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 12D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 12D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 20D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 20D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 15D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 15D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 15D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 20D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 20D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 40D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 8D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 10.2D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 9D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 10D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado Reactividad Muestras", string.Empty, 1);

                var eval = bsAnalisis.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    bsAnalisis.Remove(eval);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Completo", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Condición", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Factor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Grupo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Tipo Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Tipo Prueba", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Reactividad", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Resultado Muestra Evaluada", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in bsAnalisis)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.CodigoPostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        
                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Evaluacion.EstadoEvaluacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Evaluacion.NumeroLoteDonante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Factor.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Grupo.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Evaluacion.TipoDonacion.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Prueba);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.ResultadoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TamizajeAptoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteListadoUnidadesAptas(List<Evaluacion> evaluaciones)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 18D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 38D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 15D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 12D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 12D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 20D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 20D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 20D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 15D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 15D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 15D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 20D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 20D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 40D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 8D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 10.2D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 9D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 10D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado Unidades Aptas", string.Empty, 1);

                var eval = evaluaciones.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    evaluaciones.Remove(eval);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Código", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Nombre Completo", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Condición", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Factor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Grupo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Tipo Donación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Resultado Muestra Evaluada", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Tipo Postulante", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in evaluaciones)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.CodigoPostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.NombreCompleto);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);
                        
                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.EstadoEvaluacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NumeroLoteDonante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Factor.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.Grupo.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Postulante.TipoDonacion.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TamizajeResultado);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.PrimeraDonacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteListadoUnidadesDespachadas(List<BSAnalisis> bsAnalisis)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 30D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 15D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 15D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 40D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 15D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 40D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 15D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 15D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 15D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 15D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 20D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 20D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 40D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 8D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 10.2D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 9D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 10D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado Unidades Despachadas", string.Empty, 1);

                var eval = bsAnalisis.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    bsAnalisis.Remove(eval);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Nombre Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Abreviatura", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Días Vigencia", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Fecha Vencimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Nombre Donante", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Nombre Receptor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Fecha Entrega", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Tipo Entrega", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in bsAnalisis)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Abreviatura);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);


                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.VigenciaStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.FechaVencimientoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombrePostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombreReceptor);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaCreacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.TipoEntregaStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);
                        
                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteListadoUnidadesEliminadas(List<BSFraccionamiento> bsFracc)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaReporte.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 30D, CustomWidth = true };
                Column column2 = new Column() { Min = (UInt32Value)2U, Max = (UInt32Value)2U, Width = 15D, CustomWidth = true };
                Column column3 = new Column() { Min = (UInt32Value)3U, Max = (UInt32Value)3U, Width = 15D, CustomWidth = true };
                Column column4 = new Column() { Min = (UInt32Value)4U, Max = (UInt32Value)4U, Width = 15D, CustomWidth = true };
                Column column5 = new Column() { Min = (UInt32Value)5U, Max = (UInt32Value)5U, Width = 40D, CustomWidth = true };
                Column column6 = new Column() { Min = (UInt32Value)6U, Max = (UInt32Value)6U, Width = 15D, CustomWidth = true };
                Column column7 = new Column() { Min = (UInt32Value)7U, Max = (UInt32Value)7U, Width = 15D, CustomWidth = true };
                Column column8 = new Column() { Min = (UInt32Value)8U, Max = (UInt32Value)8U, Width = 15D, CustomWidth = true };
                Column column9 = new Column() { Min = (UInt32Value)9U, Max = (UInt32Value)9U, Width = 40D, CustomWidth = true };
                Column column10 = new Column() { Min = (UInt32Value)10U, Max = (UInt32Value)10U, Width = 15D, CustomWidth = true };
                Column column11 = new Column() { Min = (UInt32Value)11U, Max = (UInt32Value)11U, Width = 20D, CustomWidth = true };
                Column column12 = new Column() { Min = (UInt32Value)12U, Max = (UInt32Value)12U, Width = 60D, CustomWidth = true };
                Column column13 = new Column() { Min = (UInt32Value)13U, Max = (UInt32Value)13U, Width = 20D, CustomWidth = true };
                Column column14 = new Column() { Min = (UInt32Value)14U, Max = (UInt32Value)14U, Width = 40D, CustomWidth = true };
                Column column15 = new Column() { Min = (UInt32Value)15U, Max = (UInt32Value)15U, Width = 8D, CustomWidth = true };
                Column column16 = new Column() { Min = (UInt32Value)16U, Max = (UInt32Value)16U, Width = 10.2D, CustomWidth = true };
                Column column17 = new Column() { Min = (UInt32Value)17U, Max = (UInt32Value)17U, Width = 10.2D, CustomWidth = true };
                Column column18 = new Column() { Min = (UInt32Value)18U, Max = (UInt32Value)18U, Width = 9D, CustomWidth = true };
                Column column19 = new Column() { Min = (UInt32Value)19U, Max = (UInt32Value)19U, Width = 10D, CustomWidth = true };
                Column column20 = new Column() { Min = (UInt32Value)20U, Max = (UInt32Value)20U, Width = 10D, CustomWidth = true };

                columns1.Append(column1);
                columns1.Append(column2);
                columns1.Append(column3);
                columns1.Append(column4);
                columns1.Append(column5);
                columns1.Append(column6);
                columns1.Append(column7);
                columns1.Append(column8);
                columns1.Append(column9);
                columns1.Append(column10);
                columns1.Append(column11);
                columns1.Append(column12);
                columns1.Append(column13);
                columns1.Append(column14);
                columns1.Append(column15);
                columns1.Append(column16);
                columns1.Append(column17);
                columns1.Append(column18);
                columns1.Append(column19);
                columns1.Append(column20);


                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Listado Unidades Eliminadas", string.Empty, 1);

                var eval = bsFracc.FirstOrDefault(o => o.TotalRegistros != null);
                if (eval != null)
                {
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 5, TipoDato.Cadena, eval.TotalRegistros.Descripcion, string.Empty, ESTILOS.INDICE_CABECERA_TOTAL_DETALLE);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", 5, TipoDato.Cadena, eval.TotalRegistros.NroRegistros.ToString(), string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);

                    bsFracc.Remove(eval);

                }

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", k, TipoDato.Cadena, "Nombre Hemocomponente", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", k, TipoDato.Cadena, "Abreviatura", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", k, TipoDato.Cadena, "Días Vigencia", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", k, TipoDato.Cadena, "Fecha Vencimiento", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", k, TipoDato.Cadena, "Nombre Donante", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", k, TipoDato.Cadena, "Grupo", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", k, TipoDato.Cadena, "Factor", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", k, TipoDato.Cadena, "Nro Lote", string.Empty, ESTILOS.INDICE_CABECERA);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", k, TipoDato.Cadena, "Usuario Eliminación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", k, TipoDato.Cadena, "Fecha Eliminación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", k, TipoDato.Cadena, "Tipo Eliminación", string.Empty, ESTILOS.INDICE_CABECERA);
                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", k, TipoDato.Cadena, "Motivo Eliminación", string.Empty, ESTILOS.INDICE_CABECERA);


                if (worksheetPart != null)
                {
                    SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
                    foreach (var item in bsFracc)
                    {
                        Row newRow = new Row();
                        Cell cell = new Cell();

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Nombre);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.Abreviatura);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);


                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.VigenciaStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Hemocomponente.FechaVencimientoStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NombrePostulante);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.GrupoSanguineo);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.Factor);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.NroLote);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.UsuarioEliminacion.NombreCompletoAlt);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.FechaEliminacionStr);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.TipoEliminacion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(item.MotivoEliminacion);
                        cell.StyleIndex = uint.Parse(ESTILOS.INDICE_DATOS.ToString());
                        newRow.AppendChild(cell);

                        sheetData.AppendChild(newRow);
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReporteListadoCondicionPostulantexEdad(List<ReportePostulantesxEdad> condiciones)
        {
            var ruta = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla/PlantillaPostulanteEdad.xlsx"));
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                //int k = 7;

                var sheetName = "Listado";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 2D, CustomWidth = true };
                columns1.Append(column1);

                OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "A", 3, TipoDato.Cadena, "Condición del Postulante por Edades", string.Empty, 1);

                if (worksheetPart != null)
                {
                    var iix = 8;
                    foreach (var item in condiciones)
                    {

                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, item.HTotal, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, item.MTotal, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, item.HNAPermVolu, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, item.HNATempVolu, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix, TipoDato.Numero, item.MNAPermVolu, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Numero, item.MNATempVolu, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", iix, TipoDato.Numero, item.HNAPermRepo, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", iix, TipoDato.Numero, item.HNATempRepo, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", iix, TipoDato.Numero, item.MNAPermRepo, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", iix, TipoDato.Numero, item.MNATempRepo, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "N", iix, TipoDato.Numero, item.HNAPermRemu, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "O", iix, TipoDato.Numero, item.HNATempRemu, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "P", iix, TipoDato.Numero, item.MNAPermRemu, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "Q", iix, TipoDato.Numero, item.MNATempRemu, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "R", iix, TipoDato.Numero, item.HNAPermAuto, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "S", iix, TipoDato.Numero, item.HNATempAuto, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "T", iix, TipoDato.Numero, item.MNAPermAuto, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "U", iix, TipoDato.Numero, item.MNATempAuto, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "V", iix, TipoDato.Numero, item.HAptos, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "W", iix, TipoDato.Numero, item.MAptos, string.Empty, ESTILOS.INDICE_CABECERA_DETALLE);
                        iix++;
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        public byte[] ReportePronHDonacionSangre(ReporteEstadisticaPronH donSangre)
        {
            donSangre = donSangre ?? new ReporteEstadisticaPronH();
            donSangre.FechaProceso = donSangre.FechaProceso ?? DateTime.Now.ToString("01/MM/yyyy");
            donSangre.ReporteCuadro_I = donSangre.ReporteCuadro_I ?? new List<ReporteCuadro_I>();
            donSangre.ReporteCuadro_II = donSangre.ReporteCuadro_II ?? new ReporteCuadro_II();
            donSangre.ReporteCuadro_III = donSangre.ReporteCuadro_III ?? new ReporteCuadro_III();
            donSangre.ReporteCuadro_IV = donSangre.ReporteCuadro_IV ?? new ReporteCuadro_IV();
            donSangre.ReporteCuadro_V = donSangre.ReporteCuadro_V ?? new ReporteCuadro_V();
            donSangre.ReporteCuadro_VI = donSangre.ReporteCuadro_VI ?? new ReporteCuadro_VI();
            donSangre.ReporteCuadro_VII = donSangre.ReporteCuadro_VII ?? new ReporteCuadro_VII();
            donSangre.ReporteCuadro_VIII = donSangre.ReporteCuadro_VIII ?? new List<ReporteCuadro_VIII>();
            donSangre.ReporteCuadro_XI = donSangre.ReporteCuadro_XI ?? new ReporteCuadro_XI();
            donSangre.ReporteCuadro_XII = donSangre.ReporteCuadro_XII ?? new List<ReporteCuadro_XII>();
            donSangre.ReporteCuadro_XIV = donSangre.ReporteCuadro_XIV ?? new List<ReporteCuadro_XIV>();

            var ruta = ObtenerRutaPlantillaPronahebas();
            MemoryStream documentStream = SpreadsheetReader.Copy(ruta);
            using (SpreadsheetDocument spreadSheet = SpreadsheetDocument.Open(documentStream, true))
            {

                Stylesheet stylesheet = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet;
                ESTILOS = ConfigurarEstilos(spreadSheet, stylesheet);

                //int k = 7;

                var sheetName = "Formato";
                WorksheetPart worksheetPart = OpenXMLUtilitarios.ObtenerHoja(spreadSheet.WorkbookPart, "Base", sheetName);

                //Definicion de columnas estáticas
                Columns columns1 = new Columns();
                SheetData sd = worksheetPart.Worksheet.Elements<SheetData>().FirstOrDefault();
                if ((sd != null))
                {
                    columns1 = worksheetPart.Worksheet.InsertBefore(new Columns(), sd);
                }
                else
                {
                    columns1 = new Columns();
                    worksheetPart.Worksheet.Append(columns1);
                }

                Column column1 = new Column() { Min = (UInt32Value)1U, Max = (UInt32Value)1U, Width = 2D, CustomWidth = true };
                columns1.Append(column1);


                if (worksheetPart != null)
                {
                    var iix = 11;
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Cadena, donSangre.FechaProceso, string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);


                    //CUADRO I
                    iix += 5;
                    foreach (var item in donSangre.ReporteCuadro_I)
                    {

                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix, TipoDato.Numero, item.PExcluidos == 0 ? "" : item.PExcluidos.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, item.PDiferidos == 0 ? "" : item.PDiferidos.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, item.DIncompleta == 0 ? "" : item.DIncompleta.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, item.DCompleta == 0 ? "" : item.DCompleta.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, item.PTotales == 0 ? "" : item.PTotales.ToString(), string.Empty, ESTILOS.INDICE_DATO_TOT_PRONH);

                        iix++;
                    }

                    iix += 5;
                    //CUADRO II
                    var cd_II = donSangre.ReporteCuadro_II;
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", iix, TipoDato.Numero, cd_II.Voluntaria.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix, TipoDato.Numero, cd_II.Reposicion.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, cd_II.Remunerado.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, cd_II.Total.ToString(), string.Empty, ESTILOS.INDICE_DATO_TOT_PRONH);

                    //CUADRO III
                    var cd_III = donSangre.ReporteCuadro_III;
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, cd_III.PesoBajo.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, cd_III.HemoBaja.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix, TipoDato.Numero, cd_III.AfeccMedica.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Numero, cd_III.AltoRiesgo.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", iix, TipoDato.Numero, cd_III.HistViajes.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", iix, TipoDato.Numero, cd_III.Otros.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", iix, TipoDato.Numero, cd_III.Total.ToString(), string.Empty, ESTILOS.INDICE_DATO_TOT_PRONH);

                    iix += 5;
                    //CUADRO IV
                    var cd_IV = donSangre.ReporteCuadro_IV;
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", iix, TipoDato.Numero, cd_IV.Hombres.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix, TipoDato.Numero, cd_IV.Mujeres.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, cd_IV.Total.ToString(), string.Empty, ESTILOS.INDICE_DATO_TOT_PRONH);

                    //CUADRO V
                    var cd_V = donSangre.ReporteCuadro_V;
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, cd_V.EdadMenor18.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, cd_V.EdadEntre18y24.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, cd_V.EdadEntre25y44.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix, TipoDato.Numero, cd_V.EdadEntre45y64.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Numero, cd_V.EdadMayor65.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);

                    iix += 5;
                    //CUADRO VI
                    var cd_VI = donSangre.ReporteCuadro_VI;
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", iix, TipoDato.Numero, cd_VI.VoluntariaPriDon.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix, TipoDato.Numero, cd_VI.VoluntariaRep.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, cd_VI.Reposicion.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, cd_VI.Remunerado.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, cd_VI.Total.ToString(), string.Empty, ESTILOS.INDICE_DATO_TOT_PRONH);

                    //CUADRO VII
                    var cd_VII = donSangre.ReporteCuadro_VII;
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, cd_VII.VoluntariaPriDon.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix, TipoDato.Numero, cd_VII.VoluntariaRep.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Numero, cd_VII.Reposicion.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", iix, TipoDato.Numero, cd_VII.Remunerado.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", iix, TipoDato.Numero, cd_VII.Total.ToString(), string.Empty, ESTILOS.INDICE_DATO_TOT_PRONH);

                    iix += 7;
                    //CUADRO VIII
                    foreach (var item in donSangre.ReporteCuadro_VIII)
                    {

                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix, TipoDato.Numero, item.VIHTAMI == 0 ? "" : item.VIHTAMI.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, item.VIHREAC == 0 ? "" : item.VIHREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, item.VIHGRIS == 0 ? "" : item.VIHGRIS.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, item.HBSAGTAMI == 0 ? "" : item.HBSAGTAMI.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, item.HBSAGREAC == 0 ? "" : item.HBSAGREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix, TipoDato.Numero, item.HBSAGGRIS == 0 ? "" : item.HBSAGGRIS.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Numero, item.HEPCTAMI == 0 ? "" : item.HEPCTAMI.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", iix, TipoDato.Numero, item.HEPCREAC == 0 ? "" : item.HEPCREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", iix, TipoDato.Numero, item.HEPCGRIS == 0 ? "" : item.HEPCGRIS.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", iix, TipoDato.Numero, item.ANTIHBCTAMI == 0 ? "" : item.ANTIHBCTAMI.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", iix, TipoDato.Numero, item.ANTIHBCREAC == 0 ? "" : item.ANTIHBCREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "N", iix, TipoDato.Numero, item.ANTIHBCGRIS == 0 ? "" : item.ANTIHBCGRIS.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);

                        var iixR = iix + 8;
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix + 8, TipoDato.Numero, item.HTLVTAMI == 0 ? "" : item.HTLVTAMI.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix + 8, TipoDato.Numero, item.HTLVREAC == 0 ? "" : item.HTLVREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix + 8, TipoDato.Numero, item.HTLVGRIS == 0 ? "" : item.HTLVGRIS.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix + 8, TipoDato.Numero, item.SIFTAMI == 0 ? "" : item.SIFTAMI.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix + 8, TipoDato.Numero, item.SIFREAC == 0 ? "" : item.SIFREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix + 8, TipoDato.Numero, item.SIFGRIS == 0 ? "" : item.SIFGRIS.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix + 8, TipoDato.Numero, item.CHAGASTAMI == 0 ? "" : item.CHAGASTAMI.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", iix + 8, TipoDato.Numero, item.CHAGASREAC == 0 ? "" : item.CHAGASREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", iix + 8, TipoDato.Numero, item.CHAGASGRIS == 0 ? "" : item.CHAGASGRIS.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", iix + 8, TipoDato.Numero, item.OTROSTAMI == 0 ? "" : item.OTROSTAMI.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", iix + 8, TipoDato.Numero, item.OTROSREAC == 0 ? "" : item.OTROSREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "N", iix + 8, TipoDato.Numero, item.OTROSGRIS == 0 ? "" : item.OTROSGRIS.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);

                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix + 17, TipoDato.Numero, item.UNIDNOREAC == 0 ? "" : item.UNIDNOREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix + 17, TipoDato.Numero, item.UNIDREAC == 0 ? "" : item.UNIDREAC.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);

                        iix++;
                    }

                    iix += 29;
                    //CUADRO XI
                    var cd_XI = donSangre.ReporteCuadro_XI;
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "B", iix, TipoDato.Numero, cd_XI.UnidColectadas.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix, TipoDato.Numero, cd_XI.NOAptas.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, cd_XI.NOFracc.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, cd_XI.Fraccionadas.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, cd_XI.GlobulosRojos.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, cd_XI.PlasmaFresco.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix, TipoDato.Numero, cd_XI.CrioPrecipitado.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Numero, cd_XI.Plaquetas.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", iix, TipoDato.Numero, cd_XI.PlaquetaAferesis.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", iix, TipoDato.Numero, cd_XI.GlobRojAferesis.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "L", iix, TipoDato.Numero, cd_XI.PlasmaAferesis.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                    OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "M", iix, TipoDato.Numero, cd_XI.TotalHemo.ToString(), string.Empty, ESTILOS.INDICE_DATO_TOT_PRONH);

                    iix += 5;
                    //CUADRO XII
                    foreach (var item in donSangre.ReporteCuadro_XII)
                    {
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "C", iix, TipoDato.Numero, item.NroPaciente == 0 ? "" : item.NroPaciente.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, item.SangreTotal == 0 ? "" : item.SangreTotal.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, item.GR == 0 ? "" : item.GR.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, item.PLASMA == 0 ? "" : item.PLASMA.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, item.CRIO == 0 ? "" : item.CRIO.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix, TipoDato.Numero, item.PLQ == 0 ? "" : item.PLQ.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Numero, item.AFEPLQ == 0 ? "" : item.AFEPLQ.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", iix, TipoDato.Numero, item.AFEGR == 0 ? "" : item.AFEGR.ToString(), string.Empty, item.FilaTotal ? ESTILOS.INDICE_DATO_TOT_PRONH : ESTILOS.INDICE_DATO_DET_PRONH);

                        iix++;

                        if (item.FilaTotal)
                        {
                            iix += 4;
                            OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, item.GR == 0 ? "" : item.GR.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                            OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, item.PLASMA == 0 ? "" : item.PLASMA.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                            OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, item.PLQ == 0 ? "" : item.PLQ.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                            OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, item.AFEPLQ == 0 ? "" : item.AFEPLQ.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                            iix += 1;
                            OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, item.GR == 0 ? "" : item.GR.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                            OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, item.PLASMA == 0 ? "" : item.PLASMA.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                            OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, item.PLQ == 0 ? "" : item.PLQ.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                            OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, item.AFEPLQ == 0 ? "" : item.AFEPLQ.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                        }
                    }

                    iix += 5;
                    //CUADRO XIV
                    foreach (var item in donSangre.ReporteCuadro_XIV)
                    {
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "D", iix, TipoDato.Numero, item.SangreTotal == 0 ? "" : item.SangreTotal.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "E", iix, TipoDato.Numero, item.GR == 0 ? "" : item.GR.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "F", iix, TipoDato.Numero, item.PLASMA == 0 ? "" : item.PLASMA.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "G", iix, TipoDato.Numero, item.CRIO == 0 ? "" : item.CRIO.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "H", iix, TipoDato.Numero, item.PLQ == 0 ? "" : item.PLQ.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "I", iix, TipoDato.Numero, item.AFEPLQ == 0 ? "" : item.AFEPLQ.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "J", iix, TipoDato.Numero, item.AFEGR == 0 ? "" : item.AFEGR.ToString(), string.Empty, ESTILOS.INDICE_DATO_DET_PRONH);
                        OpenXMLUtilitarios.SetCellValueOperacion(worksheetPart, "K", iix, TipoDato.Numero, item.Total == 0 ? "" : item.Total.ToString(), string.Empty, ESTILOS.INDICE_DATO_TOT_PRONH);
                        iix++;
                    }
                }
                PageMargins pageMargins1 = worksheetPart.Worksheet.GetFirstChild<PageMargins>();
                spreadSheet.Close();
            }
            documentStream.Position = 0;
            return documentStream.ToArray();
        }

        private string ObtenerRutaPlantillaPronahebas()
        {
            var rutaConfigurada = Util.Get<string>("BS.Plantilla.Pronahebas");

            if (!string.IsNullOrWhiteSpace(rutaConfigurada) && rutaConfigurada.StartsWith("~/", StringComparison.Ordinal))
            {
                rutaConfigurada = HttpContext.Current.ApplicationInstance.Server.MapPath(rutaConfigurada);
            }

            if (!string.IsNullOrWhiteSpace(rutaConfigurada) && File.Exists(rutaConfigurada))
            {
                return rutaConfigurada;
            }

            var rutaPlantilla = HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantilla");
            var rutasAlternativas = new[]
            {
                Path.Combine(rutaPlantilla, "PlantillaPronahebas_HDV01.xlsx"),
                Path.Combine(rutaPlantilla, "PlantillaPronahebas_HD.xlsx"),
                Path.Combine(rutaPlantilla, "PlantillaPronahebas.xlsx")
            };

            var rutaValida = rutasAlternativas.FirstOrDefault(File.Exists);
            if (!string.IsNullOrWhiteSpace(rutaValida))
            {
                return rutaValida;
            }

            throw new FileNotFoundException("No se encontró una plantilla válida para el reporte estadístico PRONAHEBAS.", rutaConfigurada);
        }

        #endregion
        public static EstilosExcel ConfigurarEstilos(SpreadsheetDocument spreadSheet, Stylesheet stylesheet)
        {
            var estilos = new EstilosExcel();

            CellFormat datosPronHFormatTot = new CellFormat()
            {
                FontId = Convert.ToUInt32(spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.Fonts.Count() - 1),
                FillId = (UInt32Value)6U,
                BorderId = (UInt32Value)1
            };
            Alignment alCabeceraPronHTot = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosPronHFormatTot.Append(alCabeceraPronHTot);
            stylesheet.CellFormats.AppendChild(datosPronHFormatTot);
            estilos.INDICE_DATO_TOT_PRONH = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            CellFormat datosPronHFormatDet = new CellFormat()
            {
                NumberFormatId = (UInt32Value)0U,
                FontId = Convert.ToUInt32(spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.Fonts.Count() - 1),
                FillId = (UInt32Value)0U,
                BorderId = (UInt32Value)1U,
                FormatId = (UInt32Value)0U
            };
            Alignment alCabeceraPronHDet = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosPronHFormatDet.Append(alCabeceraPronHDet);
            stylesheet.CellFormats.AppendChild(datosPronHFormatDet);
            estilos.INDICE_DATO_DET_PRONH = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;


            //Estilo para los datos
            CellFormat datosFormat = new CellFormat()
            {
                FontId = (UInt32Value)6U,
                FillId = (UInt32Value)0U
            };
            Alignment alCabecera1 = new Alignment() { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosFormat.Append(alCabecera1);
            stylesheet.CellFormats.AppendChild(datosFormat);
            estilos.INDICE_DATOS = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            CellFormat datosFormat4 = new CellFormat()
            {
                FontId = (UInt32Value)5U,
                FillId = (UInt32Value)8U,
                BorderId = (UInt32Value)1U
            };

            Alignment alCabecera4 = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosFormat4.Append(alCabecera4);
            stylesheet.CellFormats.AppendChild(datosFormat4);
            estilos.INDICE_CABECERA = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;


            //Estilo para la cabecera de los montos
            CellFormat cabeceraFormat = new CellFormat()
            {
                NumberFormatId = (UInt32Value)0U,
                FontId = (UInt32Value)4U,
                FillId = (UInt32Value)4U,
                BorderId = (UInt32Value)1U
            };
            Alignment alCabecera = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            cabeceraFormat.Append(alCabecera);
            stylesheet.CellFormats.AppendChild(cabeceraFormat);
            estilos.INDICE_CABECERA_DETALLE = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            //Estilo para el detalle de los montos
            CellFormat detalleFormat = new CellFormat()
            {
                NumberFormatId = (UInt32Value)4U,
                FontId = (UInt32Value)6U,
                FillId = (UInt32Value)0U,
                BorderId = (UInt32Value)0U
            };
            Alignment alDetalle = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center };
            detalleFormat.Append(alDetalle);
            stylesheet.CellFormats.AppendChild(detalleFormat);
            estilos.INDICE_DATOS_DETALLE = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            //Estilo para el detalle de los montos
            CellFormat detalleFormatx = new CellFormat()
            {
                NumberFormatId = (UInt32Value)0U,
                FontId = (UInt32Value)6U,
                FillId = (UInt32Value)0U,
                BorderId = (UInt32Value)0U
            };
            Alignment alDetallex = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center };
            detalleFormatx.Append(alDetallex);
            stylesheet.CellFormats.AppendChild(detalleFormatx);
            estilos.INDICE_DATOS_RIGHT = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;




            //Estilo para el detalle de los montos totales
            CellFormat detalleTotalFormat = new CellFormat()
            {
                NumberFormatId = (UInt32Value)4U,
                FontId = (UInt32Value)4U,
                FillId = (UInt32Value)3U,
                BorderId = (UInt32Value)0U

            };
            Alignment alDetalleTotal = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center };
            detalleTotalFormat.Append(alDetalleTotal);
            stylesheet.CellFormats.AppendChild(detalleTotalFormat);
            estilos.INDICE_DATOS_TOTAL_DETALLE = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;



            //Estilo para la cabecera de los montos
            CellFormat cabeceraTotalFormat = new CellFormat()
            {
                NumberFormatId = (UInt32Value)0U,
                FontId = (UInt32Value)5U,
                FillId = (UInt32Value)8U, //aqui
                BorderId = (UInt32Value)1U
            };
            Alignment alCabeceraTotal = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            cabeceraTotalFormat.Append(alCabeceraTotal);
            stylesheet.CellFormats.AppendChild(cabeceraTotalFormat);
            estilos.INDICE_CABECERA_TOTAL_DETALLE = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            CellFormat cabeceraMergeFormat = new CellFormat()
            {
                NumberFormatId = (UInt32Value)0U,
                FontId = (UInt32Value)1U,
                FillId = (UInt32Value)4U
            };
            Alignment alCabeceraMerge = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            cabeceraMergeFormat.Append(alCabeceraMerge);
            stylesheet.CellFormats.AppendChild(cabeceraMergeFormat);
            estilos.INDICE_CABECERA_MERGE = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;


            //Estilo para los datos rojo
            CellFormat datosRojoFormat = new CellFormat()
            {
                FontId = (UInt32Value)2U,
                FillId = (UInt32Value)5U,
                BorderId = (UInt32Value)1U

            };
            Alignment alCabeceraRojo = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosRojoFormat.Append(alCabeceraRojo);
            stylesheet.CellFormats.AppendChild(datosRojoFormat);
            estilos.INDICE_DATO_ROJO = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            //Estilo para los datos verde
            CellFormat datosVerdeFormat = new CellFormat()
            {
                FontId = (UInt32Value)2U,
                FillId = (UInt32Value)6U,
                BorderId = (UInt32Value)1U

            };
            Alignment alCabeceraVerde = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosVerdeFormat.Append(alCabeceraVerde);
            stylesheet.CellFormats.AppendChild(datosVerdeFormat);
            estilos.INDICE_DATO_VERDE = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            //Estilo para los datos amarillo
            CellFormat datosAmarilloFormat = new CellFormat()
            {
                FontId = (UInt32Value)2U,
                FillId = (UInt32Value)7U,
                BorderId = (UInt32Value)1U,
                

            };
            Alignment alCabeceraAmarillo = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosAmarilloFormat.Append(alCabeceraAmarillo);
            stylesheet.CellFormats.AppendChild(datosAmarilloFormat);
            estilos.INDICE_DATO_AMARILLO = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            CellFormat cellFormat9 = new CellFormat()
            {
                NumberFormatId = (UInt32Value)0U,
                FontId = (UInt32Value)6U,
                FillId = (UInt32Value)0U,
                BorderId = (UInt32Value)0U,
                FormatId = (UInt32Value)0U,
                ApplyFont = true,
                ApplyAlignment = true
            };
            Alignment alignment7 = new Alignment()
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true,
                Indent = (UInt32Value)2U
            };

            cellFormat9.Append(alignment7);
            stylesheet.CellFormats.AppendChild(cellFormat9);
            estilos.INDICE_DATO_NIVEL_I = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;
            

            Font fontX = new Font();
            Color color6 = new Color() { Theme = (UInt32Value)1U };
            FontName fontName7 = new FontName() { Val = "Calibri" };
            FontFamilyNumbering fontFamilyNumbering7 = new FontFamilyNumbering() { Val = 2 };
            FontScheme fontScheme6 = new FontScheme() { Val = FontSchemeValues.Minor };

            fontX.Append(new Bold());
            fontX.Append(new DocumentFormat.OpenXml.Spreadsheet.FontSize { Val = 9D });
            fontX.Append(color6);
            fontX.Append(fontName7);
            fontX.Append(fontFamilyNumbering7);
            fontX.Append(fontScheme6);
            stylesheet.Fonts.AppendChild(fontX);

            CellFormat datosFormatNivel0 = new CellFormat()
            {
                FontId = Convert.ToUInt32(spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.Fonts.Count() - 1),
                FillId = (UInt32Value)7U,

            };


            Alignment alCabecera10 = new Alignment() { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosFormatNivel0.Append(alCabecera10);
            stylesheet.CellFormats.AppendChild(datosFormatNivel0);
            estilos.INDICE_DATO_NIVEL_0 = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            CellFormat datosFormatNivel0_Nro = new CellFormat()
            {
                FontId = Convert.ToUInt32(spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.Fonts.Count() - 1),
                FillId = (UInt32Value)7U,
                NumberFormatId = (UInt32Value)4U,

            };
            Alignment alCabecera11 = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosFormatNivel0_Nro.Append(alCabecera11);
            stylesheet.CellFormats.AppendChild(datosFormatNivel0_Nro);
            estilos.INDICE_DATO_NIVEL_0_NUMERO = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;


            CellFormat cellFormatA = new CellFormat()
            {
                NumberFormatId = (UInt32Value)0U,
                FontId = (UInt32Value)6U,
                FillId = (UInt32Value)0U,
                BorderId = (UInt32Value)0U,
                FormatId = (UInt32Value)0U,
                ApplyFont = true,
                ApplyAlignment = true
            };
            Alignment alignmentA = new Alignment()
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true,
                Indent = (UInt32Value)4U
            };

            cellFormatA.Append(alignmentA);
            stylesheet.CellFormats.AppendChild(cellFormatA);
            estilos.INDICE_DATO_NIVEL_2 = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;

            CellFormat datosFormatCenter = new CellFormat()
            {
                FontId = (UInt32Value)6U,
                FillId = (UInt32Value)0U
            };
            Alignment alCabecera1Center = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosFormatCenter.Append(alCabecera1Center);
            stylesheet.CellFormats.AppendChild(datosFormatCenter);
            estilos.INDICE_DATOS_CENTER = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;


            //Estilo para los datos amarillo
            CellFormat datosAmarilloFormat2 = new CellFormat()
            {
                FontId = (UInt32Value)6U,
                FillId = (UInt32Value)7U

            };
            Alignment alCabeceraAmarillo2 = new Alignment() { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true };
            datosAmarilloFormat2.Append(alCabeceraAmarillo2);
            stylesheet.CellFormats.AppendChild(datosAmarilloFormat2);
            estilos.INDICE_DATO_SIN_VALOR = spreadSheet.WorkbookPart.WorkbookStylesPart.Stylesheet.CellFormats.Count() - 1;



            return estilos;
        }
    }
}
