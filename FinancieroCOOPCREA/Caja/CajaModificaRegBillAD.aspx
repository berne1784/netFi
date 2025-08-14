<%@ Page Language="C#" AutoEventWireup="true" Title="Regularización Billetes AD" MasterPageFile="~/principal.master" CodeFile="CajaModificaRegBillAD.aspx.cs" Inherits="Caja_CajaModificaRegBillAD" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function NewExpanseOkayi() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }

        function cargardatos() {
            __doPostBack("<%= Buttoni.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosListaGrid();
        }

        function saveScrollPostListaGrid() {
            try {
                document.getElementById("<%=scrollPosListaGrid.ClientID%>").value = document.getElementById("divListaGrid").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosListaGrid() {
            try {
                document.getElementById("divListaGrid").scrollTop = document.getElementById("<%=scrollPosListaGrid.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosListaGrid" name="scrollPosListaGrid" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Regularización Billetes AD" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Tipo Busqueda" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10">
                        <asp:RadioButtonList ID="rblTipoBusqueda" AutoPostBack="true" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged" CssClass="txt-small" runat="server">
                            <asp:ListItem Selected="True" Value="FE">Por Fechas</asp:ListItem>
                            <asp:ListItem Value="SO">Por Socio y Fechas</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>

                    <div id="divSocio" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <asp:Label ID="Label4" runat="server" Text="Socio:"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtCodigoSocio" runat="server" OnBlur="cargardatos()" CssClass="col-2"></asp:TextBox>
                        <asp:Button ID="btnBuscarSocio" runat="server" Text="..." OnClick="btnBuscarSocio_Click" />

                        <asp:TextBox ID="txtFiltro" CssClass="col-6" runat="server"></asp:TextBox>
                    </div>

                    <asp:Panel ID="pnlFechas" runat="server" CssClass="col-10 flex flex-wrap">
                        <div class="col-5">
                            <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                            <br />
                            <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" Enabled="false" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" Enabled="true" />
                        </div>
                        <div class="col-5">
                            <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                            <br />
                            <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" Enabled="false" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" Enabled="true" />
                        </div>
                    </asp:Panel>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="col-10" OnClick="btnBuscar_Click" />
                        </div>
                    </div>
                </div>
                <div class="col-7 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Listado" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divListaGrid" onscroll="saveScrollPostListaGrid();" class="col-10 tablaFija" style="overflow-y: scroll; height: 200px">
                        <asp:GridView ID="grdregBillAD" runat="server" AutoGenerateColumns="False" CssClass="table" Width="100%"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" OnRowCommand="grdregBillAD_RowCommand"
                            EmptyDataText="No existe resgistros.">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod.Reg.Billetes">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoRegBillGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_reg_bill_ad") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoDesFonGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_destino_fondos") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoSocioGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_persona_tit") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Socio">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreSocioGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo ID.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoIDGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"descripcion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Identificación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIdentificacionGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"numero_identificacion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Agencia Transacción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAgenciaTransaccionGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"agencia_transaccion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Origen Denominación">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrigenDenominacionGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"origen_denominacion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Destino Fondos">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDestinoFondosGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"destino_fondos_descripcion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="TOTAL TRANSACCIÓN">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalTransaccionGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"movi_total_transa") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Usuario Transa.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuarioTransaGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"nombre_usuario") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fecha Transaccion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaRegGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"fecha_transaccion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod.Movi." Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoMovimientoGRDAD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"codigo_movimiento") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                        <asp:Label ID="Label5" runat="server" Text="Información" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label24" runat="server" Text="Código registro"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodigoRegistroAD" runat="server" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label18" runat="server" Text="Identificación:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtIndetificacionAD" CssClass="col-2" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label20" runat="server" Text="Nombre:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombrePersonaRealizaTransa" Enabled="false" CssClass="col-4" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <asp:Panel ID="pnlRepreApo" CssClass="col-10" runat="server">
                        <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                            <asp:Label ID="Label22" runat="server" Text="Representante/Apoderado" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                        </div>

                        <div class="col-10" style="margin-top: 5px">
                            <asp:GridView ID="grdRepreApoderado" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                AutoGenerateColumns="False" EmptyDataText="No hay registros...">
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoPersonaApoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_persona_repres")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNombresApoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "nombre")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Indentificación">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIndentificacionApoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "numero_identificacion")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label19" runat="server" Text="Origen de la denominación:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtOrigenDenominacion" CssClass="col-4" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label23" runat="server" Text="Destino de los Fondos:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlDestinoFondos" CssClass="col-2" AutoPostBack="true" Enabled="false" runat="server"></asp:DropDownList>
                        </div>
                    </div>

                    <div id="divDescripDesFon" runat="server" class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcionOtros" Enabled="false" CssClass="col-4" MaxLength="20" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div id="div1" runat="server" class="col-10 flex flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>
            </div>

            <input id="Hiddeni" type="hidden" />
            <asp:Button ID="Buttoni" runat="server" Text="Button" OnClick="Buttoni_Click" Style="display: none" />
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
                <iframe id="Iframe2" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
