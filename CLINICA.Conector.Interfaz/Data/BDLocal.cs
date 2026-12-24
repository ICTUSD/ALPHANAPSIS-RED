using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.Conector.Interfaz.Data
{
    public class BDLocal
    {
        public static bool Activo = false;
        public static DataSet ds;

        public static bool ExisteTabla(string pNombreTabla)
        {
            return BDLocal.ds.Tables.IndexOf(pNombreTabla) >= 0;
        }

        public static void LiberarTablasLocalesDB()
        {
            if (BDLocal.ds == null)
                return;
            BDLocal.ds.Clear();
        }

        public static DataRow[] ConsultarRegistro(string pNombreTabla, string pCriterioBusqueda, string pCriterioOrdenamiento = "")
        {
            DataRow[] dataRowArray = new DataRow[0];
            if (BDLocal.ds != null)
            {
                int index = BDLocal.ds.Tables.IndexOf(pNombreTabla);
                if (index >= 0)
                    dataRowArray = BDLocal.ds.Tables[index].Select(pCriterioBusqueda, pCriterioOrdenamiento);
            }
            return dataRowArray;
        }

        //public static void CargarTablasParaModuloPrincipalDB(bool AppWeb)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_SEL_PERFILXUSUARIOXACCIONES '" + ParametosGen.user + "', '361,365,366,399,400';" + " EXEC SP_SEL_CONTROL;";
        //        baseDatos.CrearComando(StrSql);
        //        if (BDLocal.ds != null)
        //            BDLocal.ds.Clear();
        //        BDLocal.ds = baseDatos.ObtenerTablasDConsulta(new string[2]
        //        {
        //  "PERFILXUSUARIOXACCION",
        //  "CONTROL"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static void CargarTablasParaConsultaOrdenesDB(bool AppWeb)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_SEL_PERFILXUSUARIOXACCIONES '" + ParametosGen.user + "', '361,365,366';" + " EXEC SP_SEL_CONTROL;" + " EXEC SP_SEL_SEDEXUSUARIO '" + ParametosGen.user + "';";
        //        baseDatos.CrearComando(StrSql);
        //        if (BDLocal.ds != null)
        //            BDLocal.ds.Clear();
        //        BDLocal.ds = baseDatos.ObtenerTablasDConsulta(new string[3]
        //        {
        //  "PERFILXUSUARIOXACCION",
        //  "CONTROL",
        //  "SEDEXUSUARIO"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static void CargarTablasParaRegistroOrdenDB(bool AppWeb)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_SEL_PERFILXUSUARIOXACCIONES '" + ParametosGen.user + "', '366,369';" + " EXEC SP_SEL_TIPOCLIENTE 'IndReg=1 ','DesTcl ';" + " EXEC SP_SEL_CONSTANTE 'CodTco in (8,9) and IndReg=1','DesCon';" + " EXEC SP_SEL_MONEDA 'IndReg=1','DesMon';" + " EXEC SP_SEL_USUARIO_CBO 'IndReg=1','NomCom';" + " EXEC SP_SEL_SEDEXTIPOSCLIENTE 1;" + " EXEC SP_SEL_CONTROL;" + " EXEC SP_SEL_SEDEXUSUARIO '" + ParametosGen.user + "';";
        //        baseDatos.CrearComando(StrSql);
        //        if (BDLocal.ds != null)
        //            BDLocal.ds.Clear();
        //        BDLocal.ds = baseDatos.ObtenerTablasDConsulta(new string[8]
        //        {
        //  "PERFILXUSUARIOXACCION",
        //  "TIPOCLIENTE",
        //  "CONSTANTE",
        //  "MONEDA",
        //  "USUARIOCBO",
        //  "SEDEXTIPOSCLIENTE",
        //  "CONTROL",
        //  "SEDEXUSUARIO"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static void CargarTablasParaRegistroResultadosDB(bool AppWeb, string CodigoUsuario, string CodigoSede, string CodigoTipoCliente, string NumeroOrden)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string str1 = "";
        //        string[] strArray1 = new string[20];
        //        strArray1[0] = str1;
        //        strArray1[1] = " EXEC SP_SEL_PERFILXUSUARIOXACCIONES '";
        //        strArray1[2] = ParametosGen.user;
        //        strArray1[3] = "', '";
        //        string[] strArray2 = strArray1;
        //        int index1 = 4;
        //        int num = 618;
        //        string str2 = num.ToString();
        //        strArray2[index1] = str2;
        //        strArray1[5] = ",";
        //        string[] strArray3 = strArray1;
        //        int index2 = 6;
        //        num = 619;
        //        string str3 = num.ToString();
        //        strArray3[index2] = str3;
        //        strArray1[7] = ",";
        //        string[] strArray4 = strArray1;
        //        int index3 = 8;
        //        num = 434;
        //        string str4 = num.ToString();
        //        strArray4[index3] = str4;
        //        strArray1[9] = ",";
        //        string[] strArray5 = strArray1;
        //        int index4 = 10;
        //        num = 620;
        //        string str5 = num.ToString();
        //        strArray5[index4] = str5;
        //        strArray1[11] = ",";
        //        string[] strArray6 = strArray1;
        //        int index5 = 12;
        //        num = 450;
        //        string str6 = num.ToString();
        //        strArray6[index5] = str6;
        //        strArray1[13] = ",";
        //        string[] strArray7 = strArray1;
        //        int index6 = 14;
        //        num = 622;
        //        string str7 = num.ToString();
        //        strArray7[index6] = str7;
        //        strArray1[15] = ",";
        //        string[] strArray8 = strArray1;
        //        int index7 = 16;
        //        num = 384;
        //        string str8 = num.ToString();
        //        strArray8[index7] = str8;
        //        strArray1[17] = ",";
        //        string[] strArray9 = strArray1;
        //        int index8 = 18;
        //        num = 621;
        //        string str9 = num.ToString();
        //        strArray9[index8] = str9;
        //        strArray1[19] = "';";
        //        string StrSql = string.Concat(strArray1) + " EXEC SP_SEL_AREASXUSUARIO " + CodigoUsuario + ";" + " EXEC SP_SEL_TIPOCLIENTE 'IndReg=1 ','DesTcl ';" + " EXEC SP_SEL_ORDEN 'CodEmp = ''1'' and CodSed = ''" + CodigoSede + "'' and CodTcl = ''" + CodigoTipoCliente + "'' and NumOrd = ''" + NumeroOrden + "''','';" + " EXEC SP_SEL_ORDENXSERVICIOS 'CodEmp = ''1'' and CodSed = ''" + CodigoSede + "'' and CodTcl = ''" + CodigoTipoCliente + "'' and NumOrd = ''" + NumeroOrden + "''','';" + " EXEC SP_SEL_RANGOS_ORDEN " + CodigoSede + "," + CodigoTipoCliente + "," + NumeroOrden + ";" + " EXEC SP_SEL_VALORES_ORDEN " + CodigoSede + "," + CodigoTipoCliente + "," + NumeroOrden + ";" + " EXEC SP_SEL_CONTROL ;" + " EXEC SP_SEL_SEDEXUSUARIO '" + ParametosGen.user + "';";
        //        baseDatos.CrearComando(StrSql);
        //        if (BDLocal.ds != null)
        //            BDLocal.ds.Clear();
        //        BDLocal.ds = baseDatos.ObtenerTablasDConsulta(new string[9]
        //        {
        //  "PERFILXUSUARIOXACCION",
        //  "AREASXUSUARIO",
        //  "TIPOCLIENTE",
        //  "ORDEN",
        //  "ORDENXSERVICIOS",
        //  "RANGOS",
        //  "VALORES",
        //  "CONTROL",
        //  "SEDEXUSUARIO"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static void CargarTablasDeOrdenConsultadaDB(bool AppWeb, string CodigoSede, string CodigoTipoCliente, string NumeroOrden, string CodigoCliente)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_SEL_ORDEN 'CodEmp = ''1'' and CodSed = ''" + CodigoSede + "'' and CodTcl = ''" + CodigoTipoCliente + "'' and NumOrd = ''" + NumeroOrden + "''','';" + " EXEC SP_SEL_ORDENXSERVICIOS 'CodEmp = ''1'' and CodSed = ''" + CodigoSede + "'' and CodTcl = ''" + CodigoTipoCliente + "'' and NumOrd = ''" + NumeroOrden + "''','';" + " EXEC SP_SEL_ORDENXMUESTRAS 1," + CodigoSede + "," + CodigoTipoCliente + "," + NumeroOrden + ";" + " EXEC SP_SEL_ORDENXMUESTRASERVICIO 1," + CodigoSede + "," + CodigoTipoCliente + "," + NumeroOrden + ";" + " EXEC SP_SEL_ORDENIMG '" + int.Parse(CodigoSede).ToString("00") + CodigoTipoCliente + NumeroOrden + "';" + " EXEC SP_SEL_DESTINO 'CodCli=" + CodigoCliente + "','DesDes';" + " EXEC SP_SEL_SEDEXTIPOSCLIENTE " + CodigoSede + ";" + " EXEC SP_SEL_CONTROL ;";
        //        baseDatos.CrearComando(StrSql);
        //        if (BDLocal.ds != null)
        //            BDLocal.ds.Clear();
        //        BDLocal.ds = baseDatos.ObtenerTablasDConsulta(new string[8]
        //        {
        //  "ORDEN",
        //  "ORDENXSERVICIOS",
        //  "ORDENXMUESTRAS",
        //  "ORDENXMUESTRASERVICIO",
        //  "ORDENIMG",
        //  "DESTINO",
        //  "SEDEXTIPOSCLIENTE",
        //  "CONTROL"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static void CargarTablasDeServicioConsultadoEnRegResultDB(bool AppWeb, int CodSed, int CodTcl, int NumOrd, int NumSSe, int CodSer, int CodPac)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_SEL_SERVICIO_INFCON " + CodSer.ToString() + ";" + " EXEC " + string.Format("SP_SEL_ORDENXCOMPONENTE {0},{1},{2},{3},{4}", (object)1, (object)CodSed, (object)CodTcl, (object)NumOrd, (object)NumSSe) + ";" + " EXEC " + string.Format("SP_SEL_ORDENXSERVICIOCOMENTARIO {0},{1},{2},{3},{4}", (object)1, (object)CodSed, (object)CodTcl, (object)NumOrd, (object)NumSSe) + ";" + " EXEC " + string.Format("SP_RPT_HISTORIAL {0},{1}", (object)CodPac, (object)CodSer) + ";";
        //        baseDatos.CrearComando(StrSql);
        //        if (BDLocal.ds != null)
        //            BDLocal.ds.Clear();
        //        BDLocal.ds = baseDatos.ObtenerTablasDConsulta(new string[4]
        //        {
        //  "SERVICIO_INFCON",
        //  "ORDENXCOMPONENTE",
        //  "ORDENXSERVICIOCOMENTARIO",
        //  "HISTORIAL"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static DataSet ObtenerTablasParaCreacionOrdenDB(bool AppWeb, List<Orden.OrdenxServicio> ListaServicio)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        string str1 = "";
        //        foreach (Orden.OrdenxServicio ordenxServicio in ListaServicio)
        //            str1 = str1 + ordenxServicio.CodSer.ToString() + ",";
        //        string str2 = str1.Substring(0, str1.Length - 1);
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_SEL_ANALISISXCOMPONENTE 'ac.Codser in (" + str2 + ") and ac.indreg=1','ac.codser, cla.ordcla, ac.ordcom';";
        //        baseDatos.CrearComando(StrSql);
        //        return baseDatos.ObtenerTablasDConsulta(new string[1]
        //        {
        //  "ANALISISXCOMPONENTE"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static DataSet ObtenerTablasParaModificacionOrdenDB(bool AppWeb, int CodSed, int CodTcl, int NumOrd, List<Orden.OrdenxServicio> ListaServicio)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        string str1 = "";
        //        foreach (Orden.OrdenxServicio ordenxServicio in ListaServicio)
        //            str1 = str1 + ordenxServicio.CodSer.ToString() + ",";
        //        string str2 = str1.Substring(0, str1.Length - 1);
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_SEL_ANALISISXCOMPONENTE 'ac.Codser in (" + str2 + ") and ac.indreg=1','ac.codser, cla.ordcla, ac.ordcom';" + " EXEC " + string.Format("SP_SEL_ORDEN_HIJOS_EXISTENTES 1,{0},{1},{2}", (object)CodSed, (object)CodTcl, (object)NumOrd) + ";";
        //        baseDatos.CrearComando(StrSql);
        //        return baseDatos.ObtenerTablasDConsulta(new string[5]
        //        {
        //  "ANALISISXCOMPONENTE",
        //  "ORDENCOMENTARIO",
        //  "ORDENXSERVICIO",
        //  "ORDENXSERVICIOPAQUETE",
        //  "ORDENXMUESTRA"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static void CargarTablasParaInformeResultadoDB(bool AppWeb, int pCodSed, int pTipCli, int? pNumIni, int? pNumFin, DateTime? pFecIni, DateTime? pFecFin, int? pCodCli, int pComReg, int IndEstRes, int IndServsAImp, string pXMLAnalisis, bool bImprimeHistorico, bool bImprimeResultsAnter)
        //{
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(AppWeb));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string str1 = "";
        //        string format1 = " EXEC SP_SEL_CABECERAREPORTERESULTADO {0},{1},{2},{3},{4},{5},{6}";
        //        object[] objArray1 = new object[7]
        //        {
        //  (object) pCodSed,
        //  (object) pTipCli,
        //  pNumIni.HasValue ? (object) pNumIni.ToString() : (object) "null",
        //  pNumFin.HasValue ? (object) pNumFin.ToString() : (object) "null",
        //  null,
        //  null,
        //  null
        //        };
        //        object[] objArray2 = objArray1;
        //        int index1 = 4;
        //        DateTime dateTime;
        //        string str2;
        //        if (!pFecIni.HasValue)
        //        {
        //            str2 = "null";
        //        }
        //        else
        //        {
        //            object[] objArray3 = new object[5]
        //            {
        //    (object) "'",
        //    null,
        //    null,
        //    null,
        //    null
        //            };
        //            object[] objArray4 = objArray3;
        //            int index2 = 1;
        //            dateTime = pFecIni.Value;
        //            string shortDateString = dateTime.ToShortDateString();
        //            objArray4[index2] = (object)shortDateString;
        //            objArray3[2] = (object)" ";
        //            object[] objArray5 = objArray3;
        //            int index3 = 3;
        //            dateTime = pFecIni.Value;
        //            // ISSUE: variable of a boxed type
        //            __Boxed<TimeSpan> timeOfDay = (System.ValueType)dateTime.TimeOfDay;
        //            objArray5[index3] = (object)timeOfDay;
        //            objArray3[4] = (object)"'";
        //            str2 = string.Concat(objArray3);
        //        }
        //        objArray2[index1] = (object)str2;
        //        object[] objArray6 = objArray1;
        //        int index4 = 5;
        //        string str3;
        //        if (!pFecFin.HasValue)
        //        {
        //            str3 = "null";
        //        }
        //        else
        //        {
        //            object[] objArray3 = new object[5]
        //            {
        //    (object) "'",
        //    null,
        //    null,
        //    null,
        //    null
        //            };
        //            object[] objArray4 = objArray3;
        //            int index2 = 1;
        //            dateTime = pFecFin.Value;
        //            string shortDateString = dateTime.ToShortDateString();
        //            objArray4[index2] = (object)shortDateString;
        //            objArray3[2] = (object)" ";
        //            object[] objArray5 = objArray3;
        //            int index3 = 3;
        //            dateTime = pFecFin.Value;
        //            // ISSUE: variable of a boxed type
        //            __Boxed<TimeSpan> timeOfDay = (System.ValueType)dateTime.TimeOfDay;
        //            objArray5[index3] = (object)timeOfDay;
        //            objArray3[4] = (object)"'";
        //            str3 = string.Concat(objArray3);
        //        }
        //        objArray6[index4] = (object)str3;
        //        objArray1[6] = pCodCli.HasValue ? (object)pCodCli.ToString() : (object)"null";
        //        object[] objArray7 = objArray1;
        //        string str4 = string.Format(format1, objArray7);
        //        string str5 = ";";
        //        string str6 = str1 + str4 + str5;
        //        string format2 = " EXEC SP_RPT_RESULTADO_MEJORADO {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},'{11}',{12}";
        //        object[] objArray8 = new object[13];
        //        objArray8[0] = (object)1;
        //        objArray8[1] = (object)pCodSed;
        //        objArray8[2] = (object)pTipCli;
        //        objArray8[3] = pNumIni.HasValue ? (object)pNumIni.ToString() : (object)"null";
        //        objArray8[4] = pNumFin.HasValue ? (object)pNumFin.ToString() : (object)"null";
        //        object[] objArray9 = objArray8;
        //        int index5 = 5;
        //        string str7;
        //        if (!pFecIni.HasValue)
        //        {
        //            str7 = "null";
        //        }
        //        else
        //        {
        //            object[] objArray3 = new object[5]
        //            {
        //    (object) "'",
        //    null,
        //    null,
        //    null,
        //    null
        //            };
        //            object[] objArray4 = objArray3;
        //            int index2 = 1;
        //            dateTime = pFecIni.Value;
        //            string shortDateString = dateTime.ToShortDateString();
        //            objArray4[index2] = (object)shortDateString;
        //            objArray3[2] = (object)" ";
        //            object[] objArray5 = objArray3;
        //            int index3 = 3;
        //            dateTime = pFecIni.Value;
        //            // ISSUE: variable of a boxed type
        //            __Boxed<TimeSpan> timeOfDay = (System.ValueType)dateTime.TimeOfDay;
        //            objArray5[index3] = (object)timeOfDay;
        //            objArray3[4] = (object)"'";
        //            str7 = string.Concat(objArray3);
        //        }
        //        objArray9[index5] = (object)str7;
        //        object[] objArray10 = objArray8;
        //        int index6 = 6;
        //        string str8;
        //        if (!pFecFin.HasValue)
        //        {
        //            str8 = "null";
        //        }
        //        else
        //        {
        //            object[] objArray3 = new object[5]
        //            {
        //    (object) "'",
        //    null,
        //    null,
        //    null,
        //    null
        //            };
        //            object[] objArray4 = objArray3;
        //            int index2 = 1;
        //            dateTime = pFecFin.Value;
        //            string shortDateString = dateTime.ToShortDateString();
        //            objArray4[index2] = (object)shortDateString;
        //            objArray3[2] = (object)" ";
        //            object[] objArray5 = objArray3;
        //            int index3 = 3;
        //            dateTime = pFecFin.Value;
        //            // ISSUE: variable of a boxed type
        //            __Boxed<TimeSpan> timeOfDay = (System.ValueType)dateTime.TimeOfDay;
        //            objArray5[index3] = (object)timeOfDay;
        //            objArray3[4] = (object)"'";
        //            str8 = string.Concat(objArray3);
        //        }
        //        objArray10[index6] = (object)str8;
        //        objArray8[7] = pCodCli.HasValue ? (object)pCodCli.ToString() : (object)"null";
        //        objArray8[8] = (object)pComReg;
        //        objArray8[9] = (object)IndEstRes;
        //        objArray8[10] = (object)IndServsAImp;
        //        objArray8[11] = (object)pXMLAnalisis;
        //        objArray8[12] = (object)(bImprimeHistorico ? 1 : 0);
        //        object[] objArray11 = objArray8;
        //        string str9 = string.Format(format2, objArray11);
        //        string str10 = ";";
        //        string StrSql = str6 + str9 + str10;
        //        if (bImprimeHistorico || bImprimeResultsAnter)
        //        {
        //            string str11 = StrSql;
        //            string format3 = " EXEC SP_RPT_RESULTADO_HISTORIALINCLUIDO {0},{1},{2},{3},{4},{5},{6},{7}";
        //            object[] objArray3 = new object[8]
        //            {
        //    (object) 1,
        //    (object) pCodSed,
        //    (object) pTipCli,
        //    pNumIni.HasValue ? (object) pNumIni.ToString() : (object) "null",
        //    pNumFin.HasValue ? (object) pNumFin.ToString() : (object) "null",
        //    null,
        //    null,
        //    null
        //            };
        //            object[] objArray4 = objArray3;
        //            int index2 = 5;
        //            string str12;
        //            if (!pFecIni.HasValue)
        //            {
        //                str12 = "null";
        //            }
        //            else
        //            {
        //                object[] objArray5 = new object[5]
        //                {
        //      (object) "'",
        //      null,
        //      null,
        //      null,
        //      null
        //                };
        //                object[] objArray12 = objArray5;
        //                int index3 = 1;
        //                dateTime = pFecIni.Value;
        //                string shortDateString = dateTime.ToShortDateString();
        //                objArray12[index3] = (object)shortDateString;
        //                objArray5[2] = (object)" ";
        //                object[] objArray13 = objArray5;
        //                int index7 = 3;
        //                dateTime = pFecIni.Value;
        //                // ISSUE: variable of a boxed type
        //                __Boxed<TimeSpan> timeOfDay = (System.ValueType)dateTime.TimeOfDay;
        //                objArray13[index7] = (object)timeOfDay;
        //                objArray5[4] = (object)"'";
        //                str12 = string.Concat(objArray5);
        //            }
        //            objArray4[index2] = (object)str12;
        //            object[] objArray14 = objArray3;
        //            int index8 = 6;
        //            string str13;
        //            if (!pFecFin.HasValue)
        //            {
        //                str13 = "null";
        //            }
        //            else
        //            {
        //                object[] objArray5 = new object[5]
        //                {
        //      (object) "'",
        //      null,
        //      null,
        //      null,
        //      null
        //                };
        //                object[] objArray12 = objArray5;
        //                int index3 = 1;
        //                dateTime = pFecFin.Value;
        //                string shortDateString = dateTime.ToShortDateString();
        //                objArray12[index3] = (object)shortDateString;
        //                objArray5[2] = (object)" ";
        //                object[] objArray13 = objArray5;
        //                int index7 = 3;
        //                dateTime = pFecFin.Value;
        //                // ISSUE: variable of a boxed type
        //                __Boxed<TimeSpan> timeOfDay = (System.ValueType)dateTime.TimeOfDay;
        //                objArray13[index7] = (object)timeOfDay;
        //                objArray5[4] = (object)"'";
        //                str13 = string.Concat(objArray5);
        //            }
        //            objArray14[index8] = (object)str13;
        //            objArray3[7] = pCodCli.HasValue ? (object)pCodCli.ToString() : (object)"null";
        //            object[] objArray15 = objArray3;
        //            string str14 = string.Format(format3, objArray15);
        //            string str15 = ";";
        //            StrSql = str11 + str14 + str15;
        //        }
        //        baseDatos.CrearComando(StrSql);
        //        BDLocal.LiberarTablasParaInformeResultadoDB();
        //        BDLocal.ds = baseDatos.ObtenerTablasDConsulta(new string[3]
        //        {
        //  "CABECERAREPORTERESULTADO",
        //  "RESULTADO_MEJORADO",
        //  "RESULTADO_HISTORIALINCLUIDO"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //}

        //public static void LiberarTablasParaInformeResultadoDB()
        //{
        //    BDLocal.ds.Tables["CABECERAREPORTERESULTADO"].Dispose();
        //    BDLocal.ds.Tables["RESULTADO_MEJORADO"].Dispose();
        //    BDLocal.ds.Tables["RESULTADO_HISTORIALINCLUIDO"].Dispose();
        //    BDLocal.ds.Tables.Remove("CABECERAREPORTERESULTADO");
        //    BDLocal.ds.Tables.Remove("RESULTADO_MEJORADO");
        //    BDLocal.ds.Tables.Remove("RESULTADO_HISTORIALINCLUIDO");
        //}

        //public static DataSet CobranzaDiariaDB(int CodSed, DateTime FecCob)
        //{
        //    DataSet dataSet = (DataSet)null;
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(false));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_RPT_REGISTRO_COBRANZAS " + CodSed.ToString() + ", '" + FecCob.ToShortDateString() + " " + (object)FecCob.TimeOfDay + "'";
        //        baseDatos.CrearComando(StrSql);
        //        dataSet = baseDatos.ObtenerTablasDConsulta(new string[2]
        //        {
        //  "MOVDELDIA",
        //  "MOVANTERIOR"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //    return dataSet;
        //}

        //public static DataSet ResumenValorizadoDB(int CodSed, DateTime FecIni, DateTime FecFin, int Segun, string TipoDetalle)
        //{
        //    DataSet dataSet = (DataSet)null;
        //    BaseDatos baseDatos = new BaseDatos(Conexion.CadenaConexion(false));
        //    try
        //    {
        //        baseDatos.ConectarDB();
        //        string StrSql = "" + " EXEC SP_RPT_RESUMEN_VALORIZADO " + CodSed.ToString() + ", '" + FecIni.ToShortDateString() + " " + (object)FecIni.TimeOfDay + "','" + FecFin.ToShortDateString() + " " + (object)FecFin.TimeOfDay + "'," + Segun.ToString() + ",'" + TipoDetalle + "'";
        //        baseDatos.CrearComando(StrSql);
        //        dataSet = baseDatos.ObtenerTablasDConsulta(new string[1]
        //        {
        //  "RESUMEN"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error: " + (object)ex);
        //    }
        //    finally
        //    {
        //        baseDatos.DesconectarDB();
        //    }
        //    return dataSet;
        //}

        public class ListaTablas
        {
            public static List<string> NombresTabla = new List<string>();
            public static List<string> ConsultasTabla = new List<string>();

            public static void AgregarReferenciaTabla(string sNombreTabla, string sConsultaTabla)
            {
                BDLocal.ListaTablas.NombresTabla.Add(sNombreTabla);
                BDLocal.ListaTablas.ConsultasTabla.Add(sConsultaTabla);
            }

            public static string[] ArregloNombresTabla()
            {
                string[] strArray = new string[BDLocal.ListaTablas.NombresTabla.Count];
                for (int index = 0; index < BDLocal.ListaTablas.NombresTabla.Count; ++index)
                    strArray[index] = BDLocal.ListaTablas.NombresTabla[index];
                return strArray;
            }
        }
    }
}
