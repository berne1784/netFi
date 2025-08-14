using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;

namespace CapaDeDatosSRP
{
    public class clsRecaudacionANT : clsConectar
    {
        //----Walter Acevedo
        //----21/09/2020
        public clsRecaudacionANT(objGeneral obj)
            : base(obj)
        { }

        public DataSet ListarRubrosANT(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDA_EMPRESAS_PUBLICAS.P_LISTA_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosCabeceraANT(string sCodigoEmpresa, string sCedula, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDA_EMPRESAS_PUBLICAS.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_id", OracleDbType.NVarchar2, 15)).Value = sCedula;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarRecaudacionANT(//Cabecera
                                                 string sCodigoEmpresa,
                                                 string sCodigoSucursal,
                                                 string sCodigoSocio,
                                                 string sIdentificacion,
                                                 string sNombres,
                                                 string sEsSocio,
                                                 string sCodigoIndentificador,
                                                 string sValRecaudado,
                                                 string sValComision,
                                                 string sValTotalTransac,
                                                 string sTlf,
                                                 string sEmail,
                                                 string sCodigoUsuario,
                                                 string sCedRealizaTransa,
                                                 string sNomRealizaTransa,
                                                 string sCodTipoId,
                                                 out string sNumPago,
                                                 out string sPVError,
                                                 out string sError,

                                                 //Detalle
                                                 DataTable dtDetalle)
        {

            string sNumTrx = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RECAUDA_EMPRESAS_PUBLICAS.P_GRABA_CABECERA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 15)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 100)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_EsSocio", OracleDbType.NVarchar2, 2)).Value = sEsSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_identificador", OracleDbType.NVarchar2)).Value = sCodigoIndentificador;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorRecaudado", OracleDbType.Decimal)).Value = sValRecaudado == "" ? "0" : sValRecaudado;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorComision", OracleDbType.Decimal)).Value = sValComision == "" ? "0" : sValComision;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValTotalTransac", OracleDbType.Decimal)).Value = sValTotalTransac == "" ? "0" : sValTotalTransac;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2)).Value = sTlf;
            myCMD.Parameters.Add(new OracleParameter("Pv_eMail", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_ced_realiza_transa", OracleDbType.NVarchar2)).Value = sCedRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_nomb_realiza_transa", OracleDbType.NVarchar2)).Value = sNomRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_IDENTIFICACION", OracleDbType.NVarchar2, 2)).Value = sCodTipoId;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_NumeroPago", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sNumPago = Convert.ToString(paramter0.Value);
            sNumTrx = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {

                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDA_EMPRESAS_PUBLICAS.P_GRABA_DETALLE";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 15)).Value = sIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 100)).Value = sNombres;
                    myCMD.Parameters.Add(new OracleParameter("Pv_EsSocio", OracleDbType.NVarchar2, 2)).Value = sEsSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_identificador", OracleDbType.NVarchar2)).Value = sCodigoIndentificador;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CodigoRubro", OracleDbType.NVarchar2)).Value = dtDetalle.Rows[i]["CodRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_DescripRubro", OracleDbType.NVarchar2)).Value = dtDetalle.Rows[i]["DescRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubro", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["ValorRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumPago;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNumTrx;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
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

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public DataSet DatosImpresionANT(string sCodigoEmpresa, string sNumeroPago, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDA_EMPRESAS_PUBLICAS.P_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumeroPago;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarRecaudacionDiariaANT(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDA_EMPRESAS_PUBLICAS.P_RECAUDACION_DIARIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_RECAUDACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean AnularPagoRecaudadoANT(string sCodigoEmpresa, string sCodUsuario, string sNumPago, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RECAUDA_EMPRESAS_PUBLICAS.P_ANULACION_RECAUDACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }
    }
}
