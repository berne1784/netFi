<%@ Page Language="C#" MasterPageFile="~/MasterFormasPopup.master" AutoEventWireup="true" CodeFile="PopupSolicitudCredito.aspx.cs" Inherits="FormasPopup_PopupSolicitudCredito" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagPrefix="uc1" TagName="SINOMessageBox" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(codigo) {
            window.parent.document.getElementById('hddCod').value = codigo;
            window.parent.document.getElementById('btnOkay11').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel11').click();
        }
    </script>

    <style type="text/css">
        /* .popup_Titlebar {
            background: url(Images/titlebar_bg.jpg);
            height: 29px;
        }*/
        /* .TitlebarLeft {
            float: left;
            padding-left: 5px;
            padding-top: 5px;
            font-family: Arial, Helvetica, sans-serif;
            font-weight: bold;
            font-size: 12px;
            color: #FFFFFF;
        }*/
        /*.TitlebarRight {
            background: url(Images/cross_icon_normal.png);
            background-position: right;
            background-repeat: no-repeat;
            height: 15px;
            width: 16px;
            float: right;
            cursor: pointer;
            margin-right: 5px;
            margin-top: 5px;
        }*/
        /*.popup_Container {
            background-color: #fffeb2;
            border: 2px solid #000000;
            padding: 0px 0px 0px 0px;
        }*/
        .popupConfirmation {
            width: 300px;
            height: 200px;
        }

        .ModalPopupBG {
            background-color: #666699;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .modalPopup {
            border: 3px solid Gray;
            background-color: #ffffdd;
            padding: 3px;
        }

            .modalPopup p {
                padding: 5px;
            }

        .sampleStyleA {
            background-color: #FFF;
        }

        .sampleStyleB {
            background-color: #FFF;
            font-family: monospace;
            font-size: 10pt;
            font-weight: bold;
        }

        .sampleStyleC {
            background-color: #ddffdd;
            font-family: sans-serif;
            font-size: 10pt;
            font-style: italic;
        }

        .sampleStyleD {
            background-color: Blue;
            color: White;
            font-family: Arial;
            font-size: 10pt;
        }

        .style13 {
            width: 212px;
        }

        .style14 {
            height: 26px;
        }

        .style18 {
            height: 15px;
        }

        .style20 {
            width: 107px;
        }

        .style21 {
        }

        .style22 {
            width: 100%;
        }

        .auto-style40 {
            width: 292px;
        }

        .auto-style41 {
            width: 49%;
        }


        .auto-style42 {
            width: 100%;
        }


        .auto-style44 {
            width: 29%;
            height: 10%;
        }


        .auto-style45 {
            height: 23px;
        }


        .auto-style46 {
            height: 138px;
        }


        .auto-style47 {
            height: 141px;
        }

        .auto-style48 {
            height: 148px;
        }


        .auto-style49 {
            height: 32px;
        }


        .auto-style52 {
            width: 684px;
        }

        .auto-style54 {
            width: 61%;
        }

        .auto-style56 {
            width: 280px;
            height: 166px;
        }
    </style>
</asp:Content>

