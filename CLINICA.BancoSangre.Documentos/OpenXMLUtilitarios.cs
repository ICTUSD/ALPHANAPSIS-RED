
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;

using DocumentFormat.OpenXml.Validation;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CLINICA.BancoSangre.Documentos
{

    public static class OpenXMLUtilitarios
    {
        public static IEnumerable<OpenXmlElement> ContentControls(this OpenXmlPart part)
        {
            return part.RootElement
                .Descendants()
                .Where(e => e is SdtBlock || e is SdtRun);
        }

        public static void SetContentControlByName(this WordprocessingDocument doc, string nameContentControl, string datoControl)
        {
            SdtElement sdtElement = null;
            List<SdtElement> listaElementos = doc.MainDocumentPart.Document.Descendants<SdtElement>()
                     .Where(
                         element =>
                         element.SdtProperties.GetFirstChild<SdtAlias>() != null &&
                         element.SdtProperties.GetFirstChild<SdtAlias>().Val.Value == nameContentControl).ToList();

            foreach (var item in listaElementos)
            {

                sdtElement = item;

                if (sdtElement != null)
                    AddTextToSdt(sdtElement, datoControl);
            }
        }

        public static void SetContentControlInTableByName(this WordprocessingDocument doc, Table table, string nameContentControl, string datoControl)
        {
            SdtElement sdtElement = null;
            List<SdtElement> listaElementos = table.Descendants<SdtElement>()
                     .Where(
                         element =>
                         element.SdtProperties.GetFirstChild<SdtAlias>() != null &&
                         element.SdtProperties.GetFirstChild<SdtAlias>().Val.Value == nameContentControl).ToList();

            foreach (var item in listaElementos)
            {

                sdtElement = item;

                if (sdtElement != null)
                    AddTextToSdt(sdtElement, datoControl);
            }
        }

        public static void SetImageContentControlByNameInHeader(this WordprocessingDocument doc, string nameContentControl, byte[] byteImg)
        {
            SdtElement controlBlock = doc.MainDocumentPart.HeaderParts.FirstOrDefault().Header
                .Descendants<SdtElement>()
                .Where
                (r =>
                    r.SdtProperties.GetFirstChild<Tag>().Val == nameContentControl
                ).SingleOrDefault();
            // Find the Blip element of the content control.
            DocumentFormat.OpenXml.Drawing.Blip blip = controlBlock.Descendants<DocumentFormat.OpenXml.Drawing.Blip>().FirstOrDefault();

            // Add image and change embeded id.
            ImagePart imagePart = doc.MainDocumentPart.HeaderParts.FirstOrDefault().AddImagePart(ImagePartType.Png);

            using (Stream fileStream = new MemoryStream(byteImg))
            {
                fileStream.Write(byteImg, 0, byteImg.Length);
                fileStream.Position = 0;
                imagePart.FeedData(fileStream);
            }

            blip.Embed = doc.MainDocumentPart.HeaderParts.FirstOrDefault().GetIdOfPart(imagePart);

        }

        public static void SetImageContentControlByNameInFooter(this WordprocessingDocument doc, string nameContentControl, byte[] byteImg)
        {
            SdtElement controlBlock = doc.MainDocumentPart.FooterParts.FirstOrDefault().Footer
                .Descendants<SdtElement>()
                .Where
                (r =>
                    r.SdtProperties.GetFirstChild<Tag>().Val == nameContentControl
                ).SingleOrDefault();
            // Find the Blip element of the content control.
            DocumentFormat.OpenXml.Drawing.Blip blip = controlBlock.Descendants<DocumentFormat.OpenXml.Drawing.Blip>().FirstOrDefault();

            // Add image and change embeded id.
            ImagePart imagePart = doc.MainDocumentPart.FooterParts.FirstOrDefault().AddImagePart(ImagePartType.Png);

            using (Stream fileStream = new MemoryStream(byteImg))
            {
                fileStream.Write(byteImg, 0, byteImg.Length);
                fileStream.Position = 0;
                imagePart.FeedData(fileStream);
            }

            blip.Embed = doc.MainDocumentPart.FooterParts.FirstOrDefault().GetIdOfPart(imagePart);

        }

        public static void SetImageContentControlByNameInBody(this WordprocessingDocument doc, string nameContentControl, byte[] byteImg)
        {
            SdtElement controlBlock = doc.MainDocumentPart.Document.Body
                .Descendants<SdtElement>()
                .Where
                (r =>
                    r.SdtProperties.GetFirstChild<Tag>().Val == nameContentControl
                ).SingleOrDefault();
            // Find the Blip element of the content control.
            DocumentFormat.OpenXml.Drawing.Blip blip = controlBlock.Descendants<DocumentFormat.OpenXml.Drawing.Blip>().FirstOrDefault();

            // Add image and change embeded id.
            ImagePart imagePart = doc.MainDocumentPart.AddImagePart(ImagePartType.Png);

            using (Stream fileStream = new MemoryStream(byteImg))
            {
                fileStream.Write(byteImg, 0, byteImg.Length);
                fileStream.Position = 0;
                imagePart.FeedData(fileStream);
            }

            blip.Embed = doc.MainDocumentPart.GetIdOfPart(imagePart);

        }

        private static void AddTextToSdt(SdtElement sdt, string text)
        {
            sdt.SdtProperties.RemoveAllChildren<SdtPlaceholder>();
            Text oldP = sdt.Descendants<Text>().FirstOrDefault();


            OpenXmlElement parent = oldP.Parent;
            parent.ReplaceChild<Text>(new Text(text), oldP);
        }

        //public static IEnumerable<OpenXmlElement> ContentControls(this WordprocessingDocument doc)
        //{
        //    foreach (var cc in doc.MainDocumentPart.ContentControls())
        //        yield return cc;
        //    foreach (var header in doc.MainDocumentPart.HeaderParts)
        //        foreach (var cc in header.ContentControls())
        //            yield return cc;
        //    foreach (var footer in doc.MainDocumentPart.FooterParts)
        //        foreach (var cc in footer.ContentControls())
        //            yield return cc;
        //    if (doc.MainDocumentPart.FootnotesPart != null)
        //        foreach (var cc in doc.MainDocumentPart.FootnotesPart.ContentControls())
        //            yield return cc;
        //    if (doc.MainDocumentPart.EndnotesPart != null)
        //        foreach (var cc in doc.MainDocumentPart.EndnotesPart.ContentControls())
        //            yield return cc;
        //}


        public static void Validador(Stream doc)
        {
            try
            {
                OpenXmlValidator validator = new OpenXmlValidator();
                int count = 0;
                foreach (ValidationErrorInfo error in validator.Validate(SpreadsheetDocument.Open(doc, true)))
                {
                    count++;
                    Console.WriteLine("Error " + count);
                    Console.WriteLine("Description: " + error.Description);
                    Console.WriteLine("Path: " + error.Path.XPath);
                    Console.WriteLine("Part: " + error.Part.Uri);
                    Console.WriteLine("-------------------------------------------");
                }
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }




        // Insert a table into a word processing document.
        public static void CreateTable(WordprocessingDocument document, List<String> listaTabla, string controlTable)
        {

            Table table = GenerarTabla(listaTabla);

            foreach (SdtElement item in document.MainDocumentPart.Document.Body.Descendants<SdtBlock>()
                        .Where(e => e.Descendants<SdtAlias>().FirstOrDefault().Val == controlTable))
            {
                item.InsertAfterSelf(table);
            }

        }

        public static void CreateTableInTable(Table tablaPadre, List<String> listaTabla, string controlTable)
        {

            Table table = GenerarTabla(listaTabla);

            foreach (SdtElement item in tablaPadre.Descendants<SdtBlock>()
                        .Where(e => e.Descendants<SdtAlias>().FirstOrDefault().Val == controlTable))
            {

                item.InsertAfterSelf(table);
            }

        }

        private static Table GenerarTabla(List<String> listaTabla)
        {
            // Create an empty table.
            Table table = new Table();

            // Create a TableProperties object and specify its border information.
            TableProperties tblProp = new TableProperties(
                new TableBorders(
                    new TopBorder()
                    {
                        Val = new EnumValue<BorderValues>(BorderValues.None),
                        Size = 16
                    },
                    new BottomBorder()
                    {
                        Val = new EnumValue<BorderValues>(BorderValues.None),
                        Size = 16
                    },
                    new LeftBorder()
                    {
                        Val = new EnumValue<BorderValues>(BorderValues.None),
                        Size = 16
                    },
                    new RightBorder()
                    {
                        Val = new EnumValue<BorderValues>(BorderValues.None),
                        Size = 16
                    },
                    new InsideHorizontalBorder()
                    {
                        Val = new EnumValue<BorderValues>(BorderValues.None),
                        Size = 16
                    },
                    new InsideVerticalBorder()
                    {
                        Val = new EnumValue<BorderValues>(BorderValues.None),
                        Size = 16
                    }
                )
            );

            // Append the TableProperties object to the empty table.
            table.AppendChild<TableProperties>(tblProp);

            foreach (string strDato in listaTabla)
            {


                // Create a row.
                TableRow tr = new TableRow();

                // Create a cell.
                TableCell tc1 = new TableCell();

                // Specify the width property of the table cell.
                tc1.Append(new TableCellProperties(new TableCellWidth() { Type = TableWidthUnitValues.Dxa, Width = "2250" }));

                // Specify the table cell content.
                tc1.Append(new Paragraph(
                        new ParagraphProperties(new Justification() { Val = JustificationValues.Left },
                            new SpacingBetweenLines() { Before = "0", After = "50", Line = "220", LineRule = LineSpacingRuleValues.Exact },
                            new ContextualSpacing() { Val = false }),
                        new Run(new RunFonts { Ascii = "Calibri" }, new RunProperties(new FontSize { Val = "20" }),
                            new Text(string.Format("☒ {0}", strDato)))));

                // Append the table cell to the table row.
                tr.Append(tc1);

                // Append the table row to the table.
                table.Append(tr);

            }
            return table;
        }



        public static void CloneTable(WordprocessingDocument document, Table tableToClone, Dictionary<string, string> datos, Dictionary<string, List<string>> listaDatos)
        {
            Table bookmark = ObtenerBookmark(document);

            DocumentFormat.OpenXml.Wordprocessing.Table clonedTable = (DocumentFormat.OpenXml.Wordprocessing.Table)tableToClone.Clone();

            foreach (KeyValuePair<string, string> item in datos)
            {
                document.SetContentControlInTableByName(clonedTable, item.Key, item.Value);
            }

            foreach (KeyValuePair<string, List<string>> item in listaDatos)
            {
                CreateTableInTable(clonedTable, item.Value, item.Key);
            }


            var objParag = new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Left },
                                new SpacingBetweenLines() { Before = "0", After = "50", Line = "220", LineRule = LineSpacingRuleValues.Exact },
                                new ContextualSpacing() { Val = false }));

            bookmark.Parent.InsertAfterSelf(clonedTable);
            bookmark.Parent.InsertAfterSelf(objParag);

        }

        public static Table ObtenerBookmark(WordprocessingDocument document)
        {

            SdtBlock ccWithTable = document.MainDocumentPart.Document.Body.Descendants<SdtBlock>().Where
                                       (r => r.SdtProperties.GetFirstChild<Tag>().Val == "tblFamiliares").LastOrDefault();
            // This should return only one table.
            Table theTable = ccWithTable.Descendants<Table>().FirstOrDefault();
            return theTable;
        }

        private static void GenerarBordeSuperior(TableRow rowCopy, int nroColumna)
        {
            TableCell tableCell1 = rowCopy.Descendants<TableCell>().ElementAt(nroColumna);
            TableCellProperties tableCellProperties1 = tableCell1.GetFirstChild<TableCellProperties>();
            TableCellBorders tableCellBorders1 = tableCellProperties1.GetFirstChild<TableCellBorders>();
            TopBorder bottomBorder1 = tableCellBorders1.GetFirstChild<TopBorder>();
            TopBorder bottomBorder2 = new TopBorder() { Val = BorderValues.Single, Color = "auto", Size = (UInt32Value)4U, Space = (UInt32Value)0U };
            tableCellBorders1.InsertBefore(bottomBorder2, bottomBorder1);
            bottomBorder1.Remove();
        }



        #region Excel
        public static DocumentFormat.OpenXml.Spreadsheet.Row GetRow(WorksheetPart worksheetPart, int rowIndex)
        {
            return worksheetPart.Worksheet.Descendants<DocumentFormat.OpenXml.Spreadsheet.Row>().Where(r => rowIndex == r.RowIndex).FirstOrDefault();
        }
        public static DocumentFormat.OpenXml.Spreadsheet.Cell GetCell(WorksheetPart worksheetpart, string columnName, int rowIndex, int rowHeigth = 14)
        {
            DocumentFormat.OpenXml.Spreadsheet.Row row = GetRow(worksheetpart, rowIndex);

            if (row == null)
            {
                return InsertCellInWorksheet(columnName, rowIndex, worksheetpart.Worksheet, rowHeigth);
            }
            else
            {
                InsertCellInWorksheet(columnName, rowIndex, worksheetpart.Worksheet, rowHeigth);
                return row.Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>().Where(c => string.Compare(c.CellReference.Value, columnName +
                       rowIndex, true) == 0).FirstOrDefault();
            }
        }
        public static DocumentFormat.OpenXml.Spreadsheet.Cell InsertCellInWorksheet(string columnName, int rowIndex, DocumentFormat.OpenXml.Spreadsheet.Worksheet worksheet, int rowHeight)
        {

            DocumentFormat.OpenXml.Spreadsheet.SheetData sheetData = worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();
            string cellReference = columnName + rowIndex;

            // If the worksheet does not contain a row with the specified row index, insert one.
            DocumentFormat.OpenXml.Spreadsheet.Row row;
            if (sheetData.Elements<DocumentFormat.OpenXml.Spreadsheet.Row>().Where(r => r.RowIndex == rowIndex).Count() != 0)
            {
                row = sheetData.Elements<DocumentFormat.OpenXml.Spreadsheet.Row>().Where(r => r.RowIndex == rowIndex).First();
            }
            else
            {
                row = new DocumentFormat.OpenXml.Spreadsheet.Row() { RowIndex = (uint)rowIndex, Height = rowHeight };
                sheetData.Append(row);
            }

            // If there is not a cell with the specified column name, insert one.  
            if (row.Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>().Where(c => c.CellReference.Value == columnName + rowIndex).Count() > 0)
            {
                return row.Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>().Where(c => c.CellReference.Value == cellReference).First();
            }
            else
            {
                // Cells must be in sequential order according to CellReference. Determine where to insert the new cell.
                DocumentFormat.OpenXml.Spreadsheet.Cell refCell = null;
                foreach (DocumentFormat.OpenXml.Spreadsheet.Cell cell in row.Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>())
                {
                    if (string.Compare(cell.CellReference.Value, cellReference, true) > 0)
                    {
                        refCell = cell;
                        break;
                    }
                }

                DocumentFormat.OpenXml.Spreadsheet.Cell newCell = new DocumentFormat.OpenXml.Spreadsheet.Cell() { CellReference = cellReference };
                //row.InsertBefore(newCell, refCell);
                row.Append(newCell);


                return newCell;
            }
        }
         
        public static void SetCellValueOperacion(WorksheetPart ws, string columna, int fila, TipoDato tipo, object valor, string formula, int styleIndex = 0)
        {
            DocumentFormat.OpenXml.Spreadsheet.Cell nuevaCelda = GetCell(ws, columna, fila, 40);

            if (tipo == TipoDato.Cadena)
            {
                nuevaCelda.DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.InlineString;
                nuevaCelda.InlineString = new DocumentFormat.OpenXml.Spreadsheet.InlineString() { Text = new DocumentFormat.OpenXml.Spreadsheet.Text((valor == null ? string.Empty : valor.ToString())) };
                nuevaCelda.StyleIndex = uint.Parse(styleIndex.ToString());
            }
            else if (tipo == TipoDato.Numero)
            {
                nuevaCelda.DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.Number;
                nuevaCelda.CellValue = new DocumentFormat.OpenXml.Spreadsheet.CellValue((valor == null ? "0" : valor.ToString()));
                nuevaCelda.StyleIndex = uint.Parse(styleIndex.ToString());
            }
            else if (tipo == TipoDato.Formula)
            {
                nuevaCelda.CellFormula = new DocumentFormat.OpenXml.Spreadsheet.CellFormula(formula);
                nuevaCelda.DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.Number;
                nuevaCelda.CellValue = new DocumentFormat.OpenXml.Spreadsheet.CellValue((valor == null ? "0" : valor.ToString()));
                nuevaCelda.StyleIndex = uint.Parse(styleIndex.ToString());
            }
        }

        public static WorksheetPart ObtenerHoja(WorkbookPart workbookPart, string sheetName, string newSheetName)
        {
            WorksheetPart worksheetPart = null;
            if (!string.IsNullOrEmpty(sheetName))
            {
                DocumentFormat.OpenXml.Spreadsheet.Sheet ss = workbookPart.Workbook.Descendants<DocumentFormat.OpenXml.Spreadsheet.Sheet>().Where(s => s.Name == sheetName).SingleOrDefault<DocumentFormat.OpenXml.Spreadsheet.Sheet>();
                ss.Name = newSheetName;
                worksheetPart = (WorksheetPart)workbookPart.GetPartById(ss.Id);
            }
            else
            {
                worksheetPart = workbookPart.WorksheetParts.FirstOrDefault();
            }
            return worksheetPart;
        }

        public static DocumentFormat.OpenXml.Spreadsheet.MergeCells ObtenerMergeCells(WorksheetPart worksheetPart)
        {
            DocumentFormat.OpenXml.Spreadsheet.MergeCells mergeCells;
            if (worksheetPart.Worksheet.Elements<DocumentFormat.OpenXml.Spreadsheet.MergeCells>().Count() > 0)
            {
                mergeCells = worksheetPart.Worksheet.Elements<DocumentFormat.OpenXml.Spreadsheet.MergeCells>().First();
            }
            else
            {
                mergeCells = new DocumentFormat.OpenXml.Spreadsheet.MergeCells();

            }

            return mergeCells;
        }


        #endregion
    }

    public enum TipoDato : int
    {
        Cadena = 1,
        Numero = 2,
        Formula = 3
    }
}
