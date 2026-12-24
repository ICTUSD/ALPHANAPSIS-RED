using CLINICA.BancoSangre.Utilitarios;
using CLINICA.Conector.Interfaz;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Windows.Forms;

namespace CLINICA.Conector.Service
{
    public partial class frmInterfazMaglumi2000 : Form
    {
        private InterfazANALIZADOR oIntAna;
        private SerialPort comport = new SerialPort();
        public event EventHandler DatosTransmitidos;
        private string sAnalizador = "MGL2M";
        private Constante Const = new Constante();
        private string TramaDatos = "";
        private bool CodIncIdMue = false;
        private List<string> lTramasDeEnvioALP;
        private int iTramaEnviadaSIGLA = 0;        
        private bool bEnvioSTX = false;
        private bool bEnvioETX = false;

        private const int idEquipo = 150033;
        protected virtual void OnDatosTransmitidos(object sender, EventArgs e)
        {
            var str = (string)sender;
            var paramss = str.Split(',');
            foreach (var param in paramss)
                lstDatos.Items.Add(param);
        }
        public frmInterfazMaglumi2000()
        {
            InitializeComponent();
           
        }
        private void frmView_Load(object sender, EventArgs e)
        {
            ListBox.CheckForIllegalCrossThreadCalls = false;
            this.oIntAna = new InterfazANALIZADOR();
            DatosTransmitidos = OnDatosTransmitidos;
            IniciarComunicacionPuerto();
        }

