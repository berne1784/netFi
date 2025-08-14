<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="AnulacionCheques.aspx.cs" Inherits="Default3" %>

<%@ Register src="UserControls/OKMessageBox.ascx" tagname="OKMessageBox" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

<uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
<table>
<tr>
<td>
    
  <fieldset id="listache" runat="server">
        <legend class="etiquetaCabeceraFormulario">Detalle de Cheques Pendientes</legend>


        <table>
            <tr>
                
                <td class="etiquetaFormulario">
                    Moneda: &nbsp;
                </td>

                <td>
                        <asp:TextBox ID="txtMoneda0" 
                            runat="server" 
                            Width="45px" 
                            AutoPostBack="True"  
                            TabIndex="5" 
                            OnTextChanged="txtMoneda0_TextChanged"
                            CssClass="configuracionControles"> </asp:TextBox>
                        &nbsp;
                        <asp:DropDownList ID="cmbMoneda" 
                            runat="server" 
                            Width="130px" 
                            AutoPostBack="True" 
                            TabIndex="5" 
                            OnTextChanged="cmbMoneda_TextChanged"
                            CssClass="configuracionControles">
                        </asp:DropDownList>
                    </td>
            
            </tr>        
        </table>


    <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>

    <asp:Panel ID="pan" runat="server" Height="300px" Width="1090px" ScrollBars="Vertical">

               
                <asp:GridView ID="grdCheques" 
                    runat="server" 
                    AutoGenerateColumns="False" 
                    GridLines="None"                    
                    Width="1070px"
                    CssClass="grids" >
                    <RowStyle CssClass="fila" />
                    <AlternatingRowStyle CssClass="filaAlterna" />
                        <Columns>
                            <asp:BoundField HeaderText="" DataField="CODIGO_SUCURSAL" />
                            <asp:BoundField HeaderText="SUCURSAL" DataField="DESC_SUCURSAL" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="" DataField="CODIGO_AGENCIA" />
                            <asp:BoundField HeaderText="AGENCIA" DataField="DESC_AGENCIA" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="" DataField="CODIGO_BANCO" />
                            <asp:BoundField HeaderText="BANCO" DataField="DESC_BANCO" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="#CTA.BANCO" DataField="CUENTA_BANCO" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="#CHEQUE" DataField="NUMERO_CHEQUE" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="VALOR" DataField="VALOR" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="BENEFICIARIO" DataField="NOMBRE_BENEFICIARIO_CH" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="CTA.SOCIO" DataField="CUEN_NUMERO_CUENTA" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="CUENTA" DataField="CUENTA_BANCO" ItemStyle-HorizontalAlign="Center"/>
                            <asp:BoundField HeaderText="" DataField="CODIGO_SOCIO" />
                            <asp:BoundField HeaderText="" DataField="CEDULA_RUC" />
                            <asp:BoundField HeaderText="" DataField="NUM_COMPROBANTE" />                            
                            
                            <asp:TemplateField HeaderText="Anula" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="ChkCheque" 
                                        OnCheckedChanged="ChkCheque_OnCheckedChanged"
                                        AutoPostBack="true"                                       
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    <FooterStyle CssClass="pieTabla" />
                    <HeaderStyle CssClass="cabeceraTabla" />
                    <PagerStyle CssClass="paginadorTabla" />
                    <SelectedRowStyle CssClass="filaSeleccionada" />
                    <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
                    <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
                    <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
                    <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
                </asp:GridView>

        
                </asp:Panel>


                <table>


                <tr>
                <td>
                
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                    &nbsp;</td>

                <td width="140">
                        <asp:Button ID="cmdAnula" runat="server" Text="Anular" OnClientClick="this.disabled = true" UseSubmitBehavior="false"
                            CssClass="botonesFormularios" onclick="cmdAnula_Click"/>               
                
                </td>
                <td width="140">
                        <asp:Button ID="cmdCancelar" runat="server" Text="Cancelar" 
                            CssClass="botonesFormularios" onclick="cmdCancelar_Click"/>               
                
                </td>
                
                
                                 
                </tr>                
                </table>
                
          </fieldset> 

</td>


</tr>
</table>

<asp:TextBox ID="sele" runat="server" Visible="false">-1</asp:TextBox>

</asp:Content>

