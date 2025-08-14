<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="CaptacionGruposOrganizados.aspx.cs" Inherits="configuraciones_CaptacionGruposOrganizados" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">

        document.onkeypress = KeyPressed;

        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 46 || tecla == 8);
        }

        function NewExpanseOkay() {
            document.getElementById('<%=txtNroSocio.ClientID %>').value = window.parent.document.getElementById('hidCodigoSocio').value;
            __doPostBack("<%= txtNroSocio.UniqueID %>", "");
        }
        function Cancelar() {

        }

        function NewExpanseOkayLG(vari) {
            if (vari == 'PRESI') {
                document.getElementById('<%=txtCodSocioPresi.ClientID %>').value = window.parent.document.getElementById('hidCodPRESI').value;
                document.getElementById('<%=txtNombreSocioPresi.ClientID %>').value = window.parent.document.getElementById('hidNomPRESI').value;
            }

            if (vari == 'TESO') {
                document.getElementById('<%=txtCodSocioTesorero.ClientID %>').value = window.parent.document.getElementById('hidCodTESO').value;
                document.getElementById('<%=txtNombreSocioTesorero.ClientID %>').value = window.parent.document.getElementById('hidNomTESO').value;
            }

            if (vari == 'SECRE') {
                document.getElementById('<%=txtCodSocioSecreatario.ClientID %>').value = window.parent.document.getElementById('hidCodSECRE').value;
                document.getElementById('<%=txtNombreSocioSecretario.ClientID %>').value = window.parent.document.getElementById('hidNomSECRE').value;
            }

            if (vari == 'VOCAL') {
                document.getElementById('<%=txtCodSocioVocal.ClientID %>').value = window.parent.document.getElementById('hidCodVOCAL').value;
                document.getElementById('<%=txtNombreSocioVocal.ClientID %>').value = window.parent.document.getElementById('hidNomVOCAL').value;
            }
        }

    </script>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td align="center">
                        <asp:Label ID="Label1" runat="server" Text="CAPTACIONES GRUPOS ORGANIZADOS" CssClass="etiquetaCabeceraFormulario"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table width="100%">
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" Text="Cod.Grupo Org.:"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodOrg" runat="server" Width="60px" Enabled="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label3" runat="server" Text="Descripción: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtDescripcion" runat="server" Width="200px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label4" runat="server" Text="Nom. Representante: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtNombreRepresentante" runat="server" Width="200px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label5" runat="server" Text="Cédula: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCedula" runat="server"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label6" runat="server" Text="Dirección: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtDireccion" runat="server" Width="200px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label7" runat="server" Text="Teléfono: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label9" runat="server" Text="Sucursal: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodigoSucursal" runat="server" Enabled="False" Width="40px"></asp:TextBox>
                                                <asp:DropDownList ID="ddlSucursal" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSucursal_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label10" runat="server" Text="Tipo Grupo: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCodigoTipoGrupo" runat="server" Enabled="False" Width="40px"></asp:TextBox>
                                                <asp:DropDownList ID="ddlTipoGrupo" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTipoGrupo_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>

                                                <asp:Label ID="Label26" runat="server" Text="Nom. Presidente(a): "></asp:Label>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="txtCodSocioPresi" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtCodSocioPresi_TextChanged"></asp:TextBox>
                                                <asp:TextBox ID="txtNombreSocioPresi" runat="server" Width="210px" Enabled="False"></asp:TextBox>
                                                <asp:Button ID="btnBuscaSocioPresi" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaSocioPresi_Click" />
                                                <input id="hidCodPRESI" type="hidden" />
                                                <input id="hidNomPRESI" type="hidden" />

                                            </td>
                                        </tr>
                                         <tr>
                                            <td>

                                                <asp:Label ID="Label19" runat="server" Text="Nom. Tesorero(a): "></asp:Label>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="txtCodSocioTesorero" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtCodSocioTesorero_TextChanged"></asp:TextBox>
                                                <asp:TextBox ID="txtNombreSocioTesorero" runat="server" Width="210px" Enabled="False"></asp:TextBox>
                                                <asp:Button ID="btnBuscaSocioTesorre" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaSocioTesorre_Click" />
                                                <input id="hidCodTESO" type="hidden" />
                                                <input id="hidNomTESO" type="hidden" />

                                            </td>
                                        </tr>
                                         <tr>
                                            <td>

                                                <asp:Label ID="Label20" runat="server" Text="Nom. Secretario(a): "></asp:Label>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="txtCodSocioSecreatario" runat="server" Width="50px" AutoPostBack="True" OnTextChanged="txtCodSocioSecreatario_TextChanged"></asp:TextBox>
                                                <asp:TextBox ID="txtNombreSocioSecretario" runat="server" Width="210px" Enabled="False"></asp:TextBox>
                                                <asp:Button ID="btnBuscaSocioSecre" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscaSocioSecre_Click" />
                                                <input id="hidCodSECRE" type="hidden" />
                                                <input id="hidNomSECRE" type="hidden" />

                                            </td>
                                        </tr>
                                         <tr>
                                            <td>

                                                <asp:Label ID="Label21" runat="server" Text="Nom. Vocal: "></asp:Label>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="txtCodSocioVocal" runat="server" Width="50px" OnTextChanged="txtCodSocioVocal_TextChanged" AutoPostBack="True"></asp:TextBox>
                                                <asp:TextBox ID="txtNombreSocioVocal" runat="server" Width="210px" Enabled="False"></asp:TextBox>
                                                <asp:Button ID="btnBuscarSocioVocal" runat="server" Text="..." CssClass="botonesAbrePopUp" OnClick="btnBuscarSocioVocal_Click" />
                                                <input id="hidCodVOCAL" type="hidden" />
                                                <input id="hidNomVOCAL" type="hidden" />

                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label11" runat="server" Text="Fecha Inicial: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFechaInicial" runat="server" Width="70px"></asp:TextBox>
                                                <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image2" TargetControlID="txtFechaInicial">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image2" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                <asp:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaInicial" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                                </asp:MaskedEditExtender>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label12" runat="server" Text="Fecha Final: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFechaFinal" runat="server" Width="70px"></asp:TextBox>
                                                <asp:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3" TargetControlID="txtFechaFinal">
                                                </asp:CalendarExtender>
                                                <asp:Image ID="Image3" runat="server" Height="16px" ImageUrl="~/Images/Calendar_scheduleHS.png" Width="17px" />
                                                <asp:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Enabled="True" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaFinal" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="">
                                                </asp:MaskedEditExtender>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label14" runat="server" Text="Estado: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlEstado" runat="server" AutoPostBack="True">
                                                    <asp:ListItem Value="N">ACTIVO</asp:ListItem>
                                                    <asp:ListItem Value="I">INACTIVO</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label13" runat="server" Text="Monto Maximo: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtMontoMaximo" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtMontoMaximo_FilteredTextBoxExtender1" TargetControlID="txtMontoMaximo"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtMontoMaximo">
                                                </asp:FilteredTextBoxExtender>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>

                                                <asp:Label ID="Label8" runat="server" Text="Observaciones: "></asp:Label>

                                            </td>
                                            <td>

                                                <asp:TextBox ID="txtObservaciones" runat="server" Height="50px" TextMode="MultiLine" Width="200px"></asp:TextBox>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" align="center">
                                                <table>
                                                    <tr>
                                                        <td>

                                                            <asp:Button ID="btnNuevo" runat="server" CssClass="botonesFormularios" Text="Nuevo" Width="90px" OnClick="btnNuevo_Click" />

                                                        </td>
                                                        <td>

                                                            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="botonesFormularios" Width="90px" OnClick="btnBuscar_Click" />
                                                        </td>
                                                        <td>

                                                            <asp:Button ID="btnGrabar" runat="server" CssClass="botonesFormularios" OnClick="btnGrabar_Click" Text="Grabar" Width="90px" />

                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnEliminar" runat="server" CssClass="botonesFormularios" Text="Eliminar" Width="90px" OnClick="btnEliminar_Click" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top">
                                    <table width="100%">
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label15" runat="server" Text="Nro.Socio"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtNroSocio" runat="server" Width="50px" CssClass="configuracionControles" OnTextChanged="txtNroSocio_TextChanged" AutoPostBack="True"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtNroSocio_FilteredTextBoxExtender" FilterType="Numbers"
                                                    runat="server" TargetControlID="txtNroSocio">
                                                </asp:FilteredTextBoxExtender>
                                                <asp:TextBox ID="txtNombreSocio" runat="server" Width="210px" Enabled="False" CssClass="configuracionControles"></asp:TextBox>
                                                <asp:LinkButton ID="lnkSocio" runat="server" Text="....."></asp:LinkButton>
                                                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                                                    CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                                                    OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="lnkSocio">
                                                </asp:ModalPopupExtender>
                                                <input id="hidCodigoSocio" type="hidden" />
                                            </td>
                                            <td>
                                                <asp:Label ID="Label17" runat="server" Text="Valor"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtValor" runat="server" Width="55px"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="txtValor_FilteredTextBoxExtender1" TargetControlID="txtValor"
                                                    FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtValor">
                                                </asp:FilteredTextBoxExtender>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label22" runat="server" Text="Tipo Valor"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlTipoValorDetalle" runat="server">
                                                    <asp:ListItem Value="F">FIJO</asp:ListItem>
                                                    <asp:ListItem Value="V">VARIABLE</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label16" runat="server" Text="Estado"></asp:Label>
                                                <br />
                                                <asp:DropDownList ID="ddlEstadoDetalle" runat="server" Width="70px" AutoPostBack="True">
                                                    <asp:ListItem Value="N">ACTIVO</asp:ListItem>
                                                    <asp:ListItem Value="I">INACTIVO</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label18" runat="server" Text="Observaciones"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtObservacionesDetalle" runat="server" Height="50px" TextMode="MultiLine" Width="115px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="botonesFormularios" Width="90px" OnClick="btnAgregar_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="6">
                                                <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical" Height="300px">
                                                    <asp:GridView ID="grdDetalle" runat="server" AutoGenerateColumns="False" CssClass="mGrid" OnRowCommand="grdDetalle_RowCommand" EmptyDataText="No hay Detalle...">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Código">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCodigoGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOCIO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Nombre">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNombreGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NOMBRE_SOCIO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Tipo Grupo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTipoGrupoGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_GRUPO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblValorGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Tipo Valor">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTipoValorGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_VALOR")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Tipo Descuento" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTipoDescuentoGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_DESCUENTO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Saldo" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSaldoGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SALDO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Vencido" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblVencidoGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VENCIDO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Estado">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblEstadoGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Observaciones">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblObservacionesGRDDETALLE" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                                            <asp:ButtonField CommandName="eliminar" Text="Eliminar">

                                                                <ItemStyle ForeColor="Red" />
                                                            </asp:ButtonField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>

                        <asp:Label ID="lblNEW" runat="server" Visible="False"></asp:Label>

                    </td>
                </tr>
            </table>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopupIngre.aspx?tipo=1&producto=1&moneda=1&tipopersona=1"
                    class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;" scrolling="auto"></iframe>
            </div>

             <asp:LinkButton ID="LinkButton4" Style="Display: none" runat="server">......</asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender5" TargetControlID="LinkButton4"
                BackgroundCssClass="ModalPopupBG" OkControlID="btnOkpnlBuscar"
                PopupControlID="pnlCargaBusqueda" runat="server">
            </asp:ModalPopupExtender>

            <asp:Panel ID="pnlCargaBusqueda" runat="server">
                <div id="Div1" style="" class="popup_Container">
                    <div class="popup_Titlebar" id="Div3" style="text-align: center; width:810px">
                        <div class="TitlebarLeft" style="text-align:left; width:790px">
                            Busqueda</div>
                        <%--<div class="TitlebarRight" onclick="cancelB();">
                        </div>--%>
                    </div>

                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <asp:Label ID="lblMensajeError" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table>
                                    <tr>
                                        <td>

                                            <asp:Label ID="Label25" runat="server" Text="Tipo Busqueda"></asp:Label>
                                            <br />
                                            <asp:RadioButtonList ID="rblTipoBusqueda" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rblTipoBusqueda_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Value="D">Por Descripción: </asp:ListItem>
                                                <asp:ListItem Value="C">Por Código: </asp:ListItem>
                                            </asp:RadioButtonList>

                                        </td>
                                        <td>

                                            <asp:TextBox ID="txtBusqueda" runat="server"></asp:TextBox>

                                        </td>
                                        <td>
                                            <asp:Button ID="btnBuscaGrupOrg" runat="server"  OnClientClick="this.disabled = true ; this.value='Buscando...';" UseSubmitBehavior="false" Text="Buscar" CssClass="botonesFormularios" Height="30px" Width="100px" OnClick="btnBuscaGrupOrg_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Panel ID="Panel3" runat="server" Width="800px" Height="200px" ScrollBars="Vertical">
                                    <asp:GridView ID="grdBusqueda" runat="server" AutoGenerateColumns="False" CssClass="mGrid" EmptyDataText="No hay datos..." OnRowCommand="grdBusqueda_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Código">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCodigoGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA_GRUPORG") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dirección">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDireccionGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DIRECCION") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Tipo Grupo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTipoGrupoGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"TIPO_GRUPO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Estado" ItemStyle-HorizontalAlign="Right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEstadoGRDBUS" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"ESTADO") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Button ID="btnSalir" runat="server" Text="SALIR" CssClass="botonesGrandesFormularios" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input id="btnOkpnlBuscar" value="SALIR" type="button" class="botonesFormularios" style="width:100px; height:35px;display:none" />
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>

            <asp:Button ID="Buttoni" runat="server" Text="Button" Style="display: none" />
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server"
                    style="height: 500px; width: 600px;" scrolling="auto"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
