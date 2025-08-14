<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="ListadoCreditoSocio.aspx.cs" Inherits="Credito_ListadoCreditoSocio" Culture="es-ES" UICulture="auto"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(numcred, codgigoprod, codigosocio) {
            window.parent.document.getElementById('txtNumCreditoOculto').value = numcred;
            window.parent.document.getElementById('txtCodigoProdOculto').value = codgigoprod;
            window.parent.document.getElementById('txtCodigoSocioOculto').value = codigosocio;
            window.parent.document.getElementById('btnOkay3').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel3').click();
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = document.getElementById('Hidden1').value;
            __doPostBack("<%= txtNroSocio.UniqueID %>", "");
        }
    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal">
                <div class="modal-container">
                    <div class="modal-header">
                        <h2>BUSQUEDA DE CRÉDITOS</h2>
                        <div class="TitlebarRight" onclick="cancel();">
                            <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                        </div>
                    </div>

                    <div class="modal-content">
                        <div class="col-10" style="text-align: center">
                            <asp:Label ID="Label3" runat="server" Text="Tipo de Busqueda"></asp:Label>
                        </div>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <asp:RadioButtonList ID="rblTiposBusqueda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rblTiposBusqueda_SelectedIndexChanged" RepeatDirection="Horizontal" Width="700px">
                                        <asp:ListItem Value="E" Selected="True">Por Estados</asp:ListItem>
                                        <asp:ListItem Value="N">Por Número de Crédito</asp:ListItem>
                                        <asp:ListItem Value="S">Por Socio</asp:ListItem>
                                    </asp:RadioButtonList>

                                </td>
                                <td>
                                    <asp:CheckBox ID="chkSucursales" runat="server" Text="Todas las Sucursales" />
                                </td>
                            </tr>
                        </table>
                        <div class="col-10" style="text-align: center">
                            <asp:Label ID="lblEtiquetaEstado" runat="server" Style="margin-left: 30px" Text="Seleccione Estado:"></asp:Label>
                            <asp:DropDownList ID="cmbEstado" runat="server">
                                <asp:ListItem Selected="True" Value="0">Ninguno</asp:ListItem>
                                <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                <asp:ListItem Value="C">Cancelado</asp:ListItem>
                                <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                <asp:ListItem Value="L">Liquidado</asp:ListItem>
                                <asp:ListItem Value="N">Negado</asp:ListItem>
                                <asp:ListItem Value="T">Aprobación Técnica</asp:ListItem>
                                <asp:ListItem Value="R">Revisión</asp:ListItem>
                                <asp:ListItem Value="X">Excepción</asp:ListItem>
                                <asp:ListItem Value="V">Vinculado</asp:ListItem>
                                <asp:ListItem Value="B">Bandejas</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>

                            <asp:TextBox ID="TxtFechaInicial" runat="server" Width="80px" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                            <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>

                            <asp:TextBox ID="txtFechaFinal" runat="server" Width="80px" Font-Bold="False"></asp:TextBox>
                            <asp:MaskedEditExtender
                                ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                            <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                            <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />

                            <asp:Label ID="lblEiquetaNumCred" runat="server" Text="Número Crédito: "></asp:Label>
                            <asp:TextBox ID="txtNumCredito" runat="server" Width="90px"></asp:TextBox>

                            <asp:Label ID="lblEtiquetaSocio" runat="server" Text="Socio: "></asp:Label>
                            <asp:TextBox ID="txtNroSocio" runat="server" Width="90px" AutoPostBack="True" OnTextChanged="txtNroSocio_TextChanged"></asp:TextBox>
                            <asp:TextBox ID="txtNombreSocio" runat="server" Width="300px" ReadOnly="True"></asp:TextBox>
                            <asp:Button ID="btnBuscaSocio" runat="server" Text="..." />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscaSocio">
                            </asp:ModalPopupExtender>
                            <input id="hidCodigoSocio" type="hidden" />
                             <input id="Hidden1" type="hidden" />
                        </div>

                        <div class="col-10 flex">
                            <div style="text-align: center" class="col-10">
                                <asp:Button ID="cmdBuscar0" runat="server" OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="Buscar" CssClass="bg-high-blue color-white" OnClick="cmdBuscar_Click"/>
                            </div>
                            <br />
                            <br />
                        </div>

                        <div class="col-10 flex">

                            <div style="width: 100%">
                                <asp:GridView ID="grdCreditos"
                                    style="border-collapse: inherit;"
                                    runat="server"
                                    AutoGenerateColumns="False"
                                    OnRowCommand="grdCreditos_RowCommand"
                                    GridLines="None"
                                    HeaderStyle-CssClass="table-header color-white bg-high-blue color-white bg-high-blue"
                                    OnPageIndexChanging="grdCreditos_PageIndexChanging" CssClass="table" 
                                    EmptyDataText="No se ha encontrado ningun crédito con el tipo de busqueda seleccionado...">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Cod.Suc." ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSucursalGRD" Text='<%# Eval("codigo_sucursal") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Sucursal" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreSucursalGRD" Text='<%# Eval("sucursal") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Num Cred." ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumCredito" Text='<%# Eval("numero_credito") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod Prod" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoProd" Text='<%# Eval("codigo_producto") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Desc Prod" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripcinProdGRD" Text='<%# Eval("descripcion_producto") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod Socio" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoSocio" Text='<%# Eval("codigo_socio") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Socio" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSocioGRD" Text='<%# Eval("nombres") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fecha" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaGRD" Text='<%# Eval("fecha_credito") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cant. Sol." ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCantidadSoliGRD" Text='<%# Eval("cant_soli") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Estado" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEstadoGRD" Text='<%# Eval("estado_cred") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Desc.Estado" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescripEstadoGRD" Text='<%# Eval("descrip_estadoCred") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cod.Ofi." ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoOfiGRD" Text='<%# Eval("oficre") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Oficial" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNombreOficialGRD" Text='<%# Eval("nombres_oficial") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Observaciones" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblObservacionesGRD" Text='<%# Eval("obs") %>' runat="server" ReadOnly="True"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-HorizontalAlign="Center" />
                                    </Columns>
                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                </asp:GridView>
                            </div>

                        </div>

                        <div class="popup_Buttons" style="display: none">
                            <input id="btnOkay" value="Done" type="button" />
                            <input id="btnCancel" value="Cancel" type="button" />
                        </div>
                        <div id="Panel1" style="display: none;">
                            <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopupC.aspx?tipo=1&producto=1&moneda=1&tipopersona=1"
                                scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
