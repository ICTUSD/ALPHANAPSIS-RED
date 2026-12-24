using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Threading;

namespace CLINICA.Conector.Interfaz.Bussiness
{

  public  class InterfazMagLumi2000
    {
        private string sAnalizador = "MGL2M";
        private bool CodIncIdMue = false;
        private int iTramaEnviadaSIGLA = 0;
        private string TramaDatos = "";
        private SerialPort comport = new SerialPort();
        private Constante Const = new Constante();
        private bool bEnvioENQ = false;
        private bool bEnvioSTX = false;
        private bool bEnvioETX = false;
        private List<string> lTramasDeEnvioSIGLA;
        private InterfazANALIZADOR oIntAna;
        public event EventHandler DatosTransmitidos;

        public InterfazMagLumi2000()
        {
            this.oIntAna = new InterfazANALIZADOR();
        }
        public void IniciarComunicacionPuerto()
        {
            this.comport.DataReceived += new SerialDataReceivedEventHandler(this.DatosRecibidos);
            this.comport.ErrorReceived += new SerialErrorReceivedEventHandler(this.ErroresRecibidos);
            string message = this.oIntAna.ConsultarConfiguracionPuerto(150033, "MAGLUMI 2000");
            if (message.Length != 0)
                throw new Exception(message);
            this.comport.BaudRate = this.oIntAna.BitsxSegundo;
            this.comport.DataBits = this.oIntAna.BitsDatos;
            this.comport.StopBits = this.oIntAna.BitsParada;
            this.comport.Parity = this.oIntAna.Paridad;
            this.comport.PortName = this.oIntAna.Puerto;
            this.comport.Handshake = this.oIntAna.ControlFlujo;
            try
            {
                this.comport.Open();
                this.DatosTransmitidos((object)(this.sAnalizador + " : Puerto abierto (" + this.comport.PortName + ",BR:" + this.comport.BaudRate.ToString() + ",DB:" + this.comport.DataBits.ToString() + ",SB:" + this.comport.StopBits.ToString() + ",PRTY:" + this.comport.Parity.ToString() + ",HS:" + this.comport.Handshake.ToString() + ")"), (EventArgs)null);
            }
            catch
            {
                EventHandler datosTransmitidos = this.DatosTransmitidos;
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
                // ISSUE: variable of the null type
                //__Null local = null;
                datosTransmitidos((object)str3, (EventArgs)local);
            }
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
                    this.lTramasDeEnvioSIGLA = this.ProcesarTrama(this.TramaDatos);
                    if (this.lTramasDeEnvioSIGLA.Count > 0)
                    {
                        this.iTramaEnviadaSIGLA = 0;
                        this.comport.Write(Convert.ToString(this.Const.CC_ENQ));
                        this.bEnvioENQ = true;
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
            else if ((int)sTrama[sTrama.Length - 1] == (int)this.Const.CC_ACK && this.lTramasDeEnvioSIGLA.Count > 0)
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
                    if (this.iTramaEnviadaSIGLA < this.lTramasDeEnvioSIGLA.Count)
                    {
                        this.comport.Write(this.lTramasDeEnvioSIGLA[this.iTramaEnviadaSIGLA]);
                        ++this.iTramaEnviadaSIGLA;
                        try
                        {
                            this.DatosTransmitidos((object)("SGL->" + this.sAnalizador + " : " + this.oIntAna.TraducirData(this.lTramasDeEnvioSIGLA[this.iTramaEnviadaSIGLA - 1])), (EventArgs)null);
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
                    this.bEnvioENQ = false;
                    this.bEnvioSTX = false;
                    this.bEnvioETX = false;
                    this.lTramasDeEnvioSIGLA.Clear();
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
            if (strArray1[0].Trim() != "")
            {
                string[] strArray2 = strArray1[1].Split('|');
                if (strArray2[0].IndexOf("Q") != -1)
                {
                    string sValor = strArray2[2].Split('^')[1];
                    string sIdAten = sValor;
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
                this.oIntAna.GuadarTramaResultados(TramaDatos, 150033);
            }
            return stringList;
        }

        private List<string> GenerarTramaPeticion(int iCodSed, int iCodTcl, int iNumOrd, string sIdAten, string sInfoMuestra, string sCodMue)
        {
            List<string> stringList1 = new List<string>();
            List<string> stringList2 = new List<string>();
            Orden orden1 = new Orden();
            List<string> stringList3 = this.oIntAna.ConsultarPruebasOrden(150033, iCodSed, iCodTcl, iNumOrd, this.oIntAna.AnalisisAProcesar, sCodMue);
            Orden orden2 = this.oIntAna.ConsultarDatosOrden(iCodSed, iCodTcl, iNumOrd);
            if (stringList3.Count > 0)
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
            }
            return stringList1;
        }

        public void IniciarMonitoreoCargaResultados()
        {
            new Thread(new ThreadStart(this.MonitorearResultadosACargar))
            {
                IsBackground = true
            }.Start();
        }

        private void MonitorearResultadosACargar()
        {
            this.oIntAna.ConsultarConfiguracionMonitor(150033, "MAGLUMI 2000", out this.CodIncIdMue);
            if (this.oIntAna.IntervaloEjecucion <= 0)
                return;
            while (true)
            {
                for (List<InterfazANALIZADOR.TramaInterfaz> tramaInterfazList = this.oIntAna.ObtenerTramaResultados(150033); tramaInterfazList.Count > 0; tramaInterfazList = this.oIntAna.ObtenerTramaResultados(150033))
                {
                    for (int index = 0; index < tramaInterfazList.Count; ++index)
                    {
                        string sError = "";
                        bool flag1 = true;
                        bool flag2 = false;
                        try
                        {
                            flag1 = this.ActualizarResultados(tramaInterfazList[index].TraDat);
                        }
                        catch (Exception ex)
                        {
                            sError = ex.Message;
                            flag2 = true;
                        }
                        if (!flag2 && flag1)
                            this.oIntAna.EliminarTramaResultados(tramaInterfazList[index].CodTri, 150033);
                        else if (!flag2)
                            this.oIntAna.AnularTramaResultados(tramaInterfazList[index].CodTri, 150033);
                        else
                            this.oIntAna.AnularTramaResultadosError(tramaInterfazList[index].CodTri, 150033, sError);
                    }
                }
                Thread.Sleep(this.oIntAna.IntervaloEjecucion);
            }
        }

        private bool ActualizarResultados(string sTramaDisponible)
        {
            List<Componente> componenteList1 = new List<Componente>();
            List<InterfazANALIZADOR.OrdenAnalizador> lstOrdAnaliz = new List<InterfazANALIZADOR.OrdenAnalizador>();
            List<InterfazANALIZADOR.PruebaAnalizador> lstPruAnaliz = new List<InterfazANALIZADOR.PruebaAnalizador>();
            int? nullable = new int?();
            bool flag = false;
            int iTipDat = 0;
            List<Componente> componenteList2 = this.oIntAna.ConsultarComponentes(150033);
            string str1 = sTramaDisponible;
            char[] chArray1 = new char[1] { this.Const.CC_CR };
            foreach (string str2 in str1.Split(chArray1))
            {
                char[] chArray2 = new char[1] { '|' };
                string[] strArray = str2.Split(chArray2);
                if (strArray.Length > 1)
                {
                    if (strArray[0] == "O")
                    {
                        string sValor = strArray[2].IndexOf("^") != -1 ? strArray[2].Substring(0, strArray[2].IndexOf("^")) : strArray[2];
                        if (this.oIntAna.EsNumero(sValor, false) && sValor.Length >= 4)
                        {
                            InterfazANALIZADOR.OrdenAnalizador ordenAnalizador = new InterfazANALIZADOR.OrdenAnalizador();
                            if (!this.CodIncIdMue)
                            {
                                ordenAnalizador.IdAten = sValor;
                            }
                            else
                            {
                                ordenAnalizador.IdAten = sValor.Substring(0, sValor.Length - 2);
                                nullable = new int?(int.Parse(sValor.Substring(sValor.Length - 2, 2)));
                            }
                            if (ordenAnalizador.IdAten.Length >= 4)
                            {
                                ordenAnalizador.CodSed = int.Parse(ordenAnalizador.IdAten.Substring(0, 2));
                                ordenAnalizador.CodTcl = int.Parse(ordenAnalizador.IdAten.Substring(2, 1));
                                ordenAnalizador.NumOrd = int.Parse(ordenAnalizador.IdAten.Substring(3, ordenAnalizador.IdAten.Length - 3));
                                lstOrdAnaliz.Add(ordenAnalizador);
                            }
                        }
                    }
                    else if (strArray[0] == "R" && (lstOrdAnaliz.Count > 0 && this.oIntAna.EsNumero(lstOrdAnaliz[lstOrdAnaliz.Count - 1].IdAten, false) && lstOrdAnaliz[lstOrdAnaliz.Count - 1].IdAten.Length >= 4))
                    {
                        string sIdPrueba = strArray[2].Substring(3, strArray[2].Length - 3);
                        if (componenteList2.Exists((Predicate<Componente>)(c =>
                        {
                            iTipDat = c.TipDat.Value;
                            return c.IdTest.Equals(sIdPrueba);
                        })))
                        {
                            InterfazANALIZADOR.PruebaAnalizador pruebaAnalizador = new InterfazANALIZADOR.PruebaAnalizador();
                            pruebaAnalizador.IdAten = lstOrdAnaliz[lstOrdAnaliz.Count - 1].IdAten;
                            pruebaAnalizador.CodSed = lstOrdAnaliz[lstOrdAnaliz.Count - 1].CodSed;
                            pruebaAnalizador.CodTcl = lstOrdAnaliz[lstOrdAnaliz.Count - 1].CodTcl;
                            pruebaAnalizador.NumOrd = lstOrdAnaliz[lstOrdAnaliz.Count - 1].NumOrd;
                            pruebaAnalizador.CodMue = nullable;
                            pruebaAnalizador.IdTest = sIdPrueba;
                            pruebaAnalizador.ValRes = strArray[3];
                            pruebaAnalizador.ValRes = pruebaAnalizador.ValRes.Replace("-1^", "");
                            pruebaAnalizador.ValRes = pruebaAnalizador.ValRes.Replace("1^", "");
                            pruebaAnalizador.ValRes = pruebaAnalizador.ValRes.Replace("0^", "");
                            if (pruebaAnalizador.ValRes.IndexOf(">=") >= 0)
                            {
                                pruebaAnalizador.OpeRes = ">=";
                                pruebaAnalizador.ValRes = pruebaAnalizador.ValRes.Replace(">=", "");
                            }
                            if (pruebaAnalizador.ValRes.IndexOf("<=") >= 0)
                            {
                                pruebaAnalizador.OpeRes = "<=";
                                pruebaAnalizador.ValRes = pruebaAnalizador.ValRes.Replace("<=", "");
                            }
                            if (pruebaAnalizador.ValRes.IndexOf(">") >= 0)
                            {
                                pruebaAnalizador.OpeRes = ">";
                                pruebaAnalizador.ValRes = pruebaAnalizador.ValRes.Replace(">", "");
                            }
                            if (pruebaAnalizador.ValRes.IndexOf("<") >= 0)
                            {
                                pruebaAnalizador.OpeRes = "<";
                                pruebaAnalizador.ValRes = pruebaAnalizador.ValRes.Replace("<", "");
                            }
                            if (iTipDat == 20001 && this.oIntAna.EsNumero(pruebaAnalizador.ValRes, false) || iTipDat == 20002 && this.oIntAna.EsNumero(pruebaAnalizador.ValRes, true) || iTipDat == 20003)
                                lstPruAnaliz.Add(pruebaAnalizador);
                        }
                    }
                }
            }
            if (lstOrdAnaliz.Count > 0 && lstPruAnaliz.Count > 0)
            {
                this.oIntAna.RegistrarResultados(150033, lstOrdAnaliz, lstPruAnaliz);
                flag = true;
            }
            return flag;
        }
    }
}
