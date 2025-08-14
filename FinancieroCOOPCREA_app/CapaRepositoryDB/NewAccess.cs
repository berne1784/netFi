using CapaDatosObjetos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaRepositoryDB
{
    public class NewAccess : NewConnect
    {
        static string sFormatoFecha = "dd/MM/yyyy";

        public NewAccess(objGeneral obj)
            : base(obj)
        { }

        //Acceso1
        public DataSet Acceso1(string sNumId, string sClave, out string sError)
        { 
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.LOGINWEB_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Lv_Numero_Id", OracleDbType.NVarchar2, 200)).Value = sNumId;
            myCMD.Parameters.Add(new OracleParameter("Lv_Clave", OracleDbType.NVarchar2, 200)).Value = sClave;
            myCMD.Parameters.Add("Respuesta_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //AsignarClaveWeb.aspx
        public Boolean ActualizaUsuario(string sCodigoEmpresa, string sCodSocio, string sClave, string sCodImagen, string sUsuarioWeb, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_ACTUALIZA_USUARIO_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_clave", OracleDbType.NVarchar2, 200)).Value = sClave;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoImagen", OracleDbType.Decimal)).Value = sCodImagen;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario_Web", OracleDbType.NVarchar2, 200)).Value = sUsuarioWeb;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);

            //sError = Convert.ToString(paramter3.Value);
            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public bool RegistrarUsuarioWeb(string sCodEmpresa, string sCodSocio, string sNumId, string sUsuarioWeb, string sClave, string sCodImg, string sPin,
                                        out string sPVError, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GRABA_USUARIO_PERSONAL", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_id", OracleDbType.NVarchar2)).Value = sNumId;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario_Web", OracleDbType.NVarchar2)).Value = sUsuarioWeb;
            myCMD.Parameters.Add(new OracleParameter("Pv_Clave", OracleDbType.NVarchar2)).Value = sClave;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoImagen", OracleDbType.Decimal)).Value = 99;
            myCMD.Parameters.Add(new OracleParameter("Pn_Pin", OracleDbType.Decimal)).Value = sPin;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public DataSet AccesoImagen(string sCodSocio, string sCodImg, out string sResultado, out string sMensaje, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGINA_WEB.P_LOGINWEB_IMAGEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Imagen", OracleDbType.Decimal)).Value = sCodImg;

            OracleParameter paramterResultado = myCMD.Parameters.Add("Pn_resultado", OracleDbType.Decimal);
            paramterResultado.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 200);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sResultado = paramterResultado.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterResultado.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
