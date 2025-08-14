using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosCredito
{
    public class clsConsultas : clsConectar
    {
        public clsConsultas(objGeneral obj)
            : base(obj)
        { }

        public clsConsultas(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargarDatos(string sInicio, string sFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PRUEBAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("iniciop", OracleDbType.Decimal)).Value = sInicio;
            myCMD.Parameters.Add(new OracleParameter("finalp", OracleDbType.Decimal)).Value = sFinal;
            myCMD.Parameters.Add("cursor_log", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }



        public DataSet CargarDatosP_RECUPERA_SOCIOS_DATOS(string sCodigoSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_RECUPERA_SOCIOS_DATOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_SOCIOS_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_DIRECCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_ACTIV_PRINCIPALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_ACTIV_SECUNDARIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_BIENES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_CONYUGES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIRECCIONES_CONYUGES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_RECUPERA_SOCIOS_DATOS_GAR(string sCodigoSocio, string sCodigoGarante, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_RECUPERA_SOCIOS_DATOS_GAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Id_Garante", OracleDbType.NVarchar2, 20)).Value = sCodigoGarante;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_GARANTES_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTES_DIRECCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTES_ACTIV_PRINCIPALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTES_ACTIV_SECUNDARIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTES_BIENES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTES_CONY_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONY_GARANTES_DIRECCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_RECUPERA_SOCIOS_GARANTES(string sCodigoSocio, string sCodigoEmpresa, string sFiltro, string sCedula, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_RECUPERA_SOCIOS_GARANTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2, 100)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro_Cedula", OracleDbType.NVarchar2, 100)).Value = sCedula;
            myCMD.Parameters.Add("C_RECUPERA_SOCIOS_GARANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_RECUPERA_GAR_FIDUCIARIAS(string sCodigoSocio, string sNumCredito, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_RECUPERA_GAR_FIDUCIARIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_GARANTIAS_FIDUCIARIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //**********ELIMINAR
        public DataSet CargarDatosP_RECUPERA_GARANTIAS_REALES(string sCodigoSocio, string sNumCredito, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_RECUPERA_GARANTIAS_REALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_RECUPERA_GARANTIAS_REALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarDatosP_CLIENTES(string sCodigoEmpresa, string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CLIENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_FILTRO", OracleDbType.NVarchar2, 100)).Value = sFiltro;
            myCMD.Parameters.Add("C_CLIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_DATOS_CREDITOS(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_DATOS_CREDITOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_DATOS_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_DATOS_COSTOS_JUDICIALES(string sCodigoCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_DATOS_COSTOS_JUDICIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sCodigoCredito;
            myCMD.Parameters.Add("C_COSTOS_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean CargarDatosP_ELIMINA_COSTO_JUDI(string sCodigoCJ, string sCodigoCredito, string sCodigoUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ELIMINA_COSTO_JUDI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CJ_CODIGO", OracleDbType.Decimal)).Value = sCodigoCJ;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sCodigoCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPvError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();
            return r;
        }
        public DataSet CargarDatosP_CLIENTES_COSJUD_ABOGADOS(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CLIENTES_COSJUD_ABOGADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_COSTOS_JUDICIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ABOGADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarDatosP_ACT_CABECERA_CJ(string sCodigoEmpresa, DataTable dt, out string sPvError, out string sError)
        {
            cn.Open();
            Decimal sDecimal;
            OracleTransaction myTrans;
            OracleCommand comando = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comando.Transaction = myTrans;
            Boolean r = true;
            sError = "";
            sPvError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                comando = new OracleCommand();
                comando.Transaction = myTrans;
                comando.Connection = cn;
                comando.CommandText = "PK_SOLICITUD_CREDITO.P_ACT_CABECERA_CJ";
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add(new OracleParameter("PN_CJ_CODIGO", OracleDbType.Decimal)).Value = dt.Rows[i]["CJ_CODIGO"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2,20)).Value = dt.Rows[i]["OPCION"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_CREDITO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                comando.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_USUARIO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_CJ_MOTIVO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CJ_MOTIVO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_CJ_RECIBO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CJ_RECIBO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_CJ_VALOR", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["CJ_VALOR"].ToString()));
                comando.Parameters.Add(new OracleParameter("PN_CJ_ABONO", OracleDbType.Decimal)).Value =  new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["CJ_VALOR"].ToString()));
                comando.Parameters.Add(new OracleParameter("PN_CJ_ESTADO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["ESTADO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_ABO_CODIGO", OracleDbType.Decimal)).Value = dt.Rows[i]["ABO_CODIGO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_CJ_NUMERO", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["CJ_NUMERO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_COD_CAUTELAR", OracleDbType.Decimal)).Value = dt.Rows[i]["COD_CAUTELAR"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_COD_TRAMITE", OracleDbType.Decimal)).Value = dt.Rows[i]["COD_TRAMITE"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_NRO_JUICIO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["NRO_JUCIO"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_NRO_JUZGADO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["NRO_JUZGADO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_CUANTIA", OracleDbType.Decimal)).Value =  new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CUANTIA"].ToString(),out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("PV_A_QUIEN", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["A_QUIEN"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_ESTADOS_PROCESO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["ESTADO_PROCESO"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_CIUDAD_DEMANDA", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CIUDAD_DEMANDA"].ToString();
                comando.Parameters.Add(new OracleParameter("pv_medida_cautelar", OracleDbType.NVarchar2)).Value = dt.Rows[i]["MEDIDA_CAUTELAR"].ToString();

                OracleParameter paramter = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
                paramter.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(comando, out sError);
                sPvError=paramter.Value.ToString();
                if (!r || !sPvError.Trim().ToUpper().Equals("NULL"))
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            sPvError = "";
            myTrans.Commit();
            return r;
    
        }

        public Boolean CargarDatosP_GENERA_TRANSACCIONES_AUTO(string sCodigoUsuario, string sCodigoSocio, string sFecha, string sCodigoEmpresa, string sCodigoSucursal, 
                                                               out string sMensajeError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_GENERA_TRANSACCIONES_AUTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaGenera", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodSucursalElabora", OracleDbType.Decimal)).Value = sCodigoSucursal;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            Boolean b = GrabarActualizarEliminar(myCMD, out sError);
            sMensajeError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();    
            return b;
        }

        public Boolean CargarDatosP_PAGCREAUT(out string sMensajeError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
//            myCMD.Parameters.Add(new OracleParameter("Pn_codigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            Boolean b = GrabarActualizarEliminar(myCMD, out sError);
            sMensajeError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();    
            return b;
        }

        public DataSet CargarDatosP_CUADRE_FINANCIERO_CONTABLE(string sCodigoEmpresa, string sFecha,string sCodigoUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_CUADRE_FINANCIERO_CONTABLE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaGenera", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add("c_datos_fin_cont", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt= DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString();
            return dt;
        }

        //***26/04/2018
        //****~Credito/costosjudiciales.aspx
        public DataSet ValorCuantiaCostoJudicial(string sCodigoEmpresa, string sNumeroCredito, out string sCuantiaCredito, 
                                                 out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREDITO.P_CALCULA_CUANTIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterCuantia = myCMD.Parameters.Add("Pn_cuantia_credito", OracleDbType.Decimal);
            paramterCuantia.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCuantiaCredito = paramterCuantia.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCuantia.Value.ToString();
            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***17/01/2023
        //****~Credito/Credito_CredAsignacionAbogadosJudicial.aspx
        public Boolean guardarCambioAbogado(string numeroCarga, string codigoEmpresa, string codigoAgencia, string codigoSucursal, string codigoUsuario, 
                                            string nombreMaquina, DataTable dt, out string sPvError, out string sError)
        {
            cn.Open();
            Decimal sDecimal;
            OracleTransaction myTrans;
            OracleCommand comando = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comando.Transaction = myTrans;
            Boolean r = true;
            sError = "";
            sPvError = "";

            int aux = 1;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                comando = new OracleCommand();
                comando.Transaction = myTrans;
                comando.Connection = cn;
                comando.CommandText = "PK_SOLICITUD_CREDITO.P_GUARDAR_CRED_CAMBIO_ABOGADO";
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(new OracleParameter("pn_numero_carga", OracleDbType.Decimal)).Value = numeroCarga;
                comando.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_CREDITO"].ToString();
                comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                comando.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                comando.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
                comando.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                comando.Parameters.Add(new OracleParameter("PN_CJ_CODIGO", OracleDbType.Decimal)).Value = dt.Rows[i]["CJ_CODIGO"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_CJ_MOTIVO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CJ_MOTIVO"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_CJ_RECIBO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["CJ_RECIBO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_CJ_VALOR", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["CJ_VALOR"].ToString()));
                comando.Parameters.Add(new OracleParameter("PN_CJ_ABONO", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["CJ_VALOR"].ToString()));
                comando.Parameters.Add(new OracleParameter("PV_CJ_ESTADO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["ESTADO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_ABO_CODIGO", OracleDbType.Decimal)).Value = dt.Rows[i]["ABO_CODIGO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_COD_CAUTELAR", OracleDbType.Decimal)).Value = dt.Rows[i]["COD_CAUTELAR"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_COD_TRAMITE", OracleDbType.Decimal)).Value = dt.Rows[i]["COD_TRAMITE"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_NRO_JUICIO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["NRO_JUCIO"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_NRO_JUZGADO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["NRO_JUZGADO"].ToString();
                comando.Parameters.Add(new OracleParameter("PN_CUANTIA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CUANTIA"].ToString(), out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("PV_A_QUIEN", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["A_QUIEN"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_ESTADOS_PROCESO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["ESTADO_PROCESO"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_CIUDAD_DEMANDA", OracleDbType.NVarchar2)).Value = dt.Rows[i]["CIUDAD_DEMANDA"].ToString();
                comando.Parameters.Add(new OracleParameter("PV_MEDIDA_CAUTELAR", OracleDbType.NVarchar2)).Value = dt.Rows[i]["MEDIDA_CAUTELAR"].ToString();

                OracleParameter paramterError = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(comando, out sError);
                sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            sPvError = "";
            myTrans.Commit();
            return r;
        }

        //***17/01/2023
        //****~Credito/Credito_CredAsignacionAbogadosJudicial.aspx
        public DataSet secuenciaCargaCambioAbogado(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SEQ_CARGA_CAMBIO_ABO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---19/04/2018--
        //****~/Credito/BandejaCreditosJudicial.aspx
        public DataSet creditosJudiciales(string sCodigoEmpresa, string sCodigoUsuario, string sEstadoJudicial, string sFechaIncial,
                                            string sFechaFinal, string sFechaCorte, string sTodos, string sCodigoAbogado, string sMuentraTodoAbogados,
                                            out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_CREDITOS_JUDICIAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_judicial", OracleDbType.NVarchar2, 200)).Value = sEstadoJudicial;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_corte", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCorte).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_todos", OracleDbType.NVarchar2, 5)).Value = sTodos;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_abogado", OracleDbType.Decimal)).Value = sCodigoAbogado;
            myCMD.Parameters.Add(new OracleParameter("pv_muestra_todo_abogados", OracleDbType.NVarchar2, 100)).Value = sMuentraTodoAbogados;

            myCMD.Parameters.Add("C_CONS_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return dt;
        }
    }
}
