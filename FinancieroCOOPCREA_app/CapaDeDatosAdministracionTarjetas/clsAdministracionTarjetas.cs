using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;



namespace CapaDeDatosAdministracionTarjetas
{
    public class clsAdministracionTarjetas: clsConectar
    {
        public clsAdministracionTarjetas(objGeneral obj)
            : base(obj)
        { }

        //**07/10/2023
        //******AdminitracionTarjetas/AdminCintasImpresion.aspx
        public DataSet listaInvetarioIncial(string tipoBusqueda,string fechaIncial, string fechaFinal, string paramVarchar, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_BUSQUEDA_INVENTARIO_CINTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_param_varchar", OracleDbType.NVarchar2)).Value = paramVarchar;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**12/11/2023
        //******AdminitracionTarjetas/AdminCintasImpresion.aspx
        public DataSet tipoCintas(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_TIPO_CINTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**12/11/2023
        //******AdminitracionTarjetas/AdminCintasImpresion.aspx
        public DataSet verificaStock(string prodCodigo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_OBTIENE_STOCK", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = prodCodigo;

            myCMD.Parameters.Add("C_STOCK", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**12/11/2023
        //******AdminitracionTarjetas/AdminCintasImpresion.aspx
        public DataSet obtieneJefeAgencia(string codigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_OBTIENE_JEFE_AGENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //12/11/2023
        //******Suministros/SumSolicitudSuministros.aspx
        public Boolean guardaSolicitudCintasImp(string accion, string codigoSucurslaDestino, string codigoUsuarioDestino, string prodCodigo, string cantidad, 
                                                string observaciones, string estado, string codigoEmpresa, string codigoAgencia, string codigoSucursal, 
                                                string codigoUsuario, string codigoMaquina, string sumCodigoSolicitud, string admTarCodigo, 
                                                out string outPutSumCodigoSolicitud,out string outPutAdmTarCodigo, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_GUARDA_SOLI_CINTAS_IMPRESION", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_destino", OracleDbType.Decimal)).Value = codigoSucurslaDestino;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_destino", OracleDbType.Decimal)).Value = codigoUsuarioDestino;
            myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2, 200)).Value = prodCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = cantidad;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;

            OracleParameter paramtersCodigoSoli = myCMD.Parameters.Add("pn_sum_codigo_solicitud", OracleDbType.Decimal);
            paramtersCodigoSoli.Direction = ParameterDirection.InputOutput;
            paramtersCodigoSoli.Value = sumCodigoSolicitud.Length == 0 ? "-1" : sumCodigoSolicitud;

            OracleParameter paramtersCodSoliAdm = myCMD.Parameters.Add("pn_adm_tar_codigo", OracleDbType.Decimal);
            paramtersCodSoliAdm.Direction = ParameterDirection.InputOutput;
            paramtersCodSoliAdm.Value = sumCodigoSolicitud.Length == 0 ? "-1" : admTarCodigo;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            outPutSumCodigoSolicitud = paramtersCodigoSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoSoli.Value.ToString();
            outPutAdmTarCodigo = paramtersCodSoliAdm.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodSoliAdm.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }            
        }

