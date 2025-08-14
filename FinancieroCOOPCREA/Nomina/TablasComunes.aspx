<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TablasComunes.aspx.cs" Inherits="Default3" MasterPageFile="~/principal.master" Title="Mantenimiento de Tablas Comunes" UICulture="es" Culture="es-MX" %>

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
            setScrollPosCampos();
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
        function saveScrollPosCampos() {
            try {
                document.getElementById("<%=scrollPosCampos.ClientID%>").value = document.getElementById("divScrollCampos").scrollTop;
            }
            catch (ex1) { }
        }
        function setScrollPosCampos() {
            try {
                document.getElementById("divScrollCampos").scrollTop = document.getElementById("<%=scrollPosCampos.ClientID%>").value;
            }
            catch (ex2) { }
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <input type="hidden" id="scrollPosCampos" name="scrollPosCampos" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:SINOMessageBox ID="SINOMessageBox1" runat="server" />
            <uc2:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc1:SINOMessageBox ID="SINOMessageBox2" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Mantenimiento de Tablas Comunes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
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
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label2" runat="server" Text="Ingreso de Datos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Código de Tabla:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodTab" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="RequiredFieldValidator2"
                                runat="server"
                                Text="*"
                                ForeColor="Red"
                                ErrorMessage="Codigo de tabla es requerido..."
                                ControlToValidate="txtCodTab"
                                ValidationGroup="tabCom"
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

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescTab" runat="server" CssClass="col-9"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="RequiredFieldValidator3"
                                runat="server"
                                Text="*"
                                ForeColor="Red"
                                ErrorMessage="Descripcion de tabla es requerido..."
                                ControlToValidate="txtDescTab"
                                ValidationGroup="tabCom"
                                SetFocusOnError="True"
                                Display="None" />

                            <asp:ValidatorCalloutExtender
                                ID="ValidatorCalloutExtender3"
                                runat="server"
                                BehaviorID="RequiredFieldValidator3_ValidatorCalloutExtender"
                                TargetControlID="RequiredFieldValidator3" Enabled="True">
                            </asp:ValidatorCalloutExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Código de Campo:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodCampo" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="RequiredFieldValidator4"
                                runat="server"
                                Text="*"
                                ForeColor="Red"
                                ErrorMessage="Codigo de Campo es requerido..."
                                ControlToValidate="txtCodCampo"
                                ValidationGroup="tabCom"
                                SetFocusOnError="True"
                                Display="None" />

                            <asp:ValidatorCalloutExtender
                                ID="ValidatorCalloutExtender4"
                                runat="server"
                                BehaviorID="RequiredFieldValidator4_ValidatorCalloutExtender"
                                TargetControlID="RequiredFieldValidator4" Enabled="True">
                            </asp:ValidatorCalloutExtender>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Descripción:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtDescCampo" runat="server" CssClass="col-9"></asp:TextBox>
                            <asp:RequiredFieldValidator
                                ID="RequiredFieldValidator5"
                                runat="server"
                                Text="*"
                                ForeColor="Red"
                                ErrorMessage="Descripcion de Campo es requerido..."
                                ControlToValidate="txtDescCampo"
                                ValidationGroup="tabCom"
                                SetFocusOnError="True"
                                Display="None" />

                            <asp:ValidatorCalloutExtender
                                ID="ValidatorCalloutExtender5"
                                runat="server"
                                BehaviorID="RequiredFieldValidator5_ValidatorCalloutExtender"
                                TargetControlID="RequiredFieldValidator5" Enabled="True">
                            </asp:ValidatorCalloutExtender>
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label7" runat="server" Text="Listado de Tablas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScroll" class="tablaFija" onscroll="saveScrollPos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdTablasComunes" runat="server" Width="100%" AutoGenerateColumns="False"
                                CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." OnRowCommand="grdTablasComunes_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="CODIGO_TABLA" HeaderText="Cod. Tabla" />
                                    <asp:BoundField DataField="DESCRIPCION_TABLA" HeaderText="Descripcion Tabla" />
                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="col-10" style="border-bottom: 1px solid #c2c2c2; margin-top: 5px">
                        <asp:Label ID="Label8" runat="server" Text="Listado Campos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div id="divScrollCampos" class="tablaFija" onscroll="saveScrollPosCampos();" style="height: 200px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                            <asp:GridView ID="grdCamposTablasComunes" Width="100%" runat="server" AutoGenerateColumns="False"
                                CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" EmptyDataText="No Hay Datos..." OnRowCommand="grdCamposTablasComunes_RowCommand" Visible="False">
                                <Columns>
                                    <asp:BoundField DataField="CODIGO_TABLA" HeaderText="Cod. Tabla" />
                                    <asp:BoundField DataField="DESCRIPCION_TABLA" HeaderText="Descripcion Tabla" />
                                    <asp:BoundField DataField="CODIGO_CAMPO" HeaderText="Cod. Campo" />
                                    <asp:BoundField DataField="DESCRIPCION_CAMPO" HeaderText="Descripcion Campo" />
                                    <asp:ButtonField CommandName="seleccionar" Text="seleccionar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
