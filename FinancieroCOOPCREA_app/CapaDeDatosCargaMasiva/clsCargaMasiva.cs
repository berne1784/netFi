using CapaDeDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using System.Globalization;

namespace CapaDeDatos
{
    public class clsCargaMasiva : clsConectar
    {
        public clsCargaMasiva(objGeneral obj)  
            : base(obj)
        {}

        public Boolean guardarCargaMasivaOfac(string numeroRegistro,
                                              string nombre,
                                              string pais,
                                              string detalleConsulta, 
                                              out string sPvError,
                                              out string sError)
        {
            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_GUARDA_GUARDA_CARGA_MASIVA_OFAC", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_registro", OracleDbType.Decimal)).Value = numeroRegistro; 
            myCMD.Parameters.Add(new OracleParameter("pv_nombre", OracleDbType.Varchar2)).Value = nombre; 
            myCMD.Parameters.Add(new OracleParameter("pv_pais", OracleDbType.Varchar2)).Value = pais; 
            myCMD.Parameters.Add(new OracleParameter("pv_detalle_consulta", OracleDbType.Varchar2)).Value = detalleConsulta; 

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;
        }


        public DataSet obtenerDatosBusquedaCargaOfac(string filtro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_OBTENER_DATOS_BUSQUEDA_OFAC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.Varchar2)).Value = filtro;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean actualizarCargaMasivaOfac(string numeroRegistro,
                                             string nombre,
                                             string pais,
                                             string detalleConsulta,
                                             out string sPvError,
                                             out string sError)
        {
            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ACTUALIZAR_DATOS_OFAC", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_registro", OracleDbType.Decimal)).Value = numeroRegistro;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre", OracleDbType.Varchar2)).Value = nombre;
            myCMD.Parameters.Add(new OracleParameter("pv_pais", OracleDbType.Varchar2)).Value = pais;
            myCMD.Parameters.Add(new OracleParameter("pv_detalle_consulta", OracleDbType.Varchar2)).Value = detalleConsulta;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();

            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;
        }




        public Boolean guardarCargaMasivaOnu(string numeroReferencia,
                                             string primerNombre,
                                             string segundoNombre,
                                             string tercerNombre,
                                             string cuartoNombre, 
                                             string comentario, 
                                             string fechaIngresoLista,
                                             string nacionalidad, 
                                             string numeroIdentificacion, 
                                             string fechaNacimiento, 
                                             string alias, 
                                             string lugarDeNacimiento, 
                                             string direccion,
                                             string titulo, 
                                             out string sPvError,
                                             out string sError)
        {
            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_GUARDA_GUARDA_CARGA_MASIVA_ONU", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_numero_referencia", OracleDbType.Varchar2)).Value = numeroReferencia;
            myCMD.Parameters.Add(new OracleParameter("pv_primer_nombre", OracleDbType.Varchar2)).Value = primerNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_segundo_nombre", OracleDbType.Varchar2)).Value = segundoNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_tercer_nombre", OracleDbType.Varchar2)).Value = tercerNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_cuarto_nombre", OracleDbType.Varchar2)).Value = cuartoNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_comentario", OracleDbType.Varchar2)).Value = comentario;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_ingreso_lista", OracleDbType.Varchar2)).Value = fechaIngresoLista;
            myCMD.Parameters.Add(new OracleParameter("pv_nacionalidad", OracleDbType.Varchar2)).Value = nacionalidad;
            myCMD.Parameters.Add(new OracleParameter("pv_documento_identificacion", OracleDbType.Varchar2)).Value = numeroIdentificacion; 
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_nacimiento", OracleDbType.Varchar2)).Value = fechaNacimiento; 
            myCMD.Parameters.Add(new OracleParameter("pv_alias", OracleDbType.Varchar2)).Value = alias;
            myCMD.Parameters.Add(new OracleParameter("pv_lugar_nacimiento", OracleDbType.Varchar2)).Value = lugarDeNacimiento; 
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.Varchar2)).Value = direccion;  
            myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.Varchar2)).Value = titulo;  
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_tipo_persona", OracleDbType.Varchar2)).Value = "1";  


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;
        }




        public DataSet obtenerDatosBusquedaCargaOnu(string filtro, string tipoBusqueda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_OBTENER_DATOS_BUSQUEDA_ONU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.Varchar2)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.Varchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean actualizarCargaMasivaOnu(string numeroReferencia,
                                                string primerNombre,
                                                 string segundoNombre,
                                                 string tercerNombre,
                                                 string cuartoNombre,
                                                 string comentario,
                                                 string fechaIngresoLista,
                                                 string nacionalidad,
                                                 string numeroIdentificacion,
                                                 string fechaNacimiento,
                                                 string alias,
                                                 string lugarDeNacimiento,
                                                 string direccion,
                                                 string titulo,
                                                 out string sPvError,
                                                 out string sError)
        {
            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ACTUALIZAR_DATOS_ONU", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_numero_referencia", OracleDbType.Varchar2)).Value = numeroReferencia;
            myCMD.Parameters.Add(new OracleParameter("pv_primer_nombre", OracleDbType.Varchar2)).Value = primerNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_segundo_nombre", OracleDbType.Varchar2)).Value = segundoNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_tercer_nombre", OracleDbType.Varchar2)).Value = tercerNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_cuarto_nombre", OracleDbType.Varchar2)).Value = cuartoNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_comentario", OracleDbType.Varchar2)).Value = comentario;
            myCMD.Parameters.Add(new OracleParameter("pv_ingreso_lista", OracleDbType.Varchar2)).Value = fechaIngresoLista;
            myCMD.Parameters.Add(new OracleParameter("pv_nacionalidad", OracleDbType.Varchar2)).Value = nacionalidad;
            myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.Varchar2)).Value = numeroIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_nacimiento", OracleDbType.Varchar2)).Value = fechaNacimiento;
            myCMD.Parameters.Add(new OracleParameter("pv_alias", OracleDbType.Varchar2)).Value = alias;
            myCMD.Parameters.Add(new OracleParameter("pv_lugar_nacimiento", OracleDbType.Varchar2)).Value = lugarDeNacimiento;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.Varchar2)).Value = direccion;
            myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.Varchar2)).Value = titulo;


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;
        }




        public Boolean guardarCargaMasivaEmpresasFantasma(string ruc,
                                                          string razonSocial,
                                                          out string sPvError,
                                                          out string sError)
        {
            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_GUARDA_CARGA_MASIVA_EMPRESAS_FANTASMA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_ruc", OracleDbType.Varchar2)).Value = ruc;
            myCMD.Parameters.Add(new OracleParameter("pv_razon_social", OracleDbType.Varchar2)).Value = razonSocial;


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;
        }




        public DataSet obtenerDatosBusquedaCargaEmpresasFantasma(string filtro, string tipoBusqueda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_OBTENER_DATOS_BUSQUEDA_EMPRESAS_FANTASMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.Varchar2)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.Varchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean actualizarCargaMasivaEmpresasFantasma(string numeroReferencia,
                                                             string ruc,
                                                             string razonSocial,
                                                             out string sPvError,
                                                             out string sError)
        {
            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ACTUALIZAR_DATOS_EMPRESAS_FANTASMA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_registro", OracleDbType.Decimal)).Value = numeroReferencia; 
            myCMD.Parameters.Add(new OracleParameter("pv_ruc", OracleDbType.Varchar2)).Value = ruc;
            myCMD.Parameters.Add(new OracleParameter("pv_razon_social", OracleDbType.Varchar2)).Value = razonSocial;


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;
        }





        public Boolean eliminarCargaMasivaTemporalSentenciados(out string sPvError,
                                                                   out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ELIMINA_CARGA_MASIVA_SENTENCIADOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }

            cn.Close();
            return r;
        }

        public Boolean guardarCargaMasivaSentenciados(string tipoIdentificacion,
                                                      string cedula,
                                                      string nombres,
                                                      string apellidos,
                                                      string nacionalidad,
                                                      string tipoGuardado,
                                                      out string sPvError,
                                                      out string sError)
        {
            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_GUARDA_GUARDA_CARGA_MASIVA_SENTENCIADOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_identificacion", OracleDbType.Varchar2)).Value = tipoIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.Varchar2)).Value = cedula;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.Varchar2)).Value = nombres;
            myCMD.Parameters.Add(new OracleParameter("pv_apellidos", OracleDbType.Varchar2)).Value = apellidos;
            myCMD.Parameters.Add(new OracleParameter("pv_nacionalidad", OracleDbType.Varchar2)).Value = nacionalidad;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_guardado", OracleDbType.Varchar2)).Value = tipoGuardado;


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;

        }


        public DataSet obtenerDatosNoGuardadosCargaMasivaSentenciados(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_OBTENER_DATOS_NO_INGRESADOS_CARGA_MASIVA_SENTENCIADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean actualizarCargaMasivaSentenciados(string cedula,
                                                      string nombres,
                                                      string apellidos,
                                                      string nacionalidad,
                                                      out string sPvError,
                                                      out string sError)
        {
            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ACTUALIZAR_DATOS_SENTENCIADOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.Varchar2)).Value = cedula;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.Varchar2)).Value = nombres;
            myCMD.Parameters.Add(new OracleParameter("pv_apellidos", OracleDbType.Varchar2)).Value = apellidos;
            myCMD.Parameters.Add(new OracleParameter("pv_nacionalidad", OracleDbType.Varchar2)).Value = nacionalidad;
           
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;

        }

        public DataSet obtenerDatosBusquedaCargaSenteciados(string filtro, string tipoBusqueda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_OBTENER_DATOS_BUSQUEDA_SENTENCIADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.Varchar2)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.Varchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }




        public Boolean guardarCargaMasivaPeps(string identificacion,
                                              string nombresApellidos,
                                              string denominacionPuesto,
                                              string entidad,
                                              string estado,
                                              out string sPvError,
                                              out string sError)
        {



            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_GUARDA_GUARDA_CARGA_MASIVA_PEPS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.Varchar2)).Value = identificacion;
            myCMD.Parameters.Add(new OracleParameter("pv_apellidos_nombres", OracleDbType.Varchar2)).Value = nombresApellidos;
            myCMD.Parameters.Add(new OracleParameter("pv_denominacion_puesto", OracleDbType.Varchar2)).Value = denominacionPuesto;
            myCMD.Parameters.Add(new OracleParameter("pv_entidad", OracleDbType.Varchar2)).Value = entidad;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.Varchar2)).Value = estado;


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;

        }


        public DataSet obtenerDatosBusquedaCargaPeps(string filtro, string tipoBusqueda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_OBTENER_DATOS_BUSQUEDA_PEPS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.Varchar2)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.Varchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean actualizarCargaMasivaPeps(string identificacion,
                                               string nombresApellidos,
                                               string denominacionPuesto,
                                               string entidad,
                                               string estado,
                                               out string sPvError,
                                               out string sError)
        {



            sPvError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ACTUALIZAR_DATOS_PEPS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.Varchar2)).Value = identificacion;
            myCMD.Parameters.Add(new OracleParameter("pv_apellidos_nombres", OracleDbType.Varchar2)).Value = nombresApellidos;
            myCMD.Parameters.Add(new OracleParameter("pv_denominacion_puesto", OracleDbType.Varchar2)).Value = denominacionPuesto;
            myCMD.Parameters.Add(new OracleParameter("pv_entidad", OracleDbType.Varchar2)).Value = entidad;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.Varchar2)).Value = estado;


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }
            cn.Close();
            return r;

        }



        public Boolean eliminarCargaMasivaOfac(out string sPvError,
                                               out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ELIMINA_CARGA_MASIVA_OFAC", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }

            cn.Close();
            return r;
        }


        public Boolean eliminarCargaMasivaOnu(out string sPvError,
                                               out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ELIMINA_CARGA_MASIVA_ONU", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }

            cn.Close();
            return r;
        }

        public Boolean eliminarCargaMasivaEmpresasFantasma(out string sPvError,
                                              out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ELIMINA_CARGA_MASIVA_EMPRESAS_FANTASMA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }

            cn.Close();
            return r;
        }


        public Boolean eliminarCargaMasivaPeps(out string sPvError,
                                             out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CARGA_MASIVA.P_ELIMINA_CARGA_MASIVA_EMPRESAS_PEPS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
            }
            else
            {
                myTrans1.Commit();
            }

            cn.Close();
            return r;
        }
    }
}
