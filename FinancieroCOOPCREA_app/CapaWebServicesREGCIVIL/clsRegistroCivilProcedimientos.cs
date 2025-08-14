using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using System.Data;
using Oracle.DataAccess.Types;

namespace CapaWebServicesREGCIVIL
{
    public class clsRegistroCivilProcedimientos : clsConectar
    {
        public clsRegistroCivilProcedimientos(objGeneral obj)
            : base(obj)
        { }

        //***12/06/2018
        //****IngresoSocios.aspx
        public Boolean GuardarDatosRegistroCivil(string sUsuarioConsulta, string sSucursalConsulta, string sNumeroCedula, string sCodigoDactilar,
                                           string sNombre, string sLugarNacimiento, string sFechaNacimiento, string sFechaCedulacion,
                                           string sFechaFallecimiento, string sFechaMatrimonio, string sInstruccion, string sProfesion,
                                           string sSexo, string sEstadoCivil, string sNacionalidad, string sDomicilio, string sCalle, string sNumeroCasa,
                                           string sCondicionCedula, string sConyuge, string sNombreMadre, string sNombrePadre, byte[] sFirma, byte[] sFotografia,
                                           out string sPVError, out string sError)
        {             
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_REGISTRO_CIVIL.P_GRABA_CONSULTA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_CONSULTA", OracleDbType.Decimal)).Value = sUsuarioConsulta;
            myCMD.Parameters.Add(new OracleParameter("PN_SUCURSAL_CONSULTA", OracleDbType.Decimal)).Value = sSucursalConsulta;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CEDULA", OracleDbType.NVarchar2, 200)).Value = sNumeroCedula;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DACTILAR", OracleDbType.NVarchar2, 200)).Value = sCodigoDactilar;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_NACIMIENTO", OracleDbType.NVarchar2, 200)).Value = sLugarNacimiento;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_NACIMIENTO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaNacimiento).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_CEDULACION", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCedulacion).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_FECHA_FALLECIMIENTO", OracleDbType.NVarchar2, 20)).Value = sFechaFallecimiento;
            myCMD.Parameters.Add(new OracleParameter("PV_FECHA_MATRIMONIO", OracleDbType.NVarchar2, 20)).Value = sFechaMatrimonio;
            myCMD.Parameters.Add(new OracleParameter("PV_INSTRUCCION", OracleDbType.NVarchar2, 200)).Value = sInstruccion;
            myCMD.Parameters.Add(new OracleParameter("PV_PROFESION", OracleDbType.NVarchar2, 200)).Value = sProfesion;
            myCMD.Parameters.Add(new OracleParameter("PV_SEXO", OracleDbType.NVarchar2, 200)).Value = sSexo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_CIVIL", OracleDbType.NVarchar2, 200)).Value = sEstadoCivil;
            myCMD.Parameters.Add(new OracleParameter("PV_NACIONALIDAD", OracleDbType.NVarchar2, 200)).Value = sNacionalidad;
            myCMD.Parameters.Add(new OracleParameter("PV_DOMICILIO", OracleDbType.NVarchar2, 200)).Value = sDomicilio;
            myCMD.Parameters.Add(new OracleParameter("PV_CALLE", OracleDbType.NVarchar2, 200)).Value = sCalle;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CASA", OracleDbType.NVarchar2, 500)).Value = sNumeroCasa;
            myCMD.Parameters.Add(new OracleParameter("PV_CONDICION_CEDULADO", OracleDbType.NVarchar2, 500)).Value = sCondicionCedula;
            myCMD.Parameters.Add(new OracleParameter("PV_CONYUGE", OracleDbType.NVarchar2, 1000)).Value = sConyuge;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_MADRE", OracleDbType.NVarchar2, 200)).Value = sNombreMadre;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_PADRE", OracleDbType.NVarchar2, 200)).Value = sNombrePadre;
            myCMD.Parameters.Add(new OracleParameter("PB_FIRMA",OracleDbType.Blob, ParameterDirection.Input)).Value = sFirma;
            myCMD.Parameters.Add(new OracleParameter("PB_FOTOGRAFIA",OracleDbType.Blob, ParameterDirection.Input)).Value = sFotografia;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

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

        //***12/06/2018
        //****IngresoSocios.aspx
        public DataSet DatosAccesoWebservices(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REGISTRO_CIVIL.P_ACCESO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add("c_acceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //***12/06/2018
        //****IngresoSocios.aspx
        public DataSet ConsultaDatos(string sNumeroCedula, out string sExiste,out string sMensaje,out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REGISTRO_CIVIL.P_CONSULTA_DATOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CEDULA", OracleDbType.NVarchar2, 20)).Value = sNumeroCedula;

            OracleParameter paramterExiste = myCMD.Parameters.Add("Pv_existe", OracleDbType.NVarchar2, 5000);
            paramterExiste.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sExiste = paramterExiste.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterExiste.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***13/06/2018
        //****IngresoSocios.aspx
        public DataSet CargarDatosRegistroCivil(string sNumeroCedula, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REGISTRO_CIVIL.P_CARGAR_DATOS_SOLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CEDULA", OracleDbType.NVarchar2, 20)).Value = sNumeroCedula;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***13/06/2018
        //****IngresoSocios.aspx
        public DataSet datosRegCivil(string sNumeroCedula, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REGISTRO_CIVIL.P_RECUPERA_DATOS_REG_CIVIL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CEDULA", OracleDbType.NVarchar2, 20)).Value = sNumeroCedula;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***12/06/2018
        //****IngresoSocios.aspx
        public DataSet VerificaDatos(string sNumeroCedula, out string sExiste, out string sMensaje, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REGISTRO_CIVIL.P_CONSULTA_DATOS_REG_CIV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CEDULA", OracleDbType.NVarchar2, 20)).Value = sNumeroCedula;

            OracleParameter paramterExiste = myCMD.Parameters.Add("Pv_existe", OracleDbType.NVarchar2, 5000);
            paramterExiste.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sExiste = paramterExiste.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterExiste.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
