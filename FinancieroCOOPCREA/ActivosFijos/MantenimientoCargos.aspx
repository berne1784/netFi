<%@ Page Language="C#" Title="Mantenimiento de Cargos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="MantenimientoCargos.aspx.cs" Inherits="ActivosFijos_MantenimientoCargos" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script languaje="javascript" type="text/javascript">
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
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosCargos();
        }
        //*******************************
        function saveScrollPosCargos() {
            try {
                document.getElementById("<%=scrollPosCargos.ClientID%>").value = document.getElementById("divCargos").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosCargos() {
            try {
                document.getElementById("divCargos").scrollTop = document.getElementById("<%=scrollPosCargos.ClientID%>").value;
            }
            catch (ex1) { };
        }
        //*******************************
    </script>
    <input type="hidden" id="scrollPosCargos" name="scrollPosCargos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <div class="col-5 caja">
                    <div class="col-10 flex flex-just-center">
                        <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Cargos" CssClass="txt-medium" Font-Bold="true" ForeColor="#000066"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Código: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Label ID="lblCodCargo" runat="server" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Descripción: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDesCargo" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label7" runat="server" Text="Tipo Cargo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="drTipoCargo" runat="server" OnSelectedIndexChanged="drTipoCargo_SelectedIndexChanged" AutoPostBack="true">  
                                <asp:ListItem  Value="" Selected="True">Seleccione una opcion</asp:ListItem>
                                <asp:ListItem  Value="F">Empleado</asp:ListItem> 
                                <asp:ListItem  Value="A">Administrador</asp:ListItem>  
                            </asp:DropDownList> 

                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Remuneración:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtRemuneracion" CssClass="col-2 txt-align-right" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" TargetControlID="txtRemuneracion"
                                FilterType="Custom, Numbers" ValidChars="." runat="server" BehaviorID="_content_FilteredTextBoxExtender3_txtRemuneracion" Enabled="True">
                            </asp:FilteredTextBoxExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Es cargo vinculado:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:Checkbox ID="chkEsVinculado" CssClass="col-2 txt-align-left" runat="server"></asp:Checkbox>
                        </div>
                    </div> 


                    <div class="col-10 flex flex-just-center" style="margin-top: 45px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja">
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="col-10" />
                        </div>
                        <div class="col-2 caja" id="divbtnRegresar" runat="server">
                            <asp:Button ID="btnRegresar" runat="server" Text="Regresar" OnClick="btnRegresar_Click" Visible="false" CssClass="col-10 bg-orange-hibiscus" />
                        </div>
                    </div>

                    <div class="col-10 flex" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Listado de Cargos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divCargos" onscroll="saveScrollPosCargos();" class="tablaFija" style="height: 300px; overflow: auto; overflow-x: scroll; overflow-y: scroll; margin-top: 5px">
                            <asp:GridView ID="grdCargos" runat="server" CssClass="table" Width="100%" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" AutoGenerateColumns="False" OnRowCommand="grdCargos_RowCommand" EmptyDataText="No hay Datos...">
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

                                    <asp:TemplateField HeaderText="Tipo Cargo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoCargo" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "TIPO_CARGO").ToString() != ""  ? DataBinder.Eval(Container.DataItem, "TIPO_CARGO").ToString() == "A" ? "Administrador" : "Empleado" : ""%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Remuneración">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRemuneracionGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"REMUNERACION") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Es vinculado">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVinculadoGRD" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"CARGO_VINCULADO") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />

                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar">
                                        <ItemStyle ForeColor="Red" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div style="display: none">
                            <asp:Label ID="lblSolicitud" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