        public void IniciarComunicacionPuerto()
        {
            this.comport.DataReceived += new SerialDataReceivedEventHandler(this.DatosRecibidos);
            this.comport.ErrorReceived += new SerialErrorReceivedEventHandler(this.ErroresRecibidos);
            try
            {
                string message = this.oIntAna.ConsultarConfiguracionPuerto(idEquipo, "MAGLUMI 2000");
                if (message.Length != 0)
                    throw new Exception(message);
                this.comport.BaudRate = this.oIntAna.BitsxSegundo;
                this.comport.DataBits = this.oIntAna.BitsDatos;
                this.comport.StopBits = this.oIntAna.BitsParada;
                this.comport.Parity = this.oIntAna.Paridad;
                this.comport.PortName = this.oIntAna.Puerto;
                this.comport.Handshake = this.oIntAna.ControlFlujo;

                if (this.comport.IsOpen == true) this.comport.Close();
                this.comport.Open();
                this.DatosTransmitidos((object)(this.sAnalizador + " : Puerto abierto (" + this.comport.PortName + ",BR:" + this.comport.BaudRate.ToString() + ",DB:" + this.comport.DataBits.ToString() + ",SB:" + this.comport.StopBits.ToString() + ",PRTY:" + this.comport.Parity.ToString() + ",HS:" + this.comport.Handshake.ToString() + ")"), (EventArgs)null);
                btnCerrar.Enabled = true;
                btnConectar.Enabled = false;
            }
            catch
            {
                //EventHandler datosTransmitidos = OnDatosTransmitidos;
                string[] strArray1 = new string[14];
                strArray1[0] = this.sAnalizador;
                strArray1[1] = " : Error al abrir el puerto (";
                strArray1[2] = this.comport.PortName;
                strArray1[3] = ",BR:";
                string[] strArray2 = strArray1;
                int index1 = 4;
                int num = this.comport.BaudRate;
                string str1 = num.ToString();
                strArray2[index1] = str1;
                strArray1[5] = ",DB:";
                string[] strArray3 = strArray1;
                int index2 = 6;
                num = this.comport.DataBits;
                string str2 = num.ToString();
                strArray3[index2] = str2;
                strArray1[7] = ",SB:";
                strArray1[8] = this.comport.StopBits.ToString();
                strArray1[9] = ",PRTY:";
                strArray1[10] = this.comport.Parity.ToString();
                strArray1[11] = ",HS:";
                strArray1[12] = this.comport.Handshake.ToString();
                strArray1[13] = ")";
                string str3 = string.Concat(strArray1);
                DatosTransmitidos((object)str3, (EventArgs)null);
            }

            string str = "HH|\\^&||PSWD|Maglumi User|||||Lis||P|E1394-97|20251202\rP|1\rO|1|2025123158||^^^10107\rR|1|^^^10107|0.225|AU/mL|0 to 0.35|N||||||20251110142447\rL|1|N\r\u0003";
            this.ProcesarTrama(str);

        }
        private void ErroresRecibidos(object sender, SerialErrorReceivedEventArgs e)
        {
            try
            {
                if (e.EventType == SerialError.Frame)
                    this.DatosTransmitidos((object)(this.sAnalizador + " : The hardware detected a framing error."), (EventArgs)null);
                else if (e.EventType == SerialError.Overrun)
                    this.DatosTransmitidos((object)(this.sAnalizador + " : A character-buffer overrun has ocurred. The next character is lost."), (EventArgs)null);
                else if (e.EventType == SerialError.RXOver)
                    this.DatosTransmitidos((object)(this.sAnalizador + " : An input buffer overflow has ocurred. There is either no room in the input buffer, or a character was received after the end-of-file (EOF) character."), (EventArgs)null);
                else if (e.EventType == SerialError.RXParity)
                    this.DatosTransmitidos((object)(this.sAnalizador + " : The hardware detected a parity error."), (EventArgs)null);
                else if (e.EventType == SerialError.TXFull)
                    this.DatosTransmitidos((object)(this.sAnalizador + " : The application tried to transmited a character, but the output buffer was full."), (EventArgs)null);
                else
                    this.DatosTransmitidos((object)(this.sAnalizador + " : Error desconocido " + e.ToString()), (EventArgs)null);
            }
            finally
            {
            }
        }
        private void DatosRecibidos(object sender, SerialDataReceivedEventArgs e)
        {
            string sTrama = this.comport.ReadExisting();
            try
            {
                this.DatosTransmitidos((object)(this.sAnalizador + "->SGL : " + this.oIntAna.TraducirData(sTrama)), (EventArgs)null);
            }
            finally
            {
            }
            if ((int)sTrama[sTrama.Length - 1] != (int)this.Const.CC_ACK && (int)sTrama[sTrama.Length - 1] != (int)this.Const.CC_NAK)
            {
                this.TramaDatos = this.TramaDatos + sTrama;
                if ((int)sTrama[sTrama.Length - 1] == (int)this.Const.CC_EOT)
                {
                    this.comport.Write(Convert.ToString(this.Const.CC_ACK));
                    try
                    {
                        this.DatosTransmitidos((object)("SGL->" + this.sAnalizador + " : " + this.oIntAna.TraducirData(Convert.ToString(this.Const.CC_ACK))), (EventArgs)null);
                    }
                    finally
                    {
                    }
                    while (this.TramaDatos.IndexOf(this.Const.CC_STX) != -1)
                        this.TramaDatos = this.TramaDatos.Remove(this.TramaDatos.IndexOf(this.Const.CC_STX), 2);
                    while (this.TramaDatos.IndexOf(this.Const.CC_ETB) != -1 && this.TramaDatos.IndexOf(this.Const.CC_LF) > this.TramaDatos.IndexOf(this.Const.CC_ETB))
                        this.TramaDatos = this.TramaDatos.Remove(this.TramaDatos.IndexOf(this.Const.CC_ETB), this.TramaDatos.IndexOf(this.Const.CC_LF) - this.TramaDatos.IndexOf(this.Const.CC_ETB) + 1);
                    while (this.TramaDatos.IndexOf(this.Const.CC_ETX) != -1 && this.TramaDatos.IndexOf(this.Const.CC_LF) > this.TramaDatos.IndexOf(this.Const.CC_ETX))
                        this.TramaDatos = this.TramaDatos.Remove(this.TramaDatos.IndexOf(this.Const.CC_ETX), this.TramaDatos.IndexOf(this.Const.CC_LF) - this.TramaDatos.IndexOf(this.Const.CC_ETX) + 1);
                    if (this.TramaDatos.IndexOf(this.Const.CC_ENQ) != -1)
                        this.TramaDatos = this.TramaDatos.Remove(this.TramaDatos.IndexOf(this.Const.CC_ENQ), 1);
                    if (this.TramaDatos.IndexOf(this.Const.CC_EOT) != -1)
                        this.TramaDatos = this.TramaDatos.Remove(this.TramaDatos.IndexOf(this.Const.CC_EOT), 1);
                    this.lTramasDeEnvioALP = this.ProcesarTrama(this.TramaDatos);
                    if (this.lTramasDeEnvioALP.Count > 0)
                    {
                        this.iTramaEnviadaSIGLA = 0;
                        this.comport.Write(Convert.ToString(this.Const.CC_ENQ));
                        try
                        {
                            this.DatosTransmitidos((object)("SGL->" + this.sAnalizador + " : " + this.oIntAna.TraducirData(Convert.ToString(this.Const.CC_ENQ))), (EventArgs)null);
                        }
                        finally
                        {
                        }
                    }
                    this.TramaDatos = "";
                }
                else
                {
                    this.comport.Write(Convert.ToString(this.Const.CC_ACK));
                    try
                    {
                        this.DatosTransmitidos((object)("SGL->" + this.sAnalizador + " : " + this.oIntAna.TraducirData(Convert.ToString(this.Const.CC_ACK))), (EventArgs)null);
                    }
                    finally
                    {
                    }
                }
            }
            else if ((int)sTrama[sTrama.Length - 1] == (int)this.Const.CC_ACK && this.lTramasDeEnvioALP.Count > 0)
            {
                if (!this.bEnvioSTX)
                {
                    this.comport.Write(Convert.ToString(this.Const.CC_STX));
                    this.bEnvioSTX = true;
                    try
                    {
                        this.DatosTransmitidos((object)("SGL->" + this.sAnalizador + " : " + this.oIntAna.TraducirData(Convert.ToString(this.Const.CC_STX))), (EventArgs)null);
                    }
                    finally
                    {
                    }
                }
                else if (this.bEnvioSTX && !this.bEnvioETX)
                {
                    if (this.iTramaEnviadaSIGLA < this.lTramasDeEnvioALP.Count)
                    {
                        this.comport.Write(this.lTramasDeEnvioALP[this.iTramaEnviadaSIGLA]);
                        ++this.iTramaEnviadaSIGLA;
                        try
                        {
                            this.DatosTransmitidos((object)("SGL->" + this.sAnalizador + " : " + this.oIntAna.TraducirData(this.lTramasDeEnvioALP[this.iTramaEnviadaSIGLA - 1])), (EventArgs)null);
                        }
                        finally
                        {
                        }
                    }
                    else
                    {
                        this.comport.Write(Convert.ToString(this.Const.CC_ETX));
                        this.bEnvioETX = true;
                        try
                        {
                            this.DatosTransmitidos((object)("SGL->" + this.sAnalizador + " : " + this.oIntAna.TraducirData(Convert.ToString(this.Const.CC_ETX))), (EventArgs)null);
                        }
                        finally
                        {
                        }
                    }
                }
                else if (this.bEnvioSTX && this.bEnvioETX)
                {
                    this.comport.Write(Convert.ToString(this.Const.CC_EOT));                    
                    this.bEnvioSTX = false;
                    this.bEnvioETX = false;
                    this.lTramasDeEnvioALP.Clear();
                    try
                    {
                        this.DatosTransmitidos((object)("SGL->" + this.sAnalizador + " : " + this.oIntAna.TraducirData(Convert.ToString(this.Const.CC_EOT))), (EventArgs)null);
                    }
                    finally
                    {
                    }
                }
            }
        }
        private List<string> ProcesarTrama(string TramaDatos)
        {
            List<string> stringList = new List<string>();
            string[] strArray1 = TramaDatos.Split(this.Const.CC_CR);
            string sIdAten = "";
            if (strArray1[0].Trim() != "")
            {
                string[] strArray2 = strArray1[1].Split('|');
                if (strArray2[0].IndexOf("Q") != -1)
                {
                    string sValor = strArray2[2].Split('^')[1];
                    sIdAten = sValor;
                    if (this.oIntAna.EsNumero(sValor, false) && sValor.Length >= 4)
                    {
                        string sCodMue = "";
                        if (this.CodIncIdMue)
                        {
                            sCodMue = sValor.Substring(sValor.Length - 2, 2);
                            sValor = sValor.Substring(0, sValor.Length - 2);
                        }
                        if (sValor.Length >= 4)
                            stringList = this.GenerarTramaPeticion(int.Parse(sValor.Substring(0, 2)), int.Parse(sValor.Substring(2, 1)), int.Parse(sValor.Substring(3, sValor.Length - 3)), sIdAten, "", sCodMue);
                    }
                }
                else
                {
                    //this.oIntAna.GuadarTramaResultados(TramaDatos, sIdAten);
                    this.oIntAna.ActualizarTramaResultadosBD(TramaDatos);
                }
            }
            return stringList;
        }
        private List<string> GenerarTramaPeticion(int iCodSed, int iCodTcl, int iNumOrd, string sIdAten, string sInfoMuestra, string sCodMue)
        {
            List<string> stringList1 = new List<string>();
            List<string> stringList2 = new List<string>();
            Orden orden1 = new Orden();

            if (Util.Get<int>("BS.INT") == 0)
            {
                var nroc = sIdAten.ToString().Length;
                var ixx = nroc - 4;

                sIdAten = sIdAten.ToString().Substring(ixx, sIdAten.Length - ixx);
                sIdAten = DateTime.Now.Year.ToString() + "000" + sIdAten;
            }


            List<string> stringList3 = this.oIntAna.ConsultarPruebasOrden(idEquipo, iCodSed, iCodTcl, sIdAten, this.oIntAna.AnalisisAProcesar, sCodMue);
            if (stringList3.Count > 0)
            {
                Orden orden2 = this.oIntAna.ConsultarDatosOrden(iCodSed, iCodTcl, sIdAten);

                int num = DateTime.Today.Year;
                string str1 = num.ToString("0000");
                num = DateTime.Today.Month;
                string str2 = num.ToString("00");
                num = DateTime.Today.Day;
                string str3 = num.ToString("00");
                object[] objArray1 = new object[13]
                {
                  (object) ("H|\\^&||PSWD|Malumi2000|||||Lis||P|E1394-97|" + (str1 + str2 + str3) + (object) this.Const.CC_CR),
                  (object) "P|1||||",
                  (object) orden2.AppPac.Trim(),
                  (object) "^",
                  (object) orden2.ApmMat.Trim(),
                  (object) "^",
                  (object) orden2.NomPac.Trim(),
                  (object) "||",
                  null,
                  null,
                  null,
                  null,
                  null
                };
                object[] objArray2 = objArray1;
                int index1 = 8;
                string str4;
                if (!orden2.FecNac.HasValue)
                {
                    str4 = "";
                }
                else
                {
                    DateTime dateTime = orden2.FecNac.Value;
                    num = dateTime.Year;
                    string str5 = num.ToString("0000");
                    dateTime = orden2.FecNac.Value;
                    num = dateTime.Month;
                    string str6 = num.ToString("00");
                    dateTime = orden2.FecNac.Value;
                    num = dateTime.Day;
                    string str7 = num.ToString("00");
                    str4 = str5 + str6 + str7;
                }
                objArray2[index1] = (object)str4;
                objArray1[9] = (object)"|";
                objArray1[10] = (object)orden2.SexPac;
                objArray1[11] = (object)"|||||||||||||||||";
                objArray1[12] = (object)this.Const.CC_CR;
                string str8 = string.Concat(objArray1);
                for (int index2 = 0; index2 < stringList3.Count; ++index2)
                {
                    object[] objArray3 = new object[9];
                    objArray3[0] = (object)str8;
                    objArray3[1] = (object)"O|";
                    object[] objArray4 = objArray3;
                    int index3 = 2;
                    num = index2 + 1;
                    string str5 = num.ToString().Trim();
                    objArray4[index3] = (object)str5;
                    objArray3[3] = (object)"|";
                    objArray3[4] = (object)sIdAten;
                    objArray3[5] = (object)"||^^^";
                    objArray3[6] = (object)stringList3[index2].Trim();
                    objArray3[7] = (object)"|R";
                    objArray3[8] = (object)this.Const.CC_CR;
                    str8 = string.Concat(objArray3);
                }
                string str9 = str8 + "L|1|N" + (object)this.Const.CC_CR;
                stringList1.Add(str9);

                this.oIntAna.ActualizarTramaEnvioBD(sIdAten, str9);

            }
            else
            {
                int num = DateTime.Today.Year;
                string str1 = num.ToString("0000");
                num = DateTime.Today.Month;
                string str2 = num.ToString("00");
                num = DateTime.Today.Day;
                string str3 = num.ToString("00");
                object[] objArray1 = new object[13]
                {
                  (object) ("H|\\^&||PSWD|Malumi2000|||||Lis||P|E1394-97|" + (str1 + str2 + str3) + (object) this.Const.CC_CR),
                  (object) "P|1||||",
                  (object) "",
                  (object) "^",
                  (object) "",
                  (object) "^",
                  (object) "",
                  (object) "||",
                  null,
                  null,
                  null,
                  null,
                  null
                };
                object[] objArray2 = objArray1;
                objArray2[8] = (object)"";
                objArray1[9] = (object)"|";
                objArray1[10] = (object)"";
                objArray1[11] = (object)"|||||||||||||||||";
                objArray1[12] = (object)this.Const.CC_CR;

                string str8 = string.Concat(objArray1);

                object[] objArray3 = new object[9];
                objArray3[0] = (object)str8;
                objArray3[1] = (object)"O|";
                object[] objArray4 = objArray3;
                int index3 = 2;
                objArray4[index3] = (object)"1";
                objArray3[3] = (object)"|";
                objArray3[4] = (object)sIdAten;
                objArray3[5] = (object)"||^^^";
                objArray3[6] = (object)"00000";
                objArray3[7] = (object)"|R";
                objArray3[8] = (object)this.Const.CC_CR;
                str8 = string.Concat(objArray3);

                string str9 = str8 + "L|1|N" + (object)this.Const.CC_CR;
                stringList1.Add(str9);

            }
            return stringList1;
        }
        private void btnConectar_Click(object sender, EventArgs e)
        {
            IniciarComunicacionPuerto();
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (this.comport.IsOpen == true) this.comport.Close();
        }
        private void btnCopiar_Click(object sender, EventArgs e)
        {
            var str = "";
            foreach (var item in lstDatos.Items)
                str = str + item.ToString() + Environment.NewLine;

            Clipboard.SetText(str);
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            lstDatos.Items.Clear();
            
        }

        private void frmInterfazMaglumi2000_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Visible = false;
                notifyIcon1.Visible = true;
            }
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon1.Visible = false;
        }
    }
}
