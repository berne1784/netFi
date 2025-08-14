<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPopup.master" CodeFile="BuscaRubrosNomina.aspx.cs" Inherits="Nomina_BuscaRubrosNomina"  UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <link href="https://fonts.googleapis.com/css?family=Open+Sans:300,400,600,700" rel="stylesheet" />
    <link href="../Styles/superb.css" rel="stylesheet" />
    <link href="../Styles/font.css" rel="stylesheet" />
    <link href="../Styles/colors.css" rel="stylesheet" />

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(mecodigo, me, codigo, texto) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById('btnOkay').click();
        }
        function cancel() {
            window.parent.document.getElementById('btnCancel').click();
        }
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>

            <div class="modal">
                <div class="modal-container">
                    <div class="modal-header">
                        <h3>BUSQUEDA DE RUBROS</h3>
                        <span class="fa fa-times-circle color-desire txt-big modal-close" onclick="cancel();"></span>
                    </div>

                    <div class="modal-content">
                        <div style="max-height: 330px; width: 780px;" class="scroll-y">
                            <asp:GridView ID="grdRubros" runat="server" AutoGenerateColumns="False" CssClass="table col-10" OnRowCommand="grdRubros_RowCommand" EmptyDataText="No existe registro de Rubros...">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod.Rub.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigoRubGRDRUB" runat="server" Text='<%# Eval("rub_codigo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Rub.Descripción">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRubDescripcionGRDRUB" runat="server" Text='<%# Eval("rub_descripcion") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Rub.Abreviado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRubAbreviadoGRDRUB" runat="server" Text='<%# Eval("rub_abreviado") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cuenta Conta.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRubCuentaContableGRDRUB" runat="server" Text='<%# Eval("rub_cuenta_contable") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="D/C">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRubDebitoCreditoGRDRUB" runat="server" Text='<%# Eval("rub_debito_credito") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                </Columns>
                                <HeaderStyle CssClass="table-header color-white bg-high-blue" />
                            </asp:GridView>
                        </div>
                    </div>

                <!--Fin modal container-->
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
