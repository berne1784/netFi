<%@ Page Title="Mantenimiento de Clientes" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Clientes.aspx.cs" Inherits="FacturacionClientes" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">

        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        function NewExpanseOkayi() {

            document.getElementById('<%=txtCodSocio.ClientID %>').value = window.parent.document.getElementById('Hiddeni').value;
          __doPostBack("<%= BtnBuscaSocio.UniqueID %>", "");
      }

      function Cancelari() {
          document.getElementById('<%= txtCodSocio.ClientID %>').value = "";
       }

       ////////////IMPRESIONES NEO

       var wcppGetPrintersDelay_ms = 5000; //5 sec

       function wcpGetPrintersOnSuccess() {
            <%-- Display client installed printers --%>
            if (arguments[0].length > 0) {
                var p = arguments[0].split("|");
                var options = '';
                for (var i = 0; i < p.length; i++) {
                    options += '<option>' + p[i] + '</option>';
                }

                alert(options);

                $('#installedPrinters').css('visibility', 'visible');
                $('#installedPrinterName').html(options);
                $('#installedPrinterName').focus();
                $('#loadPrinters').hide();
            } else {
                alert("Ninguna impresora instalada en su sistema.");
            }
        }

        function wcpGetPrintersOnFailure() {
            <%-- Do something if printers cannot be got from the client --%>
            alert("Ninguna impresora instalada en su sistema.");
        }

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
            setScrollPosClientes();
        }

        function saveScrollPosClientes() {
            try {
                document.getElementById("<%=scrollPosClientes.ClientID%>").value = document.getElementById("divScrollClientes").scrollTop;
            }
            catch (ex) { };
        }
        function setScrollPosClientes() {
            try {
                document.getElementById("divScrollClientes").scrollTop = document.getElementById("<%=scrollPosClientes.ClientID%>").value;
            }
            catch (ex1) { };
        }
    </script>
    <input type="hidden" id="scrollPosClientes" name="scrollPosClientes" value="0" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />

            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label12" runat="server" Text="Mantenimiento de Clientes" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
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
                    <div class="col-10 flex flex-wrap" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label13" runat="server" Text="Información del Cliente" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top:5px">
                        <div class="col-3">
                            <asp:Label ID="Label1" runat="server" Text="Codigo:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodCliente" runat="server" ReadOnly="True"
                                BackColor="#FFFF66" CssClass="col-3" Font-Bold="True"
                                ForeColor="#0000CC"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label2" runat="server" Text="Es Socio:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:RadioButton ID="rdSocioSi" CssClass="txt-small" runat="server" AutoPostBack="True"
                                OnCheckedChanged="rdSocioSi_CheckedChanged" Text="Si" />

                            <asp:RadioButton ID="rdSocioNo" CssClass="txt-small" runat="server" AutoPostBack="True"
                                Checked="True" OnCheckedChanged="rdSocioNo_CheckedChanged" Text="No" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="lblCodSocio" runat="server" Text="Codigo de Socio:" Visible="False"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCodSocio" runat="server" CssClass="col-3" Visible="False"
                                OnTextChanged="txtCodSocio_TextChanged" AutoPostBack="True"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtCodSocio_FilteredTextBoxExtender" runat="server" TargetControlID="txtCodSocio" FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>

                            <asp:Button ID="btnBusquedaSocio" runat="server" Text="..." Visible="false" />

                            <asp:ModalPopupExtender ID="ModalPopupExtender" runat="server"
                                BackgroundCssClass="ModalPopupBG"
                                CancelControlID="btnCanceli" OkControlID="btnOkayi"
                                PopupControlID="Div1" Drag="true" OnCancelScript="Cancelari();" OnOkScript="NewExpanseOkayi();"
                                TargetControlID="btnBusquedaSocio">
                            </asp:ModalPopupExtender>


                            <div class="popup_Buttons" style="display: none">
                                <input id="btnOkay_1" value="Done" type="button" />
                                <input id="btnCancel_1" value="Cancel" type="button" />
                                <input id="btnCanceli" value="Cancel" type="button" />
                                <input id="btnOkayi" value="Cancel" type="button" />
                            </div>

                            <div id="Div1" style="display: none;">
                                <iframe id="Iframe4" frameborder="0" src="ListadoSocioPopupIngre.aspx?tipo=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
                            </div>
                            <input id="Hiddeni" type="hidden" />

                            <asp:Button ID="BtnBuscaSocio" runat="server" OnClick="BtnBuscaSocio_Click" Text="Button" Style="display: none" />
                            <asp:TextBox ID="txtTipoSocio" runat="server" Height="16px" Visible="False" Width="8px"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label3" runat="server" Text="Nombre o Razón Social:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="Representante:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtRepresentante" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label5" runat="server" Text="Tipo Identificación:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtRucCedPas" runat="server" CssClass="col-2"></asp:TextBox>
                            <asp:DropDownList ID="ddlTipoIdentificacion" runat="server"
                                CssClass="col-7"
                                AutoPostBack="True" OnTextChanged="ddlTipoIdentificacion_TextChanged">
                                <asp:ListItem Value="05">Cedula</asp:ListItem>
                                <asp:ListItem Value="04">Ruc</asp:ListItem>
                                <asp:ListItem Value="06">Pasaporte</asp:ListItem>
                            </asp:DropDownList>

                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label6" runat="server" Text="Cédula / Ruc :"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtCedulaRuc" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label7" runat="server" Text="Sexo:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:CheckBox ID="chkMasculino" OnCheckedChanged="chkMasculino_CheckedChanged" AutoPostBack="true" runat="server" CssClass="txt-small" Text="M" />
                            <asp:CheckBox ID="chkFemenino" OnCheckedChanged="chkFemenino_CheckedChanged" AutoPostBack="true" runat="server" CssClass="txt-small" Text="F" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label8" runat="server" Text="Teléfono:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="col-4"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label9" runat="server" Text="Dirección:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-3">
                            <asp:Label ID="Label10" runat="server" Text="E-mail:"></asp:Label>
                        </div>
                        <div class="col-7">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-5">
                            <asp:CheckBox ID="chkRelaEmp" runat="server" Text="Tiene Relación con la Empresa  " CssClass="txt-small" TextAlign="Left" />
                        </div>
                        <div class="col-5">
                            <asp:CheckBox ID="chkEmpPublica" runat="server" Text="Es Empresa Pública  " CssClass="txt-small" TextAlign="Left" />
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">

                    <div class="col-10 flex flex-wrap" style="border-bottom: 1px solid #c2c2c2">
                        <asp:Label ID="Label14" runat="server" Text="Busqueda de Clientes" ForeColor="#000066" Font-Bold="true"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-1">
                            <asp:Label ID="Label11" runat="server" Text="Nombre:"></asp:Label>
                        </div>

                        <div class="col-3">
                            <asp:TextBox ID="txtNomBus" runat="server" CssClass="col-9"></asp:TextBox>
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdBuscar" runat="server" Text="Buscar" OnClick="cmdBuscar_Click" CssClass="col-10" />
                        </div>
                    </div>

                    <div class="col-10" style="margin-top:5px">
                        <div id="divScrollClientes" onscroll="saveScrollPosClientes();" class="tablaFija" style="height: 400px; overflow: auto; overflow-x: scroll; overflow-y: scroll;">
                            <asp:GridView ID="grdFactClientes" runat="server" AutoGenerateColumns="False" EmptyDataText="No se ha encontrado ningun cliente..."
                                Width="100%" HeaderStyle-CssClass="tableHeader table-header color-white bg-high-blue"
                                OnRowCommand="grdFactClientes_RowCommand" CssClass="table"
                                AlternatingRowStyle-CssClass="alt" PageSize="7">
                                <Columns>
                                    <asp:TemplateField HeaderText="Codigo" ShowHeader="False"
                                        SortExpression="codigo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCodigo" Text='<%# Eval("CODIGO_CLIENTE") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="50px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Razon Social">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRazonSocial" Text='<%# Eval("RAZON_SOCIAL") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="250px" />
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="RAZON_SOCIAL" HeaderText="Nombre o Razón Social" />--%>
                                    <asp:BoundField DataField="DIRECCION" HeaderText="Direccion" />
                                    <asp:BoundField DataField="TELEFONO" HeaderText="Telefono" />
                                    <asp:ButtonField CommandName="seleccionar" Text="Seleccionar">
                                        <ItemStyle Width="50px" />
                                    </asp:ButtonField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
            <div style="display: none">
                <asp:Label ID="lblAccion" runat="server"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
