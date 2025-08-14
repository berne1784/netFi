<%@ Page Language="C#" Title="Generación de Rol de Pagos" AutoEventWireup="true" EnableEventValidation="false" MasterPageFile="~/principal.master" CodeFile="GenerarRol.aspx.cs" Inherits="Nomina_GenerarRol" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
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
<asp:Content ID="ContentPrincipal" ContentPlaceHolderID="MainContent" runat="server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
            setScrollPosRubros();
            setScrollPosTipoEmpleado();
        }

        function saveScrollPos() {
            try {
                document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPos() {
            try {
                document.getElementById("divScroll").scrollTop = document.getElementById("<%=scrollPos.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //**********************

        //**********************

        function saveScrollPosTipoEmpleado() {
            try {
                document.getElementById("<%=scrollPosTipoEmpleado.ClientID%>").value = document.getElementById("divScrollTipoEmpleado").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosTipoEmpleado() {
            try {
                document.getElementById("divScrollTipoEmpleado").scrollTop = document.getElementById("<%=scrollPosTipoEmpleado.ClientID%>").value;
            }
            catch (ex2) { }
        }
        //**********************


        //**********************
        function saveScrollPosRubros() {
            try {
                document.getElementById("<%=scrollPosRubros.ClientID%>").value = document.getElementById("divScrollRubros").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosRubros() {
            try {
                document.getElementById("divScrollRubros").scrollTop = document.getElementById("<%=scrollPosRubros.ClientID%>").value;
            }
            catch (ex2) { }
        }

    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosTipoEmpleado" name="scrollPosTipoEmpleado" value="0" runat="server" />
    <input type="hidden" id="scrollPosRubros" name="scrollPosRubros" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label2" runat="server" Text="Generación de Rol de Pagos" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label3" runat="server" Text="Lista de Roles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdTipoRol" runat="server" AutoGenerateColumns="False" CssClass="table"
                                HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." OnRowCommand="grdTipoRol_RowCommand" Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="T.Rol">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTipoRolGRDTIPOROL" Text='<%# Eval("TIPO_ROL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Descripcion">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescripcionGRDTIPOROL" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="C.P.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPeriodicidadGRDTIPOROL" Text='<%# Eval("CODIGO_PERIODICIDAD") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Ultimo Rol">
                                        <ItemTemplate>
                                            <asp:Label ID="lblFechaGRDTIPOROL" Text='<%# Convert.ToDateTime(Eval("FECHA_ULTIMO_ROL")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Dias">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiasGRDTIPOROL" Text='<%# Eval("DIAS") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fecha Rol Calcular">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFechaRolGeneraGRDTIPOROL" Text='<%# Convert.ToDateTime(Eval("fecha_rol_a_calcular")).ToString("dd/MM/yyyy") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                    <asp:ButtonField CommandName="seleccionar" Text="selec." />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <asp:Label ID="lblTipoRol" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblDias" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>

                <div class="col-2 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label1234" runat="server" Text="Lista Tipo de Empleados" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScrollTipoEmpleado" class="tablaFija" onscroll="saveScrollPosTipoEmpleado();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdTipoEmpleado" runat="server" AutoGenerateColumns="False" CssClass="table"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%" OnRowCommand="grdTipoEmpleado_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="T.Emp.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoEmpleasoGRDTIPOEMP" Text='<%# Eval("TIPO_EMPLEADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripcion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDTIPOEMP" Text='<%# Eval("DESCRIPCION") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />

                            </Columns>
                        </asp:GridView>
                    </div>
                    <asp:Label ID="lblCodTipoEmpl" runat="server" Visible="False"></asp:Label>
                </div>

                <div class="col-3 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label4" runat="server" Text="Lista de Rubros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div id="divScrollRubros" onscroll="saveScrollPosRubros();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll; margin-top: 5px">
                        <asp:GridView ID="grdRubros" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="Codigo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodRubroGRDRubros" Text='<%# Eval("rub_codigo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="T. Rub">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTipoGRDRubros" Text='<%# Eval("rub_tipo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Descripcion">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionGRDRubros" Text='<%# Eval("rub_descripcion") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>

                    <asp:Label ID="lblCodRub" runat="server" Text="" Visible="false"></asp:Label>
                </div>
                <div class="col-2 caja">
                    <div class="col-10">
                        <asp:Label ID="Label1" runat="server" Text="FECHA DEL ROL" Font-Bold="True" Font-Size="12pt" CssClass="col-10 flex flex-just-center" ForeColor="#000066"></asp:Label>

                        <asp:TextBox ID="txtFechaRol" runat="server" Font-Bold="True" Font-Size="15pt" CssClass="col-8"></asp:TextBox>
                        <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16px" />
                        <asp:MaskedEditExtender
                            ID="MaskFechaI" runat="server" TargetControlID="txtFechaRol" Mask="99/99/9999" MaskType="Date"
                            InputDirection="RightToLeft" DisplayMoney="Left" ErrorTooltipEnabled="True" BehaviorID="_content_MaskFechaI" Century="2000" CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" CultureThousandsPlaceholder="" CultureTimePlaceholder="" />
                        <asp:CalendarExtender ID="txtFechaRol_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaRol" BehaviorID="_content_txtFechaRol_CalendarExtender" />
                    </div>

                    <div class="col-10 caja" style="margin-top:5px">
                        <asp:Button ID="btnCargarPrestamosEmpleado" runat="server" Text="Cargar Prest.Empl" CssClass="col-10" OnClick="btnCargarPrestamosEmpleado_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGenerar" OnClientClick="this.disabled = true ; this.value='Generando Rol...';" UseSubmitBehavior="false" runat="server" Text="GENERAR ROL" CssClass="col-10 bg-high-blue" OnClick="btnGenerar_Click" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
