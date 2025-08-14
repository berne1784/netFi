using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using System.Data;
using Oracle.DataAccess.Types;

namespace CapaDeDatosDocumentologia
{
    public class clsDocumentologia : clsConectar
    {
        public clsDocumentologia(objGeneral obj)
            : base(obj)
        { }

        //****10/01/2018
        //******Documentologia/TipoDocumentos.aspx
        public Boolean GuardarTipoDocumentos(string sAccion, string sCodigoEmpresa, string sCodigoUsuario, string sInputCodigoDocumento, string sDescripcion, string sDiasValidez,
                                             out string sOutputCodigoDocumento, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_DOCU_TIPOS_DOCUMENTOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigoDocu = myCMD.Parameters.Add("Pn_CodigoDocumento", OracleDbType.Decimal);
            paramterCodigoDocu.Direction = ParameterDirection.InputOutput;
            paramterCodigoDocu.Value = new OracleDecimal(Decimal.TryParse(sInputCodigoDocumento, out sDecimal) ? sDecimal : -1);

            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 500)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_DiasValidez", OracleDbType.Decimal)).Value = sDiasValidez;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sOutputCodigoDocumento = paramterCodigoDocu.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoDocu.Value.ToString();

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

        //****10/01/2018
        //******Documentologia/TipoDocumentos.aspx
        public DataSet BusquedaDocumentos(string sOpcion, string sCodigoDucumento, string sDescripcion, string sCodigoEmpresa,
                                          out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_CONS_TIPOS_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2, 20)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoDocumento", OracleDbType.Decimal)).Value = sCodigoDucumento;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //07/12/2017
        //******Documentologia/Documentacion.aspx
        public Boolean GuardarDocumentos(string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sCodigoDocumento,
                                         string sCodigoSocio, string sNumeroOperacion, byte[] sImagenDocumento, string sCodigoEmpresa,
                                         string sCodigoUsuario, string sNombreArchivo, string sAccion, string sFechaVigenia,
                                         string sObservaciones, string sCodigoAdicional, string sNumeroImagenIput, out string sNumeroImagenOut,
                                         out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_GRABAR_DOCUMENTOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subopcion", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento", OracleDbType.Decimal)).Value = sCodigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_operacion", OracleDbType.Decimal)).Value = sNumeroOperacion;//**mismo codigo del socio cuando es desde Información de Socio, cuando es desde Crédito tiene que ir el número de crédito. 
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob, ParameterDirection.Input)).Value = sImagenDocumento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_archivo", OracleDbType.NVarchar2, 500)).Value = sNombreArchivo;//***GRABAR ELIMINAR
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 10)).Value = sAccion;//***GRABAR ELIMINAR

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVigenia).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_adicional", OracleDbType.NVarchar2, 20)).Value = sCodigoAdicional;

            OracleParameter paramterNumeroIMG = myCMD.Parameters.Add("pn_numero_imagen", OracleDbType.Decimal, 200);
            paramterNumeroIMG.Direction = ParameterDirection.InputOutput;
            paramterNumeroIMG.Value = new OracleDecimal(Decimal.TryParse(sNumeroImagenIput, out sDecimal) ? sDecimal : -1);

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sNumeroImagenOut = paramterNumeroIMG.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroIMG.Value.ToString();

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

        //****25/01/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ConsultaDocumentos(string sCodigoSocio, string sNuemeroOperacion, string sCodigoAdicional, string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupoDoc,
                                          out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_CONSULTA_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_OPERACION", OracleDbType.Decimal)).Value = sNuemeroOperacion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ADICIONAL", OracleDbType.NVarchar2, 100)).Value = sCodigoAdicional;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_OPCION", OracleDbType.NVarchar2, 100)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SUBOPCION", OracleDbType.NVarchar2, 100)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_GRUPO_DOC", OracleDbType.NVarchar2, 100)).Value = sCodigoGrupoDoc;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //****26/01/2018
        //******Documentologia/Documentacion.aspx
        public DataSet VerDocumentos(string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sCodigoDocumento,
                                     string sCodigoSocio, string sNumeroOperacion, string sCodigoEmpresa,
                                     string sCodigoUsuario, string sNumeroImagen, string sCodigoAdicional, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_OBTENER_IMAGEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subopcion", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento", OracleDbType.Decimal)).Value = sCodigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_operacion", OracleDbType.Decimal)).Value = sNumeroOperacion;//**mismo codigo del socio cuando es en Informacion de socios
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_imagen", OracleDbType.Decimal)).Value = sNumeroImagen;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_adicional", OracleDbType.NVarchar2)).Value = sCodigoAdicional;

            myCMD.Parameters.Add("C_IMAGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //****29/01/2018
        public DataSet ConsultaDocumentologia(string sCodigoOpcion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_CONSULTA_DOCUMENTOLOGIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_OPCION", OracleDbType.NVarchar2, 20)).Value = sCodigoOpcion;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //****29/01/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ConsultaDocumentosSocios(string sCodigoSocio, string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo,
                                                string sCodigoDocumento, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_CONSULTA_DOCU_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_OPCION", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SUBOPCION", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_DOCUMENTO", OracleDbType.Decimal)).Value = sCodigoDocumento;

            myCMD.Parameters.Add("C_DOCU_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //****30/01/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ConsultaListaProcesos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_LISTA_PROCESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_PROCESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //****30/01/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ConsultaListaSubProcesos(string sCodigoEmpresa, string sCodigoOpcion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_LISTA_SUBPROCESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;

            myCMD.Parameters.Add("C_SUBPROCESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //****30/01/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ConsultaListaGrupos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_LISTA_GRUPOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_GRUPOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //****30/01/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ConsultaListaDocumentos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_LISTA_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //****30/01/2018
        //******Documentologia/IngresoDocumentos.aspx
        public DataSet ConsultaDocumentosIngreso(string sCodigoOpcion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_LISTA_DOCUMENTOS_INGRESO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_OPCION", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;

            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //**02/02/2018
        //******Documentologia/DocuOpcionesSistema.aspx
        public Boolean GuardaDocumentosOpcionesSistema(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoOpcion, string sCodigoSubOpcion,
                                                       string sDescripcionOpcion, string sDescripcionSubOpcion, string sAccion,
                                                       out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_DOCU_OPCIONES_SISTEMA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoOpcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoSubOpcion", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_DescripcionOpcion", OracleDbType.NVarchar2, 200)).Value = sDescripcionOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_DescripcionSubOpcion", OracleDbType.NVarchar2, 200)).Value = sDescripcionSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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

        //**02/02/2018
        //******Documentologia/DocuOpcionesSistema.aspx
        public DataSet BuscaDocumentosSistema(string sCodigoEmpresa, string sFiltro, string sTipoBusqueda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_DOCU_OPCIONES_SIS_BUSQ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;

            myCMD.Parameters.Add("C_DOCU_OPCIONES_SIS_BUSQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //**02/02/2018
        //******Documentologia/TipodGrupos.aspx
        public Boolean GuardaTipoGrupos(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoGrupo, string sDescripcion, string sOrden,
                                        string sAccion, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_DOCU_TIPOS_GRUPOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoGrupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_orden", OracleDbType.Decimal)).Value = sOrden;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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

        //**02/02/2018
        //******Documentologia/TiposGrupos.aspx
        public DataSet BuscaTiposGrupos(string sCodigoEmpresa, string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_DOCU_TIPOS_GRUPOS_BUSQ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_DOCU_TIPOS_GRUPOS_BUSQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //**02/02/2018
        //******Documentologia/DetalleDocumentos.aspx
        public Boolean GuardaDetalleDocumentos(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoOpcion, string sCodigoSubOpcion,
                                               string sCodigoGrupo, string sCodigoDocumento, string sOrden, string sAccion,
                                               out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_DOCU_DETALLE_DOCUMENTOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoOpcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoSubOpcion", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoGrupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoDocumento", OracleDbType.Decimal)).Value = sCodigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("Pn_orden", OracleDbType.Decimal)).Value = sOrden;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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

        //**02/02/2018
        //******Documentologia/DetalleDocumentos.aspx
        public DataSet BuscaDetalleDocumentos(string sCodigoEmpresa, string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_DOCU_DET_DOCUMENTOS_BUSQ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_DOCU_DET_DOCUMENTOS_BUSQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**02/02/2018
        //******Documentologia/TiposGrupos.aspx
        public DataSet ListaDocDocumentologia(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_LISTA_DOC_DOCUMENTOLOGIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_DOCU_OPCIONES_SISTEMA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TIPO_GRUPOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TIPO_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**02/02/2018
        //******Documentologia/Documentacion.aspx
        public Boolean CopiarDocumentacion(string sCodigoOpcionOrigen, string sCodigoSubOpcionOrigen, string sCodigoGrupoOrigen, string sCodigoDocumentoOrigen,
                                           string sNumeroOperacionOrigen, string sCodigoOpcionDestino, string sCodigoSubOpcionDestino, string sCodigoGrupoDestino,
                                           string sCodigoSocio, string sNumeroOperacionDestino, string sCodigoEmpresa, string sCodigoUsuario,
                                           string sNumeroImagen, string sCodigoDocumentoDestino, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_COPIAR_DOCUMENTO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion_ori", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcionOrigen;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subopcion_ori", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcionOrigen;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo_ori", OracleDbType.Decimal)).Value = sCodigoGrupoOrigen;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento_ori", OracleDbType.Decimal)).Value = sCodigoDocumentoOrigen;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_operacion_ori", OracleDbType.Decimal)).Value = sNumeroOperacionOrigen;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion_des", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcionDestino;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subopcion_des", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcionDestino;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo_des", OracleDbType.Decimal)).Value = sCodigoGrupoDestino;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_operacion_des", OracleDbType.Decimal)).Value = sNumeroOperacionDestino;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_imagen", OracleDbType.Decimal)).Value = sNumeroImagen;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento_des", OracleDbType.Decimal)).Value = sCodigoDocumentoDestino;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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

        //****07/03/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ListaDocumentos(string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sCodigoDocumento,
                                       string sCodigoSocio, string sNumeroOperacion, string sCodigoAdicional, string sCodigoEmpresa,
                                       out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_LISTA_IMAGENES_DOCU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subopcion", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento", OracleDbType.Decimal)).Value = sCodigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_operacion", OracleDbType.Decimal)).Value = sNumeroOperacion;//**mismo codigo del socio
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_adicional", OracleDbType.NVarchar2)).Value = sCodigoAdicional;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_IMAGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //****09/03/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ListaDocumentosOpciones(string sCodigoOpcion, string sCodigoSubOpcion, string sCodigoGrupo, string sCodigoDocumento,
                                       string sCodigoSocio, string sCodigoEmpresa,
                                       out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_DOCUMENTACION.P_BUSCA_IMAGEN_OPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subopcion", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento", OracleDbType.Decimal)).Value = sCodigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_IMAGEN_OPCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //****16/03/2018
        //******Documentologia/Documentacion.aspx
        public DataSet ListaGrupos(string sCodigoOpcion, string sCodigoSubOpcion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_CONS_GRUPOS_DOCU_OPCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_OPCION", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SUBOPCION", OracleDbType.NVarchar2, 200)).Value = sCodigoSubOpcion;

            myCMD.Parameters.Add("C_GRUPOS_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //****16/03/2018
        //******Documentologia/Documentacion.aspx
        public DataSet FiltroGrupos(string sCodigoSocio, string sNuemeroOperacion, string sCodigoOpcion, string sCodigoSubOpcion,
                                     string sCodigoGrupo, string sDocuCarga, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_DOCUMENTOS.P_FILTRA_GRUPOS_DOCU_OPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_OPERACION", OracleDbType.Decimal)).Value = sNuemeroOperacion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_OPCION", OracleDbType.NVarchar2, 100)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SUBOPCION", OracleDbType.NVarchar2, 100)).Value = sCodigoSubOpcion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("PV_DOCUMENTOS_CARGA", OracleDbType.NVarchar2, 200)).Value = sDocuCarga;

            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet getObtieneMaximoDocumentoModeloTC(string scodigogrupo, string sdocumento, string snumero_operacion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_TARJETAS_CREDITO_MODELO.p_obtiene_maxima_linea_pdf", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_grupo", OracleDbType.Decimal)).Value = scodigogrupo;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_documento", OracleDbType.Decimal)).Value = sdocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_operacion", OracleDbType.Decimal)).Value = snumero_operacion;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ObtenerPdfExiste(string scodigogrupo, string sdocumento, string snumero_operacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT
                                        count(*) existe
                                    FROM
                                        imagenes.docu_imagenes
                                    WHERE
                                            codigo_opcion = 'TAR_SOLI_TARJETA'
                                        AND codigo_subopcion = 'DOC_TAR_SOLI_TARJETA'
                                        AND codigo_grupo = 3
                                        AND codigo_documento = 5
                                        AND numero_operacion = :numero_solicitud";

            myCMD.CommandType = CommandType.Text;
            myCMD.Parameters.Add("numero_solicitud", snumero_operacion);

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }
    }
}
