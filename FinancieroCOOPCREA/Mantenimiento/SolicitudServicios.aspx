<%@ Page Language="C#" Title="Solicitud Servicios Cooperativa" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SolicitudServicios.aspx.cs" Inherits="Mantenimiento_SolicitudServicios" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }


        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }

        function Cancelari() {
            document.getElementById('<%= txtCodigoSocio.ClientID %>').value = "";

        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosServicios();
            setScrollPosServiciosContratados();
            setScrollPosServiciosDetalle();
        }

        function saveScrollPosServicios() {
            try {
                document.getElementById("<%=scrollPosServicios.ClientID%>").value = document.getElementById("divServicios").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosServicios() {
            try {
                document.getElementById("divServicios").scrollTop = document.getElementById("<%=scrollPosServicios.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************************

        function saveScrollPosServiciosContratados() {
            try {
                document.getElementById("<%=scrollPosServiciosContratados.ClientID%>").value = document.getElementById("divServiciosContratados").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosServiciosContratados() {
            try {
                document.getElementById("divServiciosContratados").scrollTop = document.getElementById("<%=scrollPosServiciosContratados.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************************

        function saveScrollPosServiciosDetalle() {
            try {
                document.getElementById("<%=scrollPosServiciosDetalle.ClientID%>").value = document.getElementById("divServiciosDetalle").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosServiciosDetalle() {
            try {
                document.getElementById("divServiciosDetalle").scrollTop = document.getElementById("<%=scrollPosServiciosDetalle.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************************************
    </script>
    <input type="hidden" id="scrollPosServicios" name="scrollPosServicios" value="0" runat="server" />
    <input type="hidden" id="scrollPosServiciosContratados" name="scrollPosServiciosContratados" value="0" runat="server" />
    <input type="hidden" id="scrollPosServiciosDetalle" name="scrollPosServiciosDetalle" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label7" runat="server" Text="Solicitud de Servicios de la Cooperativa" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap caja flex flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                <div class="col-1">

                    <asp:Label ID="Label1" runat="server" Text="Socio : "></asp:Label>
                </div>

                <div class="col-3">
                    <div class="col-10">
                        <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-2" AutoPostBack="True" OnTextChanged="txtCodigoSocio_TextChanged"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="txtCodigoSocio_FilteredTextBoxExtender" FilterType="Numbers"
                            runat="server" TargetControlID="txtCodigoSocio">
                        </asp:FilteredTextBoxExtender>

                        <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-6"></asp:TextBox>
                        <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                        <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                            BackgroundCssClass="ModalPopupBG"
                            CancelControlID="btnCanceli" OkControlID="btnOkayi"
                            PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                            TargetControlID="btnBuscaSocio">
                        </asp:ModalPopupExtender>

                        <div class="popup_Buttons" style="display: none">
                            <input id="btnOkay_1" value="Done" type="button" />
                            <input id="btnCancel_1" value="Cancel" type="button" />
                            <input id="btnCanceli" value="Cancel" type="button" />
                            <input id="btnOkayi" value="Cancel" type="button" />
                        </div>

                        <div id="Div1" style="display: none;">

                            <iframe id="Iframe4"
                                frameborder="0"
                                src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>

                        </div>
                        <input id="Hiddeni" type="hidden" />
                        <input id="Nombre" type="hidden" />
                    </div>
                </div>

                <div class="col-4 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center caja">

                    <div class="col-10 flex flex-wrap">
                        <div class="col-10 flex flex-wrap flex-just-s-between" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label15" Style="margin-left: 45px" runat="server" Text="Activar y Desactivar Usuarios" ForeColor="#000066"></asp:Label>
                            <asp:Label ID="Label16" Style="margin-right: 90px" runat="server" Text="Observaciones"></asp:Label>
                        </div>
                        <div class="col-3 caja">
                            <asp:DropDownList ID="ddlBloqueo" CssClass="col-9" runat="server">
                                <asp:ListItem Selected="True" Value="B">Bloquear</asp:ListItem>
                                <asp:ListItem Value="N">Habilitar</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnDesactivarUsuario" CssClass="col-10" runat="server" Text="Aceptar" OnClick="btnDesactivarUsuario_Click" />
                        </div>

                        <div class="col-5 caja" style="margin-top: 5px">
                            <asp:TextBox ID="txtObservacionesActCta" runat="server" CssClass="col-10"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10 caja" id="divBloqueDebloqueo" runat="server">
                            <div class="col-10 flex flex-just-center">
                                <asp:Label ID="lblEstadoUsuario" runat="server" CssClass="txt-align-center" Font-Bold="true"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-2 caja">
                    <asp:Button ID="cmdImpContrato" runat="server" Enabled="true" OnClick="cmdImpContrato_Click" Text="Contrato PDF" CssClass="col-10" />
                </div>


            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label9" runat="server" Text="Servicios" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div id="divServicios" onscroll="saveScrollPosServicios();" class="tablaFija" style="height: 540px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                        <asp:GridView ID="grdServicios" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                            AutoGenerateColumns="False" OnSelectedIndexChanged="grdServicios_SelectedIndexChanged" Width="100%" EmptyDataText="No hay Datos...">
                            <Columns>
                                <asp:TemplateField HeaderText="Código">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoServicioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SERVICIO")%> '></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Width="50px" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblServiDescripGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <div class="col-7 caja">

                    <div class="col-10 flex flex-wrap">
                        <div class="col-1">
                            <asp:Label ID="lblECod" runat="server" Text="Codigo"></asp:Label>
                            <br />
                            <asp:Label ID="lblCodServico" runat="server"></asp:Label>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="lblEdes" runat="server" Text="Descripción"></asp:Label>
                            <br />
                            <asp:Label ID="lblDescripSer" runat="server"></asp:Label>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label2" runat="server" Text="Fecha Ini."></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaIni" runat="server" CssClass="col-9" AutoPostBack="True" OnTextChanged="txtFechaIni_TextChanged"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label3" runat="server" Text="Fecha Fin"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaFin" runat="server" CssClass="col-9" AutoPostBack="True" OnTextChanged="txtFechaFin_TextChanged"></asp:TextBox>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label5" runat="server" Text="Cupo Maximo"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCupoMaximo" runat="server" CssClass="col-9"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCupoMaximo_FilteredTextBoxExtender" FilterType="Numbers"
                                runat="server" TargetControlID="txtCupoMaximo">
                            </asp:FilteredTextBoxExtender>
                        </div>

                        <div class="col-1">
                            <asp:Label ID="Label4" runat="server" Text="Estado"></asp:Label>
                            <br />
                            <asp:DropDownList ID="ddlEstado" CssClass="col-9" runat="server" AutoPostBack="True">
                                <asp:ListItem Value="A">ACTIVO</asp:ListItem>
                                <asp:ListItem Value="I">INACTIVO</asp:ListItem>
                                <asp:ListItem Value="E">ELIMINADO</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="btnNuevo" runat="server" OnClick="btnNuevo_Click" Text="Nuevo" CssClass="col-10" />
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="btnGrabar" runat="server" OnClick="btnGrabar_Click" Text="Grabar" CssClass="col-10" />
                        </div>

                        <div class="col-1 caja">
                            <asp:Button ID="btnEliminarSer" runat="server" Enabled="False" OnClick="btnEliminarSer_Click" Text="Eliminar" CssClass="col-10" />
                        </div>

                        <div class="col-1">
                            <asp:Label ID="lblCedulaSocio" runat="server" Style="display: none;"></asp:Label>
                            <br />
                            <asp:Label ID="lblemailSocio" runat="server" Style="display: none;"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <asp:Panel ID="Panel1" runat="server">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                <asp:Label ID="Label13" runat="server" Text="Servicios Contratados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div id="divServiciosContratados" onscroll="saveScrollPosServiciosContratados();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdServiciosContratados" runat="server" CssClass="table" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                    Width="100%" AutoGenerateColumns="False" OnSelectedIndexChanged="grdServiciosContratados_SelectedIndexChanged" EmptyDataText="No Hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOCIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Código Servicio">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodServicioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SERVICIO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Ini">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaIniGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHAINI")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Fin">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaFinGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHAFIN")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cupo Máximo" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCupoMaximoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUPO_MAXIMO")%> '></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="100px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Usu. Asig.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUsuarioAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO_ASIGNA")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Sucursal Asig.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSucursalAsigGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SUCURSAL_ASIGNA")%> '></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--<asp:TemplateField Visible="false" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblNroCtaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> ' Style="display: none;"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" ItemStyle-Width="100px" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </div>

                    <div class="col-10" style="margin-top: 30px;">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-1">

                                <asp:Label ID="Label6" runat="server" Text="Cod. Servicio"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodSerDet" runat="server" ReadOnly="True" Width="50px"></asp:TextBox>
                            </div>
                            <div class="col-3">

                                <asp:Label ID="Label8" runat="server" Text="Cod. Producto"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodProductoDet" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                                <asp:DropDownList ID="ddlProducto" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlProducto_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-1">
                                <asp:Label ID="Label10" runat="server" Text="Num. Cuenta"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtNumCuentaDet" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-1">

                                <asp:Label ID="Label11" runat="server" Text="Cupo Máximo"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCupoMaxDet" CssClass="col-9" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCupoMaxDet_FilteredTextBoxExtender1" FilterType="Numbers"
                                    runat="server" TargetControlID="txtCupoMaxDet">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-1">

                                <asp:Label ID="Label12" runat="server" Text="Fecha Actua."></asp:Label>
                                <br />
                                <asp:TextBox ID="txtFecActDet" CssClass="col-10" runat="server" ReadOnly="True"></asp:TextBox>
                            </div>

                            <div class="col-1 caja">
                                <asp:Button ID="btnNuevoDet" runat="server" OnClick="btnNuevoDet_Click" Text="Nuevo" CssClass="col-10" />
                            </div>
                            <div class="col-1 caja">
                                <asp:Button ID="btnGrabarDet" runat="server" OnClick="btnGrabarDet_Click" Text="Grabar" CssClass="col-10" />
                            </div>
                            <div class="col-1 caja">
                                <asp:Button ID="btnEliminarSerDet" runat="server" Text="Eliminar" OnClick="btnEliminarSerDet_Click" CssClass="col-10" />
                            </div>
                        </div>

                        <asp:Panel ID="Panel2" runat="server" CssClass="col-10">
                            <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                                <asp:Label ID="Label14" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            </div>
                            <div id="divServiciosDetalle" onscroll="saveScrollPosServiciosDetalle();" class="tablaFija" style="height: 200px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                                <asp:GridView ID="grdDetalleServicios" runat="server" CssClass="table" AutoGenerateColumns="False" Width="100%"
                                    HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" OnSelectedIndexChanged="grdDetalleServicios_SelectedIndexChanged" EmptyDataText="No Hay Datos...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod. Serv." ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblServGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SERVICIO")%> '></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="50px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod. Producto" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodProdDetalleGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="100px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Descripción" ItemStyle-Width="300px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripDetalleGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="300px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Num. Cuenta" ItemStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCuenNumCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="90px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cupo Máximo" ItemStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCupoMaxGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUPO_MAXIMO")%> '></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="90px" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha Actualiza" ItemStyle-Width="90px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFecActuGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FECHA_ACTUALIZA")%> '></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="90px" />
                                        </asp:TemplateField>
                                        <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True" ItemStyle-Width="100px" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <div style="display: none">
                <asp:Label ID="lblCodServicioContra" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccionDet" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCuenNumeroCta" runat="server" Visible="False"></asp:Label>
                <asp:TextBox ID="txtIdSocio" runat="server" CssClass="col-6"></asp:TextBox>
                <asp:TextBox ID="txtCabeceraDetalle" runat="server" CssClass="col-6"></asp:TextBox>
                <asp:TextBox ID="txtMontoAnteriorCab" runat="server" CssClass="col-6"></asp:TextBox>
                <asp:TextBox ID="txtMontoAnteriorDet" runat="server" CssClass="col-6"></asp:TextBox>
                <asp:TextBox ID="txtConfNuevo" runat="server" CssClass="col-6"></asp:TextBox>
            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none; height: 26px" OnClick="Button1_Click" />
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="cmdImpContrato" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
