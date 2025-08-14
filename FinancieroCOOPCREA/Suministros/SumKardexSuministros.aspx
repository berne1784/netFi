<%@ Page Language="C#" Title="Kardex de Suministros" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="SumKardexSuministros.aspx.cs" Inherits="Suministros_SumKardexSuministros" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="../UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="../UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        function NewExpanseOkaySUM(vari) {
            if (vari == 'SUMINI') {
                document.getElementById('<%=txtSuministroIni.ClientID %>').value = document.getElementById('hidCodSI').value;
                document.getElementById('<%=txtNombreSumiIni.ClientID %>').value = document.getElementById('hidNomSI').value;
            }
            if (vari == 'SUMFIN') {
                document.getElementById('<%=txtSuministroFin.ClientID %>').value = document.getElementById('hidCodSF').value;
                document.getElementById('<%=txtNombreSumiFin.ClientID %>').value = document.getElementById('hidNomSF').value;
            }
        }
        function CancelarLG() {
        }

        function DescripcionProdIni() {
            var CodIni = document.getElementById('<%=txtSuministroIni.ClientID %>').value;
            if (CodIni.length != 0) {
                __doPostBack("<%= btnCargaDescripProdIni.UniqueID %>", "");
            }
        }

        function DescripcionProdFin() {
            var CodFin = document.getElementById('<%=txtSuministroFin.ClientID %>').value;
            if (CodFin.length != 0) {
                __doPostBack("<%= btnCargarDescripcionProdFin.UniqueID %>", "");
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <head>
        <link href="../imagenes/logo_vima.png" rel="Shortcut Icon" />
    </head>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
            <div class="col-10 flex flex-just-center">
                <asp:Label ID="Label1" runat="server" Text="Kardex de Suministros" ForeColor="#000066" Font-Bold="true" CssClass="txt-medium"></asp:Label>
            </div>

            <div class="col-10 flex flex-wrap flex-just-center flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                <div class="col-6 flex flex-wrap">
                    <div class="col-8 caja">
                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center">
                            <div class="col-2">
                                <asp:Label ID="Label2" runat="server" Text="Suministro Inicial"></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtSuministroIni" onBlur="DescripcionProdIni();" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:TextBox ID="txtNombreSumiIni" runat="server" CssClass="col-7"></asp:TextBox>
                                <asp:Button ID="btnBuscaSumiIni" runat="server" Text="..." OnClick="btnBuscaSumiIni_Click" />
                                <asp:Button ID="btnCargaDescripProdIni" runat="server" Text="Button" style="display:none" OnClick="btnCargaDescripProdIni_Click" />
                                <input id="hidCodSI" type="hidden" />
                                <input id="hidNomSI" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label3" runat="server" Text="Suministro Final"></asp:Label>
                            </div>

                            <div class="col-8">
                                <asp:TextBox ID="txtSuministroFin" onBlur="DescripcionProdFin();" CssClass="col-2" runat="server"></asp:TextBox>
                                <asp:TextBox ID="txtNombreSumiFin" runat="server" CssClass="col-7"></asp:TextBox>
                                <asp:Button ID="btnBuscaSumiFin" runat="server" Text="..." OnClick="btnBuscaSumiFin_Click" />
                                <asp:Button ID="btnCargarDescripcionProdFin" runat="server" style="display:none" Text="Button" OnClick="btnCargarDescripcionProdFin_Click" />
                                <input id="hidCodSF" type="hidden" />
                                <input id="hidNomSF" type="hidden" />
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="Label4" runat="server" Text="Sucursal Inicial"></asp:Label>
                            </div>

                            <div class="col-3">
                                <asp:DropDownList ID="ddlSucursalInicial" CssClass="col-9" runat="server"></asp:DropDownList>
                            </div>

                            <div class="col-2">
                                <asp:Label ID="Label5" runat="server" Text="Sucursal Final"></asp:Label>
                            </div>

                            <div class="col-3">
                                <asp:DropDownList ID="ddlSucursalFinal" CssClass="col-9" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-10 flex flex-wrap flex-align-content-center flex-align-items-center" style="margin-top: 5px">
                            <div class="col-2">
                                <asp:Label ID="lblEtiFechaIni" runat="server" Text="Fecha Inicial: "></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="TxtFechaInicial" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskFechaI" runat="server" TargetControlID="TxtFechaInicial" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="imgPopup1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="TxtFechaInicial_CalendarExtender" PopupButtonID="imgPopup1" runat="server" Format="dd/MM/yyyy" TargetControlID="TxtFechaInicial" />
                            </div>

                            <div class="col-2">
                                <asp:Label ID="lblEtiFechaFin" runat="server" Text="Fecha Final: "></asp:Label>
                            </div>
                            <div class="col-3">
                                <asp:TextBox ID="txtFechaFinal" runat="server" CssClass="col-6" Font-Bold="False"></asp:TextBox>
                                <asp:MaskedEditExtender
                                    ID="MaskedEditExtender1" runat="server" TargetControlID="txtFechaFinal" Mask="99/99/9999" MessageValidatorTip="true"
                                    OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError" MaskType="Date"
                                    InputDirection="RightToLeft" AcceptNegative="Left" DisplayMoney="Left" ErrorTooltipEnabled="True" />
                                <asp:ImageButton ID="ImageButton1" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" Height="16" />
                                <asp:CalendarExtender ID="txtFechaFinal_CalendarExtender1" PopupButtonID="ImageButton1" runat="server" Format="dd/MM/yyyy" TargetControlID="txtFechaFinal" />
                            </div>
                        </div>
                    </div>

                    <div class="col-2 caja">
                        <div class="col-10 caja">
                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="col-10" OnClick="btnNuevo_Click" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="btnConsultar" CssClass="col-10" runat="server" OnClick="btnConsultar_Click" Text="Consultar" />
                        </div>
                        <div class="col-10 caja">
                            <asp:Button ID="btnExcel" runat="server" Text="Excel" CssClass="col-10" OnClick="btnExcel_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-10" style="margin-top: 5px; overflow-y:scroll; height:400px">
                <asp:DataList ID="dtlKardex" runat="server" DataKeyField="secuencia" OnItemDataBound="dtlKardex_ItemDataBound" Width="100%" Height="16px">
                    <ItemTemplate>
                        <table style="width: 100%; border: 1px solid #c2c2c2">
                            <tr>
                                <td style="font-size: small; font-weight: bold; width: 20px; color: #E04900;">Producto:</td>
                                <td style="font-size: small; font-weight: bold;">
                                    <asp:Label ID="lblProducto" runat="server" Text='<%# Bind("producto") %>'></asp:Label>
                                </td>

                                <td style="text-align: right; color: #E04900; font-size: small; font-weight: bold;">Saldo Cantidad:</td>
                                <td style="text-align:right">
                                    <asp:Label ID="Label3" runat="server" Text='<%# Bind("sal_cantidad") %>'></asp:Label>
                                </td>
                                <td style="text-align: right; color: #E04900; font-size: small; font-weight: bold; display:none">Secuencia:</td>
                                <td style="display:none">
                                    <asp:Label ID="lblSecuenciaDL" runat="server" Text='<%# Bind("secuencia") %>'></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td style="font-size: small; font-weight: bold; color: #E04900;">Sucursal:</td>
                                <td style="font-size: small; font-weight: bold" class="auto-style40">
                                    <asp:Label ID="lblDescripcion" runat="server" Text='<%# Bind("sucursal") %>'></asp:Label>
                                </td>
                                <td style="text-align: right; color: #E04900; font-size: small; font-weight: bold;">Saldo Unitario:</td>
                                <td style="text-align:right">
                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("sal_costo_unit") %>'></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td colspan="2" style="color: #E04900; font-size: small; font-weight: bold;"></td>
                                
                                <td style="text-align: right; color: #E04900; font-size: small; font-weight: bold;">Saldo Total:</td>
                                <td style="text-align:right">
                                    <asp:Label ID="lblSaldoAnterior" runat="server" Text='<%# Bind("sal_costo_total") %>'></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td colspan="5" style="font-size: small; font-weight: bold;">
                                    <asp:GridView ID="grdKardexDet" runat="server" AutoGenerateColumns="False" CssClass="table" HeaderStyle-CssClass="table-header tableHeader color-white bg-high-blue" HeaderStyle-BackColor="#0751C4" RowStyle-BackColor="#ffffff" FooterStyle-BackColor="#ffff66" OnRowDataBound="grdKardexDet_RowDataBound" ShowFooter="True" Width="100%" Style="font-size: xx-small">
                                        <Columns>
                                            <asp:TemplateField HeaderText="# Tran." HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#0751C4" ItemStyle-BackColor="#FFFFFF" ItemStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNumTranGRDKAR" runat="server" Text='<%# Bind("num_tran")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fecha" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#0751C4" ItemStyle-BackColor="#FFFFFF" ItemStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbltrans_fecha" runat="server" Text='<%# Convert.ToDateTime(Eval("trans_fecha")).ToString("dd/MM/yyyy") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción Movimiento" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#0751C4" ItemStyle-BackColor="#FFFFFF" ItemStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescripcionMovimientoGRDKAR" runat="server" Text='<%# Bind("descripcion")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Documento" Visible="false" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#0751C4" ItemStyle-BackColor="#FFFFFF" ItemStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDocumento" runat="server" Text='<%# Bind("documento") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cod Doc" Visible="false" FooterStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#0751C4" ItemStyle-BackColor="#FFFFFF" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text="Totales ------&gt;"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDocumento" runat="server" Text='<%# Bind("doc_codigo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField FooterStyle-Font-Size="Small" HeaderText="Cant Ing" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#0099ff" ItemStyle-BackColor="#66ccff" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="LblCantIngresos" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantIng" runat="server" Text='<%# Bind("ing_cantidad") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField FooterStyle-Font-Size="Small" HeaderText="Cost Unit Ing" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#0099ff" ItemStyle-BackColor="#66ccff" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="LblCostIng" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCostUnitIng" runat="server" Text='<%# Bind("ing_costo_unit") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField FooterStyle-Font-Size="Small" HeaderText="Cost Total Ing" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#0099ff" ItemStyle-BackColor="#66ccff" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="LblTotIng" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCostTotalIng" runat="server" Text='<%# Bind("ing_costo_total") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField FooterStyle-Font-Size="Small" HeaderText="Cant Egr" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#ff9999" ItemStyle-BackColor="#ffccff" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="LblCantEgresos" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantEgr" runat="server" Text='<%# Bind("egr_cantidad") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField FooterStyle-Font-Size="Small" HeaderText="Cost Unit Egr" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#ff9999" ItemStyle-BackColor="#ffccff" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="LblCostoEgr" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCostUnitEgr" runat="server" Text='<%# Bind("egr_costo_unit") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField FooterStyle-Font-Size="Small" HeaderText="Cost Total Egr" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#ff9999" ItemStyle-BackColor="#ffccff" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="LblTotEgr" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCostTotalEgr" runat="server" Text='<%# Bind("egr_costo_total") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cant Sal" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#99ff66" ItemStyle-BackColor="#ccff66" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblTotalCant" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCantSal" runat="server" Text='<%# Bind("sal_cantidad") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cost Unit Sal" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#99ff66" ItemStyle-BackColor="#ccff66" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblTotalCostUnit" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCostUnitSal" runat="server" Text='<%# Bind("sal_costo_unit") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cost Total Sal" HeaderStyle-Font-Size="Small" HeaderStyle-BackColor="#99ff66" ItemStyle-BackColor="#ccff66" ItemStyle-Font-Size="Small">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblTotalCostTotalSal" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCostTotalEgr" runat="server" Text='<%# Bind("sal_costo_total") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                        <br>
                    </ItemTemplate>
                </asp:DataList>
            </div>

            <asp:LinkButton ID="lnkBuscar" runat="server" Text="..." Style="display: none"></asp:LinkButton>
            <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
                BackgroundCssClass="ModalPopupBG" CancelControlID="btnCanceli" Drag="true"
                OkControlID="btnOkayi" PopupControlID="pnlBuscar"
                TargetControlID="lnkBuscar">
            </asp:ModalPopupExtender>
            <div class="popup_Buttons" style="display: none">
                <input id="btnOkayi" value="Done" type="button" />
                <input id="btnCanceli" value="Cancel" type="button" />
            </div>
            <div id="pnlBuscar" style="display: none;">
                <iframe id="Iframe1" frameborder="0" runat="server" scrolling="auto" class="col-10" style="position: fixed; top: 0; left: 0; height: 100vh;"></iframe>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
