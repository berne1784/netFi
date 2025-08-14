using System;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeDatosColegios
{
    public class clsColegios : clsConectar
    {
        public clsColegios(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarAlumnos(string PV_FILTRO, string PV_DATO,string codInstitucion, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_ALUMNOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PV_FILTRO", OracleDbType.NVarchar2).Value = PV_FILTRO;
            myCMD.Parameters.Add("PV_DATO", OracleDbType.NVarchar2).Value = PV_DATO;
            myCMD.Parameters.Add("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal).Value = codInstitucion;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet ListarInstitucion(string sUsuarioAccede, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_UNIDAD_EDUCA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PN_USUARIO_ACCEDE", OracleDbType.Decimal).Value = sUsuarioAccede;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);            
        }

        public DataSet CargarDatosAlumnos(string codInstitucion, string codAlumno, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CARGAR_DATOS_ALUMNOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal).Value = codInstitucion;
            myCMD.Parameters.Add("PV_CODIGO_ALUMNO", OracleDbType.NVarchar2).Value = codAlumno;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public Boolean Mant_Alumnos(string PV_ACCION,                                    
                                    string PN_CODIGO_USUARIO,
                                    string PN_CODIGO_UNID_EDUCA,
                                    string PV_CODIGO_ALUMNO,
                                    string PV_CODIGO_IDENTIFICACION,
                                    string PV_NUMERO_IDENTIFICACION,
                                    string PV_APELLIDO_PATERNO,
                                    string PV_APELLIDO_MATERNO,
                                    string PV_NOMBRES,
                                    string PN_CODIGO_ESTADO_CIVIL,
                                    string PV_GENERO,
                                    string PV_LUGNACI,
                                    string PV_NACIONALIDAD,
                                    string PD_FECNACI,
                                    string PV_TIPO_SANGRE,
                                    string PV_HABILIDADES_ESPECIALES,
                                    string PV_MCLI_OBSERVAC,
                                    string PV_LUGAR_DIR,
                                    string PV_CALLE_PRIN,
                                    string PV_CALLE_SECU,
                                    string PV_NUMEROCASA,
                                    string PV_SECTOR,
                                    string PV_BARRIO,
                                    string PV_REFERENCIA,
                                    string PV_TELEFONO_CONV,
                                    string PV_TELEFONO_CEL1,
                                    string PV_TELEFONO_CEL2,
                                    string PV_EMAIL,
                                    string PV_MCLI_LAT,
                                    string PV_MCLI_LONG,
                                    string PV_CODIGO_IDENTIF_PADRE,
                                    string PV_NUMERO_IDENTIF_PADRE,
                                    string PV_APELLIDO_PATERNO_PADRE,
                                    string PV_APELLIDO_MATERNO_PADRE,
                                    string PV_NOMBRES_PADRE,
                                    string PV_CODIGO_IDENTIF_MADRE,
                                    string PV_NUMERO_IDENTIF_MADRE,
                                    string PV_APELLIDO_PATERNO_MADRE,
                                    string PV_APELLIDO_MATERNO_MADRE,
                                    string PV_NOMBRES_MADRE,
                                    string PV_NUM_ID_DAT_FACTURA,
                                    string PV_NOMBRE_DAT_FACTURA,
                                    string PV_DIRECCION_DAT_FACTURA,
                                    string PV_TELEFONO_DAT_FACTURA,
                                    string PN_CODIGO_BECA,
                                    out string PV_ERROR,
                                    out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COLEGIOS.P_MANT_ALUMNOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = PV_ACCION;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = PN_CODIGO_USUARIO;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = PN_CODIGO_UNID_EDUCA;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ALUMNO", OracleDbType.NVarchar2)).Value = PV_CODIGO_ALUMNO;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_IDENTIFICACION", OracleDbType.NVarchar2)).Value = PV_CODIGO_IDENTIFICACION;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIFICACION", OracleDbType.NVarchar2)).Value = PV_NUMERO_IDENTIFICACION;
            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PATERNO", OracleDbType.NVarchar2)).Value = PV_APELLIDO_PATERNO;
            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MATERNO", OracleDbType.NVarchar2)).Value = PV_APELLIDO_MATERNO;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value = PV_NOMBRES;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ESTADO_CIVIL", OracleDbType.Decimal)).Value = PN_CODIGO_ESTADO_CIVIL;
            myCMD.Parameters.Add(new OracleParameter("PV_GENERO", OracleDbType.NVarchar2)).Value = PV_GENERO;
            myCMD.Parameters.Add(new OracleParameter("PV_LUGNACI", OracleDbType.NVarchar2)).Value = PV_LUGNACI;
            myCMD.Parameters.Add(new OracleParameter("PV_NACIONALIDAD", OracleDbType.NVarchar2)).Value = PV_NACIONALIDAD;
            myCMD.Parameters.Add(new OracleParameter("PD_FECNACI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(PD_FECNACI).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_SANGRE", OracleDbType.NVarchar2)).Value = PV_TIPO_SANGRE;
            myCMD.Parameters.Add(new OracleParameter("PV_HABILIDADES_ESPECIALES", OracleDbType.NVarchar2)).Value = PV_HABILIDADES_ESPECIALES;
            myCMD.Parameters.Add(new OracleParameter("PV_MCLI_OBSERVAC", OracleDbType.NVarchar2)).Value = PV_MCLI_OBSERVAC;
            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_DIR", OracleDbType.NVarchar2)).Value = PV_LUGAR_DIR;
            myCMD.Parameters.Add(new OracleParameter("PV_CALLE_PRIN", OracleDbType.NVarchar2)).Value = PV_CALLE_PRIN;
            myCMD.Parameters.Add(new OracleParameter("PV_CALLE_SECU", OracleDbType.NVarchar2)).Value = PV_CALLE_SECU;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMEROCASA", OracleDbType.NVarchar2)).Value = PV_NUMEROCASA;
            myCMD.Parameters.Add(new OracleParameter("PV_SECTOR", OracleDbType.NVarchar2)).Value = PV_SECTOR;
            myCMD.Parameters.Add(new OracleParameter("PV_BARRIO", OracleDbType.NVarchar2)).Value = PV_BARRIO;
            myCMD.Parameters.Add(new OracleParameter("PV_REFERENCIA", OracleDbType.NVarchar2)).Value = PV_REFERENCIA;
            myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_CONV", OracleDbType.NVarchar2)).Value = PV_TELEFONO_CONV;
            myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_CEL1", OracleDbType.NVarchar2)).Value = PV_TELEFONO_CEL1;
            myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_CEL2", OracleDbType.NVarchar2)).Value = PV_TELEFONO_CEL2;
            myCMD.Parameters.Add(new OracleParameter("PV_EMAIL", OracleDbType.NVarchar2)).Value = PV_EMAIL;
            myCMD.Parameters.Add(new OracleParameter("PV_MCLI_LAT", OracleDbType.NVarchar2)).Value = PV_MCLI_LAT;
            myCMD.Parameters.Add(new OracleParameter("PV_MCLI_LONG", OracleDbType.NVarchar2)).Value = PV_MCLI_LONG;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_IDENTIF_PADRE", OracleDbType.NVarchar2)).Value = PV_CODIGO_IDENTIF_PADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIF_PADRE", OracleDbType.NVarchar2)).Value = PV_NUMERO_IDENTIF_PADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PATERNO_PADRE", OracleDbType.NVarchar2)).Value = PV_APELLIDO_PATERNO_PADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MATERNO_PADRE", OracleDbType.NVarchar2)).Value = PV_APELLIDO_MATERNO_PADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES_PADRE", OracleDbType.NVarchar2)).Value = PV_NOMBRES_PADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_IDENTIF_MADRE", OracleDbType.NVarchar2)).Value = PV_CODIGO_IDENTIF_MADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_IDENTIF_MADRE", OracleDbType.NVarchar2)).Value = PV_NUMERO_IDENTIF_MADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_PATERNO_MADRE", OracleDbType.NVarchar2)).Value = PV_APELLIDO_PATERNO_MADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_APELLIDO_MATERNO_MADRE", OracleDbType.NVarchar2)).Value = PV_APELLIDO_MATERNO_MADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES_MADRE", OracleDbType.NVarchar2)).Value = PV_NOMBRES_MADRE;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_ID_DAT_FACTURA", OracleDbType.NVarchar2)).Value = PV_NUM_ID_DAT_FACTURA;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_DAT_FACTURA", OracleDbType.NVarchar2)).Value = PV_NOMBRE_DAT_FACTURA;
            myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_DAT_FACTURA", OracleDbType.NVarchar2)).Value = PV_DIRECCION_DAT_FACTURA;
            myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_DAT_FACTURA", OracleDbType.NVarchar2)).Value = PV_TELEFONO_DAT_FACTURA;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BECA", OracleDbType.Decimal)).Value = PN_CODIGO_BECA;
            //
            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            
            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }

        public Boolean mant_unidades_educativas(string PV_ACCION,
                                    string sCodigoUsuario,
                                    string PN_CODIGO_UNID_EDUCA,
                                    string PV_NOMBRE,
                                    string PV_REPRESENTANTE,
                                    string PV_LUGAR_DIR,
                                    string PV_CALLE_PRIN,
                                    string PV_CALLE_SECU,
                                    string PV_NUMEROCASA,
                                    string PV_SECTOR,
                                    string PV_BARRIO,
                                    string PV_REFERENCIA,
                                    string PV_RUC,
                                    string sNumCuentaCoop,
                                    string sCodProducto,
                                    out string PV_ERROR,
                                    out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COLEGIOS.P_MANT_UNID_EDUCATIVAS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = PV_ACCION;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = PN_CODIGO_UNID_EDUCA;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE", OracleDbType.NVarchar2)).Value = PV_NOMBRE;
            myCMD.Parameters.Add(new OracleParameter("PV_REPRESENTANTE", OracleDbType.NVarchar2)).Value = PV_REPRESENTANTE;
            myCMD.Parameters.Add(new OracleParameter("PV_LUGAR_DIR", OracleDbType.NVarchar2)).Value = PV_LUGAR_DIR;
            myCMD.Parameters.Add(new OracleParameter("PV_CALLE_PRIN", OracleDbType.NVarchar2)).Value = PV_CALLE_PRIN;
            myCMD.Parameters.Add(new OracleParameter("PV_CALLE_SECU", OracleDbType.NVarchar2)).Value = PV_CALLE_SECU;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMEROCASA", OracleDbType.NVarchar2)).Value = PV_NUMEROCASA;
            myCMD.Parameters.Add(new OracleParameter("PV_SECTOR", OracleDbType.NVarchar2)).Value = PV_SECTOR;
            myCMD.Parameters.Add(new OracleParameter("PV_BARRIO", OracleDbType.NVarchar2)).Value = PV_BARRIO;
            myCMD.Parameters.Add(new OracleParameter("PV_REFERENCIA", OracleDbType.NVarchar2)).Value = PV_REFERENCIA;
            myCMD.Parameters.Add(new OracleParameter("PV_RUC", OracleDbType.NVarchar2)).Value = PV_RUC;
            myCMD.Parameters.Add(new OracleParameter("PN_COL_NUM_CUENTA_COOP", OracleDbType.Decimal)).Value = sNumCuentaCoop;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            
            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }

        public DataSet ListarCursos(string PV_FILTRO, string PV_DATO,string sCodUnidEduca, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_CURSOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PV_FILTRO", OracleDbType.NVarchar2).Value = PV_FILTRO;
            myCMD.Parameters.Add("PV_DATO", OracleDbType.NVarchar2).Value = PV_DATO;
            myCMD.Parameters.Add("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal).Value = sCodUnidEduca;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet CargarPeriodoLectivo(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_PER_LECTIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean mant_cursos(string PV_ACCION,
                                    string sCodigoUsuario,
                                    string PV_PER_CODIGO,
                                    string PV_CODIGO_CURSO,
                                    string PV_DESCRIPCION,
                                    string PV_DESCRIPCION2,
                                    string PV_TUTOR,                                    
                                    string PN_CODIGO_UNID_EDUCA,
                                    out string PV_ERROR,
                                    out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COLEGIOS.P_MANT_CURSOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = PV_ACCION;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_PER_CODIGO", OracleDbType.NVarchar2)).Value = PV_PER_CODIGO;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CURSO", OracleDbType.NVarchar2)).Value = PV_CODIGO_CURSO;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = PV_DESCRIPCION;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION2", OracleDbType.NVarchar2)).Value = PV_DESCRIPCION2;
            myCMD.Parameters.Add(new OracleParameter("PV_TUTOR", OracleDbType.NVarchar2)).Value = PV_TUTOR;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL", OracleDbType.NVarchar2)).Value = "0";
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = PN_CODIGO_UNID_EDUCA;            
            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }

        public DataSet ListarRubros(string PV_FILTRO, string PV_DATO, string sCodigoUniEduca, string sCodPeriodo, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PV_FILTRO", OracleDbType.NVarchar2).Value = PV_FILTRO;
            myCMD.Parameters.Add("PV_DATO", OracleDbType.NVarchar2).Value = PV_DATO;
            myCMD.Parameters.Add("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal).Value = sCodigoUniEduca;
            myCMD.Parameters.Add("PN_PERIODO", OracleDbType.Decimal).Value = sCodPeriodo;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public Boolean mant_rubros(string PV_ACCION,
                                    string sCodigoUsuario,
                                    string PN_CODIGO_UNID_EDUCA,
                                    string PV_PER_CODIGO,
                                    string PV_CODIGO_RUBRO,
                                    string PV_DESCRIPCION,
                                    string PV_GENERA_IVA, 
                                    string sConsideraBeca,
                                    out string PV_ERROR,
                                    out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COLEGIOS.P_MANT_RUBROS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = PV_ACCION;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = PN_CODIGO_UNID_EDUCA;
            myCMD.Parameters.Add(new OracleParameter("PV_PER_CODIGO", OracleDbType.NVarchar2)).Value = PV_PER_CODIGO;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_RUBRO", OracleDbType.NVarchar2)).Value = PV_CODIGO_RUBRO;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = PV_DESCRIPCION;
            myCMD.Parameters.Add(new OracleParameter("PV_GENERA_IVA", OracleDbType.NVarchar2)).Value = PV_GENERA_IVA;
            myCMD.Parameters.Add(new OracleParameter("PV_CONSIDERA_BECA", OracleDbType.NVarchar2)).Value = sConsideraBeca;
            
            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }

        public DataSet ListarRubrosPOPUP(string PV_FILTRO, string PV_UNIDAD_EDUCATIVA, string PV_CODIGO_RUBRO, string PV_DESCRIPCION, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_LISTA_RUBROS_POPUP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PV_FILTRO", OracleDbType.NVarchar2).Value = PV_FILTRO;
            myCMD.Parameters.Add("PV_UNIDAD_EDUCATIVA", OracleDbType.Decimal).Value = PV_UNIDAD_EDUCATIVA;
            myCMD.Parameters.Add("PV_CODIGO_RUBRO", OracleDbType.NVarchar2).Value = PV_CODIGO_RUBRO;
            myCMD.Parameters.Add("PV_DESCRIPCION", OracleDbType.NVarchar2).Value = PV_DESCRIPCION;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet ListaUnidadesEducativas(string sUsuarioAccede, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_LISTA_UNIDAD_EDUCA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PN_USUARIO_ACCEDE", OracleDbType.Decimal).Value = sUsuarioAccede;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //***17/08/2017**
        //***Educativo/asignacionrubrosalunos.aspx
        public Boolean mant_rubros_alumnos(string sAccion, string sCodigoUsuario, string sCodigoUnidEducativo, string sPeriodoCodigo, string sCodigoAlumno,
                                           string sCodigoRubro, string sValor, string sOrden, string sMesAplica, string sNomMes,
                                           out string PV_ERROR, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COLEGIOS.P_MANT_RUBROS_ALUMNOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = sCodigoUnidEducativo;
            myCMD.Parameters.Add(new OracleParameter("PV_PER_CODIGO", OracleDbType.NVarchar2)).Value = sPeriodoCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ALUMNO", OracleDbType.NVarchar2)).Value = sCodigoAlumno;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_RUBRO", OracleDbType.NVarchar2)).Value = sCodigoRubro;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("PN_ORDEN", OracleDbType.Decimal)).Value = sOrden;
            myCMD.Parameters.Add(new OracleParameter("PN_MES_APLICA", OracleDbType.Decimal)).Value = sMesAplica;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_MES", OracleDbType.NVarchar2)).Value = sNomMes;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }

        //***17/08/2017**
        //***Educativo/asignacionrubrosalunos.aspx
        public DataSet ListaRubrosAlumnos(string sFiltro, string sDatos, string sCodigoUnidEduca, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_RUBROS_ALUMNOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PV_FILTRO", OracleDbType.NVarchar2).Value = sFiltro;
            myCMD.Parameters.Add("PV_DATO", OracleDbType.NVarchar2).Value = sDatos;
            myCMD.Parameters.Add("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal).Value = sCodigoUnidEduca;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //***17/08/2017**
        //***Educativo/AsignacionRubCursos.aspx
        public Boolean Mant_Rubros_Cursos(string sAccion, string sCodigoUsuario, string sCodigoUnidEducativo, string sPeriodoCodigo, string sCodigoCurso,
                                           string sCodigoRubro, string sValor, string sOrden, string sMesAplica, string sNomMes,
                                           out string PV_ERROR, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COLEGIOS.P_MANT_RUBROS_CURSOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = sCodigoUnidEducativo;
            myCMD.Parameters.Add(new OracleParameter("PV_PER_CODIGO", OracleDbType.NVarchar2)).Value = sPeriodoCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CURSO", OracleDbType.NVarchar2)).Value = sCodigoCurso;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_RUBRO", OracleDbType.NVarchar2)).Value = sCodigoRubro;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("PN_ORDEN", OracleDbType.Decimal)).Value = sOrden;
            myCMD.Parameters.Add(new OracleParameter("PN_MES_APLICA", OracleDbType.Decimal)).Value = sMesAplica;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_MES", OracleDbType.NVarchar2)).Value = sNomMes;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }

        //***17/08/2017**
        //***Educativo/AsignacionRubCursos.aspx
        public DataSet ListaRubrosCursos(string sFiltro, string sDatos, string sCodigoUnidEduca, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_RUBROS_CURSOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("PV_FILTRO", OracleDbType.NVarchar2).Value = sFiltro;
            myCMD.Parameters.Add("PV_DATO", OracleDbType.NVarchar2).Value = sDatos;
            myCMD.Parameters.Add("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal).Value = sCodigoUnidEduca;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //***17/08/2017**
        //***Educativo/AsignacionUsuarioUnidEduca.aspx
        public Boolean MantUsuariosUnidEduca(string sAccion, string sCodigoUnidEducativo, string sCodigoUsuario, string sSuperUsuario,
                                               out string PV_ERROR, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COLEGIOS.P_MANT_USUARIOS_UNID_EDUCA";
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_accion", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_unid_educa", OracleDbType.Decimal)).Value = sCodigoUnidEducativo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.NVarchar2)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_super_usuario", OracleDbType.NVarchar2)).Value = sSuperUsuario;
           

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }


        //***17/08/2017**
        //***Educativo/AsignacionUsuarioUnidEduca.aspx
        public DataSet ListaUsuariosUnidEduca(string sCodigoUnidEducativo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_USUARIO_UNID_EDUCA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = sCodigoUnidEducativo;
           
            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet CargarDatosEfectivo(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_DESGLOSE_EFECTIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("c_desglose_efectivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarTransaccion(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente,
                                    string sCodigoSucursal, string sCodigoAgencia, string sCodigoProducto,
                                    string sCodigoTransaccion, string sCodigoConcepto, string sCuentaBancos,
                                    string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                    string sValorEfectivo, string sValorCheque, string sObservaciones,
                                    string sMaquina, string sCodigoUsuario, DataTable dtDinero,
                                    DataTable dtCheques,

                                    string sCodigoUnidEduca, string sCodPeriodo, string sCodigoAlumno,
                                    string sCodigoCurso, string sFechaRecaudacion, DataSet dsRubros, string sObsRecaudacion,

                                    string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, string sValorTransaCodDesglose,
                                    DataTable dtSeries,

                                    out string sDevNumeTransaccion, out string sPVError,
                                    out string sDevFecha, out string sDevConcep, out string sError)
        {
            string sCuentaContable = "";
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

            myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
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
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDinero != null)
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }


                //****************GUARDA EN LA TABLA DE RECAUDACIONES**********************

                for (int i = 0; i < dsRubros.Tables["Rubros"].Rows.Count; i++)//
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_COLEGIOS.P_GUARDA_RECAUDACION";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_unid_educa", OracleDbType.Decimal)).Value = sCodigoUnidEduca;
                    myCMD.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodPeriodo;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_rubro", OracleDbType.NVarchar2, 200)).Value = dsRubros.Tables["Rubros"].Rows[i]["pv_codigo_rubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_alumno", OracleDbType.NVarchar2, 200)).Value = sCodigoAlumno;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_curso", OracleDbType.NVarchar2, 200)).Value = sCodigoCurso;
                    myCMD.Parameters.Add(new OracleParameter("pd_fecha_recauda", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecaudacion).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                    myCMD.Parameters.Add(new OracleParameter("pn_valor_original", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_valor_original"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_beca", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_codigo_beca"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_valor"].ToString();

                    myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                    myCMD.Parameters.Add(new OracleParameter("pn_mes_aplica", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_mes_aplica"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_id_recauda", OracleDbType.Decimal)).Value = sNumeroComprobante;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObsRecaudacion;

                    paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (dtSeries != null)
                {
                    for (int i = 0; i < dtSeries.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_SERIES_BILLETES";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtSeries.Rows[i]["Pn_codigo_Desglose"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                /*if (dtCheques != null)
                    for (int i = 0; i < dtCheques.Rows.Count; i++)
                    {
                        if (dtCheques.Rows[i]["Valor"].ToString().Trim().Length != 0)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["Bancos"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["PE"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCheque"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCuenta"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(dtCheques.Rows[i]["Valor"].ToString(), out sDecimal) ? sDecimal : 0;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                            paramter2.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter2.Value);
                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }*/
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }



        public DataSet ListaRubrosAlumno(string sCodigoUnidEducativo, string sCodigoCurso,string sPeriodo,string sCodigoAlumno, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_RUBROS_X_PAGAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = sCodigoUnidEducativo;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CURSO", OracleDbType.NVarchar2, 200)).Value = sCodigoCurso;
            myCMD.Parameters.Add(new OracleParameter("PN_PERIODO", OracleDbType.Decimal)).Value = sPeriodo;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ALUMNO", OracleDbType.NVarchar2, 200)).Value = sCodigoAlumno;
           
            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet DatosAlumno(string sCodigoUnidEducativo, string sPeriodo, string sCodigoAlumno, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CARGAR_ALUMNOS_RECAUDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.Decimal)).Value = sCodigoUnidEducativo;
            myCMD.Parameters.Add(new OracleParameter("PN_PER_CODIGO", OracleDbType.NVarchar2, 200)).Value = sPeriodo;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ALUMNO", OracleDbType.NVarchar2, 200)).Value = sCodigoAlumno;
            

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet CargarConsultaRecaudacion(string sSecuencia, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_RECAUDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_ID_RECAUDA", OracleDbType.Decimal)).Value = sSecuencia;
            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_consulta_cab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_consulta_det", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet ListaRecaudaciones(string sFechaInicial,string sFechaFinal, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_LISTA_RECAUDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //***21/08/2017**
        //***Default.aspx
        public string ValidaInstituciones(string sContrasena, out string sCodigoInstitucion, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_INGRESO_USU_FINAN_UNI_EDU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_CONTRASENA", OracleDbType.NVarchar2, 200)).Value = sContrasena;

            OracleParameter paramterCodigoIns = myCMD.Parameters.Add("PV_CODIGO_INST", OracleDbType.NVarchar2, 100);
            paramterCodigoIns.Direction = ParameterDirection.Output;

            OracleParameter paramterCodigoError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 100);
            paramterCodigoError.Direction = ParameterDirection.Output;

            DataSet dd = DevolverDataSet(myCMD, out sError);

            sCodigoInstitucion = paramterCodigoIns.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoIns.Value.ToString();

            return sPv_Error = paramterCodigoError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoError.Value.ToString();
        }

        public DataSet ListaInstituciones(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULT_INSTIT_PERMISOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
           
            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaBecas(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULT_BECAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean MantenimientoAlumnosCursos(string sAccion, string sCodigoUsuario, string sCodigoUnidEducativo, string sCodigoAlumno, string sPeriodoCodigo,string sCodigoCurso,
                                                  out string PV_ERROR, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COLEGIOS.P_MANT_ALUMNOS_CURSOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_unid_educa", OracleDbType.Decimal)).Value = sCodigoUnidEducativo;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_alumno", OracleDbType.NVarchar2)).Value = sCodigoAlumno;
            myCMD.Parameters.Add(new OracleParameter("pv_per_codigo", OracleDbType.NVarchar2)).Value = sPeriodoCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_curso", OracleDbType.NVarchar2)).Value = sCodigoCurso;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            PV_ERROR = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || PV_ERROR.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }

        public DataSet ListaAlumnosCursos(string sFiltro, string sDato, string sCodigoUnidEduca, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COLEGIOS.P_CONSULTA_ALUMNOS_CURSOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("PV_DATO", OracleDbType.NVarchar2)).Value = sDato;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UNID_EDUCA", OracleDbType.NVarchar2)).Value = sCodigoUnidEduca;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public Boolean GrabarExoneracion(string sCodigoUnidEduca, string sCodPeriodo, string sCodigoAlumno, string sCodigoCurso, 
                                         string sCodigoUsuario, string sFechaRecaudacion, DataSet dsRubros, string sObsRecaudacion,
                                         string sMaquina, string sNumeroComprobante,
                                         out string sDevNumeTransaccion, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            sDevNumeTransaccion = "";
            for (int i = 0; i < dsRubros.Tables["Rubros"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_COLEGIOS.P_EXONERA_RECAUDA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_unid_educa", OracleDbType.Decimal)).Value = sCodigoUnidEduca;
                myCMD.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodPeriodo;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_rubro", OracleDbType.NVarchar2, 200)).Value = dsRubros.Tables["Rubros"].Rows[i]["pv_codigo_rubro"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_alumno", OracleDbType.NVarchar2, 200)).Value = sCodigoAlumno;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_curso", OracleDbType.NVarchar2, 200)).Value = sCodigoCurso;
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_recauda", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecaudacion).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_original", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_valor_original"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_beca", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_codigo_beca"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_valor"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("pn_mes_aplica", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_mes_aplica"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_id_recauda", OracleDbType.Decimal)).Value = sNumeroComprobante;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sNumeroComprobante;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObsRecaudacion;

                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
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


        //***pendiente**
        public Boolean ValidaIDEmpleados(string sCodID, string sNumID, string sCodEmp, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_colegios.p_valida_identificacion", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_identificacion", OracleDbType.NVarchar2, 200)).Value = sCodID;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodEmp;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramterMensaje.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            return r;
        }

    }
}
