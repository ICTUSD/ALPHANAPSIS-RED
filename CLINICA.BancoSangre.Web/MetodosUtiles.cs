using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Servicios.Interfaces;
using CLINICA.BancoSangre.Utilitarios;
using Newtonsoft.Json;
using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;

namespace CLINICA.BancoSangre.Web
{
    public class MetodosUtiles
    {
        private const string OpcionesUsuarioCacheKey = "OpcionesUsuarioCache";
        private const string OpcionesUsuarioCacheFechaKey = "OpcionesUsuarioCacheFechaUtc";
        private const string OpcionesUsuarioCacheVersionKey = "OpcionesUsuarioCacheVersion";
        private const string OpcionesUsuarioCacheUsuarioKey = "OpcionesUsuarioCacheUsuarioId";
        private static readonly TimeSpan DuracionCacheOpciones = TimeSpan.FromMinutes(5);
        private static readonly ConcurrentDictionary<int, long> VersionOpcionesUsuario = new ConcurrentDictionary<int, long>();

        public T ConvertirEntidad<T>(string data)
        {
            CultureInfo defaultCultureInfo = CultureInfo.CurrentCulture;
            JavaScriptSerializer jsserialize = new JavaScriptSerializer();
            var entidad = (T)JsonConvert.DeserializeObject(data, typeof(T));

            return entidad;
        }
        public T EncodeEntity<T>(object obj)
        {

            Type firstType = obj.GetType();

            foreach (PropertyInfo propertyInfo in firstType.GetProperties())
            {
                if (propertyInfo.CanRead && propertyInfo.CanWrite && propertyInfo.PropertyType == typeof(string))
                {
                    object value = propertyInfo.GetValue(obj, null);
                    if (value != null)
                    {
                        propertyInfo.SetValue(obj, Microsoft.Security.Application.Encoder.HtmlEncode(value.ToString()));
                    }

                }
            }
            return (T)obj;
        }
        public string ObtenerUsuarioLogueado()
        {
            var username = HttpContext.Current.Session["LoginUsuario"];

            if (username == null)
            {
                return null;
            }

            return ((Usuario)username).Username;
            
        }

        public int ObtenerUsuarioIdLogueado()
        {
            var usuarioId = HttpContext.Current.Session["UsuarioId"];

            if (usuarioId == null)
            {
                usuarioId = 0;
            }
            
            return (Int32)usuarioId;
            
        }
        public byte[] ObtenerPlantillaExportar(string nomArchivo)
        {

            var fileName = Path.Combine(HttpContext.Current.ApplicationInstance.Server.MapPath("~/App_Data/Plantillas/"), nomArchivo);

            var archivoBytes = File.ReadAllBytes(fileName);

            return archivoBytes;

        }

        public void DescargarArchivo(byte[] archivoBytes, string nomArchivoDescarga, string contentType)
        {
            nomArchivoDescarga = Microsoft.Security.Application.Encoder.HtmlEncode(nomArchivoDescarga);
            contentType = Microsoft.Security.Application.Encoder.HtmlEncode(contentType);
            try
            {
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("Content-Length", archivoBytes.Length.ToString());
                //HttpContext.Current.Response.AddHeader("Content-Disposition", HttpContext.Current.Server.UrlEncode(string.Format("attachment; filename={0}", nomArchivoDescarga)));
                HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", nomArchivoDescarga));
                HttpContext.Current.Response.ContentType = contentType;
                HttpContext.Current.Response.OutputStream.Write(archivoBytes, 0, archivoBytes.Length);
                HttpContext.Current.Response.Flush();
                HttpContext.Current.Response.End();
            }
            catch
            {

            }
        }

