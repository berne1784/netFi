<%@ Page Title="Administración Procesos Judiciales" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="costosjudiciales.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">

        function NewExpanseOkay() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = window.parent.document.getElementById('Hidden1').value;
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }
        function Cancelar() {
            document.getElementById('<%=txtCodigoSocio.ClientID %>').value = "";
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }

        function CargarDatos() {
            __doPostBack("<%= cmdBuscarSocio.UniqueID %>", "");
        }

        function NewExpanseOkayLG() {
            document.getElementById('<%=txtCodigoCiudadDemanda.ClientID %>').value = document.getElementById('hidCodL').value;
            document.getElementById('<%=txtCiudadDemanda.ClientID %>').value = document.getElementById('hidNomL').value;

        }
        function CancelarLG() {
        }

        function CargarDatosCI() {
            __doPostBack("<%= cmdCiudad.UniqueID %>", "");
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
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />

            <div class="col-10">
                <div>
                    <asp:Label ID="lblCredSel" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblFilaSel" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblFilaSel0" runat="server" Visible="False"></asp:Label>

                    <asp:Label ID="lblNumCredito" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblProducto" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblSaldo" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lblDigitalizaSiNo" runat="server" Text="0" Visible="false"></asp:Label>
                    <asp:Label ID="lblAuxBuscaSocio" runat="server" Visible="false"></asp:Label>
                </div>
            </div>

            <div class="col-10 flex flex-just-center caja">
                <div>
                    <asp:Label ID="Label9" runat="server" Text="Codigo Socio: " CssClass="txt-medium" ForeColor="#000000" Font-Bold="true"></asp:Label>
                </div>
                <div>
                    <asp:TextBox ID="txtCodigoSocio" ForeColor="#000066" Font-Bold="true" OnBlur="CargarDatos()" runat="server" CssClass="txt-medium col-4"></asp:TextBox>
                    <asp:Button ID="btnBuscarSocio" runat="server" Text="..." />
                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="ModalPopupBG"
                        CancelControlID="btnCancel" Drag="true" OkControlID="btnOkay" OnCancelScript="Cancelar();"
                        OnOkScript="NewExpanseOkay();" PopupControlID="Panel1" TargetControlID="btnBuscarSocio">
                    </asp:ModalPopupExtender>
                    <input id="hidCodigoSocio" type="hidden" />
                    <input id="Hidden1" type="hidden" />
                </div>
                <div>
                    <asp:Label ID="Label10" runat="server" Text="Nombres: " CssClass="txt-medium" ForeColor="#000000" Font-Bold="true"></asp:Label>

                </div>
                <div style="margin-left: 20px">
                    <asp:Label ID="lblNombres" CssClass="txt-medium" ForeColor="#000066" Font-Bold="true" runat="server"></asp:Label>
                </div>
            </div>

            <div class="col-10 flex flex-wrap caja">
                <div class="col-2">
                    <div class="col-10 caja">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="cmdGrabar" runat="server" OnClick="cmdGrabar_Click" Text="Grabar" OnClientClick="this.disabled = true ; this.value='Guardando...';" UseSubmitBehavior="False" CssClass="col-10 bg-high-blue" />
                    </div>
                    <div class="col-10 caja">
                        <asp:Button ID="btnDocumentos" runat="server" CssClass="col-10" OnClick="btnDocumentos_Click" Text="Digitalización Documentos" />
                    </div>
                </div>
                <div class="col-8">
                    <div style="width: 100%; height: 150px; overflow: scroll;" class="tablaFija">
                        <asp:GridView ID="grdCreditos" runat="server" AutoGenerateColumns="False" CellPadding="4"
                            ForeColor="#333333" GridLines="None" OnRowCommand="grdCreditos_RowCommand" Width="100%"
                            CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="# Credito">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNumCredito" runat="server" Text='<%# Eval("NUMERO_CREDITO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="CODIGO_PRODUCTO" HeaderText="Cod. Prod" />
                                <asp:BoundField DataField="DESCRIP_PRODUCTO" HeaderText="Producto" />
                                <asp:BoundField DataField="FECHA_CREDITO" HeaderText="Fecha" />
                                <asp:BoundField DataField="COSTO_JUDICIAL" HeaderText="C. Judicial" />
                                <asp:BoundField DataField="SALDO_CAPITAL" HeaderText="Saldo" />
                                <asp:BoundField DataField="ESTADO_CRED" HeaderText="Est." />
                                <asp:BoundField DataField="DIAS_PROCESO" HeaderText="#Días Ult.Proc.Judi." />
                                <asp:ButtonField CommandName="seleccionar" Text="Seleccionar" />
                            </Columns>
                            <EditRowStyle BackColor="#2461BF" />
                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#EFF3FB" />
                            <SelectedRowStyle BackColor="Yellow" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                        </asp:GridView>
                    </div>
                </div>
                <div>
                    <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                    <asp:RegularExpressionValidator ID="RegValEfectivo" runat="server" ControlToValidate="txtValor" ErrorMessage="Only Decimal Value" SetFocusOnError="True" ValidationExpression="^\d*[0-9](|.\d*[0-9]|,\d*[0-9])?$"></asp:RegularExpressionValidator>
                </div>
            </div>

            <div class="col-10 flex flex-just-s-around caja" id="ProcesoJudicial" runat="server">
                <div class="col-3 caja">
                    <div class="col-10 flex flex-just-s-between">
                        <div class="col-5 txt-align-left">
                            <asp:Label ID="Label1" runat="server" CssClass="col-10" Text="Proceso Judicial"></asp:Label>
                        </div>
                        <div class="col-5 txt-align-left">
                            <asp:DropDownList ID="cmbCostosJudiciales" runat="server" CssClass="col-10" OnSelectedIndexChanged="cmbCostosJudiciales_SelectedIndexChanged" AutoPostBack="True">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-s-between" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="Label11" runat="server" Text="Medida Cauteral:" CssClass="col-10"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:CheckBox ID="chkMedidaCautelar" AutoPostBack="true" OnCheckedChanged="chkMedidaCautelar_CheckedChanged" runat="server" />
                        </div>
                    </div>

                    <div id="divTipoMedCautelar" runat="server" class="col-10 flex flex-just-s-between" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="Label8" runat="server" Text="Tipo Medida Cautelar:" CssClass="col-10"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:DropDownList ID="cmbMedidaCautelar" runat="server" CssClass="col-10"></asp:DropDownList>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-s-between" id="divAbogado" runat="server" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="Label2" runat="server" CssClass="col-10" Text="Abogado"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:DropDownList ID="cmbAbogado" CssClass="col-10" runat="server">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="Label3" runat="server" CssClass="col-10" Text="Tramite"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:DropDownList ID="cmbTramite" CssClass="col-10" runat="server">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-10 flex flex-wrap" style="margin-top:5px">
                        <div class="col-10">
                            <asp:Label ID="Label4" runat="server" Text="Ciudad de Demanda"></asp:Label>
                        </div>
                        <div class="col-10">
                            <asp:TextBox ID="txtCodigoCiudadDemanda" OnBlur="CargarDatosCI()" CssClass="col-3" runat="server"></asp:TextBox>
                            <asp:TextBox ID="txtCiudadDemanda" CssClass="col-5" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBuscaCiudad" runat="server" Text="..." OnClick="btnBuscaCiudad_Click" />
                            <input id="hidCodL" type="hidden" /><input id="hidNomL" type="hidden" />
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="Label5" runat="server" Text="Cuantia"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtCuantia" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="display: none">
                        <div class="col-5">
                            <asp:Label ID="Label7" runat="server" CssClass="col-10" Text="A quien"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtAquien" runat="server" CssClass="col-10"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="lblEtiNroJuicio" runat="server" CssClass="col-10" Text="Nor. Juicio"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtNorJucio" runat="server" CssClass="col-10"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-top:5px"> 
                        <div class="col-5">
                            <asp:Label ID="lblEtiNroJuz" runat="server" Text="Nor Juzgado"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtNorJuzgado" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="lblEtiRecibo" runat="server" Text="Nro. Recibo"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtRecibo" runat="server" CssClass="col-3"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-10 flex flex-just-s-between" style="margin-top:5px">
                        <div class="col-5">
                            <asp:Label ID="lblEtiValor" runat="server" Text="Valor"></asp:Label>
                        </div>
                        <div class="col-5">
                            <asp:TextBox ID="txtValor" runat="server" CssClass="col-3"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txtValor_FilteredTextBoxExtender" runat="server" TargetControlID="txtValor" FilterType="Custom, Numbers" ValidChars="."></asp:FilteredTextBoxExtender>
                        </div>
                    </div>
                    <div class="col-10">
                        <div class="col-10">
                            <asp:Label ID="Label6" runat="server" Text="Observaciones generales y/o medida cautelar"></asp:Label>
                        </div>
                        <div class="col-10">
                            <asp:TextBox ID="txtMotivo" runat="server" CssClass="col-10" Height="50px" TextMode="MultiLine"></asp:TextBox>
                        </div>
                    </div>

                    <div class="col-10 flex flex-just-center">
                        <div class="col-5 caja">
                            <asp:Button ID="cmdAgregar" runat="server" OnClick="cmdAgregar_Click" Text="Agregar" CssClass="col-10" />
                        </div>
                        <div class="col-5 caja">
                            <asp:Button ID="cmdNuevo" runat="server" OnClick="cmdNuevo_Click" Text="Nuevo" CssClass="col-10" />
                        </div>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblGrilla" runat="server" Text="NEW"></asp:Label>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="lblEtiEstadoProceso" runat="server" Text="Estado proceso"></asp:Label>
                        <br />
                        <asp:DropDownList ID="cmbEstadoProceso" runat="server">
                            <asp:ListItem Selected="True" Value="F">Finalizado</asp:ListItem>
                            <asp:ListItem Value="T">Tramite</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div style="display: none">
                        <asp:Label ID="Label14" runat="server" Text="Estado" Visible="false"></asp:Label>

                        <br />
                        <asp:DropDownList ID="cmbEstado" runat="server" Visible="False">
                            <asp:ListItem Selected="True" Value="P">Pendiente</asp:ListItem>
                            <asp:ListItem Value="C">Cancelado</asp:ListItem>
                            <asp:ListItem Value="E">Eliminado</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                </div>

                <div class="col-7 caja">
                    <div style="width: 100%; height: 335px; overflow: scroll;" class="tablaFija">
                        <asp:GridView ID="grdDetalleCostos" runat="server" AutoGenerateColumns="False" CellPadding="4" ForeColor="#333333"
                            GridLines="None" Width="100%" OnRowCancelingEdit="grdDetalleCostos_RowCancelingEdit"
                            OnRowDeleting="grdDetalleCostos_RowDeleting" OnRowEditing="grdDetalleCostos_RowEditing"
                            HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue color-white bg-high-blue"
                            OnRowUpdating="grdDetalleCostos_RowUpdating" OnRowCommand="grdDetalleCostos_RowCommand" CssClass="table">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <%--<asp:ButtonField CommandName="seleccionar" Visible="false" Text="Seleccionar">
                                    <ItemStyle ForeColor="#000066" />
                                </asp:ButtonField>--%>
                                <%--<asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ShowHeader="True">
                                    <ItemStyle ForeColor="Maroon" />
                                </asp:CommandField>--%>
                                <asp:TemplateField HeaderText="" ShowHeader="False" HeaderStyle-HorizontalAlign="Left" Visible="true">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDigit" runat="server" CommandName="Digit" Text="Digitalizacion"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CJ Num.">
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lnkNumeroCJGRD" Text='<%# Eval("CJ_NUMERO")%>' runat="server"></asp:LinkButton>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkNumeroCJGRD" CommandName="seleccionar" Text='<%# Eval("CJ_NUMERO")%>' runat="server"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cod">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblCodigo" Text='<%# Eval("CJ_CODIGO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigo" Text='<%# Eval("CJ_CODIGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="Proc.Judicial">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblDescripcionCstJud" Text='<%# Eval("DESCRIP_COSTO_JUDICIAL") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescripcionCstJud" Text='<%# Eval("DESCRIP_COSTO_JUDICIAL") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="M.C.">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblMedidaCautelarGRD2" Text='<%# Eval("MEDIDA_CAUTELAR") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblMedidaCautelarGRD2" Text='<%# Eval("MEDIDA_CAUTELAR") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblCodigoCautelarGRD2" Text='<%# Eval("COD_CAUTELAR") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodigoCautelarGRD2" Text='<%# Eval("COD_CAUTELAR") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tipo Medida Cautelar">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblNombreCautelarGRD2" Text='<%# Eval("NOM_CAUTELAR") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblNombreCautelarGRD2" Text='<%# Eval("NOM_CAUTELAR") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Cod Abog.">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblCodAbog" Text='<%# Eval("ABO_CODIGO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodAbog" Text='<%# Eval("ABO_CODIGO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Abogado">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblAbogado" Text='<%# Eval("ABOGADO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblAbogado" Text='<%# Eval("ABOGADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fecha">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblFecha" Text='<%# Eval("CJ_FECHA") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblFecha" Text='<%# Eval("CJ_FECHA") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cod Usu">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblCodUsuario" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodUsuario" Text='<%# Eval("CODIGO_USUARIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Usuario">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblUsuario" Text='<%# Eval("NOMBRES_USUARIO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblUsuario" Text='<%# Eval("NOMBRES_USUARIO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Credito">
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lnkNumcreditoGRD" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:LinkButton>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkNumcreditoGRD" ForeColor="#800000" CommandName="eliminar" Text='<%# Eval("NUMERO_CREDITO") %>' runat="server"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Motivo">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtMotivo" Text='<%# Eval("CJ_MOTIVO") %>' runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblMotivo" Text='<%# Eval("CJ_MOTIVO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Recibo">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtRecibo" Text='<%# Eval("CJ_RECIBO") %>' runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblRecibo" Text='<%# Eval("CJ_RECIBO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Valor">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtValor" Text='<%# Eval("CJ_VALOR") %>' runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblValor" Text='<%# Eval("CJ_VALOR") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Estado">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblEstado" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblEstado" Text='<%# Eval("ESTADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nom Estado">
                                    <EditItemTemplate>
                                        <asp:Label ID="lblNomEstado" Text='<%# Eval("NOMBRE_ESTADO") %>' runat="server"></asp:Label>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblNomEstado" Text='<%# Eval("NOMBRE_ESTADO") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Left" Visible="False">
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                        <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" />
                                </asp:TemplateField>

                            </Columns>
                            <EditRowStyle BackColor="#2461BF" />
                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#EFF3FB" />
                            <SelectedRowStyle BackColor="Yellow" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
            </div>
            <div id="Panel1" style="display: none;">
                <iframe id="frameeditexpanse" frameborder="0"  src="ListadoSocioPopupC.aspx?tipo=0&producto=1&moneda=<%=1 %>&tipopersona=0" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="cmdBuscarSocio" runat="server" Text="buscar socio" Style="display: none;" OnClick="cmdBuscarSocio_Click" />

            <div class="popup_Buttons" style="display: none">
                <input id="btnOkay1" value="Done" type="button" />
                <input id="btnCancel1" value="Cancel" type="button" />
            </div>
            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel1" Drag="true"
                OkControlID="btnOkay1" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
            <asp:Button ID="cmdCiudad" Style="display: none;" runat="server" Text="Button" OnClick="cmdCiudad_Click" />

            <!--CARGA LA DOCUMENTOLOGIA-->
            <asp:LinkButton ID="LinkButtonDOCUFIN" runat="server" Text="........." Style="display: none;"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender_DOCUFIN" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancelDOCUFIN" Drag="true"
                OkControlID="btnOkayDOCUFIN" PopupControlID="PanelDOCUFIN"
                TargetControlID="LinkButtonDOCUFIN">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayDOCUFIN" value="Done" type="button" />
                <input id="btnCancelDOCUFIN" value="Cancel" type="button" />
            </div>
            <input id="hddCodDOCUFIN" type="hidden" />
            <div id="PanelDOCUFIN" style="display: none;">
                <iframe id="IframeDOCUFIN" frameborder="0" src="" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

