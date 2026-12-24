using CLINICA.BancoSangre.Utilitarios.Errores;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.Conector.Interfaz.Data
{
    public class BaseDatos
    {
        private static DbProviderFactory Factory = (DbProviderFactory)null;
        private DbConnection Conexion = (DbConnection)null;
        public DbCommand Comando = (DbCommand)null;
        private DbTransaction Transaccion = (DbTransaction)null;
        private string Cnn;

        public BaseDatos(string StrCn)
        {
            this.Configurar(StrCn);
        }

        private void Configurar(string StrCn)
        {
            try
            {
                ConfigurationManager.AppSettings.Set("PROVEEDOR_ADONET", "System.Data.SqlClient");
                string providerInvariantName = ConfigurationManager.AppSettings.Get("PROVEEDOR_ADONET");
                this.Cnn = string.Format("{0}", (object)StrCn);
                BaseDatos.Factory = DbProviderFactories.GetFactory(providerInvariantName);
            }
            catch (ConfigurationException ex)
            {
                throw new BaseDatosException("Error al cargar la configuración del acceso a datos.", (Exception)ex);
            }
        }

        public void DesconectarDB()
        {
            if (this.Conexion == null || !this.Conexion.State.Equals((object)ConnectionState.Open))
                return;
            if (this.Comando != null)
                this.Comando.Dispose();
            this.Conexion.Close();
            this.Conexion.Dispose();
            if (this.Transaccion != null)
                this.Transaccion.Dispose();
        }

        public void ConectarDB()
        {
            if (this.Conexion != null && !this.Conexion.State.Equals((object)ConnectionState.Closed))
                throw new BaseDatosException("Conexion Abierta.");
            try
            {
                if (this.Conexion == null)
                {
                    this.Conexion = BaseDatos.Factory.CreateConnection();
                    this.Conexion.ConnectionString = this.Cnn;
                }
                this.Conexion.Open();
                if (!ParametosGen.SetLanguageEspanol)
                    return;
                this.CrearComando("SET LANGUAGE ESPAÑOL");
                this.EjecutarComando();
            }
            catch (DataException ex)
            {
                throw new BaseDatosException("Error al intentar conectarse a la Base de Datos.", (Exception)ex);
            }
        }

        public void AgregarParametro(DbType pTipo, string pCampo, object pValor, bool pEsRetorno)
        {
            DbParameter parameter = BaseDatos.Factory.CreateParameter();
            parameter.DbType = pTipo;
            parameter.Value = pValor;
            parameter.ParameterName = pCampo;
            if (pEsRetorno)
                parameter.Direction = ParameterDirection.InputOutput;
            this.Comando.Parameters.Add((object)parameter);
        }

        public void CrearComando(string StrSql)
        {
            this.Comando = BaseDatos.Factory.CreateCommand();
            this.Comando.Connection = this.Conexion;
            this.Comando.CommandType = CommandType.Text;
            this.Comando.CommandText = StrSql;
            if (this.Transaccion == null)
                return;
            this.Comando.Transaction = this.Transaccion;
        }

        public void CrearStoreProc(string StrSql)
        {
            this.Comando = BaseDatos.Factory.CreateCommand();
            this.Comando.Connection = this.Conexion;
            this.Comando.CommandType = CommandType.StoredProcedure;
            this.Comando.CommandText = StrSql;
            if (this.Transaccion == null)
                return;
            this.Comando.Transaction = this.Transaccion;
        }

        public DbDataReader EjecutarConsulta()
        {
            return this.Comando.ExecuteReader();
        }

        public string EjecutarEscalar()
        {
            string str;
            try
            {
                str = this.Comando.ExecuteScalar().ToString();
            }
            catch (InvalidCastException ex)
            {
                throw new BaseDatosException("Error al intentar ejecutar un escalar.", (Exception)ex);
            }
            return str;
        }

        public void EjecutarComando()
        {
            try
            {
                this.Comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al intentar ejecutar el comando. ", ex);
            }
        }

        public void ComenzarTransaccion()
        {
            if (this.Transaccion != null)
                return;
            this.Transaccion = this.Conexion.BeginTransaction();
        }

        public void CancelarTransaccion()
        {
            if (this.Transaccion == null)
                return;
            this.Transaccion.Rollback();
        }

        public void ConfirmarTransaccion()
        {
            if (this.Transaccion == null)
                return;
            this.Transaccion.Commit();
        }
    }
}