        public List<Opcion> ObtenerOpcionesUsuario(int usuarioId)
        {
            var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
            if (session == null)
            {
                return ServiceManager<OpcionSvc>.Provider.ListarOpciones(usuarioId) ?? new List<Opcion>();
            }

            var opciones = session[OpcionesUsuarioCacheKey] as List<Opcion>;
            var fechaCarga = session[OpcionesUsuarioCacheFechaKey] as DateTime?;
            var usuarioCache = session[OpcionesUsuarioCacheUsuarioKey] as int?;
            var versionCache = session[OpcionesUsuarioCacheVersionKey] as long?;
            var versionActual = VersionOpcionesUsuario.GetOrAdd(usuarioId, 0);
            var cacheVigente = opciones != null &&
                               fechaCarga.HasValue &&
                               usuarioCache.HasValue && usuarioCache.Value == usuarioId &&
                               versionCache.HasValue && versionCache.Value == versionActual &&
                               DateTime.UtcNow <= fechaCarga.Value.Add(DuracionCacheOpciones);

            if (cacheVigente)
            {
                return opciones;
            }

            opciones = ServiceManager<OpcionSvc>.Provider.ListarOpciones(usuarioId) ?? new List<Opcion>();
            session[OpcionesUsuarioCacheKey] = opciones;
            session[OpcionesUsuarioCacheFechaKey] = DateTime.UtcNow;
            session[OpcionesUsuarioCacheUsuarioKey] = usuarioId;
            session[OpcionesUsuarioCacheVersionKey] = versionActual;
            return opciones;
        }

        public void InvalidarOpcionesUsuario(int usuarioId)
        {
            VersionOpcionesUsuario.AddOrUpdate(usuarioId, 1, (id, version) => version + 1);

            var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
            var usuarioSesion = session == null ? null : session["UsuarioId"] as int?;
            if (usuarioSesion.HasValue && usuarioSesion.Value == usuarioId)
                LimpiarCacheOpcionesUsuario();
        }

        public void LimpiarCacheOpcionesUsuario()
        {
            var session = HttpContext.Current == null ? null : HttpContext.Current.Session;
            if (session == null) return;

            session.Remove(OpcionesUsuarioCacheKey);
            session.Remove(OpcionesUsuarioCacheFechaKey);
            session.Remove(OpcionesUsuarioCacheVersionKey);
            session.Remove(OpcionesUsuarioCacheUsuarioKey);
        }

