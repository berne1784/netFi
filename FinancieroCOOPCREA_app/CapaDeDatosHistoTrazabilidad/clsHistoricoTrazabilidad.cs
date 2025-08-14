using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Data;
using System.Security.AccessControl;

namespace CapaDeDatosHistoTrazabilidad
{
    public class clsHistoricoTrazabilidad : clsConectar
    {
        public clsHistoricoTrazabilidad(objGeneral obj)
            : base(obj)
        { }

        //--21/06/2023
        //--HistoricoTrazabilidad/HTTrazabilidadModDatosCuenta.aspx
        public Boolean guardarListaSocios(string accion,string secuencia, string descripcion, string codigoEmpresa,string codigoAgencia, string codigoSucursal, 
                                          string codigoUsuario, string nombreMaquina, DataTable dt, out string sPvError, out string sError)
        {
            sPvError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand("PK_HISTORICO_TRAZABILIDAD.P_GUARDA_LISTA_BUSQUEDA_SOCIOS", cn);
                myCMD.Transaction = myTrans;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 100)).Value = accion;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_lista", OracleDbType.Decimal)).Value = secuencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SOCIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = descripcion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
                
                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //--21/06/2023
        //--HistoricoTrazabilidad/HTTrazabilidadModDatosCuenta.aspx
        public DataSet secuenciaLista(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_HISTORICO_TRAZABILIDAD.P_SECUENCIA_LISTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--30/06/2023
        //--HistoricoTrazabilidad/HTTrazabilidadModDatosCuenta.aspx
        public DataSet listasSocios(string tipoBusqueda,string parametroNumber, string parametroVarchar, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_HISTORICO_TRAZABILIDAD.P_BUSCA_LISTA_BUSQUEDA_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 100)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_parametro_number", OracleDbType.Decimal)).Value = parametroNumber;
            myCMD.Parameters.Add(new OracleParameter("pv_parametro_varchar", OracleDbType.NVarchar2, 100)).Value = parametroVarchar;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--21/07/2023
        //--HistoricoTrazabilidad/HTTrazabilidadModDatosCuenta.aspx
        public DataSet reporteTrazabilidad(string tipoBusqueda, string tipoReporte, string canal, string parametroNumber, string fechaInicial, string fechaFinal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_HISTORICO_TRAZABILIDAD.P_REPORTE_TRAZABILIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 100)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_reporte", OracleDbType.NVarchar2, 100)).Value = tipoReporte;
            myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2, 100)).Value = canal;
            myCMD.Parameters.Add(new OracleParameter("pn_parametro_number", OracleDbType.Decimal)).Value = parametroNumber;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fech_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_REPORTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }
    }
}
