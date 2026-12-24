using CLINICA.BancoSangre.Utilitarios;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CLINICA.BancoSangre.Web.Controllers
{
    public class ReporteController : Base
    {
        // GET: Reporte
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult VerReporte(int evaluacionId, string codigoEvaluacion)
        {
            SessionHelper.Set<string>("rptName", "FichaEvaluacion.rpt");
            SessionHelper.Set<string>("codigoEvaluacion", codigoEvaluacion);
            Hashtable htParam = new Hashtable();
            htParam.Add("EvaluacionId", evaluacionId);
            SessionHelper.Set<Hashtable>("rptParam", htParam);

            return Json(true, JsonRequestBehavior.AllowGet);

        }

        public void VerReporteFichaEval()
        {
            try
            {

                string reportName = SessionHelper.Get<string>("rptName");
                string codigoEvaluacion = SessionHelper.Get<string>("codigoEvaluacion");
                Hashtable htParam = SessionHelper.Get<Hashtable>("rptParam");

                ReportDocument rdCot = new ReportDocument();
                string strRptPath = Server.MapPath("~/Reports/") + reportName;
                rdCot.Load(strRptPath);

                ConnectionInfo connInfo = new ConnectionInfo();
                connInfo.ServerName = Settings.Get<string>("SERVAPP");
                connInfo.DatabaseName = Settings.Get<string>("BDAPP");
                connInfo.UserID = Settings.Get<string>("BDUSER");
                connInfo.Password = Settings.Get<string>("BDPASSW");

                foreach (DictionaryEntry de in htParam)
                {
                    rdCot.SetParameterValue(de.Key.ToString(), de.Value);
                }

                TableLogOnInfo tableLogOnInfo = new TableLogOnInfo();
                tableLogOnInfo.ConnectionInfo = connInfo;
                
                //rdCot.SetDatabaseLogon("","","","")

                ExceptionManager.Instance.ManageMessage(connInfo.ServerName + " "+ connInfo.DatabaseName+" " + connInfo.UserID+" " + connInfo.Password);

                foreach (CrystalDecisions.CrystalReports.Engine.Table table in rdCot.Database.Tables)
                {
                    table.ApplyLogOnInfo(tableLogOnInfo);
                    table.LogOnInfo.ConnectionInfo.ServerName = connInfo.ServerName;
                    table.LogOnInfo.ConnectionInfo.DatabaseName = connInfo.DatabaseName;
                    table.LogOnInfo.ConnectionInfo.UserID = connInfo.UserID;
                    table.LogOnInfo.ConnectionInfo.Password = connInfo.Password;
                    table.Location = Settings.Get<string>("BDAPP") + ".dbo." + table.Name;
                    ExceptionManager.Instance.ManageMessage(table.Location);
                }

                
                rdCot.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "FichaEvaluacion_" + codigoEvaluacion);

            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }
        }

        public JsonResult Reporte2018(int evaluacionId, string codigoEvaluacion)
        {
            SessionHelper.Set<string>("rptName", "FichaEvaluacion2018.rpt");
            SessionHelper.Set<string>("codigoEvaluacion", codigoEvaluacion);
            Hashtable htParam = new Hashtable();
            htParam.Add("EvaluacionId", evaluacionId);
            SessionHelper.Set<Hashtable>("rptParam", htParam);

            return Json(true, JsonRequestBehavior.AllowGet);

        }

        public void VerReporteFichaEval2018()
        {
            try
            {

                string reportName = SessionHelper.Get<string>("rptName");
                string codigoEvaluacion = SessionHelper.Get<string>("codigoEvaluacion");
                Hashtable htParam = SessionHelper.Get<Hashtable>("rptParam");

                ReportDocument rdCot = new ReportDocument();
                string strRptPath = Server.MapPath("~/Reports/") + reportName;
                rdCot.Load(strRptPath);

                ConnectionInfo connInfo = new ConnectionInfo();
                connInfo.ServerName = Settings.Get<string>("SERVAPP");
                connInfo.DatabaseName = Settings.Get<string>("BDAPP");
                connInfo.UserID = Settings.Get<string>("BDUSER");
                connInfo.Password = Settings.Get<string>("BDPASSW");

                foreach (DictionaryEntry de in htParam)
                {
                    rdCot.SetParameterValue(de.Key.ToString(), de.Value);
                }

                TableLogOnInfo tableLogOnInfo = new TableLogOnInfo();
                tableLogOnInfo.ConnectionInfo = connInfo;

                //rdCot.SetDatabaseLogon("","","","")

                ExceptionManager.Instance.ManageMessage(connInfo.ServerName + " " + connInfo.DatabaseName + " " + connInfo.UserID + " " + connInfo.Password);

                foreach (CrystalDecisions.CrystalReports.Engine.Table table in rdCot.Database.Tables)
                {
                    table.ApplyLogOnInfo(tableLogOnInfo);
                    table.LogOnInfo.ConnectionInfo.ServerName = connInfo.ServerName;
                    table.LogOnInfo.ConnectionInfo.DatabaseName = connInfo.DatabaseName;
                    table.LogOnInfo.ConnectionInfo.UserID = connInfo.UserID;
                    table.LogOnInfo.ConnectionInfo.Password = connInfo.Password;
                    table.Location = Settings.Get<string>("BDAPP") + ".dbo." + table.Name;
                    ExceptionManager.Instance.ManageMessage(table.Location);
                }


                rdCot.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "FichaEvaluacion_" + codigoEvaluacion);

            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }
        }
    }
}
