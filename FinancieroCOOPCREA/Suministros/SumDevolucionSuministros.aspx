<%@ Page Language="C#" Title="Devolución de Suministros" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SumDevolucionSuministros.aspx.cs" Inherits="Suministros_SumDevolucionSuministros" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkayBR() {
            document.getElementById('<%=txtCodigoDevolucion.ClientID %>').value = window.parent.document.getElementById('HiddenBR').value;
            __doPostBack("<%= txtCodigoDevolucion.UniqueID %>", "");
        }

        function ValidarCantidadDev() {
            __doPostBack("<%= btnValidaCantidadDev.UniqueID %>", "");
        }

        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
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
            setScrollPosRecepciones();
            setScrollPosRecepcionesDet();
        }

        function saveScrollPosRecepciones() {
            try {
                document.getElementById("<%=scrollPosRecepciones.ClientID%>").value = document.getElementById("divRecepciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRecepciones() {
            try {
                document.getElementById("divRecepciones").scrollTop = document.getElementById("<%=scrollPosRecepciones.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //**********************

        //**********************
        function saveScrollPosRecepcionesDet() {
            try {
                document.getElementById("<%=scrollPosRecepcionesDet.ClientID%>").value = document.getElementById("divRecepcionesDet").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRecepcionesDet() {
            try {
                document.getElementById("divRecepcionesDet").scrollTop = document.getElementById("<%=scrollPosRecepcionesDet.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosRecepciones" name="scrollPosRecepciones" value="0" runat="server" />
    <input type="hidden" id="scrollPosRecepcionesDet" name="scrollPosRecepcionesDet" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Devolución de Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Devolución #:"></asp:Label>
                        </div>
                        <div class="col-3">
                            <asp:Label ID="lblCodigoDevlucion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                            <asp:TextBox ID="txtCodigoDevolucion" runat="server" Style="display: none" AutoPostBack="true" OnTextChanged="txtCodigoDevolucion_TextChanged"></asp:TextBox>
                            <input id="HiddenBR" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Estado:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblEstado" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Fecha:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtFecha" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Recepción #:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:Label ID="lblCodigoRecepcion" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-10">
                            <asp:Label ID="Label9" runat="server" Text="Observaciones"></asp:Label>
                            <asp:TextBox ID="txtObservaciones" runat="server" TextMode="MultiLine" Height="50px" CssClass="col-10"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Recepciones del Usuario" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div id="divBusqueda" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:Panel ID="pnlBusqueda" runat="server" CssClass="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label6" runat="server" Text="Tipo Busqueda" CssClass="col-10 flex flex-just-center"></asp:Label>

                                <div class="col-10 flex flex-just-center">
                                    <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" CssClass="txt-small" RepeatDirection="Vertical" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" runat="server">
                                        <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                                        <asp:ListItem Value="COD">Por Código</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <div class="col-2">
                                <asp:Label ID="Label10" runat="server" Text="Tipo Recepción"></asp:Label>
                                <br />
                                <asp:DropDownList ID="ddlTipoRecepcion" CssClass="col-9" runat="server">
                                    <asp:ListItem Selected="True" Value="U">Usuario</asp:ListItem>
                                    <asp:ListItem Value="S">Socio</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-4" id="divFechas" runat="server">
                                <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                                    <div class="col-5">
                                        <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6 txt-small" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                                    </div>
                                    <div class="col-5">
                                        <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                                        <br />
                                        <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6 txt-small" Font-Bold="False"></asp:TextBox>
                                        <asp:MaskedEditExtender
                                            ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                            OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                            InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                        <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                        <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                                    </div>
                                </asp:Panel>
                            </div>
                            <div class="col-1" id="divCodigoBusca" runat="server">
                                <asp:Label ID="Label7" runat="server" Text="Código"></asp:Label>
                                <br />
                                <asp:TextBox ID="txtCodigoBusqueda" CssClass="col-9" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-1 caja">
                                <asp:Button ID="btnBuscar" CssClass="col-10" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                            </div>
                        </asp:Panel>
                    </div>
                    <div class="col-10">
                        <div id="divRecepciones" onscroll="saveScrollPosRecepciones();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdListaRecepciones" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No se ha encontrado ninguna recepción...."
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" runat="server" OnRowCommand="grdListaRecepciones_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Recepción #">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoRecepcionGRD" Text='<%# Eval("SUM_CODIGO_RECEPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaRecepcionGRD" Text='<%# Convert.ToDateTime(Eval("FECHA_RECEPCION")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Observaciones">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObservacionesRecepcionGRD" Text='<%# Eval("OBSERVACIONES") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="col-10" style="margin-top: 5px">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label11" runat="server" Text="Detalle" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>
                        <div class="col-10 flex flex-just-end">
                            <div class="col-2">
                                <asp:CheckBox ID="chkDevolverTodo" Text="Devolver todo" AutoPostBack="true" OnCheckedChanged="chkDevolverTodo_CheckedChanged" CssClass="txt-small" TextAlign="Left" runat="server" />
                            </div>
                        </div>
                        <div id="divRecepcionesDet" onscroll="saveScrollPosRecepcionesDet();" class="tablaFija" style="height: 150px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdDetalleRecepciones" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No se ha encontrado ningun registro...."
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" runat="server" OnRowCommand="grdListaRecepciones_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoRecepcionGRD" Text='<%# Eval("PROD_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreProductoDETREGRD" Text='<%# Eval("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadDETREGRD" Text='<%# Eval("CANTIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad Dev.">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCantidadDevDETREGRD" Text="0" OnBlur="ValidarCantidadDev();" CssClass="col-4 txt-align-right" runat="server"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="txtCantidadDevDETREGRD_FilteredTextBoxExtender" runat="server" TargetControlID="txtCantidadDevDETREGRD" FilterType="Numbers">
                                            </asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                            <asp:GridView ID="grdDetalleDevolucion" AutoGenerateColumns="false" CssClass="table" EmptyDataText="No se ha encontrado ningun registro...."
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" Width="100%" runat="server" OnRowCommand="grdListaRecepciones_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoRecepcionGRD" Text='<%# Eval("PROD_CODIGO") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Producto">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombreProductoDETREGRD" Text='<%# Eval("PROD_DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cantidad">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCantidadDETREGRD" Text='<%# Eval("CANTIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblNumREGGRD" runat="server"></asp:Label>
                        <asp:Button ID="btnValidaCantidadDev" runat="server" Text="Button" OnClick="btnValidaCantidadDev_Click" Style="display: none" />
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
                        <asp:Button ID="btnBuscarDev" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscarDev_Click" />
                    </div>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton2" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelBR" Drag="true"
                OkControlID="btnOkayBR" PopupControlID="pnlBuscarRecepcion"
                TargetControlID="LinkButton2">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayBR" value="Done" type="button" />
                <input id="btnCancelBR" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscarRecepcion" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