        public string CargaMenuPrincipal(int idPerfil)
        {
            StringBuilder html = new StringBuilder();

            //var ADM = (int)Perfiles.Administrador;
            var usuarioId = (int)HttpContext.Current.Session["UsuarioId"];
            var listaOpciones = ObtenerOpcionesUsuario(usuarioId);

            var listaGrupos = listaOpciones.Where(m => m.ParentId == null).ToList();

            html.AppendLine("<div>");
            html.AppendLine("<ul id='menu' class='sidebar-menu'>");

            html.AppendLine("<li class='header'>MENÚ</li>");
            html.AppendLine(string.Format("<li class='sidebar-home-item'><a href='{0}' name='{0}'><i class='fa fa-home'></i><span>Inicio</span></a></li>", Util.GetUrl("~/Mantenimiento/Bienvenido")));

            foreach (var item in listaGrupos.OrderBy(p=>p.Orden))
            {                
                var subMenus = listaOpciones.Where(m => m.ParentId == item.OpcionId).ToList();
                var esGrupoMantenimiento = (item.Etiqueta ?? String.Empty).IndexOf("Mantenimiento", StringComparison.OrdinalIgnoreCase) >= 0;
                if (subMenus.Count() > 0)
                {
                    html.AppendLine("<li><a href='#' class='hide-links'><i class='fa fa-sitemap'></i><span>" + item.Etiqueta + "</span><span class='pull-right-container'></span><i class='fa fa-angle-left pull-right'></i></a>");
                    html.AppendLine("<ul class='treeview-menu'>");
                    html.AppendLine("<li>");
                    html.AppendLine("</li>");

                    if (esGrupoMantenimiento)
                    {
                        var urlCentroMantenimiento = Util.GetUrl("~/Mantenimiento/CentroMantenimiento");
                        html.AppendLine("<li class='maintenance-sidebar-home'>");
                        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='fa fa-th-large'></i><span>Centro de mantenimiento</span></a>", urlCentroMantenimiento));
                        html.AppendLine("</li>");
                    }

                    foreach (var sub in subMenus.OrderBy(p=>p.Orden))
                    {
                        html.AppendLine("<li>");
                        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl(sub.Url), sub.Etiqueta, "fa fa-users"));
                        html.AppendLine("</li>");
                    }

                    html.AppendLine("</ul>");
                    html.AppendLine("</li>");
                }
                else {
                    html.AppendLine("<li>");
                    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl(item.Url), item.Etiqueta, "fa fa-cube"));
                    html.AppendLine("</li>");
                }
            }


            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li><a href='#' class='hide-links'><i class='fa fa-sitemap'></i><span>Mantenimiento</span><span class='pull-right-container'></span><i class='fa fa-angle-left pull-right'></i></a>");
            //    html.AppendLine("<ul class='treeview-menu'");
            //    html.AppendLine("<li>");
            //    html.AppendLine("</li>");
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/CentroSalud"), "Hospitales / Clinicas", "fa fa-users"));
            //        html.AppendLine("</li>");
            //    }

            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Usuario"), "Usuario", "fa fa-tag"));
            //        html.AppendLine("</li>");
            //    }

            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Cargo"), "Cargo", "fa fa-user"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/TipoPostulante"), "Tipo Postulante", "fa fa-folder-open"));
            //        html.AppendLine("</li>");
            //    }

            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/TipoDonante"), "Tipo Donante", "fa fa-list-alt"));
            //        html.AppendLine("</li>");
            //    }

            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/TipoReposicion"), "Tipo Reposiciòn", "fa fa-cubes"));
            //        html.AppendLine("</li>");
            //    }

            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/TipoFiliacion"), "Tipo Filiacion", "fa fa-child"));
            //        html.AppendLine("</li>");
            //    }

            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/TipoDocumento"), "Tipo Documento", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/TipoInstruccion"), "Tipo Instrucción", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/EstadoCivil"), "Estado Civil", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Frecuencia"), "Frecuencia", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Servicios"), "Servicios", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }


            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Grupo"), "Grupo", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Factor"), "Factor", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/TipoDonacion"), "Tipo Donación", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Especialidad"), "Especialidad", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Hemocomponentes"), "Valores Hemocomponentes", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }
            //    if (idPerfil == ADM)
            //    {
            //        html.AppendLine("<li>");
            //        html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Mantenimiento/Consultorio"), "Consultorios", "fa fa-calendar-plus-o"));
            //        html.AppendLine("</li>");
            //    }

            //    html.AppendLine("</ul>");
            //    html.AppendLine("</li>");

            //}

            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Receptor/Index"), "Receptores", "fa fa-cube"));
            //    html.AppendLine("</li>");
            //}

            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/Postulante/Index"), "Postulantes", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}
            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/BSAnalisis/Extraccion"), "Extracción", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}
            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/BSAnalisis/Fraccionamiento"), "Fraccionando", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}
            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/BSAnalisis/Tamizaje"), "Tamizaje", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}
            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/BSAnalisis/Almacenamiento"), "Almacenamiento", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}
            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/PruebaCompatibilidad/Index"), "Compatibilidad", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}
            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/BSAnalisis/SalidaHemocomponente"), "Entrega H.", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}
            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/BSAnalisis/EliminaHemocomponente"), "Eliminar H.", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}

            //if (idPerfil == ADM)
            //{
            //    html.AppendLine("<li>");
            //    html.AppendLine(string.Format("<a href='{0}' name='{0}'><i class='{2}'></i><span>{1}</span></a>", Util.GetUrl("~/BSAnalisis/ReingresoHemocomponente"), "Reingreso H.", "fa fa-clock-o"));
            //    html.AppendLine("</li>");
            //}
            html.AppendLine("</ul>");
            html.AppendLine("</div>");
            return html.ToString();
        }


    }
}
