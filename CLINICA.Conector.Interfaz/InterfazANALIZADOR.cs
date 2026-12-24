using CLINICA.Conector.Interfaz.Data;
using CLINICA.Conector.Interfaz.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO.Ports;
using System.Text;
using System.Linq;
using CLINICA.Conector.Entidad;
using CLINICA.BancoSangre.Utilitarios;

namespace CLINICA.Conector.Interfaz
{
    public class InterfazANALIZADOR
    {
        public bool CodIncIdMue = false;
        private string cn;
        public int AnalisisAProcesar;
        public int BitsxSegundo;
        public int BitsDatos;
        public StopBits BitsParada;
        public Parity Paridad;
        public string Puerto;
        public Handshake ControlFlujo;
        public string DireccionIP;
        public int IntervaloEjecucion;
        public int iEstadoResultado;
        public int iCondicionEstado;

        public InterfazANALIZADOR()
        {
            this.cn = Conexion.CadenaConexion();
        }

        public string ConsultarConfiguracionPuerto(int iIdEquipo, string sNomEquipo)
        {
            bool flag = false;
            string str = "";
            if (Util.Get<bool>("Interfaz.Maglumi2000.Activo") && Util.Get<int>("Interfaz.Maglumi2000.Analizador") == iIdEquipo)
            {
                this.AnalisisAProcesar = Util.Get<int>("Interfaz.Maglumi2000.Analisis.Procesar");
                if (Util.Get<string>("Interfaz.Maglumi2000.Bits.Segundo") != null && Util.Get<string>("Interfaz.Maglumi2000.Bits.Segundo").ToString() != "")
                {
                    this.BitsxSegundo = int.Parse(Util.Get<string>("Interfaz.Maglumi2000.Bits.Segundo").ToString());
                    if (Util.Get<string>("Interfaz.Maglumi2000.Bits.Datos") != null && Util.Get<string>("Interfaz.Maglumi2000.Bits.Datos").ToString() != "")
                    {
                        this.BitsDatos = int.Parse(Util.Get<string>("Interfaz.Maglumi2000.Bits.Datos").ToString());
                        if (Util.Get<string>("Interfaz.Maglumi2000.Bits.Parada") != null && Util.Get<string>("Interfaz.Maglumi2000.Bits.Parada").ToString() != "")
                        {
                            this.BitsParada = (StopBits)Enum.Parse(typeof(StopBits), Util.Get<string>("Interfaz.Maglumi2000.Bits.Parada").ToString());
                            if (Util.Get<string>("Interfaz.Maglumi2000.Bits.Paridad") != null && Util.Get<string>("Interfaz.Maglumi2000.Bits.Paridad").ToString() != "")
                            {
                                this.Paridad = (Parity)Enum.Parse(typeof(Parity), Util.Get<string>("Interfaz.Maglumi2000.Bits.Paridad").ToString());
                                if (Util.Get<string>("Interfaz.Maglumi2000.Bits.Puerto") != null && Util.Get<string>("Interfaz.Maglumi2000.Bits.Puerto").ToString() != "")
                                {
                                    this.Puerto = Util.Get<string>("Interfaz.Maglumi2000.Bits.Puerto").ToString();
                                    if (Util.Get<string>("Interfaz.Maglumi2000.Bits.ControlFlujo") != null && Util.Get<string>("Interfaz.Maglumi2000.Bits.ControlFlujo").ToString() != "")
                                    {
                                        this.ControlFlujo = (Handshake)Enum.Parse(typeof(Handshake), Util.Get<string>("Interfaz.Maglumi2000.Bits.ControlFlujo").ToString());
                                    }
                                    else
                                    {
                                        str = "El 'Control de Flujo' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
                                    }
                                }
                                else
                                {
                                    str = "El 'Puerto' de Intefaz " + sNomEquipo + " no esta configurado.";
                                }
                            }
                            else
                            {
                                str = "La 'Paridad' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
                            }
                        }
                        else
                        {
                            str = "Los 'Bits de Parada' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
                        }
                    }
                    else
                    {
                        str = "Los 'Bits de Datos' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
                    }
                }
                else
                {
                    str = "Los 'Bits por Segundo' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
                }


                if (Util.Get<string>("Interfaz.Maglumi2000.CodigoMuestraId") != null && Util.Get<string>("Interfaz.Maglumi2000.CodigoMuestraId").ToString() != "")
                {
                    this.CodIncIdMue = bool.Parse(Util.Get<string>("Interfaz.Maglumi2000.CodigoMuestraId").ToString());
                    flag = true;
                }
                else
                    str = "El indicador de 'Codigo capturado inc. Id Muestra' del " + sNomEquipo + " no esta configurado.";
            }



            //for (int index = 1; index <= 6; ++index)
            //{
            //    RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\SIGLA\\INTERFACES\\INTERFAZ" + index.ToString().Trim(), true);
            //    if (bool.Parse(registryKey.GetValue("Activo").ToString()) && int.Parse(registryKey.GetValue("Analizador").ToString().Trim()) == iIdEquipo)
            //    {
            //        this.AnalisisAProcesar = int.Parse(registryKey.GetValue("Analisis a Procesar").ToString());
            //        if (registryKey.GetValue("Interface via RS232") != null && registryKey.GetValue("Interface via RS232").ToString() != "" && bool.Parse(registryKey.GetValue("Interface via RS232").ToString()))
            //        {
            //            if (registryKey.GetValue("Bits por Segundo") != null && registryKey.GetValue("Bits por Segundo").ToString() != "")
            //            {
            //                this.BitsxSegundo = int.Parse(registryKey.GetValue("Bits por Segundo").ToString());
            //                if (registryKey.GetValue("Bits de Datos") != null && registryKey.GetValue("Bits de Datos").ToString() != "")
            //                {
            //                    this.BitsDatos = int.Parse(registryKey.GetValue("Bits de Datos").ToString());
            //                    if (registryKey.GetValue("Bits de Parada") != null && registryKey.GetValue("Bits de Parada").ToString() != "")
            //                    {
            //                        this.BitsParada = (StopBits)Enum.Parse(typeof(StopBits), registryKey.GetValue("Bits de Parada").ToString());
            //                        if (registryKey.GetValue("Paridad") != null && registryKey.GetValue("Paridad").ToString() != "")
            //                        {
            //                            this.Paridad = (Parity)Enum.Parse(typeof(Parity), registryKey.GetValue("Paridad").ToString());
            //                            if (registryKey.GetValue("Puerto") != null && registryKey.GetValue("Puerto").ToString() != "")
            //                            {
            //                                this.Puerto = registryKey.GetValue("Puerto").ToString();
            //                                if (registryKey.GetValue("Control de Flujo") != null && registryKey.GetValue("Control de Flujo").ToString() != "")
            //                                {
            //                                    this.ControlFlujo = (Handshake)Enum.Parse(typeof(Handshake), registryKey.GetValue("Control de Flujo").ToString());
            //                                }
            //                                else
            //                                {
            //                                    str = "El 'Control de Flujo' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
            //                                    break;
            //                                }
            //                            }
            //                            else
            //                            {
            //                                str = "El 'Puerto' de Intefaz " + sNomEquipo + " no esta configurado.";
            //                                break;
            //                            }
            //                        }
            //                        else
            //                        {
            //                            str = "La 'Paridad' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
            //                            break;
            //                        }
            //                    }
            //                    else
            //                    {
            //                        str = "Los 'Bits de Parada' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
            //                        break;
            //                    }
            //                }
            //                else
            //                {
            //                    str = "Los 'Bits de Datos' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
            //                    break;
            //                }
            //            }
            //            else
            //            {
            //                str = "Los 'Bits por Segundo' del puerto de Intefaz " + sNomEquipo + " no esta configurado.";
            //                break;
            //            }
            //        }
            //        if (registryKey.GetValue("Interface via TCP/IP") != null && registryKey.GetValue("Interface via TCP/IP").ToString() != "" && bool.Parse(registryKey.GetValue("Interface via TCP/IP").ToString()))
            //        {
            //            if (registryKey.GetValue("Direccion IP") != null && registryKey.GetValue("Direccion IP").ToString() != "")
            //            {
            //                this.DireccionIP = registryKey.GetValue("Direccion IP").ToString();
            //                if (registryKey.GetValue("Puerto") != null && registryKey.GetValue("Puerto").ToString() != "")
            //                {
            //                    this.Puerto = registryKey.GetValue("Puerto").ToString();
            //                }
            //                else
            //                {
            //                    str = "El 'Puerto' de Intefaz " + sNomEquipo + " no esta configurado.";
            //                    break;
            //                }
            //            }
            //            else
            //            {
            //                str = "La 'Direccion IP' de Intefaz " + sNomEquipo + " no esta configurado.";
            //                break;
            //            }
            //        }
            //        if (registryKey.GetValue("Codigo capturado inc. Id Muestra") != null && registryKey.GetValue("Codigo capturado inc. Id Muestra").ToString() != "")
            //        {
            //            this.CodIncIdMue = bool.Parse(registryKey.GetValue("Codigo capturado inc. Id Muestra").ToString());
            //            flag = true;
            //            break;
            //        }
            //        str = "El indicador de 'Codigo capturado inc. Id Muestra' del " + sNomEquipo + " no esta configurado.";
            //        break;
            //    }
            //}
            if (!flag)
                str = "Los parametros de Comunicacion con el " + sNomEquipo + "  no estan total o adecuadamente configurados. (" + str + ")";
            return str;
        }

