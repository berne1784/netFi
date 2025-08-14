<%@ Page Language="C#" Title="Simulador de Créditos" AutoEventWireup="true" MasterPageFile="~/principal.master" CodeFile="SimuladorCredito.aspx.cs" Inherits="SimuladorCredito" UICulture="es" Culture="es-MX"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function tablaFija() {
            $(".tablaFija").on("scroll", function () {
                var translate = "translate(0," + this.scrollTop + "px)";
                this.querySelector(".tableHeader").style.transform = translate;
            });
        }

        $(document).ready(function () {
            tablaFija();
        });
    </script>
 </asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <head>
        <link href="imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <uc1:OKMessageBox ID="OKMessageBox1" runat="server"/>
                <div class="col-10 flex flex-just-center">
                    <asp:Label ID="Label1" runat="server" Text="Simulador de Créditos" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                </div>

                <div class="col-10 flex flex-just-s-between" style="margin-top: 10px;">
                    <div class="col-4 caja">
                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 5px;">
                            <div class="col-3">
                                <asp:Label ID="Label3" runat="server" Text="Monto solicitado:" CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtCantSolSocio" OnBlur="CargarDatosCatSolSocio()" runat="server" CssClass="col-3 txt-align-right" OnTextChanged="txtCantSolSocio_TextChanged" class="textbox type=text"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 5px;">
                            <div class="col-3">
                                <asp:Label ID="Label16" runat="server" Text="Grupo de Credito: " CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:DropDownList ID="ddlGrupoCredito" runat="server" CssClass="col-9" OnSelectedIndexChanged="ddlGrupoCredito_SelectedIndexChanged" AutoPostBack="True" class="textbox type=text"></asp:DropDownList>
                                <asp:Label ID="lblCodGrupo" runat="server" Text="lblCodGrupo" Visible="False"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 5px;">
                            <div class="col-3">
                                <asp:Label ID="Label4" runat="server" Text="Tipo de Crédito:" CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:DropDownList ID="cmbProducto" runat="server" AutoPostBack="True" CssClass="col-9" OnSelectedIndexChanged="cmbProducto_SelectedIndexChanged" class="textbox type=text"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 5px;">
                            <div class="col-3">
                                <asp:Label ID="Label2" runat="server" Text="Plazo en meses:" CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtPlazoMeses" OnBlur="CargarDatosConfParametros()" runat="server" CssClass="col-3 txt-align-right" OnTextChanged="txtPlazoMeses_TextChanged" AutoPostBack="True" class="textbox type=text"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="col-4 caja">
                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 5px;">
                            <div class="col-3">
                                <asp:Label ID="Label6" runat="server" Text="Frecuencia de Pago:" CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:DropDownList ID="cmbMeses" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cmbMeses_SelectedIndexChanged" class="textbox type=text col-9"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 5px;">
                            <div class="col-3">
                                <asp:Label ID="Label10" runat="server" Text="Número de Cuotas:" CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-7">
                                <asp:TextBox ID="txtNumCuotas" runat="server" OnTextChanged="txtNumCuotas_TextChanged" ReadOnly="True" class="textbox type=text col-3 txt-align-right"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-10 flex flex-align-items-center" style="margin-bottom: 10px;">
                            <div class="col-3">
                                <asp:Label ID="Label5" runat="server" Text="Tasa de Interés:" CssClass="txt-small"></asp:Label>
                            </div>
                            <div class="col-7">
                                 <asp:TextBox ID="txtTasaInteres" runat="server" ReadOnly="True" class="textbox type=text col-3 txt-align-right"></asp:TextBox>
                            <asp:Label ID="lblSecuencia" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>

                        <div class="col-10 caja">
                            <div class="col-10 flex flex-just-center" style="border-bottom: 1px solid #c2c2c2">
                                <asp:Label ID="Label7" runat="server" Text="Tipo Tabla" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true"></asp:Label>
                            </div>

                            <div class="col-10 flex flex-align-items-center" style="margin-bottom: 10px;">
                                <div class="flex flex-wrap col-3">
                                    <asp:Label ID="Label8" runat="server" Text="(Pago Fijo: Francesa)" CssClass="col-10 color-blue-horizon"></asp:Label>
                                    <asp:Label ID="Label9" runat="server" Text="(Capital Fijo: Alemana)" CssClass="col-10 color-blue-horizon"></asp:Label>
                                </div>

                                <div class="col-7">
                                    <asp:DropDownList ID="cmbTablaArmotizada" runat="server" CssClass="col-3">
                                        <asp:ListItem Value="P">Pago Fijo</asp:ListItem>
                                        <asp:ListItem Value="C">Capital Fijo</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-2 caja">
                        <div class="col-10 caja">
                            <asp:Button ID="cmdTablaAmortizacion" runat="server" CssClass="col-10" OnClick="cmdTablaAmortizacion_Click" Text="Generar Tabla" />
                        </div>
                        
                        <div class="col-10 caja">
                            <asp:Button ID="cmdImprimir" runat="server" CssClass="col-10" OnClick="cmdImprimir_Click" Text="Imprimir" />
                        </div>

                        <div class="col-10 caja">
                            <asp:Button ID="btnSalir" runat="server" CssClass="col-10" OnClick="btnSalir_Click" Text="Salir" />
                        </div>
                        
                        <asp:Label ID="lblnumDias" runat="server" Visible="False" CssClass="col-10"></asp:Label>
                        <asp:Label ID="lblperiodicidad" runat="server" Visible="False"></asp:Label>
                    </div>
                </div>

                <div class="col-10 caja">
                    <div class="col-10">
                        <asp:Label ID="Label18" runat="server" Text="Tabla Generada" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
                    </div>
                    
                    <div class="col-10 flex flex-just-s-between">
                        <asp:Panel ID="Panel9" runat="server" CssClass="scroll-y tablaFija" style="max-height: 400px; width: calc(70% - 20px);">
                            <asp:GridView
                                ID="grdTablaAmortizacion" AutoGenerateColumns="false" 
                                runat="server" CssClass="table col-10"
                                    EmptyDataText="No hay Datos..." OnSelectedIndexChanged="grdTablaAmortizacion_SelectedIndexChanged">
                                <Columns>
                                    <asp:BoundField DataField="orden_cuota" HeaderText="No">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="fecha_vence" HeaderText="Fecha">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="saldo" HeaderText="Saldo">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="capital" HeaderText="Capital">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="interes" HeaderText="Interés">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="pago" HeaderText="Pago">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="rubros" HeaderText="Rubros">
                                    </asp:BoundField>
                                    <asp:BoundField DataField="total" HeaderText="Total">
                                    </asp:BoundField>
                                </Columns>
                                <HeaderStyle CssClass="table-header color-white bg-high-blue tableHeader" />
                            </asp:GridView>
                        </asp:Panel>

                        <div class="col-3 caja">
                            <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 10px;">
                                <div class="col-6">
                                    <asp:Label ID="Label11" runat="server" Text="TOTAL CAPITAL: " CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtCapitalAmortizacion" runat="server" OnTextChanged="txtCapitalAmortizacion_TextChanged" ReadOnly="True" BackColor="#FFFF66" Font-Size="15px" Font-Bold="True" ForeColor="#0000CC" class="textbox type=text txt-align-right col-8"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 10px;">
                                <div class="col-6">
                                    <asp:Label ID="Label12" runat="server" Text="TOTAL INTERES: " CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtInteresAmortizacion" runat="server" OnTextChanged="txtInteresAmortizacion_TextChanged" ReadOnly="True" BackColor="#FFFF66" Font-Size="15px" Font-Bold="True"  ForeColor="#0000CC" class="textbox type=text txt-align-right col-8" ></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 10px;">
                                <div class="col-6">
                                    <asp:Label ID="Label13" runat="server" Text="TOTAL RUBROS: " CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtRubrosAmortizacion" runat="server" ReadOnly="True" BackColor="#FFFF66" Font-Size="15px" Font-Bold="True" ForeColor="#0000CC" class="textbox type=text txt-align-right col-8"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 10px;">
                                <div class="col-6">
                                    <asp:Label ID="Label14" runat="server" Text="TOTAL: " CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtTotalAmortizacion" runat="server" OnTextChanged="txtTotalAmortizacion_TextChanged" ReadOnly="True" BackColor="#FFFF66" Font-Size="15px" Font-Bold="True" ForeColor="#0000CC" class="textbox type=text txt-align-right col-8"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-s-between flex-align-items-center" style="margin-bottom: 10px; display:none">
                                <div class="col-6">
                                    <asp:Label ID="Label15" runat="server" Text="PAGO: " Visible="False" CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txPagoAmortizacion" runat="server" ReadOnly="True" CssClass="txt-align-right col-8" Visible="False" Font-Size="15px" Font-Bold="True" ForeColor="#0000CC" BackColor="#FFFF66"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-10 flex flex-just-s-between flex-align-items-center">
                                <div class="col-6">
                                    <asp:Label ID="Label17" runat="server" Text="TASA EFECTIVA ANUAL: " CssClass="txt-medium" Font-Bold="true"></asp:Label>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtTasaEfecAnual" runat="server" CssClass="txt-align-right col-8" BackColor="#FFFF66" Font-Bold="True" Font-Size="15px" ForeColor="#0000CC" ReadOnly="True"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                </ContentTemplate>
     <Triggers>
         <asp:PostBackTrigger ControlID="cmdImprimir" />
     </Triggers>
                
       </asp:UpdatePanel>
</asp:Content>





