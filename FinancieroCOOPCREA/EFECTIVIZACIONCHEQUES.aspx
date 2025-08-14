<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="EfectivizacionCheques.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

    <script language="javascript" type="text/javascript">
        //bono esto
        document.onkeypress = KeyPressed;

        function KeyPressed(e) { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

        //fin bono

        function seleca() {
            __doPostBack("<%= Button1.UniqueID %>", "");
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

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <uc1:OKMessageBox runat="server" ID="OKMessageBox" />
    <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            setScrollPos();
        }
        function saveScrollPos() {
            document.getElementById("<%=scrollPos.ClientID%>").value = document.getElementById("divScroll").scrollTop;
        }
        function setScrollPos() {
            document.getElementById("divScroll").scrollTop =
                document.getElementById("<%=scrollPos.ClientID%>").value;
        }
    </script>
    <input type="hidden" id="scrollPos" name="scrollPos" value="0" runat="server" />
    <div class="col-10 flex flex-wrap">
        <fieldset class="col-6 flex flex-wrap" style="margin-right: 5px;">
            <legend style="color: #000066 !important;">EFECTIVIZACIÓN DE CHEQUES</legend>
            <div class="col-10 flex flex-just-start">
                <label class="txt-medium" style="margin-top: 5px;">Código Moneda:</label>
                <div style="margin: 5px 10px">
                    <asp:TextBox ID="txtMoneda0"
                        runat="server"
                        Width="45px"
                        AutoPostBack="True"
                        TabIndex="5"
                        Enabled="false"
                        CssClass="configuracionControles">
                    </asp:TextBox>
                    <asp:DropDownList ID="cmbMoneda"
                        runat="server"
                        Width="130px"
                        AutoPostBack="True"
                        TabIndex="5"
                        OnTextChanged="cmbMoneda_TextChanged"
                        CssClass="configuracionControles">
                    </asp:DropDownList>
                    <asp:Label ID="lblMenMoneda" runat="server" Style="display: none;"></asp:Label>
                </div>
            </div>
            <div class="col-10 flex flex-just-start">
                 <label class="txt-medium" style="margin-top: 5px;">Opción de búsqueda :</label>                
                <div>                    
                    <asp:RadioButtonList ID="rblbuscar" AutoPostBack="true" CssClass="col-10 txt-small" RepeatDirection="Vertical" TextAlign="Right" OnSelectedIndexChanged="rblbuscar_SelectedIndexChanged" runat="server">
                        <asp:ListItem Value="1" Selected="True">TODAS  &nbsp;</asp:ListItem>
                        <asp:ListItem Value="0">POR SUCURSAL &nbsp;</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                
                <div style="margin: 5px 10px">
                    <asp:TextBox ID="txtcodigo_sucursal"
                        runat="server"
                        Width="45px"
                        AutoPostBack="True"
                        TabIndex="5"
                        CssClass="configuracionControles"
                        Enabled="true">
                    </asp:TextBox>
                    <asp:DropDownList ID="ddlSucursal"
                        runat="server"
                        Width="130px"
                        AutoPostBack="True"
                        TabIndex="5"
                        OnTextChanged="ddlSucursal_TextChanged"
                        CssClass="configuracionControles">
                    </asp:DropDownList>
                </div>
            </div>
            
            <div class="col-10" style="margin-top: 10px;">
                <div id="divScroll" class="tablaFija col-10" onscroll="saveScrollPos();" style="height: 350px; overflow: auto; overflow-x: hidden; overflow-y: scroll;">
                    <asp:GridView ID="grdEfectiviza"
                        runat="server"
                        AutoGenerateColumns="False"
                        Width="100%"
                        CssClass="table col-10"
                        GridLines="None"
                        HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                        <Columns>
                            <asp:TemplateField HeaderText="Ver">
                                <ItemTemplate>
                                    <input name="rbsel" type="radio"
                                        value='<%# Eval("CODIGO_MOVIMIENTO") %>' onclick="seleca();" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Moneda" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblMonedaGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DESCRIPCION_MONEDA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Movimiento">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoMovimientoGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CODIGO_MOVIMIENTO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Sucursal">
                                <ItemTemplate>
                                    <asp:Label ID="lblDesSucursal" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "DESCRIPCION_SUCURSAL") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fecha.Dep.Banco">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaDeGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FECHA_DEP_BANCO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fec.Efectiviza">
                                <ItemTemplate>
                                    <asp:Label ID="lblFechaEfectivizaDeGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "FECHA_EFECTIVIZA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Pech Código" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblPechDiasDeGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "PECH_CODIGO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Días">
                                <ItemTemplate>
                                    <asp:Label ID="lblDiasDeGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "PECH_DIAS") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="#Transacción">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroTransaccionGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CODIGO_TRANSACCION") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Concepto" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoConceptoGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CODIGO_CONCEPTO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoBancoGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CODIGO_BANCO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Banco">
                                <ItemTemplate>
                                    <asp:Label ID="lblBancoGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "BANCO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cta.Cte.">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroCuentaGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NUMERO_CUENTA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="#Cheque">
                                <ItemTemplate>
                                    <asp:Label ID="lblNumeroChequeGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "NUMERO_CHEQUE") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Valor">
                                <ItemTemplate>
                                    <asp:Label ID="lblValorGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "VALOR") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Act Finan" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoActFinancieraGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CODIGO_ACT_FINANCIERA") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Prod. Código" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCodigoProductoGRD" runat="server" Text='<%#DataBinder.Eval(Container.DataItem, "CODIGO_PRODUCTO") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sel">
                                <ItemTemplate>
                                    <asp:CheckBox ID="ChkCheque"
                                        AutoPostBack="true"
                                        runat="server"
                                        OnCheckedChanged="ChkCheque_CheckedChanged" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="col-10 flex flex-just-end" style="margin-top: 10px; margin-bottom: 5px;">
                <label class="txt-medium" style="margin-right: 5px;">TOTAL DE CHEQUES EFECTIVIZADOS:</label>
                <asp:TextBox ID="txtEfectivizaTotal" runat="server" Style="margin-left: 5px;"
                    CssClass="input-medium" Width="200px" Font-Size="Large">0.00</asp:TextBox>
            </div>
        </fieldset>

        <div class="col-3 flex flex-wrap">
            <fieldset class="col-10 flex flex-align-content-center">
                <legend style="color: #000066 !important;">Datos del Socio</legend>
                <div class="col-10 flex flex-just-start flex flex-wrap">
                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 10px;">
                        <label class="txt-small"># CUENTA:</label>
                        <asp:TextBox ID="txtNumCuenta" runat="server" CssClass="configuracionControles" Width="100px"></asp:TextBox>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 10px;">
                        <label class="txt-small">CÓDIGO</label>
                        <asp:TextBox ID="txtCodSocio" runat="server" Width="100px" CssClass="configuracionControles"></asp:TextBox>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 10px;">
                        <label class="txt-small">NOMBRES</label>
                        <asp:TextBox ID="txtNombreSocio" runat="server" CssClass="configuracionControles" Width="200px"></asp:TextBox>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-bottom: 10px;">
                        <label class="txt-small"># IDENTIFICACIÓN</label>
                        <asp:TextBox ID="txtNumIdentificacion" runat="server" CssClass="configuracionControles" Width="200px"></asp:TextBox>
                    </div>
                </div>
            </fieldset>

            <fieldset class="col-10 flex flex-wrap">
                <legend style="color: #000066 !important;">Finaliza Efectivización</legend>
                <div class="col-10 flex flex-just-center">
                    <asp:Button ID="cmdEfectiviza" runat="server" CssClass="col-10 bg-high-blue" Text="EFECTIVIZAR" OnClick="cmdEfectiviza_Click" OnClientClick="this.disabled = true" UseSubmitBehavior="false" />
                </div>
                <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" Style="display: none" />
            </fieldset>
        </div>
    </div>


</asp:Content>

