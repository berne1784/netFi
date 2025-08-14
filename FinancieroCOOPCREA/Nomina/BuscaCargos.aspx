<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterFormasPopup.master" CodeFile="BuscaCargos.aspx.cs" Inherits="Nomina_BuscaCargos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../fuentes/open_sans.css" rel="stylesheet" />
    <link href="../Styles/superb.css" rel="stylesheet" />
    <link href="../Styles/font.css" rel="stylesheet" />
    <link href="../Styles/colors.css" rel="stylesheet" />

    <script language="javascript" type="text/javascript">
        function mostrarMensaje(mecodigo, me, sRemuneracion, sTipoCargo, sVinculado, codigo, texto, sremu, tipoCargo, esvinculado) {
            window.parent.document.getElementById(codigo).value = mecodigo;
            window.parent.document.getElementById(texto).value = me;
            window.parent.document.getElementById(sremu).value = sRemuneracion; 
            window.parent.document.getElementById(tipoCargo).value = sTipoCargo;
            window.parent.document.getElementById(esvinculado).value = sVinculado;
            window.parent.document.getElementById('btnOkayi').click(); 
        }
        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="modal">
                <div class="modal-container">
                    <div class="modal-header">
                        <h3>BUSQUEDA DE CARGOS</h3>
                        <span class="fa fa-times-circle modal-close color-desire txt-big" onclick="cancel();"></span>
                    </div>

                    <div class="modal-content" style="width: 700px;">
                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 15px;">
                            <asp:Label ID="Label1" runat="server" Text="Nombre del Cargo:" style="margin-right: 6px;"></asp:Label>
                            <asp:TextBox ID="txtFiltro" runat="server" Width="220px" style="margin-right: 20px;"></asp:TextBox>
                            <asp:ImageButton ID="ImgBtnBuscar" runat="server" ImageUrl="~/icon/Buscar1.png" Width="45px" Height="40px" OnClick="ImgBtnBuscar_Click" />
                        </div>

                        <div class="col-10 tablaFija scroll-y" style="max-height: 200px;">
                            <asp:GridView ID="grdCargos" runat="server" CssClass="table col-10" AutoGenerateColumns="False" OnRowCommand="grdCargos_RowCommand" EmptyDataText="No hay Datos..." Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Cod. Emp." Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodEmpGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_EMPRESA") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cod. Cargo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodCargoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_CARGO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Des. Cargo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesCargoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>  

                                    <asp:TemplateField HeaderText="Es Vinculado" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCargoVinculado" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CARGO_VINCULADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField> 

                                    <asp:TemplateField HeaderText="Tipo Cargo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoCargo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CARGO").ToString() != ""  ? DataBinder.Eval(Container.DataItem, "TIPO_CARGO").ToString() == "A" ? "Administrador" : "Empleado" : "" %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Remuneración">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRemuneracionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"REMUNERACION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                                </Columns>
                                <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
