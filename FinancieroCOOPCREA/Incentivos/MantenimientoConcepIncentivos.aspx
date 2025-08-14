<%@ Page Language="C#" AutoEventWireup="true" Title="Mantenimiento de conceptos e incentivos" MasterPageFile="~/principal.master" CodeFile="MantenimientoConcepIncentivos.aspx.cs" Inherits="Incentivos_MantenimientoConcepIncentivos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            tablaFija();
        });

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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" CssClass="txt-medium" Font-Bold="true" ForeColor="#000066" Text="MANTENIMIENTO DE CONCEPTOS E INCENTIVOS"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-4 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Datos del Concepto" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Código Concepto: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodConcepto" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCodConcepto_FilteredTextBoxExtender" runat="server"
                                TargetControlID="txtCodConcepto" FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Descripción: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDecripcion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Detalle Calculo: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDetCalculo" runat="server" Height="90px" TextMode="MultiLine" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Cod. Aplicante: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodAplicante" runat="server" Enabled="False" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlCodAplicante" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="ddlCodAplicante_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center flex-just-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-6 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-bottom: 5px">
                        <asp:Label ID="Label7" runat="server" Text="Listado de Conceptos" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>
                    <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>

                    <asp:Panel runat="server" Height="220px" CssClass="tablaFija" ScrollBars="Vertical">
                        <asp:GridView ID="grdConceptosIncentivos" runat="server" CssClass="table"
                            HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue" Width="100%"
                            AutoGenerateColumns="False" OnRowCommand="grdConceptosIncentivos_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Cod." ItemStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodConcepGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripción">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripConceoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DESCRIPCION") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Det. Calculo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDepCalculoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"DETALLE_CALCULO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cod. Apl.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodAplicanteGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CODIGO_APLICANTE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                    <ItemStyle ForeColor="Red" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
