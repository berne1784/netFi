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
    public class clsInformacionInSitu : clsConectar
    {
        public clsInformacionInSitu(objGeneral obj)
            : base(obj)
        { }


        //****04/04/2018
        //****~Credito/InformeVerificacionInSitu.aspx
        public DataSet InformacionInSitu(string sCodigoEmpresa, string sCodigoUsuario, string sNumeroCredito,
                                        out string sTieneGarante, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORME_CRED_IN_SITU.P_OBTIENE_DATOS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIRECCION_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_PASIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_INGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_EGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterTieneGarante = myCMD.Parameters.Add("Pv_tiene_garantes", OracleDbType.NVarchar2, 5000);
            paramterTieneGarante.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sTieneGarante = Convert.ToString(paramterTieneGarante.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTieneGarante.Value);
            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }


        //****05/04/2018
        //****~Credito/InformeVerificacionInSitu.aspx
        public DataSet InformacionGarantes(string sCodigoEmpresa, string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORME_CRED_IN_SITU.P_OBTIENE_GARANTES_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_DATOS_GARANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****05/04/2018
        //****~Credito/InformeVerificacionInSitu.aspx
        public DataSet InformacionAdicionalGarantes(string sCodigoEmpresa, string sCodigoSocioCredito, string sCodigoSocioGarante, string sCedulaGarante,
                                                    out string sTotalActivos, out string sTotalPasivos, out string sPatrimonio,
                                                    out string sTotalIngresos, out string sTotalEgresos, out string sTotIngMenosGast,
                                                    out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORME_CRED_IN_SITU.P_INFORMACION_GARANTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodSocioDelCredito", OracleDbType.Decimal)).Value = sCodigoSocioCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodSocioDelGarante", OracleDbType.Decimal)).Value = sCodigoSocioGarante;
            myCMD.Parameters.Add(new OracleParameter("Pv_cedula_garante", OracleDbType.NVarchar2, 20)).Value = sCedulaGarante;

            myCMD.Parameters.Add("C_SOCIOS_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_PASIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_INGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_EGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIRECCION_GARANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterTotActivos = myCMD.Parameters.Add("Pn_TotalActivos", OracleDbType.Decimal);
            paramterTotActivos.Direction = ParameterDirection.Output;

            OracleParameter paramterTotPasivos = myCMD.Parameters.Add("Pn_TotalPasivos", OracleDbType.Decimal);
            paramterTotPasivos.Direction = ParameterDirection.Output;

            OracleParameter paramterPatrimonio = myCMD.Parameters.Add("Pn_Patrimonio", OracleDbType.Decimal);
            paramterPatrimonio.Direction = ParameterDirection.Output;

            OracleParameter paramterTotIngresos = myCMD.Parameters.Add("Pn_Total_Ingresos", OracleDbType.Decimal);
            paramterTotIngresos.Direction = ParameterDirection.Output;

            OracleParameter paramterTotEgresos = myCMD.Parameters.Add("Pn_Total_Egresos", OracleDbType.Decimal);
            paramterTotEgresos.Direction = ParameterDirection.Output;

            OracleParameter paramterTotIngreMenosEgre = myCMD.Parameters.Add("Pn_Tot_Ing_menos_Gast", OracleDbType.Decimal);
            paramterTotIngreMenosEgre.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sTotalActivos = Convert.ToString(paramterTotActivos.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTotActivos.Value);

            sTotalPasivos = Convert.ToString(paramterTotPasivos.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTotPasivos.Value);

            sPatrimonio = Convert.ToString(paramterPatrimonio.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterPatrimonio.Value);

            sTotalIngresos = Convert.ToString(paramterTotIngresos.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTotIngresos.Value);

            sTotalEgresos = Convert.ToString(paramterTotEgresos.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTotEgresos.Value);

            sTotIngMenosGast = Convert.ToString(paramterTotIngreMenosEgre.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTotIngreMenosEgre.Value);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }


        //****06/04/2018
        //****~Credito/InformeVerificacionInSitu.aspx
        public Boolean GrabarImagenesInsitu(string sNumeroCredito, string sCodigoSocioCredito, string sCodigoSocioGarante,
                                            string sCodigoEmpresa, string sCodigoUsuario, string sSocioGarante,
                                            string sMotivoOtorgaCredito, string sAccion, DataTable dt, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPV_Error = "";
            int aux = 1;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "IMAGENES.PK_DOCUMENTACION.P_GRABAR_IMG_IN_SITU";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("PV_NUM_IDENT_SOC_GAR", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["num_iden_soc_gar"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO_CRED", OracleDbType.Decimal)).Value = sCodigoSocioCredito;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO_GAR", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioGarante, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob, ParameterDirection.Input)).Value = dt.Rows[i]["imagen"];
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_ARCHIVO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["nombre_archivo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2, 5000)).Value = dt.Rows[i]["observaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_IMAGEN", OracleDbType.Decimal)).Value = dt.Rows[i]["numero_imagen"].ToString(); ;
                myCMD.Parameters.Add(new OracleParameter("PV_SOCIO_GARANTE", OracleDbType.NVarchar2, 200)).Value = sSocioGarante;
                myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO_OTORGA_CREDITO", OracleDbType.NVarchar2, 1000)).Value = sMotivoOtorgaCredito;
                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = sAccion;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                aux++;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }


        //****06/04/2018
        //****~Credito/InformeVerificacionInSitu.aspx
        public DataSet ImagenesInSituDeudor(string sNumeroCredito, string sNumeroIdentificacion, string sNumeroImagen, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_LISTA_IMAGEN_IN_SITU_S", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_IDENT_SOCIO", OracleDbType.NVarchar2, 20)).Value = sNumeroIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_IMAGEN", OracleDbType.Decimal)).Value = sNumeroImagen;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_IMAGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****06/04/2018
        //****~Credito/InformeVerificacionInSitu.aspx
        public DataSet ImagenesInSituGarante(string sNumeroCredito, string sNumeroIdentificacionGar, string sNumeroImagen, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_LISTA_IMAGEN_IN_SITU_G", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_IDENT_GARANTE", OracleDbType.NVarchar2, 20)).Value = sNumeroIdentificacionGar;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_IMAGEN", OracleDbType.Decimal)).Value = sNumeroImagen;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_IMAGEN_GAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****06/04/2018
        //****~Credito/InformeVerificacionInSitu.aspx
        public DataSet ImagenesInSitu(string sNumeroCredito, string sNumeroIdenSocioGar, string sSocioGarante, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_LISTA_IMAGEN_IN_SITU_S_G", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_IDENT_SOC_GAR", OracleDbType.NVarchar2, 20)).Value = sNumeroIdenSocioGar;
            myCMD.Parameters.Add(new OracleParameter("PV_SOCIO_GARANTE", OracleDbType.NVarchar2, 5)).Value = sSocioGarante;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_IMAGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****09/04/2018
        //****~Credito/InformeVerificacionInSitu.aspx
        public Boolean GrabarObservacionesInsitu(string sNumeroCredito, string sObservacionesInSitu, string sCodigoUsuario, string sCodigoEmpresa,
                                                 string sCodigoTerminal, out string sMensaje, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPV_Error = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_INFORME_CRED_IN_SITU.P_GUARDA_OBS_IN_SITU";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones_in_situ", OracleDbType.NVarchar2, 1000)).Value = sObservacionesInSitu;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 100)).Value = sCodigoTerminal;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);
            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }
    }
}
