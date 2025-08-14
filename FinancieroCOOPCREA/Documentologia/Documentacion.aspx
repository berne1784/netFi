<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="Documentacion.aspx.cs" Inherits="Mantenimiento_Documentacion" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCodDOCUFIN').value = codigo;
            window.parent.document.getElementById('btnOkayDOCUFIN').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancelDOCUFIN').click();
        }

        function cancel1() {
            __doPostBack("<%= btnSaliIngreImagen.UniqueID %>", "");
            document.getElementById('btnCancelLC').click();
        }


        function previewFile() {

            var preview = document.querySelector('#<%=Image1.ClientID %>');
            var file = document.querySelector('#<%=FileUpload1.ClientID %>').files[0];
            var reader = new FileReader();

            reader.onloadend = function () {
                preview.src = reader.result;
            }

            if (file) {
                reader.readAsDataURL(file);
            } else {
                preview.src = "";
            }
        }

        $(document).ready(function () {
            tablaFija();
        });

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }
    </script>

    <link href="../Styles/vima.css" rel="stylesheet" />
    <link href="../Styles/superb.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
            setScrollPosPrin();
        }

        function saveScrollPosPrin() {
            try {
                document.getElementById("<%=scrollPosPrin.ClientID%>").value = document.getElementById("divScrollPrin").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosPrin() {
            try {
                document.getElementById("divScrollPrin").scrollTop =
                   document.getElementById("<%=scrollPosPrin.ClientID%>").value;
            }
            catch (ex1) { };
        }


        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop =
                   document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosPrin" name="scrollPosPrin" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-10">
                <table style="width: 100%">
                    <tr>
                        <td>
                            <div class="modal-header">
                                <div>
                                    DIGITALIZACIÓN
                                <asp:Label ID="Label7" Style="margin-left: 50px" ForeColor="#000066" Font-Bold="true" runat="server" Text="Socio: "></asp:Label>
                                    <asp:Label ID="lblCedulaSocio" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                                    <asp:Label ID="lblNombreSocio" Style="margin-left: 10px" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>

                                    <asp:Label ID="lblEtiNomConyuge" runat="server" ForeColor="#000066" Font-Bold="true" Style="margin-left: 20px" Text="Conyuge: "></asp:Label>
                                    <asp:Label ID="lblCedulaConySocio" ForeColor="#000066" Font-Bold="true" Style="margin-left: 10px" runat="server"></asp:Label>
                                    <asp:Label ID="lblNombreConySocio" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                                </div>
                                <div class="TitlebarRight" onclick="cancel();">
                                    <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>

                <div class="modal-content">
                    <div class="col-10 flex flex-wrap">
                        <div class="col-5 caja" id="TabPrincipal" runat="server">
                            <div class="col-10 flex flex-wrap">
                                <div>
                                    <asp:Label ID="Label8" runat="server" Text="Digitalización"></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlConSinDocumentos" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlConSinDocumentos_SelectedIndexChanged">
                                        <asp:ListItem Value="T">TODOS</asp:ListItem>
                                        <asp:ListItem Value="C">DIGITALIZADOS</asp:ListItem>
                                        <asp:ListItem Value="SC">NO DIGITALIZADOS</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <asp:Label ID="Label6" runat="server" Style="margin-left: 30px" Text="Filtrar por Grupo: "></asp:Label>
                                    <br />
                                    <asp:DropDownList ID="ddlBusGrupo" Width="190px" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlBusGrupo_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-10">
                                <div id="divScrollPrin" class="tablaFija" onscroll="saveScrollPosPrin();" style="height: 300px; overflow-x: hidden; overflow-y: auto; font-size: 13px;">
                                    <asp:GridView ID="grdDocumentos" Width="100%" runat="server" Font-Size="11px" AutoGenerateColumns="False"
                                        CssClass="table" OnRowCommand="grdDocumentos_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" EmptyDataText="No hay registros.." AllowSorting="True" OnRowDataBound="grdDocumentos_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="CHK" HeaderStyle-Width="20px">
                                                <ItemTemplate>
                                                    <asp:Image ID="ImgGRD" Width="20px" runat="server" ImageUrl="~/icon/visto.png" Visible='<%# DataBinder.Eval(Container.DataItem, "EXISTE_CARGA").ToString() != "0"   ? true : false %> ' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ORD." Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblOrdenGRDDOC" Text='<%# Eval("ORDEN") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Opción" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblCodOpcionGRDDOC" Text='<%# Eval("PROCESO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.SubOpción" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblCodSubOpcionGRDDOC" Text='<%# Eval("SUB_PROCESO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Grupo" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblCodGrupoGRDDOC" Text='<%# Eval("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción Grupo">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblDescripcionGRDDOC" Text='<%# Eval("DESCRIPCION_GRUPO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Des.SubGrupo">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblDescripcionSubGrupoGRDDOC" Text='<%# Eval("DESCRIPCION_SUBPROCESO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod.Documento" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblCodigoDocumentoGRDDOC" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción Docu.">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblDescripcionDocumentoGRDDOC" Text='<%# Eval("DESCRIPCION_DOCUMENTO") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Días Validez" ItemStyle-HorizontalAlign="Right">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblDiasValidezGRDDOC" Text='<%# Eval("DIAS_VALIDEZ_DOCU") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Codigo ALterno" ItemStyle-HorizontalAlign="Right" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label Style="font-size: 13px;" ID="lblCodigoAdicionalGRDDOC" Text='<%# Eval("CODIGO_ADICIONAL") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="Ver_Documento" Text="Lst.Docu." ControlStyle-CssClass="font-size: 13px;">
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>

                                            <asp:ButtonField CommandName="Carga_Documento" ButtonType="Link" Text="Cargar Docu." ControlStyle-CssClass="font-size: 13px;">
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Selec." ControlStyle-CssClass="font-size: 13px;">
                                                <ItemStyle ForeColor="#000066" />
                                            </asp:ButtonField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="col-10" style="margin-top: 20px">
                                <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="2" Height="265px"
                                    Width="100%" CssClass="tabs flex flex-wrap col-10">
                                    <asp:TabPanel ID="TabDocumentos" runat="server" HeaderText="Documentos">
                                        <ContentTemplate>
                                            <div style="width: 600px; height: 250px; overflow: scroll" class="tablaFija">
                                                <asp:GridView ID="grdImagenesDocu" Font-Size="11px" CssClass="table" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdImagenesDocu_RowComand" EmptyDataText="No existen registros para le tipo de documento seleccionado... " OnRowDataBound="grdImagenesDocu_RowDataBound">
                                                    <Columns>

                                                        <asp:TemplateField HeaderText="# Operación" Visible="True">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblNumeroOperacionGRDDOCIMG" Text='<%# Eval("NUMERO_OPERACION") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod.Adi.">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblCodigoAdicionalGRDDOCIMG" Text='<%# Eval("CODIGO_ADICIONAL") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="#">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblNumeroImagenGRDDOCIMG" Text='<%# Eval("NUMERO_IMAGEN") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod.Opción" Visible="False">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblCodOpcionGRDDOCIMG" Text='<%# Eval("CODIGO_OPCION") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod.SubOpción" Visible="False">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblCodSubOpcionGRDDOCIMG" Text='<%# Eval("CODIGO_SUBOPCION") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod.Grupo" Visible="False">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblCodGrupoGRDDOCIMG" Text='<%# Eval("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod.Doc" Visible="False">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblCodDocumentoGRDDOCIMG" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Cod.Socio" Visible="False">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblCodSocioGRDDOCIMG" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tipo" Visible="False">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblTipoArchivoGRDDOCIMG" Text='<%# Eval("TIPO_ARCHIVO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Nombre Archivo">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblNombreArchivoGRDDOCIMG" Text='<%# Eval("NOMBRE_ARCHIVO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha Carga">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblFechaCargaGRDDOCIMG" Text='<%# Eval("FECHA_CARGA") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Fecha Vigencia">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblFechaVigenciaGRDDOCIMG" Text='<%# Convert.ToDateTime(Eval("FECHA_VIGENCIA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <%--FLUJO TARJETAS--%>
                                                        <asp:TemplateField HeaderText="">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblCodigoUsuarioGRDDOCIMG" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Usuario">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblNombreUsuarioGRDDOCIMG" runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>
                                                        <%--FIN FLUJO TARJETAS--%>

                                                        <asp:TemplateField HeaderText="Observaciones">
                                                            <ItemTemplate>
                                                                <asp:Label Style="font-size: 13px;" ID="lblObservacionesGRDDOCIMG" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                        </asp:TemplateField>

                                                        <asp:ButtonField CommandName="Ver_Documento" Text="Ver Imagen">
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                            <ItemStyle ForeColor="#000066" />
                                                        </asp:ButtonField>

                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                                            <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                                                            <ItemStyle ForeColor="#CC0000" />
                                                        </asp:ButtonField>

                                                    </Columns>
                                                    <HeaderStyle CssClass="table-header tableHeader" />
                                                </asp:GridView>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="Busqueda Documentos">
                                        <ContentTemplate>
                                            <div class="col-10 flex flex-wrap">
                                                <div>
                                                    <asp:DropDownList ID="ddlProcesoCodOpcion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlProcesoCodOpcion_SelectedIndexChanged" Width="100px"></asp:DropDownList>
                                                </div>
                                                <div>
                                                    <asp:DropDownList ID="ddlSubProCodigoSubOpcion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSubProCodigoSubOpcion_SelectedIndexChanged" Width="100px"></asp:DropDownList>
                                                </div>
                                                <div>
                                                    <asp:DropDownList ID="ddlGrupo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlGrupo_SelectedIndexChanged" Width="100px"></asp:DropDownList>
                                                </div>
                                                <div>
                                                    <asp:DropDownList ID="ddlDocumento" runat="server" AutoPostBack="True" Width="100px" OnSelectedIndexChanged="ddlDocumento_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                                <div>
                                                    <asp:Button ID="btnBusDocuSocios" runat="server" Text="Buscar" OnClientClick="this.disabled = true ; this.value='Cargando...';" UseSubmitBehavior="False" CssClass="bg-high-blue" OnClick="btnBusDocuSocios_Click" Width="90px" />
                                                </div>
                                            </div>

                                            <div class="col-10">
                                                <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="width: 600px; height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                                    <asp:GridView ID="grdDocumentosSocio" runat="server" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue" CssClass="table" Width="100%" AutoGenerateColumns="False" OnRowCommand="grdDocumentosSocio_RowCommand" EmptyDataText="No existen documentos...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="ORD.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblOrdenGRDDOCSOCIO" Text='<%# Eval("ORDEN") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.Proceso" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodProcesoGRDDOCSOCIO" Text='<%# Eval("PROCESO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Des.Proceso">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblProcesoGRDDOCSOCIO" Text='<%# Eval("DESCRIPCION_PROCESO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Código SubProceso" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoSubprocesoGRDDOCSOCIO" Text='<%# Eval("SUB_PROCESO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Des.Sub.Proceso">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSubprocesoGRDDOCSOCIO" Text='<%# Eval("DESCRIPCION_SUBPROCESO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.<br>Grupo" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGrupoGRDDOCSOCIO" Text='<%# Eval("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Grupo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblGrupoGRDDOCSOCIO" Text='<%# Eval("GRUPO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.<br>Doc." Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoDocumentoGRDDOCSOCIO" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Docu.">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDocumentoGRDDOCSOCIO" Text='<%# Eval("DOCUMENTO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.Socio" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoSocioGRDDOCSOCIO" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="Ver_Documento" Text="Lst.Docu.">
                                                                <ItemStyle ForeColor="#000066" />
                                                            </asp:ButtonField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>

                                    <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="Lista Documentos">
                                        <ContentTemplate>
                                            <div class="col-10 flex">
                                                <div style="width: 600px; height: 250px; overflow: scroll" class="tablaFija">
                                                    <asp:GridView ID="grdDocumentosSocioIMG" Font-Size="11px" runat="server" AutoGenerateColumns="False" CssClass="table" 
                                                        OnRowCommand="grdDocumentosSocioIMG_RowCommand" EmptyDataText="No existen registros para le tipo de documento seleccionado... " OnRowDataBound="grdDocumentosSocioIMG_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="#">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNumeroImagenGRDDOCIMGSOC" Text='<%# Eval("NUMERO_IMAGEN") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.Opción" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodOpcionGRDDOCIMGSOC" Text='<%# Eval("CODIGO_OPCION") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.SubOpción">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodSubOpcionGRDDOCIMGSOC" Text='<%# Eval("CODIGO_SUBOPCION") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.Grupo" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodGrupoGRDDOCIMGSOC" Text='<%# Eval("CODIGO_GRUPO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.Doc" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodDocumentoGRDDOCIMGSOC" Text='<%# Eval("CODIGO_DOCUMENTO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.Socio" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodSocioGRDDOCIMGSOC" Text='<%# Eval("CODIGO_SOCIO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="# Operación">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNumeroOperacionGRDDOCIMGSOC" Text='<%# Eval("NUMERO_OPERACION") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Tipo" Visible="False">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTipoArchivoGRDDOCIMGSOC" Text='<%# Eval("TIPO_ARCHIVO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Cod.Usuario">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoUsuarioGRDDOCIMGSOC" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Nombre Archivo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNombreArchivoGRDDOCIMGSOC" Text='<%# Eval("NOMBRE_ARCHIVO") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Fecha Carga">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblFechaCargaGRDDOCIMGSOC" Text='<%# Eval("FECHA_CARGA") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Fecha Vigencia">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblFechaVigenciaGRDDOCIMGSOC" Text='<%# Convert.ToDateTime(Eval("FECHA_VIGENCIA")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Código Adicional">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoAdicionalGRDDOCIMGSOC" Text='<%# Eval("CODIGO_ADICIONAL") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObservacionesGRDDOCIMGSOC" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:ButtonField CommandName="Ver_Documento" Text="Ver Docu.">
                                                                <ItemStyle ForeColor="#000066" />
                                                            </asp:ButtonField>

                                                            <asp:ButtonField CommandName="copiar" Text="Copiar">
                                                                <ItemStyle ForeColor="#000066" />
                                                            </asp:ButtonField>

                                                        </Columns>
                                                        <HeaderStyle CssClass="table-header tableHeader color-white bg-high-blue" />
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:TabPanel>
                                </asp:TabContainer>
                            </div>
                        </div>
                        <div class="col-5 caja" id="div_IMG_PDF" runat="server">
                            <div class="col-10 flex flex-wrap flex-just-center flex-just-s-between">
                                <div class="txt-align-center">
                                    <asp:Label ID="Label1" runat="server" Font-Size="9pt" Text="Fecha de Carga"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblFechaCarga" runat="server" Font-Bold="False" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                                </div>
                                <div class="txt-align-center">
                                    <asp:Label ID="Label2" runat="server" Font-Size="9pt" Text="Fecha Vigencia"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblFechaVigencia" runat="server" Font-Bold="False" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                                </div>
                                <div class="txt-align-center">

                                    <asp:Label ID="Label3" runat="server" Font-Size="9pt" Text="Nombre del Documento"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblNombreDocumento" runat="server" Font-Bold="False" Font-Names="Adobe Fan Heiti Std B" Font-Size="9pt" ForeColor="#000066"></asp:Label>
                                </div>
                                <div class="txt-align-center">
                                    <asp:ImageButton ID="imgBtnFullScreem" ImageUrl="~/icon/Completa.png" runat="server" OnClick="imgBtnFullScreem_Click" Width="30px" ToolTip="Maximizar" />
                                    <asp:ImageButton ID="ImgBtnExitFullScreem" runat="server" ImageUrl="~/icon/Media.png" OnClick="ImgBtnExitFullScreem_Click" ToolTip="Minimizar" Width="30px" />
                                </div>
                            </div>

                            <div class="col-10">
                                <div style="height: 480px" id="td_ImgDoc" runat="server" class="col-10">
                                    <div style="background: url('../Images/bg-pdfarchive.png'); height: 480px; background-size: cover;" class="col-10">
                                        <iframe id="IframePDF" runat="server" style="height: 520px;" class="col-10"></iframe>

                                        <asp:Image ID="imgImagenes" runat="server" Height="520px" ToolTip="Imagen" CssClass="col-10" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-10" style="display: none">
                            <asp:Label ID="lblEliminaSN" runat="server" Visible="true"></asp:Label>
                            <asp:Label ID="lblCodigoOpcion" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoSubOpcion" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoSocio" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoGrupo" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoDocumento" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblDescripGrupo" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblDescripDocu" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblNumeroOperacion" runat="server" Visible="False"></asp:Label>

                            <asp:Label ID="lblCodigoOpcionDes" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoSubOpDes" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoGrupoDes" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoSocioDes" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoDocumentoDes" runat="server" Visible="false"></asp:Label>

                            <asp:Label ID="lblCodigoOpcionOri" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoSubOpOri" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoGrupoOri" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoDocOri" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoSocioOri" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblNumeroOperaOri" runat="server" Visible="false"></asp:Label>

                            <asp:Label ID="lblNumeroOperacionAUX" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblNumeroImagen" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblTipoArchivo" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoOpcionAUX" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblCodigoSubOpcionAUX" runat="server" Visible="false"></asp:Label>

                            <asp:Label ID="lblActivaInactiva" runat="server" Visible="false"></asp:Label>

                            <asp:Label ID="lblCodigoAlterno" runat="server" Visible="false"></asp:Label>

                            <asp:Label ID="lblCodigoAlternoInicial" runat="server" Visible="false"></asp:Label>


                            <asp:Label ID="lblNumeroRegDocuIni" runat="server" Text="0" Visible="false"></asp:Label>

                            <asp:Label ID="lblCodigoGrupoDoc" runat="server" Text="" Visible="false"></asp:Label>
                        </div>
                    </div>
                    <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
                    <asp:ModalPopupExtender ID="ModalPopupExtender5"
                        TargetControlID="LinkButton4"
                        BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancelLC"
                        PopupControlID="pnlCargaBusqueda"
                        runat="server">
                    </asp:ModalPopupExtender>

                    <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                        <div id="Div1" style="width: 400px; text-align: center" class="modal-container">
                            <div class="modal-header">
                                <h2>CARGA DE ARCHIVOS</h2>
                            </div>

                            <div style="text-align: center; width: 100%; color: white; font-size: 12px">
                            </div>

                            <div class="TitlebarRight" onclick="cancel1();">
                                <span class="modal-close fa fa-times-circle color-desire"></span>
                            </div>

                            <table width="100%">
                                <tr>
                                    <td align="center" colspan="2">
                                        <asp:Image ID="Image1" runat="server" Width="100px" Height="120px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:FileUpload ID="FileUpload1" onchange="previewFile(this)" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label4" runat="server" Text="Fecha Vigencia: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtFechaVigencia" runat="server" Width="70px"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="txtFechaVigencia" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFechaVigencia_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaVigencia" />

                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <asp:Label ID="Label5" runat="server" Text="Observaciones: "></asp:Label>

                                    </td>
                                    <td>

                                        <asp:TextBox ID="txtObservacionesDocumento" runat="server" Height="50px" TextMode="MultiLine" Width="200px"></asp:TextBox>

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <table width="100%">
                                            <tr>
                                                <td align="center">
                                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" Height="35px" Width="100px" />
                                                </td>
                                                <td colspan="3" align="center">
                                                    <asp:Button ID="btnSaliIngreImagen" runat="server" Text="Salir" CssClass="botonesFormularios" Height="35px" Width="100px" OnClick="btnSaliIngreImagen_Click" Style="display: none" />
                                                    <input id="btnOkpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                                                    <input id="btnCancelLC" value="Regresar" type="button" class="botonesFormularios" style="width: 100px; height: 30px; display: none" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:Label ID="lblMensajeError" runat="server" ForeColor="DarkRed" Font-Names="Adobe Fan Heiti Std B" Font-Size="12pt"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </asp:Panel>

                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGuardar" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