        //public string ConsultarConfiguracionMonitor(int iIdEquipo, string sNomEquipo, out bool bCodIncIdMue)
        //{
        //    bool flag = false;
        //    string str = "";
        //    bCodIncIdMue = false;
        //    for (int index = 1; index <= 6; ++index)
        //    {
        //        RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\SIGLA\\INTERFACES\\INTERFAZ" + index.ToString().Trim(), true);
        //        if (bool.Parse(registryKey.GetValue("Activo").ToString()) && int.Parse(registryKey.GetValue("Analizador").ToString().Trim()) == iIdEquipo)
        //        {
        //            if (registryKey.GetValue("Intervalo de Recepcion") != null && registryKey.GetValue("Intervalo de Recepcion").ToString() != "")
        //            {
        //                this.IntervaloEjecucion = int.Parse(registryKey.GetValue("Intervalo de Recepcion").ToString().Trim().ToUpper()) * 1000;
        //                if (registryKey.GetValue("Estado Resultado Asignado") != null && registryKey.GetValue("Estado Resultado Asignado").ToString() != "")
        //                {
        //                    this.iEstadoResultado = int.Parse(registryKey.GetValue("Estado Resultado Asignado").ToString());
        //                    if (registryKey.GetValue("Condicion Asignacion Estado") != null && registryKey.GetValue("Condicion Asignacion Estado").ToString() != "")
        //                    {
        //                        this.iCondicionEstado = int.Parse(registryKey.GetValue("Condicion Asignacion Estado").ToString());
        //                        if (registryKey.GetValue("Codigo capturado inc. Id Muestra") != null && registryKey.GetValue("Codigo capturado inc. Id Muestra").ToString() != "")
        //                        {
        //                            bCodIncIdMue = bool.Parse(registryKey.GetValue("Codigo capturado inc. Id Muestra").ToString());
        //                            flag = true;
        //                            break;
        //                        }
        //                        str = "El indicador de 'Codigo capturado inc. Id Muestra' del " + sNomEquipo + " no esta configurado.";
        //                        break;
        //                    }
        //                    str = "La Condicion de Asignacion del Estado de Resultado del " + sNomEquipo + " no esta configurado.";
        //                    break;
        //                }
        //                str = "El Estado de Resultado del " + sNomEquipo + " no esta configurado.";
        //                break;
        //            }
        //            str = "El 'Intervalo de Ejecución' del Monitor " + sNomEquipo + " no esta configurado.";
        //            break;
        //        }
        //    }
        //    if (!flag)
        //        str = "El Monitor del Analizador " + sNomEquipo + "  no esta configurado.";
        //    return str;
        //}

