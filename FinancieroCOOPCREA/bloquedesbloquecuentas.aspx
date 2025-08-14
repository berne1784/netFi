<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="bloquedesbloquecuentas.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script language="javascript" type="text/javascript">
        document.onkeypress = KeyPressed;
        function KeyPressed(e)
        { return ((window.event) ? event.keyCode : e.keyCode) != 13; }
        function CargarDatos() {
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function NewExpanseOkay() {
            document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= Button1.UniqueID %>", "");
        }
        function Cancelar() {
            <%--document.getElementById('<%=txtNumeroCuenta.ClientID %>').value = "";
            __doPostBack("<%= Button1.UniqueID %>", "");--%>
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

        function validarNumericos(event, input) {
            const key = event.key;
            const regex = /^[0-9.]$/;

            // Permitir números y el punto decimal
            if (!regex.test(key)) {
                return false;
            }

            // Permitir solo un punto decimal
            if (key === '.' && input.value.includes('.')) {
                return false;
            }

            return true;
        }

        // Restringe a dos decimales
        function validarDecimales(input) {
            const valor = input.value;

            // Validar formato numérico con dos decimales
            const regex = /^\d*\.?\d{0,2}$/;
            if (!regex.test(valor)) {
                input.value = valor.slice(0, -1); // Elimina el último carácter inválido
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label1" runat="server" Text="Datos de la Cuenta" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label2" runat="server" Text="Moneda:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtMoneda" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtMoneda_TextChanged"></asp:TextBox>
                            <asp:DropDownList ID="cmbMoneda" runat="server" AutoPostBack="True" CssClass="col-3" OnSelectedIndexChanged="cmbMoneda_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label3" runat="server" Text="Producto:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtProducto" runat="server" AutoPostBack="True" CssClass="col-2" OnTextChanged="txtProducto_TextChanged"></asp:TextBox>
                            <asp:DropDownList ID="cmbProducto" runat="server" AutoPostBack="True" CssClass="col-7" OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label4" runat="server" Text="Número Cuenta: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNumeroCuenta" runat="server" CssClass="col-2" OnBlur="CargarDatos()"></asp:TextBox>
                            <asp:TextBox ID="txtNombreCuenta" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                            <asp:Button ID="btnBuscaNumCuenta" runat="server" Text="..." />
                            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" CancelControlID="btnCancel" Drag="true"
                                OkControlID="btnOkay" OnCancelScript="Cancelar();" OnOkScript="NewExpanseOkay();"
                                PopupControlID="Panel1" TargetControlID="btnBuscaNumCuenta">
                            </asp:ModalPopupExtender>
                            <input id="Hidden1" type="hidden" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label5" runat="server" Text="Origen Cuenta:"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtCodigoSucursal" runat="server" CssClass="col-4" ReadOnly="True"></asp:TextBox>
                            <asp:TextBox ID="txtNombreSucursal" runat="server" CssClass="col-5" ReadOnly="True"></asp:TextBox>
                        </div>

                        <div class="col-1" style="margin-right: 20px">
                            <asp:Label ID="Label14" runat="server" Text="Num.Libreta:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:TextBox ID="txtNumLibreta" runat="server" CssClass="col-10" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label6" runat="server" Text="Saldo Disponible:"></asp:Label>
                        </div>
                        <div class="col-2">
                            <asp:Label ID="lblSaldoDisponible" runat="server" ForeColor="#000066" Font-Bold="true" CssClass="txt-big"></asp:Label>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label15" runat="server" Text="Estado Cuenta:"></asp:Label>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtCodEstadoCuenta" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                            <asp:TextBox ID="txtEstadoCuenta" runat="server" CssClass="col-6" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdGrabar" runat="server" Text="Grabar" OnClick="cmdGrabar_Click" CssClass="col-10" />
                        </div>
                    </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label7" runat="server" Text="Datos del Socio" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center">
                        <div class="col-2">
                            <asp:Label ID="Label8" runat="server" Text="Socio:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCodigoSocio" runat="server" CssClass="col-2" ReadOnly="True"></asp:TextBox>
                            <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="col-7" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label9" runat="server" Text="Cédula/Ruc: "></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCedulaSocio" runat="server" CssClass="col-3" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label10" runat="server" Text="Nombre Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombreCuenta1" runat="server" CssClass="col-9" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex txt-align-center flex-align-items-center" style="margin-top: 5px">
                        <asp:Label ID="Label11" runat="server" Text="Datos del Beneficiario" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label12" runat="server" Text="Benef. Cuenta:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtNombreBeneficiario" runat="server" CssClass="col-9" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-align-items-center" style="margin-top: 5px">
                        <div class="col-2">
                            <asp:Label ID="Label13" runat="server" Text="Cédula/Ruc:"></asp:Label>
                        </div>
                        <div class="col-8">
                            <asp:TextBox ID="txtCedulaBeneficiario" runat="server" CssClass="col-3" ReadOnly="True"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10 flex flex-wrap">
                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label16" runat="server" Text="Cuentas Bloquedas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    <div style="width: 100%; height: 195px; overflow: scroll;" class="tablaFija">
                        <asp:GridView ID="grdDesbloquear" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table" EmptyDataText="No ha encontrado ningun registro de cuentas bloqueadas..."
                            OnRowCommand="grdDesbloquear_RowCommand" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                            <RowStyle CssClass="fila" />
                            <Columns>
                                <asp:TemplateField HeaderText="Cod">
                                    <ItemTemplate>
                                        <%-- Mostrar un LinkButton si codigo_bloqueo es 11 --%>
                                        <asp:LinkButton ID="lnkCodigo" Text='<%# Eval("codigo_bloqueo") %>' 
                                                        CommandArgument='<%# Eval("codigo_bloqueo") %>' 
                                                        CommandName="VerDetalles" 
                                                        runat="server" Visible='<%# Eval("codigo_bloqueo").ToString() == "11" %>'>
                                        </asp:LinkButton>
        
                                        <%-- Mostrar un Label si codigo_bloqueo no es 11 --%>
                                        <asp:Label ID="lblCodigo" Text='<%# Eval("codigo_bloqueo") %>' 
                                                   runat="server" Visible='<%# Eval("codigo_bloqueo").ToString() != "11" %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Descripcion" DataField="descripcion_bloqueo" />
                                <asp:TemplateField HeaderText=" Valor Bloqueado">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValor" Text='<%# Eval("valor_bloqueo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Right" />
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Valor Desbloquear">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtValor" Style="text-align: right" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Right" />
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:TemplateField>
                                <asp:ButtonField CommandName="salir" Text="Desbloq. Todo" />

                                <%--<asp:TemplateField HeaderText="Observación">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtObservacion" Text='<%# Eval("observaciones") %>' runat="server" Width="200px"></asp:TextBox>                                                        
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                            </Columns>
                        </asp:GridView>
                    </div>

                    
                        <div style="width: 100%; height: 195px; overflow: scroll;" class="tablaFija">
                            <div id="divDetalleCoactiva" runat="server" visible="false">
                                <asp:GridView ID="grdCoactivaDATOS" runat="server" Width="100%" CssClass="table" Font-Bold="true" AutoGenerateColumns="false"
                                    HeaderStyle-CssClass="tableHeader table-header color-orange-hibiscus bg-high-blue" EmptyDataText="No se ha encontrado ningun registro."
                                    OnRowCommand="grdCoactivaDATOS_RowCommand" OnRowDataBound="grdCoactivaDATOS_RowDataBound">

                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelectAll_CheckedChanged" Visible="false"/>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelect" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelect_CheckedChanged" Visible="true" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                        
                                        <asp:TemplateField HeaderText="Secuencial" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSecuencial" Text='<%# Bind("SECUENCIAL") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CODIGO_BLOQUEO" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodigoBloqueo" Text='<%# Bind("CODIGO_BLOQUEO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="USUARIO_EJECUTOR">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUsuarioEjecutor" Text='<%# Bind ("USUARIO_EJECUTOR") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="VALOR_BLOQUEADO">
                                            <ItemTemplate>
                                                <asp:Label ID="lblValorBloqueado" Text='<%# Bind ("VALOR_BLOQUEADO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                                        
                                        <asp:TemplateField HeaderText="FECHA_BLOQUEO">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFechaBloqueo" Text='<%# Bind ("FECHA_BLOQUEO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ENTIDAD_SOLICITANTE">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEntidadSolicitante" Text='<%# Bind ("ENTIDAD_SOLICITANTE") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="NUMERO_JUICIO_COACTIVA">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroJuicioCoactiva" Text='<%# Bind ("NUMERO_JUICIO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="NUMERO_OFICIO">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNumeroOficio" Text='<%# Bind ("NUMERO_OFICIO") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="OBSERVACION_DESBLOQUEO">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObserDesbloqueo" Text='<%# Bind ("OBSERVACION_DESBLOQUEO") %>' runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                </div>

                <div class="col-5 caja">
                    <div class="col-10 txt-align-left">
                        <asp:Label ID="Label17" runat="server" Text="Bloquear Cuentas" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center">
                        <div class="col-3">
                            <asp:Label ID="Label18" runat="server" Text="Descripcion Bloqueo"></asp:Label>
                            <br />
                            <asp:DropDownList ID="cmbBloqueo" runat="server" CssClass="col-9" OnSelectedIndexChanged="cmbBloqueo_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>

                        <div class="col-2">
                            <asp:Label ID="Label19" runat="server" Text="Valor"></asp:Label>
                            <br />
                            <asp:TextBox ID="txtValorBloq" runat="server" Style="text-align: right" CssClass="col-5" onkeypress="return validarNumericos(event, this)" 
                                 oninput="validarDecimales(this)" 
                                 placeholder="0.00"></asp:TextBox>
                            </div>

                        <div class="col-2 caja">
                            <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" Text="Agregar" CssClass="col-10 bg-high-blue" OnClientClick="this.disabled = true" UseSubmitBehavior="false" />
                        </div>
                    </div>

                    <div class="col-10 flex flex-wrap flex-just-center" runat="server" visible="false" id="divOpcCoactivas">
                        <table >
                            <tr>
                                <td>
                                    <asp:Label ID="Label21" runat="server" Text="Entidad Solicitante" Width="50px"></asp:Label>    
                                </td>
                                <td colspan="4">
                                    <asp:TextBox ID="TextBox1" runat="server" Style="text-align: right" CssClass="col-5" Width="300px"></asp:TextBox>
                                </td>
                                </td>
                            </tr>
                            <tr>
                                <td><asp:Label ID="Label20" runat="server" Text="Numero Juicio Coactivo"></asp:Label></td>
                                <td><asp:TextBox ID="TextBox2" runat="server" Style="text-align: right" CssClass="col-5" Width="300px"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label22" runat="server" Text="Número de oficio"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="TextBox3" runat="server" Style="text-align: right" CssClass="col-5" Width="300px"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label23" runat="server" Text="Valor Ordenante"></asp:Label> 
                                </td>
                                <td> 
                                    <asp:TextBox ID="TextBox4" runat="server" Style="text-align: right" CssClass="col-5" Width="300px" onkeypress="return validarNumericos(event, this)" 
                                 oninput="validarDecimales(this)" 
                                 placeholder="0.00"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="Label24" runat="server" Text="Total Bloqueo"></asp:Label> 
                                </td>
                                <td> 
                                    <asp:TextBox ID="TextBox5" runat="server" Style="text-align: right" CssClass="col-5" Width="300px" Enabled="false"></asp:TextBox>

                                </td>
                            </tr>
                        </table>
                        
                    </div>

                    <div class="col-10" style="margin-top: 5px">
                        <div style="width: 100%; height: 140px; overflow: scroll;" class="tablaFija">
                            <asp:GridView ID="grdBloquar" runat="server" Width="100%" AutoGenerateColumns="False"
                                OnRowCommand="grdBloquar_RowCommand" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                                OnRowDataBound="grdBloquar_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="Codigo" HeaderText="Codigo" />
                                    <asp:BoundField DataField="Descripcion" HeaderText="Descripcion" />
                                    <asp:BoundField DataField="Valor" HeaderText="Valor" />
                                    <asp:BoundField HeaderText="Entidad Solicitante" DataField="EntidadSolicitante" />
                                    <asp:BoundField HeaderText="Número Juicio Coactivo" DataField="NumeroJuicio" />
                                    <asp:BoundField HeaderText="Número de Oficio" DataField="NumeroOficio" />                                    
                                    <asp:BoundField HeaderText="Valor Ordenante" DataField="ValorOrdenante" DataFormatString="{0:C}" />
                                    <asp:ButtonField CommandName="eliminar" Text="Eliminar" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0" src="ListadoSocioPopup.aspx?tipo=0&producto=<%= txtProducto.Text %>&moneda=<%= txtMoneda.Text %>&tipopersona=1" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

            <div class="col-10 flex flex-wrap">
                
            </div>
            

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

