using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;

namespace CapaDatosVentanillasCompartidas
{
    public class clsProcedimientos : clsConectar
    {
        public clsProcedimientos(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        //26/09/2017
        //*******************VentanillasCompartidas/VentanillasCompartidasDeposito.aspx
        public DataSet CargarTipoIdPersonas(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VENTANILLAS_COMPARTIDAS.P_CONSULTA_TIPO_ID_PERSONAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //26/09/2017
        //*******************VentanillasCompartidas/VentanillasCompartidasDeposito.aspx
        public DataSet CargarTipoIdOrganizaciones(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VENTANILLAS_COMPARTIDAS.P_CONSULTA_TIPO_ID_ORG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //26/09/2017
        //*******************VentanillasCompartidas/VentanillasCompartidasDeposito.aspx
        public DataSet CargarTipoCuentas(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VENTANILLAS_COMPARTIDAS.P_CONSULTA_TIPO_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //02/10/2017
        //*******************VentanillasCompartidas/VentanillasCompartidasDeposito.aspx
        public DataSet ListaInstituciones(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VENTANILLAS_COMPARTIDAS.P_CONSULTA_INSTITUCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //03/10/2017
        //*******************VentanillasCompartidas/VentanillasCompartidasDeposito.aspx
        public DataSet ListaTipoTransacciones(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VENTANILLAS_COMPARTIDAS.P_CONSULTA_TIPO_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //02/10/2017
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean GuardarDepositoVentCompartida(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                         string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                         string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                         string sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                         DataTable dtDinero, string sCodBanco, string sCodEfectiviza, string sNumCheque, string sNumCuentaCheque,
                                         string sC, out string sDevNumeTransaccion, out string sPVError, out string sDevFecha, out string sDevConcep, out string sError,

                                         //**********DATOS PARA EL CONUMO DEL WEBSEVICES----DEPOSITO VENTANILLA COMPARTIDA
                                        string MsgId, string CreDtTm, string NbOfTxs, string CtrlSum, string SttlmMtd, string CdBCE, string BICFI1,
                                        string Id1, string BICFI2, string EndToEndId, string TxId, string Ccy, string IntrBkSttlmAmt, string IntrBkSttlmDt,
                                        string ChrgBr, string Nm, string Id2, string Cd_TXID, string BICFI3, string Id3, string Id4, string Prtry,
                                        string BICFI4, string Id5, string Nm1, string Id6, string Cd_TXID1, string Id7, string Prtry1, string InstrInf, string ip, string usuario,
                                        out string MsgIdReq, out string CreDtTmReq, out string BICFIReq, out string BICFIReq1, out string OrgnlMsgId,
                                        out string OrgnlMsgNmId, out string GrpSts, out string AnyBIC, out string Cd, out string AddtlInf)
        {
            //******Llama al Web Services de Depositos******
            clsSOAP sSoap = new clsSOAP();

            MsgIdReq = ""; CreDtTmReq = ""; BICFIReq = ""; BICFIReq1 = ""; OrgnlMsgId = "";
            OrgnlMsgNmId = ""; GrpSts = ""; AnyBIC = ""; Cd = ""; AddtlInf = "";

            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "";//***NOMBRE DE PAQUETE Y PROCEDIMIENTO
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter0 = myCMD.Parameters.Add("", OracleDbType.Date);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevFecha = Convert.ToString(paramter0.Value);
            sDevConcep = Convert.ToString(paramter1.Value);
            sDevNumeTransaccion = Convert.ToString(paramter2.Value);
            
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            if (!r || sError.Trim().Length !=0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            /*sSoap.DepositoVentanilla(MsgId, CreDtTm.ToString(), NbOfTxs, CtrlSum, SttlmMtd, CdBCE, BICFI1, Id1, BICFI2, EndToEndId,
                                     TxId, Ccy, IntrBkSttlmAmt, IntrBkSttlmDt.ToString(), ChrgBr, Nm, Id2, Cd_TXID, BICFI3, Id3, Id4,
                                     Prtry, BICFI4, Id5, Nm1, Id6, Cd_TXID1, Id7, Prtry1, InstrInf, ip, usuario,
                                     out MsgIdReq, out CreDtTmReq, out BICFIReq, out BICFIReq1, out OrgnlMsgId, out OrgnlMsgNmId,
                                     out GrpSts, out AnyBIC, out Cd, out AddtlInf);
            if (GrpSts != "ACSP")
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }*/


            //****CONFIRMACION PARA GUARDAR
            myTrans.Commit();
            cn.Close();
            return r;

        }
    }
}