        public Orden ConsultarDatosOrden(int iCodSed, int iCodTcl, string sNumOrd)
        {
            var registros = ServiceManager<UsuarioSvc>.Provider.ObtenerUsuario(sNumOrd);
            var orden = new Orden()
            {
                NcoPac = registros.NroDocumento,
                NomPac = registros.Nombres,
                AppPac = registros.ApellidoPaterno,
                ApmMat = registros.ApellidoMaterno,
                EdaPac = registros.Edad,
                FecNac = registros.FechaNacimiento,
                SexPac = registros.Sexo
            };

            return orden;
        }

        public List<string> ConsultarPruebasOrden(int iIdEquipo, int iCodSed, int iCodTcl, string sNumOrd, int iAnalisisAProcesar, string sCodMue = "")
        {
            List<string> stringList = new List<string>();

            var registros = ServiceManager<UsuarioSvc>.Provider.ListarPruebaUsuario(sNumOrd);
            try
            {
                stringList.AddRange(registros.Select(x => x.CodigoUnico).ToList());
            }
            catch { return new List<string>(); }
            return stringList;            
        }

        //public List<PruebaAnalizador> ConsultarPruebasOrdenes(int iIdEquipo, string sFechaIni, string sFechaFin, int iAnalisisAProcesar)
        //{
        //    var pruebaAnalizadorList = new List<PruebaAnalizador>();
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            return pruebaAnalizadorList;
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new ClinicaException(ExceptionIds.ErrorMaglumi
        //                  , "Error en el metodo:ConsultarPruebasOrdenes."
        //                  , new object[] { null });
        //        }
        //    }

        //    //BaseDatos baseDatos = new BaseDatos(this.cn);
        //    //List<InterfazANALIZADOR.PruebaAnalizador> pruebaAnalizadorList = new List<InterfazANALIZADOR.PruebaAnalizador>();
        //    //try
        //    //{
        //    //    baseDatos.ConectarDB();
        //    //    baseDatos.CrearStoreProc("SP_SEL_PRUEBASINTERFAZ_ORDENES");
        //    //    baseDatos.AgregarParametro(DbType.String, "@FECINI", (object)sFechaIni, false);
        //    //    baseDatos.AgregarParametro(DbType.String, "@FECFIN", (object)sFechaFin, false);
        //    //    baseDatos.AgregarParametro(DbType.Int32, "@IDEQUI", (object)iIdEquipo, false);
        //    //    baseDatos.AgregarParametro(DbType.Int32, "@QUEPRO", (object)iAnalisisAProcesar, false);
        //    //    DbDataReader dbDataReader = baseDatos.EjecutarConsulta();
        //    //    while (dbDataReader.Read())
        //    //        pruebaAnalizadorList.Add(new InterfazANALIZADOR.PruebaAnalizador()
        //    //        {
        //    //            CodSed = (int)dbDataReader["CodSed"],
        //    //            CodTcl = (int)dbDataReader["CodTcl"],
        //    //            NumOrd = (int)dbDataReader["NumOrd"],
        //    //            IdTest = dbDataReader["IdTest"].ToString()
        //    //        });
        //    //    dbDataReader.Close();
        //    //    return pruebaAnalizadorList;
        //    //}
        //    //finally
        //    //{
        //    //    baseDatos.DesconectarDB();
        //    //}
        //}

        public void GuadarTramaResultados(string TramaDatos, string sNumOrd)
        {
            ServiceManager<UsuarioSvc>.Provider.RecibirTramaUsuario(sNumOrd, TramaDatos);          
        }

        //public List<TramaInterfaz> ObtenerTramaResultados(int iIdEqui)
        //{
        //    List<TramaInterfaz> tramaInterfazList = new List<TramaInterfaz>();
        //    TramaInterfaz tramaInterfaz = new TramaInterfaz();
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {
        //            return tramaInterfazList;
        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new ClinicaException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:ObtenerTramaResultados."
        //                  , new object[] { null });
        //        }
        //    }

        //    //BaseDatos baseDatos = new BaseDatos(this.cn);
        //    //List<TramaInterfaz> tramaInterfazList = new List<TramaInterfaz>();
        //    //TramaInterfaz tramaInterfaz = new TramaInterfaz();
        //    //try
        //    //{
        //    //    baseDatos.ConectarDB();
        //    //    baseDatos.CrearStoreProc("SP_SEL_TRAMAINTERFAZ");
        //    //    baseDatos.AgregarParametro(DbType.String, "@IDEQUI", (object)iIdEqui, false);
        //    //    DbDataReader dbDataReader = baseDatos.EjecutarConsulta();
        //    //    while (dbDataReader.Read())
        //    //        tramaInterfazList.Add(new InterfazANALIZADOR.TramaInterfaz()
        //    //        {
        //    //            CodTri = int.Parse(dbDataReader["CodTri"].ToString()),
        //    //            TraDat = dbDataReader["TraDat"].ToString()
        //    //        });
        //    //    dbDataReader.Close();
        //    //    return tramaInterfazList;
        //    //}
        //    //finally
        //    //{
        //    //    baseDatos.DesconectarDB();
        //    //}
        //}

        //public void EliminarTramaResultados(int iCodTri, int iIdEqui)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new ClinicaException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:EliminarTramaResultados."
        //                  , new object[] { null });
        //        }
        //    }

        //    //BaseDatos baseDatos = new BaseDatos(this.cn);
        //    //try
        //    //{
        //    //    baseDatos.ConectarDB();
        //    //    baseDatos.CrearStoreProc("SP_DEL_TRAMAINTERFAZ");
        //    //    baseDatos.AgregarParametro(DbType.Int32, "@CODTRI", (object)iCodTri, false);
        //    //    baseDatos.AgregarParametro(DbType.Int32, "@IDEQUI", (object)iIdEqui, false);
        //    //    baseDatos.EjecutarComando();
        //    //}
        //    //finally
        //    //{
        //    //    baseDatos.DesconectarDB();
        //    //}
        //}

        //public void AnularTramaResultados(int iCodTri, int iIdEqui)
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new ClinicaException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:AnularTramaResultados."
        //                  , new object[] { null });
        //        }
        //    }

        //    //BaseDatos baseDatos = new BaseDatos(this.cn);
        //    //try
        //    //{
        //    //    baseDatos.ConectarDB();
        //    //    baseDatos.CrearStoreProc("SP_ANU_TRAMAINTERFAZ");
        //    //    baseDatos.AgregarParametro(DbType.Int32, "@CODTRI", (object)iCodTri, false);
        //    //    baseDatos.AgregarParametro(DbType.Int32, "@IDEQUI", (object)iIdEqui, false);
        //    //    baseDatos.EjecutarComando();
        //    //}
        //    //finally
        //    //{
        //    //    baseDatos.DesconectarDB();
        //    //}
        //}

        //public void AnularTramaResultadosError(int iCodTri, int iIdEqui, string sError = "")
        //{
        //    using (var ctx = new ModelBD())
        //    {
        //        try
        //        {

        //        }
        //        catch (Exception ex)
        //        {
        //            ExceptionManager.Instance.ManageException(ex);
        //            throw new ClinicaException(ExceptionIds.ErrorUsuario
        //                  , "Error en el metodo:AnularTramaResultadosError."
        //                  , new object[] { null });
        //        }
        //    }

        //    //BaseDatos baseDatos = new BaseDatos(this.cn);
        //    //try
        //    //{
        //    //    baseDatos.ConectarDB();
        //    //    baseDatos.CrearStoreProc("SP_ANU_TRAMAINTERFAZERROR");
        //    //    baseDatos.AgregarParametro(DbType.Int32, "@CODTRI", (object)iCodTri, false);
        //    //    baseDatos.AgregarParametro(DbType.Int32, "@IDEQUI", (object)iIdEqui, false);
        //    //    baseDatos.AgregarParametro(DbType.String, "@MSGERR", (object)sError, false);
        //    //    baseDatos.EjecutarComando();
        //    //}
        //    //finally
        //    //{
        //    //    baseDatos.DesconectarDB();
        //    //}
        //}

        //public string CheckSum(string Trama, Constante.SistemaNumerico pSistemaNumerico = Constante.SistemaNumerico.Hexadecimal)
        //{
        //    int num1 = 0;
        //    byte[] numArray = new byte[1];
        //    for (int index = 0; index < Trama.Length; ++index)
        //        num1 += (int)Convert.ToByte(Trama[index]);
        //    int num2 = num1 % 256;
        //    string str;
        //    if (pSistemaNumerico == Constante.SistemaNumerico.Hexadecimal)
        //    {
        //        numArray[0] = byte.Parse(num2.ToString());
        //        str = BitConverter.ToString(numArray);
        //    }
        //    else
        //        str = num2.ToString("000");
        //    return str;
        //}

        public string TraducirData(string sTrama)
        {
            Constante constante = new Constante();
            string str = "";
            for (int index = 0; index < sTrama.Length; ++index)
                str = (int)sTrama[index] != (int)constante.CC_SOH ? ((int)sTrama[index] != (int)constante.CC_STX ? ((int)sTrama[index] != (int)constante.CC_ETX ? ((int)sTrama[index] != (int)constante.CC_EOT ? ((int)sTrama[index] != (int)constante.CC_ENQ ? ((int)sTrama[index] != (int)constante.CC_ACK ? ((int)sTrama[index] != (int)constante.CC_LF ? ((int)sTrama[index] != (int)constante.CC_CR ? ((int)sTrama[index] != (int)constante.CC_NAK ? ((int)sTrama[index] != (int)constante.CC_ETB ? ((int)sTrama[index] != (int)constante.CC_NUL ? str + (object)sTrama[index] : str + "<NUL>") : str + "<ETB>") : str + "<NAK>") : str + "<CR>") : str + "<LF>") : str + "<ACK>") : str + "<ENQ>") : str + "<EOT>") : str + "<ETX>") : str + "<STX>") : str + "<SOH>";
            return str;
        }

        //public List<Componente> ConsultarComponentes(int iIdEquipo)
        //{
        //    ComponenteB componenteB = new ComponenteB(ParametosGen.userInterfaz, ParametosGen.passInterfaz);
        //    List<ClsOperador> listaWhere = new List<ClsOperador>();
        //    List<ClsOperador> listaOrder = new List<ClsOperador>();
        //    listaWhere.Add(new ClsOperador()
        //    {
        //        NomCampo = "IdEqui",
        //        Operador = "Igual",
        //        Valor = iIdEquipo.ToString()
        //    });
        //    return componenteB.ListarComponente(listaWhere, listaOrder);
        //}

        //public void RegistrarResultados(int iIdEquipo, List<OrdenAnalizador> lstOrdAnaliz, List<PruebaAnalizador> lstPruAnaliz)
        //{
        //    OrdenB oNegOrdenB = new OrdenB(ParametosGen.userInterfaz, ParametosGen.passInterfaz);
        //    ComponenteB componenteB = new ComponenteB(ParametosGen.userInterfaz, ParametosGen.passInterfaz);
        //    List<Orden> ordenList1 = new List<Orden>();
        //    List<Orden.OrdenxServicio> ordenxServicioList = new List<Orden.OrdenxServicio>();
        //    List<Orden.OrdenxComponente> lstOrdenxCompsPRUEBA = new List<Orden.OrdenxComponente>();
        //    List<Componente.Rango> ListaRangosOrden = new List<Componente.Rango>();
        //    int iCodEmp = 1;
        //    string sValFmt = "";
        //    string sOpeRes = "";
        //    string EstadoResultadoxAsignar = "";
        //    int codalm = 0;
        //    RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\SIGLA\\GENERAL\\SEDE", true);
        //    if (registryKey.GetValue("Almacen") != null && registryKey.GetValue("Almacen").ToString() != "")
        //        codalm = int.Parse(registryKey.GetValue("Almacen").ToString());
        //    for (int index = 0; index < lstOrdAnaliz.Count; ++index)
        //    {
        //        int iCodSed = lstOrdAnaliz[index].CodSed;
        //        int iCodTcl = lstOrdAnaliz[index].CodTcl;
        //        int iNumOrd = lstOrdAnaliz[index].NumOrd;
        //        List<PruebaAnalizador> lstPruSelAnaliz = lstPruAnaliz.FindAll((Predicate<InterfazANALIZADOR.PruebaAnalizador>)(pa => pa.CodSed == iCodSed && pa.CodTcl == iCodTcl && pa.NumOrd == iNumOrd));
        //        if (lstPruSelAnaliz.Count > 0)
        //        {
        //            List<Orden> ordenList2 = oNegOrdenB.ConsultarCabeceraOrdenB(iCodEmp, iCodSed, iCodTcl, iNumOrd);
        //            ListaRangosOrden = componenteB.ConsultarRangosOrdenSegunCondicionB(ordenList2[0].CodSed, ordenList2[0].CodTcl, ordenList2[0].NumOrd, 1, ordenList2[0].EdaPac, ordenList2[0].TipEda, ordenList2[0].SexPac, ordenList2[0].FecAte, ordenList2[0].IndPrm ? "S" : "N", ordenList2[0].IndMes ? "S" : "N");
        //            if (ordenList2.Count > 0)
        //            {
        //                int j;
        //                int iCanResFaltante;
        //                string sComEnt;
        //                string sMotRec;
        //                string sResRec;
        //                string sMotAnu;
        //                string sIdTest;
        //                string sValCor;
        //                string sValRep;
        //                byte[] bValImg;
        //                bool bActualizoAlMenosUno;
        //                bool bIndNor;
        //                bool bValorCritico;
        //                oNegOrdenB.CargarServiciosPendsIdEqui(iCodEmp, iCodSed, iCodTcl, iNumOrd, iIdEquipo).ForEach((Action<Orden.OrdenxServicio>)(os =>
        //                {
        //                    bActualizoAlMenosUno = false;
        //                    oNegOrdenB.ConsultarOrdenxComponenteB(iCodEmp, iCodSed, iCodTcl, iNumOrd, os.NumSee, out sComEnt, out sMotRec, out sResRec, out sMotAnu, iIdEquipo);
        //                    for (j = 0; j < lstPruSelAnaliz.Count; ++j)
        //                    {
        //                        sIdTest = lstPruSelAnaliz[j].IdTest;
        //                        sValCor = lstPruSelAnaliz[j].ValRes;
        //                        sOpeRes = lstPruSelAnaliz[j].OpeRes;
        //                        bValImg = lstPruSelAnaliz[j].Imagen;
        //                        lstOrdenxCompsPRUEBA = oNegOrdenB.LComponente.FindAll((Predicate<Orden.OrdenxComponente>)(oc =>
        //                        {
        //                            int? nullable = oc.IdEqui;
        //                            int num1 = iIdEquipo;
        //                            int num2;
        //                            if ((nullable.GetValueOrDefault() != num1 ? 0 : (nullable.HasValue ? 1 : 0)) != 0 && oc.IdTest.Trim().ToUpper().Equals(sIdTest.Trim().ToUpper()))
        //                            {
        //                                nullable = oc.CodMue;
        //                                if (!nullable.HasValue)
        //                                {
        //                                    num2 = 1;
        //                                    goto label_7;
        //                                }
        //                            }
        //                            nullable = oc.IdEqui;
        //                            int num3 = iIdEquipo;
        //                            if ((nullable.GetValueOrDefault() != num3 ? 0 : (nullable.HasValue ? 1 : 0)) != 0 && oc.IdTest.Trim().ToUpper().Equals(sIdTest.Trim().ToUpper()))
        //                            {
        //                                nullable = oc.CodMue;
        //                                if (nullable.HasValue)
        //                                {
        //                                    nullable = oc.CodMue;
        //                                    int? codMue = lstPruSelAnaliz[j].CodMue;
        //                                    num2 = nullable.GetValueOrDefault() != codMue.GetValueOrDefault() ? 0 : (nullable.HasValue == codMue.HasValue ? 1 : 0);
        //                                    goto label_7;
        //                                }
        //                            }
        //                            num2 = 0;
        //                            label_7:
        //                            return num2 != 0;
        //                        }));
        //                        lstOrdenxCompsPRUEBA.ForEach((Action<Orden.OrdenxComponente>)(oc =>
        //                        {
        //                            if ((oc.TipDat == 20002 || oc.TipDat == 20001) && this.EsNumero(sValCor, true))
        //                            {
        //                                bIndNor = true;
        //                                bIndNor = ComponenteB.DeterminarNormalidad(sValCor, ListaRangosOrden.FindAll((Predicate<Componente.Rango>)(ran => ran.CodCom == oc.CodCom)), out bValorCritico, out sValRep);
        //                                if (oc.IndRep && oc.ValFmt.Trim() != "")
        //                                    oc.ValPre = oc.ValFmt;
        //                                oNegOrdenB.ActualizarOrdenxComponenteB(oc.NumSse, oc.NumSco, sOpeRes, sValCor, out sValFmt, "", bIndNor, 140002, bValorCritico, sValRep, (byte[])null, ListaRangosOrden);
        //                                bActualizoAlMenosUno = true;
        //                            }
        //                            else if (oc.TipDat == 20003)
        //                            {
        //                                oNegOrdenB.ActualizarOrdenxComponenteB(oc.NumSse, oc.NumSco, sOpeRes, sValCor, out sValFmt, "", true, 140002, false, sValCor, (byte[])null, ListaRangosOrden);
        //                                bActualizoAlMenosUno = true;
        //                            }
        //                            else
        //                            {
        //                                if (oc.TipDat != 20005)
        //                                    return;
        //                                oNegOrdenB.ActualizarOrdenxComponenteB(oc.NumSse, oc.NumSco, sOpeRes, sValCor, out sValFmt, "", true, 140002, false, sValCor, bValImg, ListaRangosOrden);
        //                                bActualizoAlMenosUno = true;
        //                            }
        //                        }));
        //                    }
        //                    if (!bActualizoAlMenosUno)
        //                        return;
        //                    iCanResFaltante = 0;
        //                    oNegOrdenB.LComponente.ForEach((Action<Orden.OrdenxComponente>)(oc =>
        //                    {
        //                        if (oc.ValRes.Trim().Length != 0)
        //                            return;
        //                        ++iCanResFaltante;
        //                    }));
        //                    if (this.iEstadoResultado == 0 || this.iEstadoResultado == 1 && iCanResFaltante > 0 && (this.iCondicionEstado == 1 || this.iCondicionEstado == 2) || this.iEstadoResultado == 2 && (iCanResFaltante > 0 && this.iCondicionEstado == 2))
        //                        EstadoResultadoxAsignar = "S";
        //                    else if (this.iEstadoResultado == 1 && this.iCondicionEstado == 0 || this.iEstadoResultado == 1 && iCanResFaltante == 0 && (this.iCondicionEstado == 1 || this.iCondicionEstado == 2) || this.iEstadoResultado == 2 && this.iCondicionEstado == 1 && iCanResFaltante > 0)
        //                        EstadoResultadoxAsignar = "C";
        //                    else if (this.iEstadoResultado == 2 && this.iCondicionEstado == 0 || this.iEstadoResultado == 2 && (iCanResFaltante == 0 && (this.iCondicionEstado == 1 || this.iCondicionEstado == 2)))
        //                        EstadoResultadoxAsignar = "A";
        //                    if (EstadoResultadoxAsignar == "S")
        //                    {
        //                        os.IndModOrdenxServicioComentario = true;
        //                        oNegOrdenB.GrabarRegistroResultadoB(os, false, codalm);
        //                    }
        //                    else if (EstadoResultadoxAsignar == "C" || EstadoResultadoxAsignar == "A")
        //                    {
        //                        if (os.ResRec.Length == 0 && os.EstRes == 100003)
        //                        {
        //                            os.ResRec = "RESPUESTA AUTOMATICA: PROCESADO POR EL ANALIZADOR AUTOMATIZADO";
        //                            oNegOrdenB.RegistrarRepuestaRevisionDB(os);
        //                        }
        //                        os.IndModOrdenxServicioComentario = true;
        //                        oNegOrdenB.GrabarRegistroResultadoB(os, true, codalm);
        //                        if (EstadoResultadoxAsignar == "A")
        //                            oNegOrdenB.AprobarRegistroResultadoB(os, -1);
        //                    }
        //                }));
        //            }
        //        }
        //    }
        //}

        public byte[] HexStringToByteArray(string s)
        {
            s = s.Replace(" ", "");
            byte[] numArray = new byte[s.Length / 2];
            int startIndex = 0;
            while (startIndex < s.Length)
            {
                numArray[startIndex / 2] = Convert.ToByte(s.Substring(startIndex, 2), 16);
                startIndex += 2;
            }
            return numArray;
        }

        public string ByteArrayToHexString(byte[] data)
        {
            StringBuilder stringBuilder = new StringBuilder(data.Length * 3);
            foreach (byte num in data)
                stringBuilder.Append(Convert.ToString(num, 16).PadLeft(2, '0').PadRight(3, ' '));
            return stringBuilder.ToString().ToUpper();
        }

        public bool EsNumero(string sValor, bool bIncluyeDecimal)
        {
            bool flag = true;
            int num = 0;
            sValor = sValor.Trim();
            for (int index = 0; index < sValor.Length; ++index)
            {
                if ((int)sValor[index] >= 48 && (int)sValor[index] <= 57)
                    flag = true;
                else if ((int)sValor[index] == 45)
                {
                    if (index == 0)
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        break;
                    }
                }
                else if (bIncluyeDecimal && (int)sValor[index] == 46)
                {
                    ++num;
                    if (num <= 1)
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        break;
                    }
                }
                else
                {
                    flag = false;
                    break;
                }
            }
            return flag;
        }

