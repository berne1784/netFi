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
using System.Collections;

namespace CapaDeDatosCaja
{

    public class clscheque : clsConectar
    {
        public clscheque(objGeneral obj)
            : base(obj)
        { }
        public DataSet seleccionaChequesTransac(string sCodEmp, string sCodSuc, string sCodAgen, string sCodUsu, out string sError)
        {//AnulacionCheques.aspx
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_selecciona_cheque_transac", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgen;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;

            myCMD.Parameters.Add("c_cheques_transacciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarCheques(string sCodigoEmpresa, string sRangoDesde, string sRangoHasta,
                           string sCodigoBanco, string sCuentaBanco, string sCodigoSucursal,
                           string sCodigoAgencia, string sCodigoSucursalDest, string sCodigoAgenciaDest,
                           string sCodigoUsuario, string sFechaIngreso, string sAccion,
                           out string sSecuencia, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_MODULO_RETIRO_CHEQUES.P_CABECERA_CONTROL_CHEQUES";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_RANGO_DESDE_CH", OracleDbType.Decimal)).Value = sRangoDesde;
            myCMD.Parameters.Add(new OracleParameter("PN_RANGO_HASTA_CH", OracleDbType.Decimal)).Value = sRangoHasta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BANCO", OracleDbType.Decimal)).Value = sCodigoBanco;
            myCMD.Parameters.Add(new OracleParameter("PV_CUENTA_BANCO", OracleDbType.NVarchar2, 200)).Value = sCuentaBanco;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL_DEST", OracleDbType.Decimal)).Value = sCodigoSucursalDest;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA_DEST", OracleDbType.Decimal)).Value = sCodigoAgenciaDest;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INGRESO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFechaIngreso));
            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            OracleParameter paramter0 = myCMD.Parameters.Add("PN_SECUENCIA_ID", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_codigoerror", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sSecuencia = Convert.ToString(paramter0.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                //if (dtCheque != null)
                //    for (int i = 0; i < dtCheque.Rows.Count; i++)
                //    {
                //        myCMD = new OracleCommand();
                //        myCMD.Transaction = myTrans;
                //        myCMD.Connection = cn;
                //        myCMD.CommandText = "PK_MODULO_RETIRO_CHEQUES.P_DETALLE_CONTROL_CHEQUES";
                //        myCMD.CommandType = CommandType.StoredProcedure;
                //        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                //        myCMD.Parameters.Add(new OracleParameter("PN_SECUENCIA_ID", OracleDbType.Decimal)).Value = sSecuencia;
                //        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BANCO", OracleDbType.Decimal)).Value = sCodigoBanco;
                //        myCMD.Parameters.Add(new OracleParameter("PV_CUENTA_BANCO", OracleDbType.Decimal)).Value =  sCuentaBanco;
                //        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
                //        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                //        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL_DEST", OracleDbType.Decimal)).Value = sCodigoSucursalDest;
                //        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA_DEST", OracleDbType.Decimal)).Value = sCodigoAgenciaDest;
                //        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                //        myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INGRESO", OracleDbType.Date)).Value = dtCheque.Rows[i]["fecha"].ToString();
                //        myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CHEQUE", OracleDbType.Decimal)).Value = dtCheque.Rows[i]["numero"].ToString();
                //        paramter0 = myCMD.Parameters.Add("Pv_codigoerror", OracleDbType.NVarchar2, 200);
                //        paramter0.Direction = ParameterDirection.Output;
                //        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                //        sPVError = Convert.ToString(paramter0.Value);
                //        if (!r || sPVError.Trim().Length != 0)
                //        {
                //            myTrans.Rollback();
                //            cn.Close();
                //            return r;
                //        }
                //    }
                myTrans.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

        }
    }
}
