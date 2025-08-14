<%@ Page Language="C#" Title="Imprimir Rol de Pagos Empleado" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="ImpresionRolEmpleado.aspx.cs" Inherits="Nomina_ImpresionRolEmpleado" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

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
    <asp:ScriptManager ID="ScriptManager1" AsyncPostBackTimeout="36000" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPosRoles();
            setScrollPosOpSis();
            setScrollPosOpAsig();
        }

        function saveScrollPosRoles() {
            try {
                document.getElementById("<%=scrollPosRoles.ClientID%>").value = document.getElementById("divRoles").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosRoles() {
            try {
                document.getElementById("divRoles").scrollTop =
                   document.getElementById("<%=scrollPosRoles.ClientID%>").value;
            }
            catch (ex1) { };
        }

        //************************************************************
        function saveScrollPosOpSis() {
            try {
                document.getElementById("<%=scrollPosOpSis.ClientID%>").value = document.getElementById("divOpciones").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpSis() {
            try {
                document.getElementById("divOpciones").scrollTop =
                   document.getElementById("<%=scrollPosOpSis.ClientID%>").value;
            }
            catch (ex1) { };
        }


        //************************************************************
        function saveScrollPosOpAsig() {
            try {
                document.getElementById("<%=scrollPosOpAsig.ClientID%>").value = document.getElementById("divOpAsignadas").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosOpAsig() {
            try {
                document.getElementById("divOpAsignadas").scrollTop =
                   document.getElementById("<%=scrollPosOpAsig.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosRoles" name="scrollPosRoles" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpSis" name="scrollPosOpSis" value="0" runat="server" />
    <input type="hidden" id="scrollPosOpAsig" name="scrollPosOpAsig" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-wrap">
                <div class="col-10 txt-align-center">
                    <asp:Label ID="Label1" runat="server" Text="IMPRESION INDIVIDUAL ROL DE PAGOS" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                </div>

                <!--INGRESO DE VACACIONES-->
                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label13Et" runat="server" Text="Datos del Empleado" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Código Empleado:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodSoli" runat="server" CssClass="col-2" BackColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC"></asp:TextBox>
                        </div>
                        <div class="col-3" style="display: none">
                            <asp:Label ID="Label16" runat="server" Text="Código Emp:"></asp:Label>
                        </div>
                        <div class="col-7" style="display: none">
                            <asp:TextBox ID="txtCodEmp" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>

                        <div class="col-3">
                            <asp:Label ID="LblCargo" runat="server" Text="Código Cargo:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodCargo" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:TextBox ID="txtNombreCargo" runat="server" CssClass="col-7"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Nombres: "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNombres" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="lblApellidos" runat="server" Text="Apellidos : "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtApellidos" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Fecha del Rol :"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:DropDownList ID="ddlFechaRol" runat="server" AutoPostBack="True" CssClass="col-5"  Format="dd/MM/yyyy" OnSelectedIndexChanged="ddlFechaRol_SelectedIndexChanged" ></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Dias Trabajados "></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDiasLaborados" runat="server" CssClass="col-3" BackColor="#FFFF66" Font-Bold="True" ForeColor="#0000CC"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Observaciones:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtObservaciones" runat="server" CssClass="col-4" TextMode="MultiLine" MaxLength="900" Height="45px" Width="200px" Enabled="false"> </asp:TextBox>
                        </div>
                    </div>


                </div>

                <div class="col-2 caja">

                        <div class="col-10 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" Visible="False" />
                            <asp:Button ID="btnImprimirRol" runat="server" Text="Imprimir Rol PDF" CssClass="col-10" OnClick="btnImprimirRol_Click" />
                        </div>
                    

                </div>

                <!--LISTADO DE EMPLEADOS-->
                
            </div>

            <div style="display: none">
                <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodRol" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblAccionGrabarOp" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblDesOpRol" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblCodigoOpcion" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="lblNombreTablaROL" runat="server" Visible="False"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnImprimirRol" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>