        public string ReplicarChar(char pCarac, int CantChar)
        {
            string str = "";
            for (int index = 1; index <= CantChar; ++index)
                str += (string)(object)pCarac;
            return str;
        }


        #region  RECEPCION DATOS
        const int R = 0;
        const int POSICION_NUMERAL = 1;
        const int POSICION_CODIGO_PRUEBA = 2;
        const int POSICION_NUMERO_ORDEN = 2;
        const int POSICION_RESULTADO = 3;
        const int POSICION_UNIDAD = 4;
        const int POSICION_RANGO = 5;

        private BIntPrueba ProcesarResultadosLocales(string linea)
        {
            var RESULTADOS = linea.Split('|').ToList().Select((x, y) => new { Value = x, Index = y }).ToList();
            var CODIGO_UNICO = RESULTADOS[POSICION_CODIGO_PRUEBA].Value.Replace("^", "").Trim();
            //var RESULTADO = string.Join("|", RESULTADOS.Where(z => z.Index > POSICION_CODIGO_PRUEBA).Select(x => x.Value));
            var RESULTADO = string.Join("|", RESULTADOS.Where(z => z.Index == POSICION_RESULTADO).Select(x => x.Value));
            var UNIDAD = RESULTADOS[POSICION_UNIDAD].Value.Trim();
            var RANGO = RESULTADOS[POSICION_RANGO].Value.Trim();

            var valor = Convert.ToDecimal(RESULTADO);
            ////MAG 2000 800
            //var valorR1 = Convert.ToDecimal(RANGO.Replace("to", "^").Split('^')[0].ToString());
            //var valorR2 = Convert.ToDecimal(RANGO.Replace("to", "^").Split('^')[1].ToString());

            //MAG X3
            var valorR1 = Convert.ToDecimal(RANGO.Replace("to", "-").Split('-')[0].ToString());
            var valorR2 = Convert.ToDecimal(RANGO.Replace("to", "-").Split('-')[1].ToString());

            var prueba = new BIntPrueba()
            {
                CodigoUnico = CODIGO_UNICO,
                ResultadoPrueba = valor >= valorR1 && valor <= valorR2 ? "NO REACTIVO" : "REACTIVO",
                Valor = Convert.ToDecimal(RESULTADO),
                ValorReferencia = RANGO.Replace("to", " - ").Trim(),
                Unidad = UNIDAD,
                FechaProcesaMaglumi = RESULTADOS[RESULTADOS.Count - 1].Value,
                FechaProcesamiento = DateTime.Now,
                FechaModificacion = DateTime.Now,
                EstadoInterfaz = 1,
                EstadoMaglumiId = (int)EstadoMaglumi.CONRESPUESTA
            };
            return prueba;
        }

