<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="MantenimientoConceptosOT.aspx.cs" Inherits="configuraciones_MantenimientoOTConceptos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        function mostrarMensaje(me) {
            window.parent.document.getElementById('Hiddeni').value = me;
            window.parent.document.getElementById('btnOkayi').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }
    </script>

    <style type="text/css">
        .auto-style1 {
            width: 386px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="modal">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBoxPopup1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBoxPopup1" runat="server" />
            <div class="modal-container col-5">

                <div class="modal-header">
                    <div class="TitlebarLeft">
                        <h2>MANTENIMIENTO DE CONCEPTOS OT</h2>
                    </div>
                    <div class="TitlebarRight" onclick="cancel();">
                        <span class="fa fa-times-circle modal-close color-desire txt-big"></span>
                    </div>
                </div>
                <div class="modal-content">
                    <table width="100%">
                        <tr>
                            <td>
                                <table width="80%">
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label28" runat="server" Text="Moneda : " Visible="False"></asp:Label>
                                        </td>
                                        <td>

                                            <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" Visible="False">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="Label9" runat="server" Text="Código Transa.:"></asp:Label>

                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtCodTransaOT" runat="server" Width="50px" Enabled="False"></asp:TextBox>
                                            <asp:DropDownList ID="ddlTransaOT" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlTransaOT_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="Label2" runat="server" Text="Código Concepto:"></asp:Label>

                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtCodConceptoOT" runat="server" Width="50px"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="txtCodConceptoOT_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodConceptoOT" FilterType="Numbers">
                                            </asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="Label3" runat="server" Text="Descripción: "></asp:Label>

                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtDescrip" runat="server" Width="200px"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label5" runat="server" Text="Abreviado: "></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtAbreviado" runat="server" Width="90px"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="Label4" runat="server" Text="Visualiza:"></asp:Label>

                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlVisualiza" runat="server" AutoPostBack="True">
                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="Label6" runat="server" Text="Afecta Caja: "></asp:Label>

                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlAfectaCaja" runat="server" AutoPostBack="True">
                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="Label7" runat="server" Text="Contabiliza: "></asp:Label>

                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlContabiliza" runat="server" AutoPostBack="True">
                                                <asp:ListItem Value="S">SI</asp:ListItem>
                                                <asp:ListItem Value="N">NO</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <asp:Label ID="Label8" runat="server" Text="Id Transa.:"></asp:Label>

                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtIdTransa" runat="server" Width="50px" Enabled="False"></asp:TextBox>
                                            <asp:DropDownList ID="ddlIdTransa" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlIdTransa_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="left">
                                <table>
                                    <tr>
                                        <td align="center">                                     
                                                                                       
                                            <asp:Button ID="btnNuevoOtConcep" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevoOtConcep_Click" />
                                            
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">                                           
                                            <asp:Button ID="btnSaveOTConcep" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnSaveOTConcep_Click"/>
                                            
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">                                            
                                            <asp:Button ID="btnEliOTConce" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliOTConce_Click" />

                                          
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>

                    <table width="100%">
                        <tr>
                            <td align="center"></td>
                            <td align="center"></td>
                            <td align="center"></td>
                        </tr>
                    </table>
                    <table width="100%">
                        <tr>
                            <td>
                                <fieldset>
                                    <legend>Listado de los Conceptos</legend>
                                    <asp:Panel ID="Panel1" runat="server" Height="150px" ScrollBars="Vertical">
                                        <asp:GridView ID="grdListaConceptos" runat="server" AutoGenerateColumns="False" CssClass="mGrid" Width="100%" OnSelectedIndexChanged="grdListaConceptos_SelectedIndexChanged">
                                            <Columns>
                                                <asp:TemplateField HeaderText="C.OT.T">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodTransaOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_ot_transaccion")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="C.C.OT.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCodConOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "codigo_concepto_ot")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Descripción">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescripOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "descripcion")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Abreviado">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAbreviadoOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "abreviado")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="A.C.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAfecCajaOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "afecta_caja")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Conta.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblContaOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "contabiliza")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Visualiza">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblVisualizaOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "visualiza")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ID.Transa.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIdTransaOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "id_transa")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Des.ID.Transa.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDesIdTransaOTGRDOTCONCEP" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "CONCEPTO_ID_TRANSA")%> '></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="true" />

                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblElimina" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblDescripcionOpcion" runat="server" Visible="False"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
