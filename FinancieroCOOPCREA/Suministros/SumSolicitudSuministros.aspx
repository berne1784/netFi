<%@ Page Language="C#" AutoEventWireup="true" Title="Solicitud de Suministros" MasterPageFile="~/principal.master" CodeFile="SumSolicitudSuministros.aspx.cs" Inherits="Suministros_SumSolicitudSuministros" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoProducto.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            NombreProducto();
        }

        function NombreProducto() {
            var txt1 = document.getElementById('<%=txtCodigoProducto.ClientID%>').value;
            if (txt1.length != 0) {
                __doPostBack("<%= btnBuscaNombreProducto.UniqueID %>", "");
            }
        }

        function NewExpanseOkayS() {
            document.getElementById('<%=txtNumeroSolicitud.ClientID %>').value = window.parent.document.getElementById('HiddenS').value;
            __doPostBack("<%= txtNumeroSolicitud.UniqueID %>", "");
        }

        function cancelB() {
            window.parent.document.getElementById('btnCancelpnlBuscar').click();
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Solicitud de Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Datos de la Solicitud" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Solicitud Nro.:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="lblNumeroSolicitud" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:TextBox ID="txtNumeroSolicitud" AutoPostBack="true" OnTextChanged="txtNumeroSolicitud_TextChanged" runat="server" Style="display: none"></asp:TextBox>
                            <input id="HiddenS" type="hidden" />
                        </div>
                        <div class="col-2">
                            <asp:Label ID="Label11" runat="server" Text="Estado"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Solicitante:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoUsuarioSolicitante" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:Label ID="lblNombreSolicitante" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class=" col-2">
                            <asp:Label ID="Label16" runat="server" Text="Tipo Solicitud:"></asp:Label>
                        </div>
                        <div class=" col-8">
                            <asp:DropDownList ID="ddlTipoSolicitud" CssClass="col-5" runat="server">
                                <asp:ListItem Selected="True" Value="D">Para Despacho</asp:ListItem>
                                <asp:ListItem Value="C">Compra</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Fecha:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtFecha" runat="server" CssClass="col-3" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="txtFecha" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFecha_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFecha" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Prioridad:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlPrioridad" CssClass="col-3" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label12" runat="server" Text="Proceso a quien solicita:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoDepartamento" CssClass="col-2" runat="server"></asp:TextBox>
                            <asp:DropDownList ID="ddlDepartamentos" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartamentos_SelectedIndexChanged" CssClass="col-3" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label14" runat="server" Text="Destino:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoDestino" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlDestino" runat="server" CssClass="col-3" AutoPostBack="true" OnSelectedIndexChanged="ddlDestino_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label15" runat="server" Text="SubDestino:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSubDestino" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlSubDestino" runat="server" CssClass="col-3" AutoPostBack="true" OnSelectedIndexChanged="ddlSubDestino_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtObservaciones" TextMode="MultiLine" CssClass="col-9" Height="50px" runat="server"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label10" runat="server" Text="Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap" style="margin-top: 5px">
                        <div class="col-6">
                            <asp:Label ID="Label8" runat="server" Text="Suministro"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCodigoProducto" CssClass="col-3" OnBlur="NombreProducto();" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBuscaProducto" runat="server" Text="..." OnClick="btnBuscaProducto_Click" />
                            <asp:Button ID="btnBuscaNombreProducto" runat="server" Text="Button" Style="display: none" OnClick="btnBuscaNombreProducto_Click" />
                            <asp:Label ID="lblNombreProducto" runat="server"></asp:Label>
                            <input id="Hiddeni" type="hidden" />
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Cantidad"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtCantidad" CssClass="col-9 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCantidad"
                                FilterType="Custom, Numbers" runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtCantidad">
                            </asp:FilteredTextBoxExtender>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" CssClass="col-10" />
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblCodigoProductoAUX" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divSuministros" onscroll="saveScrollPosSuministros();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdSuministros" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No se he encontrado ningun registro..." runat="server" OnRowCommand="grdSuministros_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSuministroGRDSUM" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionSuministroGRDSUM" Text='<%# Bind ("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadGRDSUM" Text='<%# Bind ("CANTIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" ControlStyle-ForeColor="#800000" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblNewDetalle" runat="server"></asp:Label>
                        <asp:Label ID="lblNumeroGRID" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton1" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelS" Drag="true"
                OkControlID="btnOkayS" PopupControlID="pnlBuscarSoli"
                TargetControlID="LinkButton1">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayS" value="Done" type="button" />
                <input id="btnCancelS" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarSoli" style="display: none;">
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <asp:LinkButton ID="LinkButton4" Style="display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender3" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar" CancelControlID="btnCancelpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server" CssClass="modal">
                <div id="Div1" style="" class="modal-container col-8">
                    <div class="modal-header" id="Div3">
                        <div class="TitlebarLeft">
                            <h2>Busqueda de Suministros</h2>
                        </div>
                        <div class="TitlebarRight" onclick="cancelB();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>
                    <div class="modal-content">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label13" runat="server" Text="Tipo de Busqueda"></asp:Label>
                                <br />
                                <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                    <asp:ListItem Selected="True" Value="DES">Por Descripción</asp:ListItem>
                                    <asp:ListItem Value="COD">Por Código</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="lblEtiquetaCodDescrip" runat="server"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodigoDescripcion" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnBuscaProductos" runat="server" Text="Buscar" OnClick="btnBuscaProductos_Click" CssClass="col-10" />
                            </div>
                            <div class="col-2 caja">
                                <asp:Button ID="btnCargarProductos" runat="server" Text="Cargar" CssClass="col-10" OnClick="btnCargarProductos_Click" />
                            </div>
                        </div>
                        <div class="col-10 flex flex-just-center" style="margin-top:5px">
                            <asp:Label ID="lblMensajeBuscaProductos" runat="server"></asp:Label>
                        </div>
                        <div id="divBuscaProducto" onscroll="saveScrollPosBuscaProducto();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdProductos" AutoGenerateColumns="false" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%"
                                EmptyDataText="No se he encontrado ningun registro..." runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoSuministroGRDSUM" Text='<%# Bind ("PROD_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionSuministroGRDSUM" Text='<%# Bind ("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoCuentaGRDSUM" Text='<%# Bind ("CUE_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descrip.Cuenta">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionCuentaGRDSUM" Text='<%# Bind ("CUE_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Afec.Inv." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAfectaInventarioGRDSUM" Text='<%# Bind ("PROD_AFECTA_INVENTARIO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Stock">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStockGRDSUM" Text='<%# Bind ("ingresos") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCantidadSolicitadaGRDSUM" Text="0" CssClass="col-4 txt-align-right" runat="server"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtCantidadSolicitadaGRDSUM"
                                                FilterType="Custom, Numbers" runat="server">
                                            </asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div style="display: none">
                            <asp:Button ID="btnSalirIngreClave" runat="server" Text="Salir" CssClass="botonesFormularios" Height="35px" Width="100px" />
                            <input id="btnOkpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                            <input id="btnCancelpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width: 100px; height: 35px; display: none" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