        //**13/11/2023
        //******AdminitracionTarjetas/AdminCintasImpresion.aspx
        public DataSet buscaSoliCintasImp(string tipoBusqueda, string codigoSucursal, string fechaIncial, string fechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_BUSCA_SOLI_CINTAS_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**13/11/2023
        //******AdminitracionTarjetas/AdminCintasImpresion.aspx
        public DataSet inventarioFinal(string fechaIncial, string fechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_INVENTARIO_FINAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_INV_FIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**14/11/2023
        //******Suministros/SumDevolucionCintasDestruccion.aspx
        public Boolean guardaSolicitudDevolucion(string accion, string fechaSolicitud, string codigoSucursalDev, string numeroCintasDev, string observaciones,
                                                 string estado, string codigoEmpresa, string codigoAgencia, string codigoSucursal, string codigoUsuario,
                                                 string codigoMaquina, string inAdmCodigoDev, out string outAdmCodigoDev, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_GUARDA_SOLI_DEVOLUCION_CINTAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_devolucion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaSolicitud).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_dev", OracleDbType.Decimal)).Value = codigoSucursalDev;
            myCMD.Parameters.Add(new OracleParameter("pn_num_cintas_dev", OracleDbType.Decimal)).Value = numeroCintasDev;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;

            OracleParameter paramtersAdmTarCodDev = myCMD.Parameters.Add("pn_adm_tar_cod_dev", OracleDbType.Decimal);
            paramtersAdmTarCodDev.Direction = ParameterDirection.InputOutput;
            paramtersAdmTarCodDev.Value = inAdmCodigoDev.Length == 0 ? "-1" : inAdmCodigoDev;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            outAdmCodigoDev = paramtersAdmTarCodDev.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersAdmTarCodDev.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //**14/11/2023
        //******AdminitracionTarjetas/AdminCintasImpresion.aspx
        public DataSet buscaSoliDev(string tipoBusqueda, string codigoUsuario, string codigoDevolucion, string fechaIncial, string fechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_BUSCA_SOLI_DEV_CINTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_adm_tar_cod_dev", OracleDbType.Decimal)).Value = codigoDevolucion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**14/11/2023
        //******AdminitracionTarjetas/AdminCintasImpresion.aspx
        public DataSet ListaSoliDev(string tipoBusqueda, string codigoDevolucion, string fechaIncial, string fechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_LISTA_SOLI_DEV_CINTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_adm_tar_cod_dev", OracleDbType.Decimal)).Value = codigoDevolucion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**15/11/2023
        //******AdminitracionTarjetas/AdminDescargaTarjetasAprobadas.aspx
        public DataSet listaTarjetasTCAprobadas(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_LISTA_SOLICITUD_TC_APROBADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**15/11/2023
        //******AdminitracionTarjetas/AdminDescargaTarjetasAprobadas.aspx
        public DataSet listObservacionesTarAprob(string codigoTabla, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_LISTA_OBS_DES_TAR_APROB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tabla", OracleDbType.Decimal)).Value = codigoTabla;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**16/11/2013
        //**AdministracionTarjetas/AdminDescargaTarjetasAprobadas.aspx
        public Boolean guardarSoliTarAprob(string sAccion, string numeroSoliTarjetas, string cantTarEntregada, string cantTarDanio,
                                           string observaciones, string estado, string codigoEmpresa, string codigoAgencia, string codigoSucursal,
                                           string codigoUsuario, string codigoMaquina, string inputAdmTarDesCodigo, DataTable dt,out string outPutAdmTarDesCodigo, out string sPVError, out string sError)
        {
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_GUARDA_DESCARGA_TARJETAS_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_soli_aprobadas", OracleDbType.Decimal)).Value = numeroSoliTarjetas;
            myCMD.Parameters.Add(new OracleParameter("pn_cant_tar_entregada", OracleDbType.Decimal)).Value = cantTarEntregada;
            myCMD.Parameters.Add(new OracleParameter("pn_cant_tar_danio", OracleDbType.Decimal)).Value = cantTarDanio;
            myCMD.Parameters.Add(new OracleParameter("pv_observacibones", OracleDbType.NVarchar2, 1000)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;

            OracleParameter paramtersCodigoSoli = myCMD.Parameters.Add("pn_adm_tar_des_codigo", OracleDbType.Decimal);
            paramtersCodigoSoli.Direction = ParameterDirection.InputOutput;
            paramtersCodigoSoli.Value = inputAdmTarDesCodigo.Length == 0 ? "-1" : inputAdmTarDesCodigo;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            outPutAdmTarDesCodigo = paramtersCodigoSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoSoli.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_ADMINISTRACION_TARJETAS.P_GUARDA_DESCARGA_TARJETAS_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_adm_tar_des_codigo", OracleDbType.Decimal)).Value = outPutAdmTarDesCodigo;
                        myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_SOLICITUD"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_impresion_si_no", OracleDbType.NVarchar2)).Value = dt.Rows[i]["IMPRESION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_observaciones", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_OBSERVACION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //**19/11/2023
        //******AdminitracionTarjetas/AdminDescargaTarjetasAprobadas.aspx
        public DataSet buquedaDescargasTarjetas(string tipoBusqueda,string fechaIncial, string fechaFinal, string codigoDescarga, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_BUSQUEDA_DESCARGAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_adm_tar_des_codigo", OracleDbType.Decimal)).Value = codigoDescarga;

            myCMD.Parameters.Add("C_DATOS_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**19/11/2023
        //******AdministracionTarjetas/AdminDescargaTarjetasAprobadas.aspx
        public Boolean generarDescarga(string admCodigoDescarga, string codigoUsuario, string codigoEmpresa, string codigoSucursal, 
                                                 string codigoAgencia, string codigoTerminal, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_GENERA_DESCARGA_TARJETAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_adm_tar_des_codigo", OracleDbType.Decimal)).Value = admCodigoDescarga;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = codigoTerminal;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //**19/11/2023
        //******AdminitracionTarjetas/.aspx
        public DataSet distribucionTarjetasTC(string fechaIncial,string fechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_DISTRIBUCION_TARJETAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_DIS_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIS_TOT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**22/11/2023
        //******AdminitracionTarjetas/AdminTarjetasDebito.aspx
        public DataSet listaFactTarjetasDebito(string tipoBusqueda, string fechaIncial, string fechaFinal, string paramVarchar, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_BUSQUEDA_FACT_TARJETAS_DEBITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_param_varchar", OracleDbType.NVarchar2)).Value = paramVarchar;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**23/11/2023
        //******AdminitracionTarjetas/AdminTarjetasDebito.aspx
        public DataSet datosCredenciales(string credCodigo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_CREDENCIALES_SQL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_cred_codigo", OracleDbType.Decimal)).Value = credCodigo;

            myCMD.Parameters.Add("C_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        //**26/11/2023
        //******AdminitracionTarjetas/AdminTarjetasDebito.aspx
        public DataSet listaSucursales(string codigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_TARJETAS.P_LISTA_SUCURSALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }
    }
}
