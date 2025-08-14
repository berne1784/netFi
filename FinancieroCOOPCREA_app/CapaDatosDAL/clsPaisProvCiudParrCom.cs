using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDatosDAL
{
    public class clsPaisProvCiudParrCom: clsConectar
    {
        public clsPaisProvCiudParrCom(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public clsPaisProvCiudParrCom(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosPais(string sCodigoPais, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_PAIS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.NVarchar2)).Value = sCodigoPais;
            myCMD.Parameters.Add("C_SIFV_PAIS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosProvincia(string sCodigoPais, string sCodigoProvincia, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_PROVINCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.NVarchar2)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.NVarchar2)).Value = sCodigoProvincia;
            myCMD.Parameters.Add("C_SIFV_PROVINCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosCiudades(string sCodigoPais, string sCodigoProvincia, string sCodigoCiudad, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_CIUDADES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.NVarchar2)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.NVarchar2)).Value = sCodigoProvincia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ciudad", OracleDbType.NVarchar2)).Value = sCodigoCiudad;
            myCMD.Parameters.Add("C_SIFV_PROVINCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosParroquia(string sCodigoPais, string sCodigoProvincia, string sCodigoCiudad, string sCodigoParroquia, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_PARROQUIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.NVarchar2)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.NVarchar2)).Value = sCodigoProvincia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ciudad", OracleDbType.NVarchar2)).Value = sCodigoCiudad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Parroquia", OracleDbType.NVarchar2)).Value = sCodigoParroquia;
            myCMD.Parameters.Add("C_SIFV_PARROQUIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosComunidades(string sCodigoPais, string sCodigoProvincia, string sCodigoCiudad, string sCodigoParroquia, string sCodigoComunidad, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_COMUNIDADES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.NVarchar2)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.NVarchar2)).Value = sCodigoProvincia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ciudad", OracleDbType.NVarchar2)).Value = sCodigoCiudad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Parroquia", OracleDbType.NVarchar2)).Value = sCodigoParroquia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_comunidad", OracleDbType.NVarchar2)).Value = sCodigoComunidad;
            myCMD.Parameters.Add("C_SIFV_COMUNIDADES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarDatosPaises(string sCodigoPais, string sDescripcion, string sEstado, string sAccion, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_INGRESO_SIFV_PAIS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.Decimal)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sMensaje = paramter.Value.ToString();
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosProvincias(string sCodigoPais, string sCodigoProvincia, string sDescripcion, string sAccion, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_INGRESO_SIFV_PROVINCIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.Decimal)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.Decimal)).Value = sCodigoProvincia;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sMensaje = paramter.Value.ToString();
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosCiudades(string sCodigoPais, string sCodigoProvincia, string sCodigoCiudad, string sDescripcion, string sAccion, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_INGRESO_SIFV_CIUDADES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.Decimal)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.Decimal)).Value = sCodigoProvincia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ciudad", OracleDbType.Decimal)).Value = sCodigoCiudad;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sMensaje = paramter.Value.ToString();
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosParroquia(string sCodigoPais, string sCodigoProvincia, string sCodigoCiudad, string sCodigoParroquia, string sDescripcion, string sAccion, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_INGRESO_SIFV_PARROQUIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.Decimal)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.Decimal)).Value = sCodigoProvincia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ciudad", OracleDbType.Decimal)).Value = sCodigoCiudad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Parroquia", OracleDbType.Decimal)).Value = sCodigoParroquia;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sMensaje = paramter.Value.ToString();
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosComunidad(string sCodigoPais, string sCodigoProvincia, string sCodigoCiudad, string sCodigoParroquia, string sCodigoComunidad, string sDescripcion, string sAccion, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_INGRESO_SIFV_COMUNIDADES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.Decimal)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.Decimal)).Value = sCodigoProvincia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ciudad", OracleDbType.Decimal)).Value = sCodigoCiudad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Parroquia", OracleDbType.Decimal)).Value = sCodigoParroquia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Comunidad", OracleDbType.Decimal)).Value = sCodigoComunidad;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sMensaje = paramter.Value.ToString();
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public DataSet CargarDatosEmpresas(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_EMPRESAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_SIFV_EMPRESAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosSucursales(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_SUCURSAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            myCMD.Parameters.Add("C_SIFV_SUCURSAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarDatosEmpresas(string sCodigoEmpresa, string sNombre, string sDireccion, string sTelefono, 
                                            string sGerente, string sRuc, string sCodPais,string sCodProv,string sCodCiud,
                                            string sNombre1, string sAccion, out string sCodDev,
                                            out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_INGRESO_SIFV_EMPRESAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter = myCMD.Parameters.Add("Pn_Codigo_Empresa", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombre", OracleDbType.NVarchar2)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("Pv_Direccion", OracleDbType.NVarchar2)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("Pv_Gerente", OracleDbType.NVarchar2)).Value = sGerente;
            myCMD.Parameters.Add(new OracleParameter("Pv_Ruc", OracleDbType.NVarchar2)).Value = sRuc;
            myCMD.Parameters.Add(new OracleParameter("Pn_Pais", OracleDbType.Decimal)).Value = sCodPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Provincia", OracleDbType.Decimal)).Value = sCodProv;
            myCMD.Parameters.Add(new OracleParameter("Pn_Ciudad", OracleDbType.Decimal)).Value = sCodCiud;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombre1", OracleDbType.NVarchar2)).Value = sNombre1;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sCodDev = paramter.Value.ToString();
            sMensaje = paramter1.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosSucursales(string sCodigoEmpresa, string sCodigoPais, string sCodigoProvincia, string sCodigoSucu,
                                            string sDescripcion, string sCodigoSuper, string sDireccion, string sTelefono,
                                            string sHorario,string sCiudad, string sZona, string sCodigoCiudad, string sAccion, 
                                            out string sCodDev, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_INGRESO_SIFV_SUCURSALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.Decimal)).Value = sCodigoPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_provincia", OracleDbType.Decimal)).Value = sCodigoProvincia;
            OracleParameter paramter = myCMD.Parameters.Add("Pn_Codigo_Sucursal", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigoSucu;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Super", OracleDbType.NVarchar2)).Value = sCodigoSuper;
            myCMD.Parameters.Add(new OracleParameter("Pv_Direccion", OracleDbType.NVarchar2)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("Pv_Horario", OracleDbType.NVarchar2)).Value = sHorario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Ciudad", OracleDbType.NVarchar2)).Value = sCiudad;
            myCMD.Parameters.Add(new OracleParameter("Pv_Zona", OracleDbType.NVarchar2)).Value = sZona;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ciudad", OracleDbType.Decimal)).Value = sCodigoCiudad;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sCodDev = paramter.Value.ToString();
            sMensaje = paramter1.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return r;
        }

        public DataSet CargarDatosEfectivizacion(string sCodigoEmpresa, string sCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_CAPTA_DIAS_EFECTIVIZA_CHEQ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_pech_codigo", OracleDbType.NVarchar2)).Value = sCodigo;
            myCMD.Parameters.Add("C_CAPTA_DIAS_EFECTIVIZA_CHEQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarDatosEfectivizacion(string sCodigo, string sNombre, string sDias, string sPeriocidad,
                                                string sCodigoEmpresa, string sAccion, out string sMensaje, 
                                                out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_INGRESO_DIAS_EFECTIVIZA_CHEQ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Pech_Codigo", OracleDbType.Decimal)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("Pn_Pech_Dias", OracleDbType.NVarchar2)).Value = sDias;
            myCMD.Parameters.Add(new OracleParameter("Pv_Periodicidad", OracleDbType.NVarchar2)).Value = sPeriocidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sMensaje = paramter1.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return r;
        }

    }
}
