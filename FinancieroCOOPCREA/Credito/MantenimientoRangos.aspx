<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="MantenimientoRangos.aspx.cs" Inherits="Credito_MantenimientoRangos" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
           <table style="width:100%">
               <tr>
                   <td align="center">
                       <asp:Label ID="Label1" runat="server" Text="PARAMETROS GENERALES" CssClass="etiquetaCabeceraTabla"></asp:Label>
                   </td>
               </tr>
           </table>

            <table style="width:100%">
                <tr>
                    <td class="auto-style40">

                    </td>
                    <td class="auto-style49">

                    </td>
                    <td>

                    </td>

                </tr>

                <tr>
                    <td class="auto-style40">

                    </td>
                    <td class="auto-style49">

                    </td>
                    <td>

                    </td>

                </tr>

                <tr>
                    <td class="auto-style40" valign="top">
                        <table>
                            <tr>
                                <td>

                                    <asp:Label ID="Label2" runat="server" Text="CODIGO : "></asp:Label>

                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodParGenRango" runat="server" Enabled="False" Width="40px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label3" runat="server" Text="DESCRIPCIÓN : "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtDesParGenRango" runat="server" Enabled="False"></asp:TextBox>

                                </td>
                            </tr>
                        </table>

                        <table style="width:100%">
                            <tr>
                                <td>

                                </td>
                                <td>

                                </td>
                                <td>

                                </td>
                                <td>

                                </td>
                                <td>

                                </td>
                            </tr>
                            <tr>
                                <td style="width:20%">

                                </td>
                                <td style="width:15%">
                                    <asp:ImageButton ID="ibNuevo" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" OnClick="ibNuevo_Click" Width="26px" />
                                </td>
                                <td style="width:15%">
                                    <asp:ImageButton ID="ibGuarda" runat="server" CssClass="itemMenuSelec" Enabled="False" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda_Click" Width="26px" />
                                </td>
                                <td>
                                    <asp:ImageButton ID="ibBorra" runat="server" CssClass="itemMenuSelec" Enabled="False" Height="27px" ImageUrl="~/icon/gtk-cancel.png" OnClick="ibBorra_Click" Width="26px" />
                                </td>
                                <td></td>
                            </tr>
                        </table>

                        <br />
                        <br />

                        <table style="width:100%">
                            <tr>
                                <td align="center">

                                    <asp:Label ID="lblMensaje" runat="server" Font-Bold="True" Font-Size="Medium"></asp:Label>

                                </td>
                            </tr>
                        </table>
                    </td>

                    <td class="auto-style49" valign="top">

                        <asp:Label ID="lblCodigo" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblOpcion" runat="server" Visible="False"></asp:Label>
                        <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>

                    </td>
                    <td valign="top">
                        <table>
                            <tr>
                                <td>

                                    <asp:Label ID="Label4" runat="server" Text="DESCRIPCIÓN DEL PARÁMETRO : "></asp:Label>

                                </td>
                                <td>
                                    <asp:TextBox ID="txtBuscarParametro" runat="server" Width="250px" AutoPostBack="True" OnTextChanged="txtBuscarParametro_TextChanged"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" OnClick="btnBuscar_Click" />
                                </td>
                            </tr>
                        </table>

                        <table>
                            <tr>
                                <td class="auto-style50">

                                    <asp:GridView ID="gvParamGene" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="mGrid" GridLines="Vertical" OnPageIndexChanging="gvParamGene_PageIndexChanging" OnSelectedIndexChanged="gvParamGene_SelectedIndexChanged" PageSize="5" style="margin-left: 0px" TabIndex="2" Width="762px">
                                        <RowStyle BackColor="#CCCCCC" CssClass="fila" ForeColor="#333333" />
                                        <AlternatingRowStyle BackColor="White" CssClass="filaAlterna" ForeColor="#284775" />
                                        <Columns>
                                            <asp:BoundField DataField="CODIGO_PARAMETRO" HeaderText="CODIGO">
                                            <HeaderStyle Height="10px" HorizontalAlign="Justify" />
                                            <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DESCRIPCION_PARAMETRO" HeaderText="DESCRIPCION">
                                            <HeaderStyle HorizontalAlign="Justify" />
                                            <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="FECHA_CREACION" HeaderText="FECHA DE CREACION">
                                            <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ULT_FECHA_ACT" HeaderText="FECHA DE ACTUALIZACION">
                                            <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="COD_USUARIO_CREA" HeaderText="USUARIO CREA">
                                            <ItemStyle HorizontalAlign="Justify" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="COD_USUARIO_MOD" HeaderText="USUARIO MODIFICA">
                                            <ItemStyle HorizontalAlign="Justify" Wrap="False" />
                                            </asp:BoundField>
                                            <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True">
                                            <ControlStyle Font-Bold="True" ForeColor="#000099" />
                                            <ItemStyle HorizontalAlign="Justify" />
                                            </asp:CommandField>
                                        </Columns>
                                        <PagerSettings FirstPageImageUrl="~/imagenes/control_start_blue.png" LastPageImageUrl="~/imagenes/control_end_blue.png" Mode="NextPreviousFirstLast" NextPageImageUrl="~/imagenes/control_fastforward_blue.png" PageButtonCount="20" PreviousPageImageUrl="~/imagenes/control_rewind_blue.png" />
                                        <PagerStyle CssClass="paginadorTabla" />
                                        <HeaderStyle BackColor="#669999" CssClass="cabeceraTabla" />
                                        <%--CssClass="cabeceraTabla"--%>
                                        <SelectedRowStyle CssClass="filaSeleccionada" />
                                        <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                                        <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                                        <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                                        <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                                    </asp:GridView>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>  
                <tr>
                    <td>

                    </td>
                    <td class="auto-style49"></td>
                    <td></td>
                </tr>              
            </table>

            <table style="width:100%">
                <tr>
                    <td align="center">

                        <asp:Label ID="Label6" runat="server" Text="DETALLE DE LOS PARAMETROS" CssClass="etiquetaCabeceraTabla"></asp:Label>

                    </td>
                </tr>
            </table>

            <table style="width:100%">
                <tr>
                    <td class="auto-style45">

                    </td>
                    <td class="auto-style48">

                    </td>
                    <td>

                    </td>
                </tr>
                <tr>
                    <td class="auto-style45">

                    </td>
                    <td class="auto-style48">

                    </td>
                    <td>

                    </td>
                </tr>
                <tr>
                    <td class="auto-style45" > <%--class="auto-style43"--%>
                        <table style="width:100%">
                            <tr>
                                <td>

                                    <asp:Label ID="Label7" runat="server" Text="CODIGO : "></asp:Label>

                                </td>
                                <td>
                                    <asp:TextBox ID="txtCodParDetRango" runat="server" Enabled="False" Width="40px"></asp:TextBox>
                                </td>
                                
                            </tr>

                            <tr>
                                <td>

                                    <asp:Label ID="Label8" runat="server" Text="DESCRIPCIÓN : "></asp:Label>

                                </td>
                                <td>
                                    <asp:TextBox ID="txtDesParDetRango" runat="server" Enabled="False"></asp:TextBox>
                                </td>
                                
                            </tr>

                            <tr>
                                <td>

                                    <asp:Label ID="Label10" runat="server" Text="LIM.INFERIOR : "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtLimInf" runat="server" Enabled="False"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td style="width:100%">

                                    <asp:Label ID="Label9" runat="server" Text="LIM.SUPERIOR : "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtLimSup" runat="server" Enabled="False"></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label11" runat="server" Text="DATO ADICIONAL : "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtDatoAdicional" runat="server" Enabled="False"></asp:TextBox>

                                </td>
                            </tr>
                        </table>


                        <table style="width:100%">
                            <tr>
                                <td>

                                </td>
                                <td>

                                </td>
                                <td>

                                </td>
                                <td>

                                </td>
                                <td>

                                </td>
                                <tr>
                                <td>

                                </td>
                                <td style="width:15%">

                                </td>
                                <td style="width:15%">

                                </td>
                                <td>

                                </td>
                                <td>

                                </td>
                                    <tr>
                                <td style="width:20%">

                                </td>
                                <td style="width:15%">

                                    <asp:ImageButton ID="ibNuevo1" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" OnClick="ibNuevo1_Click" Width="26px" />

                                </td>
                                <td style="width:15%">

                                    <asp:ImageButton ID="ibGuarda1" runat="server" CssClass="itemMenuSelec" Enabled="False" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda1_Click" Width="26px" />

                                </td>
                                <td>

                                    <asp:ImageButton ID="ibBorra1" runat="server" CssClass="itemMenuSelec" Enabled="False" Height="27px" ImageUrl="~/icon/gtk-cancel.png" OnClick="ibBorra1_Click" Width="26px" />

                                </td>
                                <td>

                                </td>
                            </tr>
                        </table>

                        <br />
                        <br />
                        
                        <table style="width:100%">
                            <tr>
                                <td align="center">

                                    <asp:Label ID="lblMenDetalle" runat="server" Font-Bold="True" Font-Size="Medium"></asp:Label>

                                </td>
                            </tr>
                        </table>

                    </td>
                    <td class="auto-style48" valign="top">

                        <asp:Label ID="lblOpcionDet" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblAccionDet" runat="server" Visible="False"></asp:Label>

                    </td>
                    <td valign="top">

                        <asp:GridView ID="gvParDetalle" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="mGrid" EmptyDataText="EL PARAMETRO SELECCIONADO NO CONTIENE DETALLES.." GridLines="Vertical" OnPageIndexChanging="gvParDetalle_PageIndexChanging" OnSelectedIndexChanged="gvParDetalle_SelectedIndexChanged" PageSize="5" Visible="False" Width="760px">
                            <RowStyle BackColor="#CCCCCC" CssClass="fila" ForeColor="#333333" />
                            <AlternatingRowStyle BackColor="White" CssClass="filaAlterna" ForeColor="#284775" />
                            <Columns>
                                <asp:BoundField DataField="CODIGO_PARAMETRO" HeaderText="CODIGO">
                                <HeaderStyle Height="5px" VerticalAlign="Top" Wrap="True" />
                                <HeaderStyle HorizontalAlign="Justify" />
                                <ItemStyle Height="10px" HorizontalAlign="Left" />
                                </asp:BoundField>
                                <asp:BoundField DataField="CODIGO_DET_PARAM" HeaderText="CODIGO DETALLE">
                                <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:BoundField DataField="DESCRIPCION" HeaderText="DESCRIPCION">
                                <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:BoundField DataField="LIMITE_INFERIOR" HeaderText="LIM.INFERIOR" />
                                <asp:BoundField DataField="LIMITE_SUPERIOR" HeaderText="LIM.SUPERIOR" />
                                <asp:BoundField DataField="DATO_ADICIONAL" HeaderText="DATO ADICIONAL" />
                                <asp:BoundField DataField="FECHA_CREACION" HeaderText="FECHA DE CREACION">
                                <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ULT_FECHA_ACT" HeaderText="FECHA DE ACTUALIZACION">
                                <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:BoundField DataField="COD_USUARIO_CREA" HeaderText="USUARIO CREA">
                                <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:BoundField DataField="COD_USUARIO_MOD" HeaderText="USUARIO MODIFICA">
                                <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:CommandField SelectText="Seleccionar" ShowSelectButton="True">
                                <ControlStyle Font-Bold="True" ForeColor="#000099" />
                                <ItemStyle Font-Bold="True" />
                                <ItemStyle HorizontalAlign="Justify" />
                                </asp:CommandField>
                            </Columns>
                            <%--<EditRowStyle BackColor="#9966FF" />
                                 <FooterStyle BackColor="#5D7B9D" CssClass="pieTabla" ForeColor="White" />
                                 <HeaderStyle BackColor="#669999" CssClass="cabeceraTabla" />--%>
                            <PagerSettings FirstPageImageUrl="~/imagenes/control_start_blue.png" LastPageImageUrl="~/imagenes/control_end_blue.png" Mode="NextPreviousFirstLast" NextPageImageUrl="~/imagenes/control_fastforward_blue.png" PageButtonCount="20" PreviousPageImageUrl="~/imagenes/control_rewind_blue.png" />
                            <PagerStyle CssClass="paginadorTabla" />
                            <SelectedRowStyle CssClass="filaSeleccionada" />
                            <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                            <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                            <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                            <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                        </asp:GridView>

                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
<asp:Content ID="Content3" runat="server" contentplaceholderid="HeadContent">
    <style type="text/css">
        .auto-style40 {
            width: 260px;
        }
        .itemMenuSelec {}
        .auto-style45 {
            width: 300px;
        }
        .auto-style48 {
            width: 96px;
        }
        .auto-style49 {
            width: 81px;
        }
        .auto-style50 {
            width: 757px;
        }
    </style>
</asp:Content>
