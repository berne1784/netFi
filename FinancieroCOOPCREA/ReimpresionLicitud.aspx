<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ReimpresionLicitud.aspx.cs" Inherits="ReimpresionLicitud" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .auto-style40 {
            width: 292px;
        }

        .auto-style41 {
            width: 91px;
        }

        .auto-style42 {
            width: 331px;
        }

        .auto-style43 {
            width: 111px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <table width="100%">
                <tr>
                    <td align="center">

                        <asp:Label ID="Label1" runat="server" CssClass="etiquetaCabeceraFormulario" Text="REIMPRESION DE LICITUD"></asp:Label>

                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <table style="width: 100%;">
                            <tr>
                                <td style="width: 150px"><asp:Label ID="lblEtiSocio" runat="server" Text="SOCIO: "></asp:Label>
                                </td>
                                <td class="auto-style42">
                                    <asp:TextBox ID="txtCodSocio" runat="server" AutoPostBack="True" CssClass="configuracionControles" Font-Bold="True" OnTextChanged="txtCodSocio_TextChanged" Width="50px"></asp:TextBox>
                                    <asp:TextBox ID="txtNomSocio" runat="server" Width="250px" Enabled="False"></asp:TextBox>
                                </td>
                                <td rowspan="3" class="auto-style43">
                                    <asp:RadioButtonList ID="optOpcion" runat="server" OnSelectedIndexChanged="optOpcion_SelectedIndexChanged" AutoPostBack="True">
                                        <asp:ListItem Selected="True" Value="S">Socio</asp:ListItem>
                                        <asp:ListItem Value="F">Fecha</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                                <td rowspan="3">
                                    <asp:Button ID="cmdBuscar" runat="server" OnClick="cmdBuscar_Click" Text="Buscar" CssClass="botonesFormularios" Height="35px" Width="100px" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 150px"><asp:Label ID="lblEtiFecIni" runat="server" Text="FECHA INICIAL: "></asp:Label>
                                </td>
                                <td class="auto-style42">
                                    <asp:TextBox ID="txtFechaFactInicio" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaFactInicio_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image3" TargetControlID="txtFechaFactInicio">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 150px"><asp:Label ID="lblEtiFecFin" runat="server" Text="FECHA FINAL: "></asp:Label>
                                </td>
                                <td class="auto-style42">
                                    <asp:TextBox ID="txtFechaFactFinal" runat="server" CssClass="configuracionControles" Font-Bold="True" Width="90px" OnTextChanged="txtFechaFactFinal_TextChanged" AutoPostBack="True"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtFechaFactFinal_CalendarExtender" runat="server" Enabled="True" Format="dd/MM/yyyy" PopupButtonID="Image1" TargetControlID="txtFechaFactFinal">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/Calendar_scheduleHS.png" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 150px">&nbsp;</td>
                                <td class="auto-style42">&nbsp;</td>
                                <td class="auto-style43">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>

                        <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">
                            <asp:GridView ID="grdLicitud" runat="server" CssClass="mGrid" AutoGenerateColumns="False" EmptyDataText="No Existe Licitud de Fondos con los parametros especificados..." OnSelectedIndexChanged="grdLicitud_SelectedIndexChanged">
                                <Columns>
                                    <asp:TemplateField HeaderText="CODIGO SOCIO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodSocioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_SOCIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="# CUENTA">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNumCuentaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CUEN_NUMERO_CUENTA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="COD. PRODUCTO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodProdGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="SOCIO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNomSocio" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SOCIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="SALDO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSaldoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SALDO_TRANSA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="FECHA IMP.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFecImpGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "MOVI_FECHA_IMPRESION")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="USUARIO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUsuarioGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "USUARIO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SECUENCIA">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSecuenciaGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "SECUENCIA")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

<%--                                     <asp:TemplateField HeaderText="TIPO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO")%> '></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />

                                </Columns>
                            </asp:GridView>
                        </asp:Panel>

                    </td>
                </tr>
            </table>

              <!--------------MODAL PARA LICITUD DE FONDOS------------------>
     <div id="pnlConcep" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server"
                    height="400px" width="1000px" scrolling="auto"></iframe>
            </div>

    <div class="popup_Buttons" style="display: none">
                <input id="btnOkayCL" value="Done" type="button" />
                <input id="btnCancelC" value="Cancel" type="button" />
            </div>

   <asp:LinkButton ID="LinkButton3" runat="server" Text=".....conce...." style="display: none;"></asp:LinkButton>
        <asp:ModalPopupExtender ID="ModalPopupExtender4" 
            runat="server" 
            BackgroundCssClass="ModalPopupBG"
            CancelControlID="btnCancelC"
            OkControlID="btnOkayCL" 
            PopupControlID="pnlConcep"  
            Drag="true" 
            OnCancelScript="Cancelar1L();"  
            OnOkScript="NewExpanseOkay1L();"
            TargetControlID="LinkButton3">
        </asp:ModalPopupExtender>
    <!--------------------------------------------->
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
