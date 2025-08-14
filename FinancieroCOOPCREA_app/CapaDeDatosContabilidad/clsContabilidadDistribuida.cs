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

namespace CapaDeDatosContabilidad
{
    public class clsContabilidadDistribuida : clsConectar
    {
        public clsContabilidadDistribuida(objGeneral obj)
            : base(obj)
        { }

        //***12/03/2018
        //***Contabilidad/ContabilizacionDistribuida.aspx
        public Boolean GuardarContabilidadDistribuida(string sAccion, string sNumeroContabilidad, string sFechaConta, string sCodigoUsuario,
                                                       string sCueCodigo, string sComConcepto, string sCreditoDebito, string sValor, string sPeriodoCodigo,
                                                       string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal18,string sSucursalElabora, DataTable dt,
                                                       string sTipoDocumento, out string sNumeroContaOut, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            string sPrimeraVez = "S";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIZA_DISTRIBUIDA.P_GRABA_CONTA_DISTRIBUIDA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_CONTABILIZA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaConta).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_TIP_DOC_CODIGO", OracleDbType.Decimal)).Value = sTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCueCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_COM_CONCEPTO", OracleDbType.NVarchar2, 200)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("PV_COM_CRE_DEB", OracleDbType.NVarchar2, 200)).Value = sCreditoDebito;
            myCMD.Parameters.Add(new OracleParameter("PN_COM_VALOR", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("PN_PER_CODIGO", OracleDbType.Decimal)).Value = sPeriodoCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal18;
            myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.NVarchar2, 10)).Value = sPrimeraVez;
            myCMD.Parameters.Add(new OracleParameter("PN_SUCURSAL_ELABORA", OracleDbType.Decimal)).Value = sSucursalElabora;
            
            OracleParameter paramterNumContaIN = myCMD.Parameters.Add("PN_NUMERO_CONTABILIZA", OracleDbType.Decimal);
            paramterNumContaIN.Direction = ParameterDirection.InputOutput;
            paramterNumContaIN.Value = new OracleDecimal(Decimal.TryParse(sNumeroContabilidad, out sDecimal) ? sDecimal : -1);

            OracleParameter paramterErrorCab = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterErrorCab.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroContaOut = paramterNumContaIN.Value.ToString();
            sPVError = paramterErrorCab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCab.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                sPrimeraVez = "N";

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans1;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CONTABILIZA_DISTRIBUIDA.P_GRABA_CONTA_DISTRIBUIDA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 20)).Value = sAccion;
                    myCMD.Parameters.Add(new OracleParameter("PD_FECHA_CONTABILIZA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaConta).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("PV_TIP_DOC_CODIGO", OracleDbType.Decimal)).Value = sTipoDocumento;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CUE_CODIGO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_COM_CONCEPTO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["COM_CONCEPTO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_COM_CRE_DEB", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["COM_CRE_DEB"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_COM_VALOR", OracleDbType.Decimal)).Value = dt.Rows[i]["COM_VALOR"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_PER_CODIGO", OracleDbType.Decimal)).Value = sPeriodoCodigo;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SUCURSAL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.NVarchar2, 10)).Value = sPrimeraVez;
                    myCMD.Parameters.Add(new OracleParameter("PN_SUCURSAL_ELABORA", OracleDbType.Decimal)).Value = sSucursalElabora;

                    OracleParameter paramterNumContaINDet = myCMD.Parameters.Add("PN_NUMERO_CONTABILIZA", OracleDbType.Decimal);
                    paramterNumContaINDet.Direction = ParameterDirection.InputOutput;
                    paramterNumContaINDet.Value = new OracleDecimal(Decimal.TryParse(sNumeroContaOut, out sDecimal) ? sDecimal : -1);

                    OracleParameter paramterErrorDet = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorDet.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorDet.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDet.Value.ToString();

                    if (!r || sPVError.Length != 0 || sError.Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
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

        //***12/03/2018
        //***Contabilidad/PopupBuscaContaDistribuida.aspx
        public DataSet BusquedaContaDistribuida(string sCondicion,string sFechaInicial,string sFechaFinal, string sNumeroContabilizacion,
                                                out string sPvError, out string sError)
        {
            Decimal sDecimal;

            OracleCommand myCMD = new OracleCommand("PK_CONTABILIZA_DISTRIBUIDA.P_BUSQUEDA_CONTABILIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CONDICION", OracleDbType.NVarchar2, 20)).Value = sCondicion;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INICIAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FINAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CONTABILIZA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumeroContabilizacion, out sDecimal) ? sDecimal : -1); ;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //***12/03/2018
        //***Contabilidad/PopupBuscaContaDistribuida.aspx
        public DataSet DatosContaDistribuida(string sNumeroContabilizacion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIZA_DISTRIBUIDA.P_RECUPERA_CONTABILIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CONTABILIZA", OracleDbType.Decimal)).Value = sNumeroContabilizacion;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //***13/03/2018
        //***Contabilidad/ContabilizacionDistribuida.aspx
        public Boolean ContabilizaContabilidadDistribuida(string sNumeroContabiliza,out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIZA_DISTRIBUIDA.P_CONTABILIZA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CONTABILIZA", OracleDbType.Decimal)).Value = sNumeroContabiliza;
           
            OracleParameter paramterErrorCab = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterErrorCab.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterErrorCab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCab.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }
    }
}
