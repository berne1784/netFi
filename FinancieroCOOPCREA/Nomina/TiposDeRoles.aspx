<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TiposDeRoles.aspx.cs" Inherits="Default3" MasterPageFile="~/principal.master" Title="Mantenimiento Tipo de Roles" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="DatePickerControl" Namespace="DatePickerControl" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc2" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" src="../jquery/jquery-1.8.2.js"></script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/3.1.0/jquery.min.js"></script>
    <script type="text/javascript">
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function cancel() {
            window.parent.document.getElementById('btnCanceli').click();
        }

        function Cancelar() {
            document.getElementById('txtLugarSoli2.ClientID').value = "";
        }

        function contadorTexto(campo, cuentaCampos, limiteMaximo) {
            if (campo.value.length > limiteMaximo) //Si muy largo, cortar.
                campo.value = campo.value.substring(0, limiteMaximo);
            else
                cuentaCampos.value = (limiteMaximo - campo.value.length);
        }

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
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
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
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Mantenimiento Tipo de Roles" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-1 caja">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="col-10" OnClick="btnGuardar_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="col-10" OnClick="btnEliminar_Click" />
                    </div>
                </div>

                <div class="col-4 caja">
                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Tipo de Rol:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtTipoRol" runat="server" ReadOnly="True" CssClass="col-2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="col-9"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="RequiredFieldValidator1"
                                runat="server"
                                Text="*"
                                ForeColor="Red"
                                ErrorMessage="Descripción es requerido..."
                                ControlToValidate="txtDescripcion"
                                ValidationGroup="tiposRol"
                                SetFocusOnError="True"
                                Display="None" />

                            <asp:ValidatorCalloutExtender
                                ID="RequiredFieldValidator1_ValidatorCalloutExtender"
                                runat="server"
                                BehaviorID="RequiredFieldValidator1_ValidatorCalloutExtender"
                                TargetControlID="RequiredFieldValidator1" Enabled="True">
                            </asp:ValidatorCalloutExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Periodo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:DropDownList ID="ddlPeriodo" runat="server" CssClass="col-5" OnSelectedIndexChanged="ddlPeriodo_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Fecha Ult.Generación:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <cc1:DatePicker ID="txtFecha" runat="server" />
                            <asp:RequiredFieldValidator
                                ID="RequiredFieldValidator2"
                                runat="server"
                                Text="*"
                                ForeColor="Red"
                                ErrorMessage="Fecha es requerido..."
                                ControlToValidate="txtFecha"
                                ValidationGroup="tiposRol"
                                SetFocusOnError="True"
                                Display="None" />

                            <asp:ValidatorCalloutExtender
                                ID="ValidatorCalloutExtender2"
                                runat="server"
                                BehaviorID="RequiredFieldValidator2_ValidatorCalloutExtender"
                                TargetControlID="RequiredFieldValidator2" Enabled="True">
                            </asp:ValidatorCalloutExtender>
                        </div>
                    </div>
                </div>
                <div class="col-5 caja">
                    <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                        <asp:GridView ID="grdTipoRol" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-high-blue bg-high-blue" EmptyDataText="No Hay Datos..." OnRowCommand="grdTipoRol_RowCommand" Width="100%">
                            <Columns>
                                <asp:BoundField DataField="TIPO_ROL" HeaderText="Tipo Rol" />
                                <asp:BoundField DataField="DESCRIPCION" HeaderText="Descripcion" />
                                <asp:BoundField DataField="CODIGO_PERIODICIDAD" HeaderText="Periodicidad" />
                                <asp:BoundField DataField="FECHA_ULTIMO_ROL" HeaderText="Fecha Ultimo Rol" />
                                <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