        private string ObtenerNumeroOrden(string linea)
        {
            var RESULTADOS = linea.Split('|').ToList().Select((x, y) => new { Value = x, Index = y }).ToList();
            var NUMERO_ORDEN = "";

            if (Util.Get<int>("BS.INT") == 0)
            {
                var data = RESULTADOS[POSICION_NUMERO_ORDEN].Value;
                var nroc = data.ToString().Length;
                var ixx = nroc - 4;

                data = data.ToString().Substring(ixx, data.Length - ixx);
                NUMERO_ORDEN =  DateTime.Now.Year.ToString() + "000" + data;
            }
            else
            {
                NUMERO_ORDEN = RESULTADOS[POSICION_NUMERO_ORDEN].Value;
            }

            
            
            return NUMERO_ORDEN;
        }

        public void ActualizarTramaResultadosBD(string txt)
        {
            //var ruta = @"D:\Descargas\SIGA\636670812587826072.txt";
            //var ruta = Path.Combine(Path.GetTempPath(), DateTime.Now.Ticks.ToString() + ".txt");
            //File.WriteAllText(txt, ruta);

            //var lineas = File.ReadAllLines(ruta);
            var lineas = txt.Split('\r');
            var linea_orden = lineas.Where(x => x.StartsWith("O|1|")).FirstOrDefault();
            if (!string.IsNullOrEmpty(linea_orden))
            {
                var NUMERO_ORDEN = ObtenerNumeroOrden(linea_orden);

                var PRUEBAS_ORDEN_BD = ServiceManager<UsuarioSvc>.Provider.ListarPruebaUsuario(NUMERO_ORDEN);
                if (PRUEBAS_ORDEN_BD != null && PRUEBAS_ORDEN_BD.Count > 0)
                {
                    var PRUEBAS_ORDEN_MG = new List<BIntPrueba>();
                    foreach (var linea in lineas)
                    {
                        if (linea.StartsWith("R|1|") || linea.StartsWith("R|2|") || linea.StartsWith("R|3|") || linea.StartsWith("R|4|")
                            || linea.StartsWith("R|5|") || linea.StartsWith("R|6|") || linea.StartsWith("R|7|"))
                        {
                            PRUEBAS_ORDEN_MG.Add(ProcesarResultadosLocales(linea));
                        }
                    }

                    var RESULTADO_FINAL = (from a in PRUEBAS_ORDEN_BD
                                           join b in PRUEBAS_ORDEN_MG on a.CodigoUnico equals b.CodigoUnico
                                           select new BIntPrueba()
                                           {
                                               BIntPruebaId = a.BIntPruebaId,
                                               Descripcion = a.Descripcion,
                                               CodigoUnico = a.CodigoUnico,
                                               CodigoUnicoExamen = a.CodigoUnicoExamen,
                                               ResultadoPrueba = b.ResultadoPrueba,
                                               Valor = b.Valor,
                                               ValorReferencia = b.ValorReferencia,
                                               Unidad = b.Unidad,
                                               FechaModificacion = b.FechaModificacion,
                                               FechaProcesamiento = b.FechaProcesamiento,
                                               ModificadoPor = "AUTO",
                                               FechaProcesaMaglumi = b.FechaProcesaMaglumi,
                                               EstadoInterfaz = b.EstadoInterfaz,
                                               EstadoMaglumiId = b.EstadoMaglumiId
                                           }).ToList();

                    ServiceManager<UsuarioSvc>.Provider.ActualizarPruebas(RESULTADO_FINAL);

                    ServiceManager<UsuarioSvc>.Provider.RecibirTramaUsuario(NUMERO_ORDEN, txt);
                }
            }
        }
        public void ActualizarTramaEnvioBD(string numOrden, string txt)
        {
            try
            {
                ServiceManager<UsuarioSvc>.Provider.EnviarTramaUsuario(numOrden, txt);
            }
            catch
            {

            }
        }
        #endregion

        public class OrdenAnalizador
        {
            public int CodSed;
            public int CodTcl;
            public int NumOrd;
            public string IdAten;
        }

        public class PruebaAnalizador
        {
            public string OpeRes = "=";
            public int? CodMue = new int?();
            public int CodSed;
            public int CodTcl;
            public int NumOrd;
            public string IdAten;
            public string IdTest;
            public string ValRes;
            public byte[] Imagen;
        }

        public class TramaInterfaz
        {
            public int CodTri;
            public string TraDat;
        }
    }
}