<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="modal-container col-10">
                <div class="modal-header">
                    <div>
                        <h2>SOLICITUD DE CRÉDITO</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <table style="width: 100%;">
                        <tr>
                            <td valign="top">
                                <table>
                                    <tr>
                                        <td valign="top">
                                            <asp:Label ID="Label6" runat="server" Text="Nro.Socio"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNroSocio" runat="server" OnBlur="CargarDatos()" Width="90px" CssClass="configuracionControles" AutoPostBack="True" Enabled="False"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="txtNroSocio_FilteredTextBoxExtender" FilterType="Numbers"
                                                runat="server" TargetControlID="txtNroSocio">
                                            </asp:FilteredTextBoxExtender>

                                            <input id="hidCodigoSocio" type="hidden" />
                                        </td>
                                        <td valign="top">
                                            <asp:Label ID="Label7" runat="server" Text="Socio"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNombreSocio" runat="server" Width="400px" Enabled="False" CssClass="configuracionControles"></asp:TextBox>
                                            <%--<asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Button" Visible="False" /> QUITAR COMENTARIO PARA VER LOS GARANTES--%>
                                        </td>
                                        <td valign="top">
                                            <asp:Label ID="Label8" runat="server" Text="C.I."></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNorIdentificacion" runat="server" Width="100px" Enabled="False"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label1" runat="server" Text="Moneda"></asp:Label><br />

                                            <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="20px" Enabled="False"></asp:TextBox>
                                            <asp:DropDownList ID="cmbMoneda" runat="server" Width="89px" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged"
                                                AutoPostBack="True" CssClass="configuracionControles" Enabled="False">
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label2" runat="server" Text="Tipo Cliente"></asp:Label><br />
                                            <asp:TextBox ID="txtTipoPersona" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="20px" Enabled="False"></asp:TextBox>
                                            <asp:DropDownList ID="cmbTipoPersona" runat="server" Width="79px" OnSelectedIndexChanged="cmbTipoPersona_SelectedIndexChanged"
                                                AutoPostBack="True" CssClass="configuracionControles" Enabled="False">
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label9" runat="server" Text="Información Crédito" Visible="False"></asp:Label>
                                            <br />
                                            <input id="txtNumCreditoOculto" type="hidden" />
                                            <input id="txtCodigoProdOculto" type="hidden" />
                                            <input id="txtCodigoSocioOculto" type="hidden" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label10" runat="server" Text="Auxiliares" Visible="False"></asp:Label>
                                            <br />
                                            <asp:TextBox ID="txtNumCreditoAux" runat="server" Width="50px"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoProdAux" runat="server" Width="50px"></asp:TextBox>
                                            <asp:TextBox ID="txtCodigoSocioAux" runat="server" Width="50px"></asp:TextBox>
                                        </td>

                                    </tr>
                                </table>
                                <asp:Panel ID="Panel8" runat="server">
                                    <table width="100%">
                                        <tr>
                                            <td valign="top">
                                                <asp:Label ID="Label13" runat="server" Text="Estado Operación: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodOperacion" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                                                <asp:DropDownList ID="ddlEstOperacion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEstOperacion_SelectedIndexChanged" Width="100px">
                                                </asp:DropDownList>

                                            </td>
                                            <td valign="top">
                                                <asp:Panel ID="pnlNumCred" runat="server" Visible="false">
                                                    <asp:Label ID="Label12" runat="server" Text="Num. Credito Anterior: "></asp:Label>
                                                    <br />
                                                    <asp:TextBox ID="txtCodCredAnt" runat="server" Width="80px" Enabled="False"></asp:TextBox>
                                                    <asp:Button ID="brnListCredLiquidados" runat="server" CssClass="botonesAbrePopUp" OnClick="brnListCredLiquidados_Click" Text="..." />
                                                </asp:Panel>
                                            </td>

                                            <td valign="top">
                                                <input id="Hidden11" type="hidden" />
                                                <asp:Label ID="Label15" runat="server" Text="Destino Geográfico: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodDesGeografico" runat="server" Width="60px"
                                                    CssClass="configuracionControles" AutoPostBack="True" Enabled="False"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCodDesGeografico" FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>

                                                <asp:TextBox ID="txtDesGeografico" runat="server" Width="200px"
                                                    CssClass="configuracionControles" Enabled="False"></asp:TextBox>

                                            </td>

                                            <td valign="top">
                                                <asp:Label ID="Label3" runat="server" Text="Producto"></asp:Label><br />
                                                <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True" CssClass="configuracionControles" Width="20px"></asp:TextBox>
                                                <asp:DropDownList ID="cmbProducto" runat="server" Width="200px" OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged"
                                                    AutoPostBack="True" CssClass="configuracionControles">
                                                </asp:DropDownList>
                                                <asp:Label ID="lblEstadoProducto" runat="server" Visible="False"></asp:Label>
                                            </td>
                                            <td valign="top">
                                                <asp:Label ID="Label4" runat="server" Text="Tipo Crédito"></asp:Label><br />
                                                <asp:TextBox ID="txtTipoCredito" runat="server" CssClass="configuracionControles" Width="20px"></asp:TextBox>
                                                <asp:TextBox ID="txtNomTipoCredito" runat="server" Enabled="False" CssClass="configuracionControles"></asp:TextBox>
                                            </td>
                                            <td valign="top">
                                                <asp:Label ID="lblEtiNivEst" runat="server" Text="Nivel Estudios: "></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodNivelInstruc" runat="server" Width="20px"></asp:TextBox>
                                                <asp:DropDownList ID="ddlNivelInstruccion" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlNivelInstruccion_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </td>
                                            <td valign="top">
                                                <asp:Label ID="Label11" runat="server" Text="Sub Seg. Credito"></asp:Label>
                                                <br />
                                                <asp:TextBox ID="txtCodSubSegmento" runat="server" Width="20px" ReadOnly="True"></asp:TextBox>

                                                <asp:DropDownList ID="ddlSudSegmento" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSudSegmento_SelectedIndexChanged" Width="157px">
                                                </asp:DropDownList>
                                            </td>

                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>

                    <asp:Panel ID="pnlTabContenedor" runat="server">
                        <asp:TabContainer ID="TabContainer2" runat="server" ActiveTabIndex="6" Height="450px"
                            Width="100%" AutoPostBack="True" CssClass="tabs flex flex-wrap col-10">
                            <asp:TabPanel ID="TabPanel1" runat="server" HeaderText="DATOS" CssClass="PanelEst" Height="372px">
                                <HeaderTemplate>DATOS</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="width: 200px">
                                                        <fieldset class="auto-style56">
                                                            <legend>Datos del Crédito</legend>
                                                            <table>
                                                                <tr>
                                                                    <td class="etiquetaFormulario">Crédito No: </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNumCreditos" runat="server" Width="150px" CssClass="configuracionControles"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="etiquetaFormulario">No. Credito Otorgado </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNumCreditosOtorgados" runat="server" Width="150px" CssClass="configuracionControles"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="etiquetaFormulario">Estado </td>
                                                                    <td>
                                                                        <asp:DropDownList ID="cmbEstado" runat="server" Width="150px" CssClass="configuracionControles" Enabled="False" EnableTheming="True">
                                                                            <asp:ListItem Value="P">Pendiente</asp:ListItem>
                                                                            <asp:ListItem Value="C">Cancelado</asp:ListItem>
                                                                            <asp:ListItem Value="A">Aprobado</asp:ListItem>
                                                                            <asp:ListItem Value="L">Liquidado</asp:ListItem>
                                                                            <asp:ListItem Value="T">Tecnico Aprobado</asp:ListItem>
                                                                            <asp:ListItem Value="R">Revision</asp:ListItem>
                                                                            <asp:ListItem Value="N">Negado</asp:ListItem>
                                                                            <asp:ListItem Value="E">Eliminado</asp:ListItem>
                                                                        </asp:DropDownList></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="etiquetaFormulario">No. Carpeta Documento </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNumCarpetaDoc" runat="server" Width="150px" CssClass="configuracionControles"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="etiquetaFormulario">Fecha: </td>
                                                                    <td class="etiquetaFormulario">
                                                                        <asp:TextBox ID="txtFecha" runat="server" Width="150px" CssClass="configuracionControles"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td></td>
                                                                </tr>
                                                            </table>
                                                        </fieldset>
                                                    </td>
                                                    <td style="width: 300px"><%--MODIFICADO AGREGADO EL STYLE--%><fieldset style="width: 787px">
                                                        <%--MODIFICADO AGREGADO EL STYLE    style="width:50%"  class="fieldSetCierreCaja"--%><legend>Detalle de Cuentas Disponibles del Socio</legend>
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td>
                                                                    <div style="width: 787px; height: 150px; overflow: scroll;">
                                                                        <asp:GridView ID="grdDetalleCuentas" Width="100%" runat="server" AutoGenerateColumns="False"
                                                                            GridLines="None"
                                                                            CssClass="mGrid">
                                                                            <AlternatingRowStyle CssClass="filaAlterna" />
                                                                            <RowStyle CssClass="fila" />
                                                                            <Columns>
                                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtCodigoProducto" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '
                                                                                            Visible="False"></asp:TextBox><asp:TextBox ID="txtNumCuenta" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '
                                                                                                Visible="False"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                                <asp:BoundField DataField="DESCRIPCION" HeaderText="Producto" ItemStyle-HorizontalAlign="Center">
                                                                                    <HeaderStyle Height="10px" />
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:BoundField>
                                                                                <asp:TemplateField HeaderText="No. Cuen" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblCUEN_NUMERO_CUENTA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Saldo Tot" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblCUEN_SALDO_TOTAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_TOTAL")%> '></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Saldo Disp" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblCUEN_SALDO_DISP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_SALDO_DISP")%> '></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                                <%--== "0"--%><%--CK_CALCULA_SP--%><%--CUEN_SALDO_DISP  SALDOP   --%><%--  CK_CALCULA_SP    .Equals("1")   --%><asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:CheckBox ID="chkCalculaSaldo" runat="server" AutoPostBack="True" Checked='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO").ToString()!="0"   ? true : false %> ' OnCheckedChanged="chkCalculaSaldo_CheckedChanged" /><asp:TextBox ID="txtSaldo" runat="server"
                                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO")%> ' Visible="False"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Saldo Promedio" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblSaldoPromedio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_SALDO_PROMEDIO")%> '></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <%--VALOR_SALDO_PROMEDIO--%><ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Orden" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtOrden" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ORDEN_PIGNORA")%> ' Width="40px"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Valor a Pignorar" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblVALOR_PIGNORA" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_PIGNORA")%> '></asp:Label>
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="A" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:RadioButton ID="opSelecciona" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem, "ACREDITA").Equals("S") ? true : false %> '
                                                                                            onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                                                                    </ItemTemplate>
                                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <FooterStyle CssClass="pieTabla" />
                                                                            <HeaderStyle CssClass="cabeceraTabla" />
                                                                            <%--CssClass="cabeceraTabla"--%><PagerStyle CssClass="paginadorTabla" />
                                                                            <SelectedRowStyle BackColor="Yellow" />
                                                                            <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                                                            <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                                                            <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                                                            <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                                                        </asp:GridView>
                                                                        <%--<asp:Panel ID="Panel8" runat="server" Height="100px" Width="100%" ScrollBars="Vertical"><%--MODIFICADO SE CAMBIO AL DIV POR UN PANEL PARA EL SCROLL--%>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </fieldset>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <table>
                                                            <tr>
                                                                <td style="width: 459px"><%--MODIFICADO ORIGINAL 700--%><fieldset style="width: 380px">
                                                                    <legend>Cálculo de Saldos Promedio</legend>
                                                                    <table class="style22">
                                                                        <%--MODIFICADO ORIGINAL 100--%><tr>
                                                                            <td class="etiquetaFormulario">Dias: </td>
                                                                            <td class="auto-style20">
                                                                                <asp:TextBox ID="txtDias" runat="server" CssClass="configuracionControles" Width="50px" AutoPostBack="True"></asp:TextBox></td>
                                                                            <td rowspan="3">
                                                                                <table style="width: 100%;">
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Base Crét. </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtBaseCredito" runat="server" CssClass="configuracionControles"></asp:TextBox></td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="etiquetaFormulario">F. Inicial: </td>
                                                                            <td class="auto-style20">
                                                                                <asp:TextBox ID="txtFechaInicial" runat="server" CssClass="configuracionControles" Width="70px" OnClick="limpiar()" AutoPostBack="true"></asp:TextBox>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="etiquetaFormulario">F. Final: </td>
                                                                            <td class="auto-style20">
                                                                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="configuracionControles" Width="70px" OnClick="limpiar()" AutoPostBack="true"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center" colspan="3">&nbsp;</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td></td>
                                                                            <td></td>
                                                                        </tr>
                                                                    </table>
                                                                </fieldset>
                                                                </td>
                                                                <td valign="top" align="center">
                                                                    <table>
                                                                        <tr>
                                                                            <td>

                                                                                <asp:Button ID="btnGarantiasPropuestas" runat="server" OnClick="Button2_Click" Text="Garantias Propuestas" CssClass="botonesFormularios" Height="40px" Width="200px" />

                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Button ID="btnDocumentos" runat="server" CssClass="botonesFormularios" OnClick="btnDocumentos_Click" Text="Digitalización Documentos" Width="200px" Height="40px" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                                <td valign="top"></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel2" runat="server" HeaderText="NEGOCIACION" CssClass="PanelEst">
                                <HeaderTemplate>NEGOCIACION</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <div style="width: 100%; height: 550px; overflow: scroll;">
                                                <%--ORI.height: 550px;--%><table style="width: 104%;">
                                                    <%--MODIFICADO ORIGINAL 100%--%><tr>
                                                        <td style="width: 10%" valign="top"><%--AGREGADO valign="top"--%><table style="width: 127%;">
                                                            <tr>
                                                                <td class="auto-style40" valign="top" align="left">
                                                                    <fieldset style="width: 96%">
                                                                        <%-- MODIFICADO SE REEMPLAZO EL class="fieldSetCierreCaja"--%><legend>Datos Generales</legend>
                                                                        <table style="width: 100%;">
                                                                            <tr>
                                                                                <td class="etiquetaFormulario">Destino Finaciero: </td>
                                                                                <td style="width: 76%">
                                                                                    <asp:TextBox ID="txtDestFinaciero" runat="server" Width="35px" CssClass="configuracionControles"
                                                                                        AutoPostBack="True"></asp:TextBox><asp:DropDownList ID="cmbDestFinanciero" runat="server"
                                                                                            Width="200px" OnSelectedIndexChanged="cmbDestFinanciero_SelectedIndexChanged"
                                                                                            AutoPostBack="True" CssClass="configuracionControles">
                                                                                        </asp:DropDownList><asp:Label ID="lblMenDestFinanciero" runat="server" ForeColor="#FF6600"></asp:Label></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td class="etiquetaFormulario">Sector Economico: </td>
                                                                                <td class="auto-style2">
                                                                                    <asp:TextBox ID="txtSectorEconomico" runat="server" Width="35px"
                                                                                        AutoPostBack="True" CssClass="configuracionControles"></asp:TextBox><asp:DropDownList ID="cmbSecEconomico" runat="server" CssClass="configuracionControles"
                                                                                            Width="200px" OnSelectedIndexChanged="cmbSecEconomico_SelectedIndexChanged" AutoPostBack="True">
                                                                                        </asp:DropDownList><asp:Label ID="lblMenSectorEconomico" runat="server" ForeColor="#FF6600"></asp:Label></td>
                                                                            </tr>
                                                                        </table>
                                                                    </fieldset>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style40">
                                                                    <asp:Panel ID="PanelActEco" runat="server">
                                                                        <fieldset style="width: 114%">
                                                                            <%--MODIFICADO ORI.class="fieldSetCierreCaja"--%><legend>ACTIVIDAD ECONOMICA</legend>
                                                                            <table style="width: 153%;">
                                                                                <tr>
                                                                                    <td class="etiquetaFormulario">Sector: </td>
                                                                                    <td style="width: 84%"><%--AGREGADO style="width:76%"--%><asp:TextBox ID="txtSectorActividad" runat="server"
                                                                                        Width="35px" AutoPostBack="True" CssClass="configuracionControles"></asp:TextBox>
                                                                                        <asp:TextBox ID="txtDescSector" runat="server" Width="242px"></asp:TextBox>
                                                                                        &nbsp;&nbsp;&nbsp;&nbsp; 
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td class="etiquetaFormulario">SubSector: </td>
                                                                                    <td class="auto-style2">
                                                                                        <asp:TextBox ID="txtSubSectorActividad" runat="server" CssClass="configuracionControles"
                                                                                            Width="35px" AutoPostBack="True"></asp:TextBox><asp:DropDownList ID="cmbSubSectorActividad" CssClass="configuracionControles"
                                                                                                runat="server" OnSelectedIndexChanged="cmbSubSectorActividad_SelectedIndexChanged"
                                                                                                Width="247px" AutoPostBack="True">
                                                                                            </asp:DropDownList><asp:Label ID="lblMenSubSectorActividad" runat="server" ForeColor="#FF6600"></asp:Label></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td class="etiquetaFormulario">Industria Nivel 1: </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtIndNivel1" runat="server" CssClass="configuracionControles"
                                                                                            Width="39px" AutoPostBack="True"></asp:TextBox><asp:DropDownList ID="cmbIndNivel1" CssClass="configuracionControles"
                                                                                                runat="server" OnSelectedIndexChanged="cmbIndNivel1_SelectedIndexChanged" Width="243px"
                                                                                                AutoPostBack="True">
                                                                                            </asp:DropDownList><asp:Label ID="lblMenIndNivel1" runat="server" ForeColor="#FF6600"></asp:Label></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td class="etiquetaFormulario">Industria Nivel 2: </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtIndNivel2" runat="server" CssClass="configuracionControles"
                                                                                            Width="45px" AutoPostBack="True"></asp:TextBox><asp:DropDownList ID="cmbIndNivel2" CssClass="configuracionControles"
                                                                                                runat="server" OnSelectedIndexChanged="cmbIndNivel2_SelectedIndexChanged" Width="237px"
                                                                                                AutoPostBack="True">
                                                                                            </asp:DropDownList><asp:Label ID="lblMenIndNivel2" runat="server" ForeColor="#FF6600"></asp:Label></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td class="etiquetaFormulario">Para Ocupar en: </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtOcupar" runat="server" CssClass="configuracionControles"
                                                                                            Width="51px" AutoPostBack="True"></asp:TextBox><asp:DropDownList ID="cmbOcupar" CssClass="configuracionControles"
                                                                                                runat="server" OnSelectedIndexChanged="cmbOcupar_SelectedIndexChanged" Width="233px"
                                                                                                AutoPostBack="True">
                                                                                                <%--MODIFICADO EL TAMANO DEL TXT ORI.Width=100--%>
                                                                                            </asp:DropDownList><asp:Label ID="lblMenOcupar" runat="server" ForeColor="#FF6600"></asp:Label></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                </tr>
                                                                            </table>
                                                                        </fieldset>
                                                                    </asp:Panel>
                                                                    <fieldset style="width: 96%">
                                                                        <table style="width: 100%;">
                                                                            <tr>
                                                                                <td class="etiquetaFormulario">Obs. Destino. Cred. </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtObsDestinoCredito" runat="server" Width="100px" CssClass="configuracionControles"></asp:TextBox></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td class="etiquetaFormulario">F Recursos Crédito </td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtRecursosCreditos" runat="server" Width="100px" AutoPostBack="True" CssClass="configuracionControles"></asp:TextBox><asp:DropDownList ID="cmbRecursosCreditos" CssClass="configuracionControles"
                                                                                        runat="server" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="cmbRecursosCreditos_SelectedIndexChanged">
                                                                                    </asp:DropDownList><asp:Label ID="lblMenRecursosCreditos" runat="server" ForeColor="#FF6600"></asp:Label></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td colspan="2">
                                                                                    <asp:CheckBox ID="chkAutoDebito" runat="server" Text="Débito Automático" TextAlign="Left" CssClass="configuracionControles" Checked="True" /></td>
                                                                            </tr>
                                                                        </table>
                                                                    </fieldset>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        </td>
                                                        <td style="width: 200px"></td>
                                                        <td valign="top" align="left" class="auto-style52">
                                                            <fieldset style="width: 93%">
                                                                <%--class="fieldSetCierreCaja"--%><legend>Cantidad Solicitada, Periodicidad y Forma de Pago</legend>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td class="etiquetaFormulario">Cant. SolicitadaSocio: </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtCantSolSocio" OnBlur="CargarDatosCatSolSocio()" runat="server" CssClass="configuracionControles"
                                                                                Width="150px"></asp:TextBox></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="2">
                                                                            <asp:Panel ID="Panel2" runat="server">
                                                                                <table style="width: 100%;">
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Segmento SB </td>
                                                                                        <td colspan="3">
                                                                                            <asp:TextBox ID="txtCodigoSegmentoSB" runat="server" Width="50px"></asp:TextBox><asp:TextBox
                                                                                                ID="txtSegmentoSB" runat="server" Width="250px"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Cant. Solicitada Real: </td>
                                                                                        <td colspan="3">
                                                                                            <asp:TextBox ID="txtCantidadSolicitadaReal" runat="server" Width="150px"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Total Inversión: </td>
                                                                                        <td colspan="3">
                                                                                            <asp:TextBox ID="txtTotalInversion" runat="server" Width="150px"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Plazo en Meses </td>
                                                                                        <td colspan="3">
                                                                                            <asp:TextBox ID="txtPlazoMeses" OnBlur="CargarDatosConfParametros()" runat="server"
                                                                                                Width="150px"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Periodicidad </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtPeriocidad" runat="server" Width="50px" AutoPostBack="True"></asp:TextBox></td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="cmbMeses" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMeses_SelectedIndexChanged"
                                                                                                Width="150px">
                                                                                            </asp:DropDownList></td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtNumDias" runat="server" Width="50px"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">No. Cuotas </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtNumCuotas" runat="server" Width="100px"></asp:TextBox></td>
                                                                                        <td class="etiquetaFormulario">Tasa de Interés </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtTasaInteres" runat="server" Width="100px" ReadOnly="True"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">No. Dias Primer Pago </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtNumDiasPrimerPago" runat="server" Width="100px"></asp:TextBox></td>
                                                                                        <td>
                                                                                            <asp:CheckBox ID="chkDiaFijo" runat="server" Text="Día Fijo:" TextAlign="Left" Checked="True" /></td>
                                                                                        <td>
                                                                                            <asp:CheckBox ID="chkIntFijo" runat="server" Text="Int. Fijo" TextAlign="Left" Checked="True" /></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">% Pignoración </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtPorPignoracion" runat="server" Width="100px"></asp:TextBox></td>
                                                                                        <td>
                                                                                            <asp:CheckBox ID="chkPermanente" runat="server" Text="Permanente:" TextAlign="Left" /></td>
                                                                                        <td>
                                                                                            <asp:CheckBox ID="chkDesemPac" runat="server" Text="Desem Pac:" TextAlign="Left" /></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Periodos Gracia: </td>
                                                                                        <td colspan="3">
                                                                                            <asp:TextBox ID="txtPeriodosGracia" runat="server" Width="100px"></asp:TextBox></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Tabla Amortizada </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="cmbTablaArmotizada" runat="server" Width="100px">
                                                                                                <asp:ListItem Value="P">Pago Fijo</asp:ListItem>
                                                                                                <asp:ListItem Value="C">Capital Fijo</asp:ListItem>
                                                                                                <asp:ListItem Value="F">Flujos</asp:ListItem>
                                                                                            </asp:DropDownList></td>
                                                                                        <td colspan="2">&nbsp;</td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">S. Acreditado: </td>
                                                                                        <td colspan="3">
                                                                                            <asp:TextBox ID="txtSAcreditado" runat="server" Width="100px"></asp:TextBox></td>
                                                                                    </tr>
                                                                                </table>
                                                                            </asp:Panel>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </fieldset>
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Panel ID="Panel3" runat="server">
                                                                            <fieldset style="width: 93%">
                                                                                <legend>Tasas de Interes y Mora del Credito Otorgado</legend>
                                                                                <table style="width: 100%;">
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">Tasa Efectiva Anual: </td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtTasaEfectivaAnual" runat="server" CssClass="configuracionControles" Width="60px"></asp:TextBox></td>
                                                                                        <td class="etiquetaFormulario">Tasa de Interes Real:</td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtTasaInteresReal" runat="server" CssClass="configuracionControles" Width="60px"></asp:TextBox></td>
                                                                                        <td class="etiquetaFormulario">Mora</td>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtMora" runat="server" CssClass="configuracionControles" Width="60px"></asp:TextBox></td>
                                                                                        <td class="etiquetaFormulario">Impuestos</td>
                                                                                        <td>&#160;&#160; </td>
                                                                                    </tr>
                                                                                </table>
                                                                                <table>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <div style="width: 100%; height: 100px; overflow: scroll;">
                                                                                                <%--MODIFICADO ORI.height: 150px;--%><asp:GridView ID="grdImpuestos" runat="server" AutoGenerateColumns="False" CellPadding="4"
                                                                                                    ForeColor="#333333" GridLines="None" CssClass="mGrid">
                                                                                                    <AlternatingRowStyle BackColor="White" />
                                                                                                    <Columns>
                                                                                                        <asp:TemplateField HeaderText="Cod">
                                                                                                            <ItemTemplate>
                                                                                                                <asp:Label ID="lblCODIGO_TIPO_IMPUESTO" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_TIPO_IMPUESTO")%> '></asp:Label>
                                                                                                            </ItemTemplate>
                                                                                                            <HeaderStyle Height="5px" />
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:BoundField DataField="DESCRIPCION" HeaderText="Descripción" />
                                                                                                        <asp:TemplateField HeaderText="P/V">
                                                                                                            <ItemTemplate>
                                                                                                                <asp:Label ID="lblVALOR_PORC" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_PORC")%> '></asp:Label>
                                                                                                            </ItemTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:TemplateField HeaderText="Valor">
                                                                                                            <ItemTemplate>
                                                                                                                <asp:Label ID="lblVALOR" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%> '></asp:Label>
                                                                                                            </ItemTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:TemplateField HeaderText="Valor Total">
                                                                                                            <ItemTemplate>
                                                                                                                <asp:Label ID="lblVALOR_TOTAL" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_TOTAL")%> '></asp:Label>
                                                                                                            </ItemTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                    </Columns>
                                                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                                </asp:GridView>
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </fieldset>
                                                                        </asp:Panel>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                        <td valign="top">
                                                            <table style="width: 56%;">
                                                                <tr>
                                                                    <td style="width: 100%" valign="top"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <table style="width: 100%;">
                                                                            <tr>
                                                                                <td>&#160;&#160; </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2"></td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel3" runat="server" HeaderText="TABLA DE AMORTIZACION" CssClass="PanelEst">
                                <HeaderTemplate>TABLA DE AMORTIZACION</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                        <ContentTemplate>
                                            <div style="width: 100%; height: 550px; overflow: scroll;">
                                                <%--MODIFICADO ORIGINAL height 550--%><table style="width: 100%;">
                                                    <tr>
                                                        <td>
                                                            <fieldset>
                                                                <legend>Tabla Generada</legend>
                                                                <table>
                                                                    <tr>
                                                                        <td style="width: 830px">
                                                                            <table style="width: 100%;">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Panel ID="Panel9" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">
                                                                                            <%--MODIFICADO SE CAMBIO AL DIV POR UN PANEL PARA EL SCROLL--%><asp:GridView ID="grdTablaAmortizacion" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" CssClass="mGrid">
                                                                                                <AlternatingRowStyle BackColor="White" />
                                                                                                <Columns>
                                                                                                    <asp:BoundField DataField="orden_cuota" HeaderText="No">
                                                                                                        <ItemStyle Width="50px" />
                                                                                                    </asp:BoundField>
                                                                                                    <asp:BoundField DataField="fecha_vence" HeaderText="Fecha">
                                                                                                        <ItemStyle Width="100px" />
                                                                                                    </asp:BoundField>
                                                                                                    <asp:BoundField DataField="saldo" HeaderText="Saldo">
                                                                                                        <ItemStyle Width="100px" />
                                                                                                    </asp:BoundField>
                                                                                                    <asp:BoundField DataField="capital" HeaderText="Capital">
                                                                                                        <ItemStyle Width="100px" />
                                                                                                    </asp:BoundField>
                                                                                                    <asp:BoundField DataField="interes" HeaderText="Interes">
                                                                                                        <ItemStyle Width="100px" />
                                                                                                    </asp:BoundField>
                                                                                                    <asp:BoundField DataField="pago" HeaderText="Pago">
                                                                                                        <ItemStyle Width="100px" />
                                                                                                    </asp:BoundField>
                                                                                                    <asp:BoundField DataField="rubros" HeaderText="Rubros">
                                                                                                        <ItemStyle Width="100px" />
                                                                                                    </asp:BoundField>
                                                                                                    <asp:BoundField DataField="total" HeaderText="Total">
                                                                                                        <ItemStyle Width="100px" />
                                                                                                    </asp:BoundField>
                                                                                                </Columns>
                                                                                                <EditRowStyle BackColor="#2461BF" />
                                                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                <RowStyle BackColor="#EFF3FB" />
                                                                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                            </asp:GridView>
                                                                                        </asp:Panel>
                                                                                        <%--<div style="width: 820px; height: 150px; overflow: scroll;">--%></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <table style="width: 100%;">
                                                                                            <tr>
                                                                                                <td>Totales</td>
                                                                                                <td>Capital</td>
                                                                                                <td>Interes</td>
                                                                                                <td>Pago</td>
                                                                                                <td>Rubros</td>
                                                                                                <td>Total</td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>&nbsp;</td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtCapitalAmortizacion" runat="server" ReadOnly="True" Width="100px"></asp:TextBox></td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtInteresAmortizacion" runat="server" ReadOnly="True" Width="100px"></asp:TextBox></td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txPagoAmortizacion" runat="server" ReadOnly="True" Width="100px"></asp:TextBox></td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtRubrosAmortizacion" runat="server" ReadOnly="True" Width="100px"></asp:TextBox></td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtTotalAmortizacion" runat="server" ReadOnly="True" Width="100px"></asp:TextBox></td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                        <td valign="top">
                                                                            <table style="width: 100%;">
                                                                                <tr>
                                                                                    <td>&#160;&#160; </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;</td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;</td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;</td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </fieldset>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <div style="width: 100%; height: 100px; overflow: scroll;">
                                                                <asp:GridView ID="grdRubrosAdicionales" runat="server" CellPadding="4" ForeColor="#333333"
                                                                    GridLines="None" AutoGenerateColumns="False" Height="38px" CssClass="mGrid">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Cod">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblCODIGO_OT_RUB_AD" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_OT_RUB_AD")%>'
                                                                                    runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Descripcion">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDESCRIPCION" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%>'
                                                                                    runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Prod Capta">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblCODIGO_PRODUCTO_CAPTA" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO_CAPTA") %>'
                                                                                    runat="server"></asp:Label><asp:DropDownList ID="cmbCODIGO_PRODUCTO_CAPTA" Visible='<%# DataBinder.Eval(Container.DataItem, "TIPO_CTA").Equals("S") ? 
                                                                                                                   Convert.ToDouble(DataBinder.Eval(Container.DataItem, "VALOR_TOTAL_DIST_CANSOL")) > 0 ? true : false : false%> '
                                                                                        runat="server" Width="200px" AutoPostBack="True" OnSelectedIndexChanged="cmbCODIGO_PRODUCTO_CAPTA_SelectedIndexChanged">
                                                                                        <%--: false --%>
                                                                                    </asp:DropDownList>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="#Cuenta">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblCUEN_NUMERO_CUENTA" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%>'
                                                                                    runat="server"></asp:Label><asp:DropDownList ID="cmbCUEN_NUMERO_CUENTA" Visible="false"
                                                                                        runat="server" Width="100px">
                                                                                    </asp:DropDownList>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Tipo">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblPORC_VALOR" Text='<%# DataBinder.Eval(Container.DataItem, "PORC_VALOR")%>'
                                                                                    runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Valor">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblVALOR" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR")%>'
                                                                                    runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Total Flat">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblVALOR_TOTAL_FLAT" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_TOTAL_FLAT")%>'
                                                                                    runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="T.DT Cansol">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblVALOR_TOTAL_DIST_CANSOL" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_TOTAL_DIST_CANSOL")%>'
                                                                                    runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="T.DT Sal Cap">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblVALOR_TOTAL_DIST_SALCAP" Text='<%# DataBinder.Eval(Container.DataItem, "VALOR_TOTAL_DIST_SALCAP")%>'
                                                                                    runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Tipo Cta">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblTIPO_CTA" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CTA")%>'
                                                                                    runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="" Visible="false">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblFORMA_APLICA" Text='<%# DataBinder.Eval(Container.DataItem, "FORMA_APLICA")%>'
                                                                                    runat="server"></asp:Label><asp:Label ID="lblTABLA" Text='<%# DataBinder.Eval(Container.DataItem, "TABLA")%>'
                                                                                        runat="server"></asp:Label><asp:Label ID="lblCAMPO" Text='<%# DataBinder.Eval(Container.DataItem, "CAMPO")%>'
                                                                                            runat="server"></asp:Label><asp:Label ID="lblTIPO_CALCULO" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CALCULO")%>'
                                                                                                runat="server"></asp:Label><asp:Label ID="lblCUE_CODIGO" Text='<%# DataBinder.Eval(Container.DataItem, "CUE_CODIGO")%>'
                                                                                                    runat="server"></asp:Label><asp:Label ID="lblMODIFICA_VALOR" Text='<%# DataBinder.Eval(Container.DataItem, "MODIFICA_VALOR")%>'
                                                                                                        runat="server"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                                <%--<asp:Panel ID="Panel10" runat="server" Height="100px" Width="100%" ScrollBars="Vertical">--%>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <fieldset style="width: 300px">
                                                                <legend>TASAS</legend><%--class="fieldSetCierreCaja"--%>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td class="etiquetaFormulario">Tasa Efectiva </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtTasaEfectiva" runat="server" Width="50px" CssClass="configuracionControles"></asp:TextBox></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="etiquetaFormulario">Tasa de Interes </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtTasaIntREal" runat="server" Width="50px" CssClass="configuracionControles"></asp:TextBox></td>
                                                                    </tr>
                                                                </table>
                                                            </fieldset>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <table>
                                                                <tr>
                                                                    <td class="etiquetaFormulario">Total de Falt========&gt; </td>
                                                                    <td class="etiquetaFormulario">
                                                                        <asp:TextBox ID="txtTotFalt" runat="server" ReadOnly="True" Width="70px"></asp:TextBox>&#160;&#160;&#160; </td>
                                                                    <td class="etiquetaFormulario">Total de Cansol========&gt; </td>
                                                                    <td class="etiquetaFormulario">
                                                                        <asp:TextBox ID="txtTotCansol" runat="server" ReadOnly="True" Width="70px"></asp:TextBox>&#160;&#160; </td>
                                                                    <td class="etiquetaFormulario">Total de Saldo Capital========&gt; </td>
                                                                    <td class="etiquetaFormulario">
                                                                        <asp:TextBox ID="txtTotSalCap" runat="server" ReadOnly="True" Width="70px"></asp:TextBox></td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel4" runat="server" HeaderText="FLUJO DE CAJA" CssClass="PanelEst">
                                <HeaderTemplate>FLUJO DE CAJA</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                        <ContentTemplate>
                                            <div style="width: 100%; height: 550px; overflow: scroll;">
                                                <fieldset style="width: 97%">
                                                    <legend>DETALLE FLUJO CAJA MENSUAL FAMILIAR</legend>
                                                    <table style="width: 50%;">
                                                        <%--MODIFICADO ORI.100%--%><tr>
                                                            <td class="auto-style41">
                                                                <table style="width: 50%;">
                                                                    <tr>
                                                                        <td colspan="4" class="etiquetaFormulario">MONTOS APROXIMADOS DE ENDEUDAMIENTO Y CUOTA A PAGAR&#160; </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td class="etiquetaFormulario">Monto Total de Endeudamiento: </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtTotalEndeudamiento" runat="server"></asp:TextBox></td>
                                                                        <td class="etiquetaFormulario">Cuota Mensual </td>
                                                                        <td>
                                                                            <asp:TextBox ID="txtCuotaMensual" runat="server"></asp:TextBox></td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="auto-style41">
                                                                <fieldset class="FiSetSC">
                                                                    <legend>NEGOCIOS DEL SOCIO</legend>
                                                                    <table style="width: 50%">
                                                                        <tr>
                                                                            <td class="auto-style54">Tiene Negocio<asp:CheckBox ID="chkTieneNegocio" runat="server" AutoPostBack="True"
                                                                                Text="SI/NO" OnCheckedChanged="chkTieneNegocio_CheckedChanged" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="auto-style54">
                                                                                <asp:Panel ID="Panel5" runat="server" Width="999px">
                                                                                    <div style="width: 100%; height: 130px; overflow: scroll;">
                                                                                        <%--SE MODIFICO EL style Y height: ORI.style="width: 100%; height: 200px;--%><asp:GridView ID="grdNegocio" runat="server" AutoGenerateColumns="False"
                                                                                            CellPadding="4" ForeColor="#333333" GridLines="None" Width="50px" CssClass="mGrid">
                                                                                            <AlternatingRowStyle BackColor="White" />
                                                                                            <Columns>
                                                                                                <asp:TemplateField HeaderText="Num">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblSec" runat="server"
                                                                                                            Text='<%# DataBinder.Eval(Container.DataItem, "RowNumber")%>'>
                                                                                                        </asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Actividad">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:DropDownList ID="cmbActividad" Width="150px" runat="server"></asp:DropDownList>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Tamaño">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:DropDownList ID="cmbTamano" Width="100px" runat="server">
                                                                                                            <asp:ListItem Value="G">Grande</asp:ListItem>
                                                                                                            <asp:ListItem Value="M">Mediano</asp:ListItem>
                                                                                                            <asp:ListItem Value="P">Pequeño</asp:ListItem>
                                                                                                        </asp:DropDownList>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Tipo">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:DropDownList ID="cmbTipo" Width="100px" runat="server"></asp:DropDownList>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Ventas">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:TextBox ID="txtVentas" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtVentas"
                                                                                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                        </asp:FilteredTextBoxExtender>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Ctas x Cobrar">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:TextBox ID="txtCtasxCobrar" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" TargetControlID="txtCtasxCobrar"
                                                                                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                        </asp:FilteredTextBoxExtender>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Compr/Cost.V">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:TextBox ID="txtComprasCost" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" TargetControlID="txtComprasCost"
                                                                                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                        </asp:FilteredTextBoxExtender>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="ManoOb. Directa">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:TextBox ID="txtManoObraDirecta" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" TargetControlID="txtManoObraDirecta"
                                                                                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                        </asp:FilteredTextBoxExtender>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Gast. Empresa">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:TextBox ID="txtGastosEmpresa" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" TargetControlID="txtGastosEmpresa"
                                                                                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                        </asp:FilteredTextBoxExtender>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Deudas Empresa">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:TextBox ID="txtDeudaEmpresa" onblur="NewFila()" Width="70px" runat="server"></asp:TextBox><asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" TargetControlID="txtDeudaEmpresa"
                                                                                                            FilterType="Custom, Numbers" ValidChars="." runat="server">
                                                                                                        </asp:FilteredTextBoxExtender>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:TemplateField HeaderText="Actividad">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:DropDownList ID="cmbActividad1" Width="150px" runat="server">
                                                                                                            <asp:ListItem Value="P">Primario</asp:ListItem>
                                                                                                            <asp:ListItem Value="S">Segundario</asp:ListItem>
                                                                                                        </asp:DropDownList>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>
                                                                                                <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                                                                            </Columns>
                                                                                            <EditRowStyle BackColor="#2461BF" />
                                                                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                            <RowStyle BackColor="#EFF3FB" />
                                                                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                        </asp:GridView>
                                                                                    </div>
                                                                                </asp:Panel>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="auto-style54">
                                                                                <asp:Panel ID="Panel6" runat="server">
                                                                                    <table style="width: 86%;">
                                                                                        <%--SE MODIFICO ORI.100%--%><tr>
                                                                                            <td>&nbsp;</td>
                                                                                            <td class="etiquetaFormulario">Ventas</td>
                                                                                            <td class="etiquetaFormulario">Ctas X Cobrar</td>
                                                                                            <td class="etiquetaFormulario">Compra / Costos</td>
                                                                                            <td class="etiquetaFormulario">Valor Mano Directo</td>
                                                                                            <td class="etiquetaFormulario">Gasto Empresa</td>
                                                                                            <td class="etiquetaFormulario">Deuda Empresa</td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="etiquetaFormulario">Totales=========&gt;</td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblTotalVentas" runat="server"></asp:Label></td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblTotalCtasCobrar" runat="server"></asp:Label></td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblTotalComprarCosto" runat="server"></asp:Label></td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblTotalManoDirecto" runat="server"></asp:Label></td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblTotalGastoEmpresa" runat="server"></asp:Label></td>
                                                                                            <td>
                                                                                                <asp:Label ID="lblTotalDeudaEmpresa" runat="server"></asp:Label></td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </asp:Panel>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="auto-style54">
                                                                                <table style="width: 86%;">
                                                                                    <%--MODIFICADO ORI.100%--%><tr>
                                                                                        <td class="etiquetaFormulario">INGRESOS</td>
                                                                                        <td class="etiquetaFormulario">GASTOS</td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td valign="top">
                                                                                            <div style="width: 100%; height: 130px; overflow: scroll;">
                                                                                                <%--MODIFICADO ORI.style="width: 100%; height: 200px;--%><asp:GridView Width="100%" ID="grdIngresos" runat="server" AutoGenerateColumns="False"
                                                                                                    CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid" EmptyDataText="No hay Datos...">
                                                                                                    <AlternatingRowStyle BackColor="White" />
                                                                                                    <Columns>
                                                                                                        <asp:BoundField DataField="codigo" HeaderText="Cod" />
                                                                                                        <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Ingreso" />
                                                                                                        <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                                                        <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                                                                        <asp:ButtonField CommandName="eliminar" Visible="false" Text="Eliminar" />
                                                                                                    </Columns>
                                                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                                </asp:GridView>
                                                                                            </div>
                                                                                        </td>
                                                                                        <td valign="top">
                                                                                            <div style="width: 100%; height: 130px; overflow: scroll;">
                                                                                                <%--MODIFICADO ORI. style="width: 100%; height: 200px;--%><asp:GridView Width="100%" ID="grdEgresos" runat="server" AutoGenerateColumns="False"
                                                                                                    CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid" EmptyDataText="No hay Datos...">
                                                                                                    <AlternatingRowStyle BackColor="White" />
                                                                                                    <Columns>
                                                                                                        <asp:BoundField DataField="codigo" HeaderText="Cod" />
                                                                                                        <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Egreso" />
                                                                                                        <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                                                        <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                                                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar" Visible="false" />
                                                                                                    </Columns>
                                                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                                                </asp:GridView>
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="etiquetaFormulario">TOTAL INGRESOS&nbsp; =======&gt;&nbsp;
                                                                                                <asp:Label ID="lblTotalIngresos" runat="server"></asp:Label></td>
                                                                                        <td class="etiquetaFormulario">TOTAL GASTOS&nbsp; =======&gt;&nbsp;
                                                                                                <asp:Label ID="lblTotalGastos" runat="server"></asp:Label></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table style="width: 75%;">
                                                                                                <%--MODIFICADO ORI.100%--%><tr>
                                                                                                    <td>&nbsp;</td>
                                                                                                    <td class="etiquetaFormulario">INDICADORES</td>
                                                                                                </tr>
                                                                                                <tr>
                                                                                                    <td align="center" class="style18">&nbsp;</td>
                                                                                                    <td class="style18">
                                                                                                        <table style="width: 100%;">
                                                                                                            <tr>
                                                                                                                <td class="etiquetaFormulario">TOTAL INGRESOS GENERAL ======&gt;<asp:Label ID="lblTotalIngresosGeneral"
                                                                                                                    runat="server"></asp:Label></td>
                                                                                                                <td class="etiquetaFormulario">SALDO NETO ======&gt;<asp:Label ID="lblSaldoNeto" runat="server"></asp:Label></td>
                                                                                                                <td class="etiquetaFormulario">UTILIDADNETA ======&gt;<asp:Label ID="lblUtilidadNeta" runat="server"></asp:Label></td>
                                                                                                            </tr>
                                                                                                        </table>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </fieldset>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </fieldset>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel5" runat="server" HeaderText="TabPanel5" CssClass="PanelEst">
                                <HeaderTemplate>INF. FINANCIERA</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                        <ContentTemplate>
                                            <fieldset class="fieldSetCierreCaja">
                                                <legend>SITUACION PATRIMONIAL</legend>
                                                <table style="width: 100%;">
                                                    <tr>
                                                        <td class="etiquetaFormulario">ACTIVOS (BIENES QUE POSEE)</td>
                                                        <td rowspan="2" valign="top" class="etiquetaFormulario" cssclass="configuracionControles">PATRIMONIO<br />
                                                            <asp:Label ID="lblTotalPatrimonio" runat="server" Text=""></asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 56%">
                                                            <div style="width: 100%; height: 130px; overflow: scroll;">
                                                                <asp:GridView ID="grdActivos" Width="100%" runat="server" AutoGenerateColumns="False"
                                                                    CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid" EmptyDataText="No hay Datos...">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="codigo" HeaderText="Codigo" />
                                                                        <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Activo" />
                                                                        <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                        <asp:BoundField DataField="observacion" HeaderText="Observaciones" />
                                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar" Visible="false" />
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="etiquetaFormulario">TOTAL ACTIVOS ======&gt;<asp:Label ID="lblTotalActivos" runat="server"></asp:Label></td>
                                                        <td>&nbsp;</td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;</td>
                                                        <td>&nbsp;</td>
                                                    </tr>
                                                    <tr>
                                                        <td class="etiquetaFormulario">PASIVOS (DEUDAS QUE TIENE)</td>
                                                        <td rowspan="2" valign="bottom">&nbsp;</td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div style="width: 100%; height: 130px; overflow: scroll;">
                                                                <%--MODIFICADO ORI.height: 200px;--%><asp:GridView Width="100%" ID="grdPasivos" runat="server" AutoGenerateColumns="False"
                                                                    CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid" EmptyDataText="No hay Datos...">
                                                                    <AlternatingRowStyle BackColor="White" />
                                                                    <Columns>
                                                                        <asp:BoundField DataField="codigo" HeaderText="Codigo" />
                                                                        <asp:BoundField DataField="descripcion" HeaderText="Descripcion del Pasivo" />
                                                                        <asp:BoundField DataField="valor" HeaderText="Valor" />
                                                                        <asp:BoundField DataField="observacion" HeaderText="Observaciones" />
                                                                        <asp:ButtonField CommandName="eliminar" Text="Eliminar" Visible="false" />
                                                                    </Columns>
                                                                    <EditRowStyle BackColor="#2461BF" />
                                                                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                    <RowStyle BackColor="#EFF3FB" />
                                                                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                </asp:GridView>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="etiquetaFormulario">TOTAL PASIVOS ======&gt;<asp:Label ID="lblTotalPasivos" runat="server"></asp:Label></td>
                                                        <td>&nbsp;</td>
                                                    </tr>
                                                    <tr>
                                                        <td class="auto-style47"></td>
                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel6" runat="server" HeaderText="TabPanel6" CssClass="PanelEst">
                                <HeaderTemplate>FLUJO DE PRODUCCION</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                        <ContentTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td class="etiquetaFormulario">TIPOS DE PRODUCCION </td>
                                                    <td class="etiquetaFormulario">INGRESOS DE PRODUCCION</td>
                                                </tr>
                                                <tr>
                                                    <td valign="top">
                                                        <table style="width: 75%;">
                                                            <tr>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div style="width: 100%; height: 135px; overflow: scroll;">
                                                                        <asp:GridView ID="grdTipoProduccion" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdTipoProduccion_RowCommand" Width="100%" CssClass="mGrid">
                                                                            <AlternatingRowStyle BackColor="White" />
                                                                            <Columns>
                                                                                <asp:TemplateField HeaderText="Codigo">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblCodigoProduccion" Text='<%# Eval("codigo_tipo_produccion") %>' runat="server"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="descripcion">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblNombreProduccion" Text='<%# Eval("descripcion") %>' runat="server"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:ButtonField CommandName="salir" Text="Seleccionar" ItemStyle-Width="100px" />
                                                                            </Columns>
                                                                            <EditRowStyle BackColor="#2461BF" />
                                                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                            <RowStyle BackColor="#EFF3FB" />
                                                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="etiquetaFormulario">CLASIFICACION COSTOS</td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblCodigoProduccion" runat="server"></asp:Label><asp:Label ID="lblNombreProduccion" runat="server"></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div style="width: 90.8%; height: 135px; overflow: scroll;">
                                                                        <asp:GridView ID="grdClasificacionCostos" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" OnRowCommand="grdClasificacionCostos_RowCommand" Width="100%" CssClass="mGrid">
                                                                            <AlternatingRowStyle BackColor="White" />
                                                                            <Columns>
                                                                                <asp:TemplateField HeaderText="Codigo">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblCodigoClasificacionCostos" runat="server" Text='<%# Eval("codigo_clasificacion_costos") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
                                                                                <asp:ButtonField CommandName="salir" ItemStyle-Width="100px" Text="Seleccionar" />
                                                                            </Columns>
                                                                            <EditRowStyle BackColor="#2461BF" />
                                                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                            <RowStyle BackColor="#EFF3FB" />
                                                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td valign="top">
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td>&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div style="width: 100%; height: 135px; overflow: scroll;">
                                                                        <asp:GridView ID="grdIngresosProduccionEditable" Width="100%" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid">
                                                                            <AlternatingRowStyle BackColor="White" />
                                                                            <Columns>
                                                                                <asp:TemplateField HeaderText="Ord.">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblOrderProd" Text='<%# Eval("ORDEN_CUOTA") %>' runat="server"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Fecha">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblFechaProd" Text='<%# Eval("fecha_pago") %>' runat="server"></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Cant.">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtCantProd" Text='<%# Eval("CANTIDAD") %>' onblur="concatenar()" runat="server" Width="50px"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="U.M.">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtUMProd" Text='<%# Eval("UNIDAD_MEDIDA") %>' runat="server" Width="50px"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Per. M.">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtPerMesProd" Text='<%# Eval("CANTIDAD_PERIODO_MES") %>' onblur="concatenar()" runat="server" Width="70px"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Precio">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtPreProd" Text='<%# Eval("PRECIO") %>' runat="server" onblur="concatenar()" Width="70px"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Ing. Ventas">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="lblIngVentasProd" Text='<%# Eval("TOTAL") %>' ReadOnly="true" runat="server"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <EditRowStyle BackColor="#2461BF" />
                                                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                            <RowStyle BackColor="#EFF3FB" />
                                                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="text-align: center">&nbsp;</td>
                                                            </tr>
                                                            <tr>
                                                                <td class="etiquetaFormulario">COSTOS DE PRODUCCION</td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblCodigoCostProduccion" runat="server"></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div style="width: 100%; height: 121px; overflow: scroll;">
                                                                        <asp:GridView ID="grdCostosProducionEditable" Width="100%" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" CssClass="mGrid">
                                                                            <AlternatingRowStyle BackColor="White" />
                                                                            <Columns>
                                                                                <asp:TemplateField HeaderText="Ord">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblOrdCostProd" runat="server" Text='<%# Eval("ORDEN_CUOTA") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Fecha">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="lblFechaCostProd" runat="server" Text='<%# Eval("fecha_pago") %>'></asp:Label>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Costos">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtCostosCostosProd" runat="server" Text='<%# Eval("costos_produccion") %>' Width="70px"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                            <EditRowStyle BackColor="#2461BF" />
                                                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                            <RowStyle BackColor="#EFF3FB" />
                                                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                                        </asp:GridView>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;</td>
                                                    <td style="text-align: center">&nbsp;</td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style48"></td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel7" runat="server" HeaderText="TabPanel7" CssClass="PanelEst">
                                <HeaderTemplate>INFORME TECNICO</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                        <ContentTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>
                                                        <fieldset class="fieldSetCierreCaja">
                                                            <legend>INFORME TECNICO</legend>
                                                            <table>
                                                                <tr>
                                                                    <td valign="top">
                                                                        <table>
                                                                            <tr>
                                                                                <td>Oficial de Crédito</td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtCodigoOficialCredito" runat="server" AutoPostBack="True" Width="40px"></asp:TextBox>
                                                                                    <asp:DropDownList ID="cmbOficialCredito" runat="server"
                                                                                        OnSelectedIndexChanged="cmbOficialCredito_SelectedIndexChanged"
                                                                                        Width="300px" AutoPostBack="True">
                                                                                    </asp:DropDownList>
                                                                                    <br />
                                                                                    <asp:Label ID="lblMenOficialCredito" runat="server" ForeColor="#FF6600"></asp:Label>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>Observaciones</td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtObservaciones1" runat="server" Width="350px" Height="50px" TextMode="MultiLine"></asp:TextBox></td>

                                                                            </tr>
                                                                            <tr>
                                                                                <td></td>
                                                                                <td colspan="2">
                                                                                    <asp:TextBox ID="txtObservaciones2" runat="server" Width="350px" Height="50px" TextMode="MultiLine"></asp:TextBox>
                                                                                </td>
                                                                            </tr>

                                                                            <tr>
                                                                                <td></td>
                                                                                <td>
                                                                                    <asp:Label ID="lblMensajeGrabarInfTec" runat="server" Style="font-weight: 700; font-size: medium"></asp:Label>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                    <td valign="top">
                                                                        <table>
                                                                            <tr>
                                                                                <td>
                                                                                    <asp:Label ID="Label16" runat="server" Text="Excepciones de Crédito" Font-Bold="True" Font-Size="12pt"></asp:Label>
                                                                                    <div id="divScroll" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                                                                                        <asp:GridView ID="grdExcepciones" runat="server" AutoGenerateColumns="False" CssClass="mGrid">
                                                                                            <Columns>
                                                                                                <asp:TemplateField HeaderText="Codigo">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblCodigoExceptionGRDEXCEP" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_EXCEPCION")%> ' runat="server"></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>

                                                                                                <asp:TemplateField HeaderText="Descripción">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblDescripcionGRDEXCEP" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> ' runat="server"></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>

                                                                                                <asp:TemplateField HeaderText="Estado">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:Label ID="lblEstadoGRDEXCEP" Text='<%# DataBinder.Eval(Container.DataItem, "ESTADO")%> ' runat="server"></asp:Label>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>

                                                                                                <asp:TemplateField HeaderText="Observaciones">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:TextBox ID="txtObservacionesGRDEXCEP" Height="50px" Enabled="false" TextMode="MultiLine" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> ' runat="server"></asp:TextBox>
                                                                                                    </ItemTemplate>
                                                                                                </asp:TemplateField>

                                                                                                <asp:TemplateField HeaderText="S">
                                                                                                    <ItemTemplate>
                                                                                                        <asp:CheckBox ID="chkSelecciona" runat="server" AutoPostBack="true" Checked='<%# DataBinder.Eval(Container.DataItem, "EXISTE").ToString() != "0"   ? true : false %> ' />
                                                                                                    </ItemTemplate>
                                                                                                    <HeaderStyle Width="20px" />
                                                                                                </asp:TemplateField>

                                                                                            </Columns>
                                                                                        </asp:GridView>
                                                                                    </div>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </fieldset>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="etiquetaFormulario">ANALISIS DE LAS 5 DE CRÉDITO</td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div style="width: 100%; height: 126px; overflow: scroll;">
                                                            <asp:GridView ID="grdCincoCredito" Width="100%" runat="server" CellPadding="4" ForeColor="#333333"
                                                                GridLines="None" AutoGenerateColumns="False" CssClass="mGrid">
                                                                <AlternatingRowStyle BackColor="White" />
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Codigo">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtCodigo" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_cinco_cs")%> '
                                                                                runat="server" ReadOnly="True" Width="70px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Aspecto">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtAspecto" Text='<%# DataBinder.Eval(Container.DataItem, "DESCRIPCION")%> '
                                                                                runat="server" ReadOnly="True" Width="300px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Observación">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtObservacion" Text='<%# DataBinder.Eval(Container.DataItem, "OBSERVACIONES")%> '
                                                                                runat="server" Width="350px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EditRowStyle BackColor="#2461BF" />
                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                <RowStyle BackColor="#EFF3FB" />
                                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="etiquetaFormulario">SCORE DE CREDITO</td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div style="width: 100%; height: 132px; overflow: scroll;">
                                                            <asp:GridView ID="grdScore" Width="100%" runat="server" CellPadding="4" ForeColor="#333333"
                                                                GridLines="None" AutoGenerateColumns="False" CssClass="mGrid">
                                                                <AlternatingRowStyle BackColor="White" />
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Codigo">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtCodigo" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_tipo_acreedor")%> '
                                                                                runat="server" ReadOnly="true" Width="60px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Tipo Acreedor">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtTipoAcreedor" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion_tipo_acreedor")%> '
                                                                                runat="server" ReadOnly="true" Width="300px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="# Acre">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtNumAcre" Text='<%# DataBinder.Eval(Container.DataItem, "numero_creditos")%> '
                                                                                runat="server" Width="50px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Saldo Deuda">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtSaldoDeuda" Text='<%# DataBinder.Eval(Container.DataItem, "saldo")%> '
                                                                                runat="server" Width="50px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Deuda Directa">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtDeudaDirecta" Text='<%# DataBinder.Eval(Container.DataItem, "deuda")%> '
                                                                                runat="server" Width="50px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Deuda Indirecta">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtDeudaIndirecta" Text='<%# DataBinder.Eval(Container.DataItem, "tipo_deuda")%> '
                                                                                runat="server" Width="50px"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Calificación Credito">
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList ID="cmbCalificar" Text='<%# DataBinder.Eval(Container.DataItem, "calificacion_act")%> '
                                                                                runat="server" Width="70px">
                                                                                <asp:ListItem>A</asp:ListItem>
                                                                                <asp:ListItem>B</asp:ListItem>
                                                                                <asp:ListItem>C</asp:ListItem>
                                                                                <asp:ListItem>D</asp:ListItem>
                                                                                <asp:ListItem>E</asp:ListItem>
                                                                                <asp:ListItem>F</asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EditRowStyle BackColor="#2461BF" />
                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                <RowStyle BackColor="#EFF3FB" />
                                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="etiquetaFormulario">TOTALES=================&gt;</td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 100%;">
                                                            <tr>
                                                                <td class="etiquetaFormulario">Codigo Score</td>
                                                                <td class="etiquetaFormulario">Calf A</td>
                                                                <td class="etiquetaFormulario">Calf B</td>
                                                                <td class="etiquetaFormulario">Calf C</td>
                                                                <td class="etiquetaFormulario">Calf D</td>
                                                                <td class="etiquetaFormulario">Calf E</td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtCodigoScore" runat="server" CssClass="configuracionControles"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="txtCalfA" runat="server" CssClass="configuracionControles"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="txtCalfB" runat="server" CssClass="configuracionControles"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="txtCalfC" runat="server" CssClass="configuracionControles"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="txtCalfD" runat="server" CssClass="configuracionControles"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="txtCalfE" runat="server" CssClass="configuracionControles"></asp:TextBox></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style49"></td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>
                            <asp:TabPanel ID="TabPanel8" runat="server" HeaderText="TabPanel8" CssClass="PanelEst">
                                <HeaderTemplate>HIST. CREDITO</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                        <ContentTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td>&nbsp;&nbsp;</td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div style="width: 100%; height: 130px; overflow: scroll;">
                                                            <%--MODIFICADO ORI.height: 200px; --%><asp:GridView ID="grdHistCabecera" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False" OnRowCommand="grdHistCabecera_RowCommand" Width="100%" CssClass="mGrid" EmptyDataText="No hay registro de creditos...">
                                                                <AlternatingRowStyle BackColor="White" />
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Producto" DataField="producto" />
                                                                    <asp:TemplateField HeaderText="# Credito">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblNumCredito" Text='<%# DataBinder.Eval(Container.DataItem, "NUMERO_CREDITO")%> ' runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField HeaderText="Cant. Sol." DataField="CANT_SOLI" />
                                                                    <asp:BoundField HeaderText="T. dias Mora" DataField="TOT_DIAS_MORA" />
                                                                    <asp:BoundField HeaderText="Estado" DataField="estado" />
                                                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                                                        <ControlStyle ForeColor="#000099" />
                                                                        <ItemStyle Width="80px" />
                                                                    </asp:ButtonField>
                                                                </Columns>
                                                                <EditRowStyle BackColor="#2461BF" />
                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                <RowStyle BackColor="#EFF3FB" />
                                                                <SelectedRowStyle BackColor="Yellow" Font-Bold="True" ForeColor="#333333" />
                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div style="width: 100%; height: 130px; overflow: scroll;">
                                                            <%--MODIFICADO ORI.height: 200px;--%><asp:GridView ID="grdHistDetalle" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333" GridLines="None" Width="100%" CssClass="mGrid" EmptyDataText="No existe registro del detalle de credito...">
                                                                <AlternatingRowStyle BackColor="White" />
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="No" DataField="ORDENCAL">
                                                                        <HeaderStyle Width="10px" />
                                                                        <ItemStyle Width="10px" />
                                                                    </asp:BoundField>
                                                                    <asp:BoundField HeaderText="F. Inicial" DataField="FECINICAL" />
                                                                    <asp:BoundField HeaderText="F. Final" DataField="FECFINCAL" />
                                                                    <asp:BoundField HeaderText="Saldo" DataField="SALDO" />
                                                                    <asp:BoundField HeaderText="Capital" DataField="CAPITAL" />
                                                                    <asp:BoundField HeaderText="Interes" DataField="INTERES" />
                                                                    <asp:BoundField HeaderText="Dias Mora" DataField="DIASMORACAL" />
                                                                    <asp:BoundField HeaderText="Mora" DataField="MORA" />
                                                                    <asp:BoundField HeaderText="Rubros" DataField="RUBROS" />
                                                                    <asp:BoundField HeaderText="Total" DataField="total" />
                                                                    <asp:BoundField HeaderText="Est" DataField="ESTADOCAL">
                                                                        <ItemStyle Width="50px" />
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <EditRowStyle BackColor="#2461BF" />
                                                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                                                <RowStyle BackColor="#EFF3FB" />
                                                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                                                <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                                                <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="text-align: right" class="auto-style45">Total Créditos:&nbsp;&nbsp;&nbsp;
                                                            <asp:Label ID="lblTotalCreditos" runat="server"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td class="auto-style46"></td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>


                            <asp:TabPanel ID="TabPanel9" runat="server" HeaderText="TabPanel9" CssClass="PanelEst">
                                <HeaderTemplate>COLATERALES</HeaderTemplate>
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                                        <ContentTemplate>
                                            <table style="width: 100%;">
                                                <tr>
                                                    <td style="width: 200px" class="etiquetaFormulario">Ingrese El Numero de Cedula:</td>
                                                    <td>
                                                        <asp:TextBox ID="txtNumCedula" runat="server" CssClass="configuracionControles"></asp:TextBox><asp:Button ID="cmdProcesar" runat="server" OnClick="cmdProcesar_Click" Text="Procesar" CssClass="botonesFormularios" /></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="text-align: center;">
                                                        <asp:Label ID="lblMensajeCola" runat="server" Style="font-size: large; font-weight: 700"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <div style="width: 100%; height: 275px; overflow: scroll;">
                                                            <asp:GridView ID="grdColateral"
                                                                runat="server"
                                                                AutoGenerateColumns="False"
                                                                GridLines="None"
                                                                CssClass="mGrid"
                                                                Width="100%">
                                                                <AlternatingRowStyle CssClass="filaAlterna" />
                                                                <RowStyle CssClass="fila" />
                                                                <Columns>
                                                                    <asp:BoundField HeaderText="Fecha" DataField="fecha_credito" />
                                                                    <asp:BoundField HeaderText="Nombre" DataField="nombre" />
                                                                    <asp:BoundField HeaderText="Cant Sol" DataField="cant_soli" />
                                                                    <asp:BoundField HeaderText="Sal Cap" DataField="saldo_capital" />
                                                                    <asp:BoundField HeaderText="Producto" DataField="producto" />
                                                                    <asp:BoundField HeaderText="# Cuotas Mora" DataField="num_cuotas_en_mora" />
                                                                    <asp:BoundField HeaderText="Dias Tot Mora" DataField="TOTAL_DIAS_MORA" />
                                                                    <asp:BoundField HeaderText="# Credito" DataField="numero_credito" />
                                                                    <asp:BoundField HeaderText="Estado" DataField="estado" />
                                                                    <asp:BoundField HeaderText="Tipo Credito" DataField="PG" />
                                                                </Columns>
                                                                <FooterStyle CssClass="pieTabla" />
                                                                <HeaderStyle CssClass="cabeceraTabla" />
                                                                <PagerStyle CssClass="paginadorTabla" />
                                                                <SelectedRowStyle CssClass="filaSeleccionada" />
                                                                <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                                                <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                                                <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                                                <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                                            </asp:GridView>
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:TabPanel>

                            <asp:TabPanel ID="TabPanel10" runat="server" HeaderText="Impresion" CssClass="PanelEst">
                                <HeaderTemplate>IMPRESIÓN</HeaderTemplate>
                                <ContentTemplate>
                                    <fieldset>
                                        <legend>OPCIONES DE IMPRESIÓN</legend>
                                        <table style="width: 100%">
                                            <tr>
                                                <td>En caso de NO seleccionar esta opción, el documento irá directamente a la impresora: </td>
                                            </tr>
                                        </table>
                                        <table class="auto-style42">
                                            <tr>
                                                <td class="auto-style44" valign="top"><strong>
                                                    <asp:CheckBox ID="chkWord" runat="server" Text="Imprimir a Word"
                                                        Checked="True" /></strong></td>
                                                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                                                <td valign="top" style="width: 70%">
                                                    <label class="checkbox">
                                                        <input type="checkbox" id="useDefaultPrinter" checked="checked" /><strong>Impresora por defecto</strong>
                                                    </label>
                                                    <br />
                                                    <div id="loadPrinters">
                                                        <input type="button" onclick="javascript: jsWebClientPrint.getPrinters();" value="Cargar impresoras..." style="width: 122px" cssclass="botonesFormularios" /><br />
                                                    </div>
                                                </td>
                                                <td>
                                                    <div id="installedPrinters" style="visibility: hidden">
                                                        <br />
                                                        <label for="installedPrinterName">Seleccione una impresora instalada:</label>
                                                        <select name="installedPrinterName" id="installedPrinterName"></select>
                                                    </div>
                                                    <br />
                                                    <br />
                                                    <input id="Button1" type="button" style="font-size: 1px; width: 1px;" runat="server" onclick="javascript: jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());" value="Imprime Bloque de texto..." visible="False" />&nbsp;&nbsp;&nbsp;&nbsp;</input></input></td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                            </tr>
                                        </table>
                                    </fieldset>
                                </ContentTemplate>
                            </asp:TabPanel>
                        </asp:TabContainer>
                    </asp:Panel>
                </div>
            </div>

            <asp:LinkButton ID="LinkButton5" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender6" runat="server" BackgroundCssClass="ModalPopupBG"
                CancelControlID="btnCancelG" Drag="true" OkControlID="btnOkayG" OnCancelScript="CancelarG();"
                OnOkScript="NewExpanseOkayG();" PopupControlID="PanelG" TargetControlID="LinkButton5">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayG" value="Done" type="button" />
                <input id="btnCancelG" value="Cancel" type="button" />
            </div>

            <div id="PanelG" style="display: none;">
                <iframe id="Iframe5" runat="server" frameborder="0" scrolling="auto" class="col-10" style="position:fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <!--CARGA LOS DIFERENTES DOCUMENTOS-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position:fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
