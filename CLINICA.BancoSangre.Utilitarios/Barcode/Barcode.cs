using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace CLINICA.BancoSangre.Utilitarios.Barcode
{
    public class Barcode
    {

        public string Generar(string codigo11digitos, string FechaCodBarra = "")
        {

            var ruta = HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/BarCode");
            ruta = string.Format("{0}\\{1}.png", ruta, codigo11digitos);
            BarcodeLib.Barcode b = new BarcodeLib.Barcode();

            int W = Util.Get<int>("Eti.W");   //Convert.ToInt32(185); //200  400   250  190  325  //;
            int H = Util.Get<int>("Eti.H"); // Convert.ToInt32(60);  //65  110    65   65 115  //;
            BarcodeLib.TYPE type = BarcodeLib.TYPE.CODE128;
            type = BarcodeLib.TYPE.CODE128;
            b.LabelFont = new Font("Calibri", 10.0f, FontStyle.Bold);
            b.BarWidth = null;
            b.AspectRatio = null;
            b.IncludeLabel = true;
            b.Alignment = BarcodeLib.AlignmentPositions.LEFT;
            b.AlternateLabel = string.Format("{0}  {1}", codigo11digitos, FechaCodBarra);
            b.RotateFlipType = (RotateFlipType)Enum.Parse(typeof(RotateFlipType), "RotateNoneFlipNone", true);
            b.LabelPosition = BarcodeLib.LabelPositions.BOTTOMLEFT;
            var barCode = b.Encode(type, codigo11digitos, Color.Black, Color.White, W, H);
            b.SaveImage(ruta, BarcodeLib.SaveTypes.PNG);
            return ruta;

            //var ruta = HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/BarCode");
            //ruta = string.Format("{0}\\{1}.png", ruta, codigo11digitos);
            //BarcodeLib.Barcode b = new BarcodeLib.Barcode();
            //int W = 240;// Convert.ToInt32(this.txtWidth.Text.Trim()); 200
            //int H = 50;// Convert.ToInt32(this.txtHeight.Text.Trim()); 65
            //b.Alignment = BarcodeLib.AlignmentPositions.CENTER;
            //BarcodeLib.TYPE type = BarcodeLib.TYPE.CODE128;
            //type = BarcodeLib.TYPE.CODE128;
            ////b.LabelFont= new Font("Calibri", 9.0f,FontStyle.Bold);
            //b.BarWidth = null;
            //b.AspectRatio = null;
            //b.IncludeLabel = true;
            //b.AlternateLabel = string.Format("{0}  {1}", codigo11digitos, FechaCodBarra);
            //b.RotateFlipType = (RotateFlipType)Enum.Parse(typeof(RotateFlipType), "RotateNoneFlipNone", true);
            //b.LabelPosition = BarcodeLib.LabelPositions.BOTTOMCENTER;
            //var barCode = b.Encode(type, codigo11digitos, Color.Black, Color.White, W, H);
            //b.SaveImage(ruta, BarcodeLib.SaveTypes.PNG);
            //return ruta;
        }

        public string GenerarEquipo(string codigo11digitos, string CodPostulante = "", string FechaCodBarra = "")
        {

            var ruta = HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/BarCode");
            ruta = string.Format("{0}\\{1}.png", ruta, codigo11digitos);
            BarcodeLib.Barcode b = new BarcodeLib.Barcode();

            int W = Util.Get<int>("Eti.W");// Convert.ToInt32(this.txtWidth.Text.Trim()); 200  400   250  190  325
            int H = Util.Get<int>("Eti.H");// Convert.ToInt32(this.txtHeight.Text.Trim());  65  110    65   65 115
            BarcodeLib.TYPE type = BarcodeLib.TYPE.CODE128;
            type = BarcodeLib.TYPE.CODE128;
            b.LabelFont = new Font("Calibri", 10.0f, FontStyle.Bold);
            b.BarWidth = null;
            b.AspectRatio = null;
            b.IncludeLabel = true;
            b.Alignment = BarcodeLib.AlignmentPositions.LEFT;
            b.AlternateLabel = string.Format("{0}  {1}", codigo11digitos, FechaCodBarra);
            b.RotateFlipType = (RotateFlipType)Enum.Parse(typeof(RotateFlipType), "RotateNoneFlipNone", true);
            b.LabelPosition = BarcodeLib.LabelPositions.BOTTOMLEFT;
            var barCode = b.Encode(type, codigo11digitos, Color.Black, Color.White, W, H);
            b.SaveImage(ruta, BarcodeLib.SaveTypes.PNG);
            return ruta;



            //var ruta = HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/BarCode");
            //ruta = string.Format("{0}\\{1}.png", ruta, codigo11digitos);
            //BarcodeLib.Barcode b = new BarcodeLib.Barcode();
            //int W = 240;// Convert.ToInt32(this.txtWidth.Text.Trim()); 200
            //int H = 65;// Convert.ToInt32(this.txtHeight.Text.Trim()); 65
            //b.Alignment = BarcodeLib.AlignmentPositions.CENTER;
            //BarcodeLib.TYPE type = BarcodeLib.TYPE.CODE128;
            //type = BarcodeLib.TYPE.CODE128;
            ////b.LabelFont= new Font("Calibri", 9.0f,FontStyle.Bold);
            //b.BarWidth = null;
            //b.AspectRatio = null;
            //b.IncludeLabel = true;
            //b.AlternateLabel = string.Format("{0}  {1}", codigo11digitos, FechaCodBarra);
            //b.RotateFlipType = (RotateFlipType)Enum.Parse(typeof(RotateFlipType), "RotateNoneFlipNone", true);
            //b.LabelPosition = BarcodeLib.LabelPositions.BOTTOMCENTER;
            //var barCode = b.Encode(type, codigo11digitos, Color.Black, Color.White, W, H);
            //b.SaveImage(ruta, BarcodeLib.SaveTypes.PNG);
            //return ruta;
        }

        public string GenerarHemo(string codigo11digitos, string FechaCodBarra = "")
        {

            var ruta = HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/BarCode");
            ruta = string.Format("{0}\\{1}.png", ruta, codigo11digitos);
            BarcodeLib.Barcode b = new BarcodeLib.Barcode();

            int W = Util.Get<int>("EtiHemo.W");
            int H = Util.Get<int>("EtiHemo.H");
            BarcodeLib.TYPE type = BarcodeLib.TYPE.CODE128;
            type = BarcodeLib.TYPE.CODE128;
            b.LabelFont = new Font("Calibri", 10.0f, FontStyle.Bold);
            b.BarWidth = null;
            b.AspectRatio = null;
            b.IncludeLabel = true;
            b.Alignment = BarcodeLib.AlignmentPositions.LEFT;
            b.AlternateLabel = string.Format("{0}  {1}", codigo11digitos, FechaCodBarra);
            b.RotateFlipType = (RotateFlipType)Enum.Parse(typeof(RotateFlipType), "RotateNoneFlipNone", true);
            b.LabelPosition = BarcodeLib.LabelPositions.BOTTOMLEFT;
            var barCode = b.Encode(type, codigo11digitos, Color.Black, Color.White, W, H);
            b.SaveImage(ruta, BarcodeLib.SaveTypes.PNG);
            return ruta;

        }

        public string GenerarHemoAltaResolucion(string codigo11digitos)
        {
            var ruta = HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/BarCode");
            ruta = string.Format("{0}\\{1}.png", ruta, codigo11digitos);

            // La etiqueta térmica muestra el valor legible por separado. El PNG contiene
            // únicamente las barras y se genera sobredimensionado para imprimirlo a
            // tamaño físico sin interpolación ni pérdida de contraste.
            var anchoConfigurado = Util.Get<int>("EtiHemo.W");
            var altoConfigurado = Util.Get<int>("EtiHemo.H");
            // Se sobredimensiona la fuente para que, al reducirse en la impresora térmica,
            // cada barra conserve separación y no se fusione con las adyacentes.
            var ancho = Math.Max(anchoConfigurado * 8, 1800);
            var alto = Math.Max(altoConfigurado * 4, 300);

            using (var barcode = new BarcodeLib.Barcode())
            {
                barcode.BarWidth = null;
                barcode.AspectRatio = null;
                barcode.IncludeLabel = false;
                barcode.Alignment = BarcodeLib.AlignmentPositions.LEFT;
                barcode.RotateFlipType = RotateFlipType.RotateNoneFlipNone;

                using (var imagen = barcode.Encode(
                    BarcodeLib.TYPE.CODE128,
                    codigo11digitos,
                    Color.Black,
                    Color.White,
                    ancho,
                    alto))
                {
                    var bitmap = imagen as Bitmap;
                    if (bitmap != null)
                    {
                        bitmap.SetResolution(600, 600);
                    }
                    imagen.Save(ruta, System.Drawing.Imaging.ImageFormat.Png);
                }
            }

            return ruta;
        }

        public string GenerarHemoVectorial(string codigo11digitos)
        {
            // La salida SVG se usa como imagen dentro de la etiqueta. Al ser vectorial,
            // las barras llegan a la resolución nativa de la impresora Zebra y no se
            // degradan por el redimensionamiento que realiza el navegador al imprimir.
            string patron;

            using (var barcode = new BarcodeLib.Barcode())
            {
                barcode.BarWidth = null;
                barcode.AspectRatio = null;
                barcode.IncludeLabel = false;
                barcode.Alignment = BarcodeLib.AlignmentPositions.LEFT;
                barcode.RotateFlipType = RotateFlipType.RotateNoneFlipNone;

                using (barcode.Encode(
                    BarcodeLib.TYPE.CODE128,
                    codigo11digitos,
                    Color.Black,
                    Color.White,
                    2000,
                    300))
                {
                    patron = barcode.EncodedValue;
                }
            }

            // El padding físico de la etiqueta y el espacio restante de la columna
            // funcionan como zonas silenciosas. No se agregan módulos blancos dentro
            // de la imagen para aprovechar todo el ancho y conservar barras legibles
            // cuando la etiqueta se imprime reducida.
            const decimal zonaSilenciosaIzquierda = 1.5m;
            const decimal zonaSilenciosaDerecha = 0m;
            const int alto = 100;
            var ancho = patron.Length + zonaSilenciosaIzquierda + zonaSilenciosaDerecha;
            var svg = new StringBuilder();

            svg.Append("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 ")
                .Append(ancho.ToString(CultureInfo.InvariantCulture))
                .Append(" ")
                .Append(alto)
                .Append("' preserveAspectRatio='none' shape-rendering='crispEdges'>")
                .Append("<rect width='100%' height='100%' fill='#fff'/>");

            var posicion = 0;
            while (posicion < patron.Length)
            {
                if (patron[posicion] != '1')
                {
                    posicion++;
                    continue;
                }

                var inicio = posicion;
                while (posicion < patron.Length && patron[posicion] == '1')
                {
                    posicion++;
                }

                svg.Append("<rect x='")
                    .Append((zonaSilenciosaIzquierda + inicio).ToString(CultureInfo.InvariantCulture))
                    .Append("' y='0' width='")
                    .Append(posicion - inicio)
                    .Append("' height='")
                    .Append(alto)
                    .Append("' fill='#000'/>");
            }

            svg.Append("</svg>");
            return svg.ToString();
        }
    }
}
