<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="Mantenimiento.aspx.cs" Inherits="Incorporar_Mantenimiento" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Src="~/UserControls/OKMessageBox.ascx" TagName="OKMessageBox" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/SINOMessageBox.ascx" TagName="SINOMessageBox" TagPrefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .itemMenuSelec
        {
            color: #ffffff;
            margin-left: 1px;
        }
        .auto-style50 {
            width: 40px;
        }
        .auto-style52 {
            width: 67px;
        }

        .auto-style54 {
            width: 243px;
        }

        .auto-style55 {
            width: 191px;
        }

        .auto-style56 {
            width: 43px;
        }
        .auto-style58 {
            width: 68px;
        }
        .auto-style59 {
            width: 737px;
        }
        .auto-style60 {
            width: 300px;
        }

    </style>
    </asp:Content>

 
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">

        function limpiar() {
            document.getElementById('<%=txtCodParamGen.ClientID%>').value='';

        }
 </script><asp:ScriptManager ID="ScriptManager1" runat="server"> </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%"><%--class="anchoTotal"--%>
                <tr>
                    <td align="center">

                        <asp:Label ID="Label6" runat="server" CssClass="etiquetaCabeceraTabla" Text="PARAMETROS GENERALES"></asp:Label>

                    </td>
                </tr>
            </table>
        <table width="100%">   <%--class="anchoTotal" --%>        
          <tr>
              <td class="auto-style3">

              </td>
              <td class="auto-style58"></td>
              <td class="auto-style59"></td>
          </tr>
            <tr>
                <td class="auto-style3">

                    &nbsp;</td>
                <td class="auto-style58">
                   
                </td>
                <td class="auto-style59"></td>
            </tr>

            <tr>
                
                <td class="auto-style32" valign="top">
                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="CODIGO : "></asp:Label>
                            </td>
                            <td>

                                <asp:TextBox ID="txtCodParamGen" runat="server" Enabled="False" Width="30px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txtCodParamGen_FilteredTextBoxExtender" FilterType="Numbers"
                                     runat="server" TargetControlID="txtCodParamGen">
                                </asp:FilteredTextBoxExtender>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="DESCRIPCION : "></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDescripParamGene" runat="server" Enabled="False"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                    <table style="width:100%"><%--class="anchoTotal"--%>
                        <tr>
                            <td>

                            </td>
                            <td>

                            </td>
                            <td>

                            </td>
                            <td></td>
                            <td></td>
                        </tr>

                        <tr>
                            <td style="width:20%">

                            </td>
                            <td style="width:15%">

                                <asp:ImageButton ID="ibNuevo" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" OnClick="ibNuevo_Click" Width="26px" />

                            </td>
                            <td style="width:15%">

                                <asp:ImageButton ID="ibGuarda" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda_Click" Width="26px" Enabled="False" />

                            </td>
                            <td>

                                <asp:ImageButton ID="ibBorra" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/gtk-cancel.png" OnClick="ibBorra_Click" Width="26px" Enabled="False" />

                            </td>
                            <td>

                            </td>
                        </tr>

                        
                    </table>
                    <br />
                    <br />
                    
                    <table width="100%"><%--class="anchoTotal"--%>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblMensaje" runat="server" Font-Size="Medium"></asp:Label>
                            </td>
                        </tr>
                    </table>
                    
                </td>
                <td class="auto-style58" valign="top" align="center">
                    
                    <asp:Label ID="lblAccion" runat="server" Visible="False"></asp:Label>
                    <br />
                    <asp:Label ID="lblOpcion" runat="server" Visible="False"></asp:Label>
                    
                    <asp:Label ID="lblCodigo" runat="server" Visible="False"></asp:Label>
                    <asp:Label ID="lblDes" runat="server" Visible="False"></asp:Label>
                    
                </td>
                <td valign="top" class="auto-style59">
                    <table>
                        <tr>
                            <td>
                                <table>
                                    <tr>
                                        <td class="auto-style55">
                                            <asp:Label ID="Label3" runat="server" Text="DESCRIPCION DEL PARAMETRO : "></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtBuscaParametro" runat="server" Width="249px" AutoPostBack="True" OnTextChanged="txtBuscaParametro_TextChanged"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" OnClick="btnBuscar_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="gvParamGene" runat="server" style="margin-left: 0px" AutoGenerateColumns="False" GridLines="Vertical" Width="755px" PageSize="5" CssClass="mGrid" OnSelectedIndexChanged="gvParamGene_SelectedIndexChanged" AllowPaging="True" OnPageIndexChanging="gvParamGene_PageIndexChanging" TabIndex="2">
                                    <RowStyle BackColor="#CCCCCC" CssClass="fila" ForeColor="#333333" />
                                    
                                    <AlternatingRowStyle BackColor="White" CssClass="filaAlterna" ForeColor="#284775" />
                                    <Columns>
                                        <asp:BoundField DataField="CODIGO_PARAMETRO" HeaderText="CODIGO">
                                        <HeaderStyle HorizontalAlign="Justify" Height="10px" />
                                        <ItemStyle HorizontalAlign="Justify" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="DESCRIPCION_PARAMETRO" HeaderText="DESCRIPCION" >
                                        <HeaderStyle HorizontalAlign="Justify" />
                                        <ItemStyle HorizontalAlign="Justify" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FECHA_CREACION" HeaderText="FECHA DE CREACION" >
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
                                        <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" >
                                        <ControlStyle Font-Bold="True" ForeColor="#000099" />
                                        <ItemStyle HorizontalAlign="Justify" />
                                        </asp:CommandField>
                                    </Columns>
                                 <PagerSettings FirstPageImageUrl="~/imagenes/control_start_blue.png" LastPageImageUrl="~/imagenes/control_end_blue.png" Mode="NextPreviousFirstLast" NextPageImageUrl="~/imagenes/control_fastforward_blue.png" PageButtonCount="20" PreviousPageImageUrl="~/imagenes/control_rewind_blue.png" />
                                 <PagerStyle CssClass="paginadorTabla" />
                                 <HeaderStyle CssClass="cabeceraTabla" BackColor="#669999"/>  <%--CssClass="cabeceraTabla"--%>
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
                <td class="auto-style58"></td>
                <td class="auto-style59"></td>
            </tr>
              
        </table>


            <table width="100%"> <%--class="anchoTotal"--%>
                <tr>
                    <td align="center">

                        <asp:Label ID="Label7" runat="server" CssClass="etiquetaCabeceraTabla" Text="DETALLE DE LOS PARAMETROS"></asp:Label>

                    </td>
                </tr>
            </table>



            <table width="100%"> <%--class="anchoTotal"--%>
                <tr>
                    <td class="auto-style60">

                    </td>
                    <td class="auto-style56">

                    </td>
                    <td>

                    </td>
                </tr>
                <tr>
                    <td class="auto-style60">

                    </td>
                    <td class="auto-style56">

                    </td>
                    <td>

                    </td>
                </tr>
                <tr>
                    
                    <td class="auto-style60" valign="top">
                        <table>
                            <tr>
                                <td>

                                    <asp:Label ID="Label4" runat="server" Text="CODIGO : "></asp:Label>

                                </td>
                                <td valign="top">

                                    <asp:TextBox ID="txtCodParDet" runat="server" Width="30px" Enabled="False"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" FilterType="Numbers"
                                     runat="server" TargetControlID="txtCodParDet">
                                </asp:FilteredTextBoxExtender>

                                </td>
                            </tr>
                            <tr>
                                <td>

                                    <asp:Label ID="Label5" runat="server" Text="DESCRIPCION : "></asp:Label>

                                </td>
                                <td>

                                    <asp:TextBox ID="txtDesParDet" runat="server" Enabled="False"></asp:TextBox>

                                </td>
                            </tr>
                        </table>
                        <table width="100%"> <%--class="anchoTotal"--%>
                            <tr>
                                <td>

                                    &nbsp;</td>
                                <td class="auto-style50">&nbsp;</td>
                                <td>&nbsp;</td>
                                <td class="auto-style52">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td ></td>
                                <td class="auto-style50"></td>
                                <td></td>
                                <td class="auto-style52"></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td>

                                </td>
                                <td class="auto-style50">

                                    <asp:ImageButton ID="ibNuevo1" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/document-new.png" OnClick="ibNuevo1_Click" Width="26px" />

                                </td>
                                <td class="auto-style50">

                                    <asp:ImageButton ID="ibGuarda1" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/3floppy_unmount.png" OnClick="ibGuarda1_Click" Width="26px" Enabled="False" />

                                </td>
                                <td class="auto-style52">

                                    <asp:ImageButton ID="ibBorra1" runat="server" CssClass="itemMenuSelec" Height="27px" ImageUrl="~/icon/gtk-cancel.png" OnClick="ibBorra1_Click" Width="26px" Enabled="False" />

                                </td>
                                <td></td>
                            </tr>
                        </table>
                        <br />
                        <br />
                        <table width="100%"><%--class="anchoTotal"--%>
                            <tr>
                                <td align="center">

                                    <asp:Label ID="lblMenDetalle" runat="server" Font-Size="Medium"></asp:Label>

                                </td>
                            </tr>
                        </table>

                       

                    </td>
                    <td class="auto-style56" valign="top">

                        <asp:Label ID="lblAccionDet" runat="server" Visible="False"></asp:Label>
                        <br />
                        <asp:Label ID="lblOpcionDet" runat="server" Visible="False"></asp:Label>

                        <asp:Label ID="lblCodParDet" runat="server" Visible="False"></asp:Label>

                    </td>
                    <td>
                        
                         <asp:GridView ID="gvParDetalle" runat="server" AutoGenerateColumns="False" Width="760px"  PageSize="5" GridLines="Vertical" OnPageIndexChanging="gvParDetalle_PageIndexChanging" OnSelectedIndexChanged="gvParDetalle_SelectedIndexChanged" EmptyDataText="EL PARAMETRO SELECCIONADO NO CONTIENE DETALLES.." Visible="False" CssClass="mGrid" AllowPaging="True">
                            <RowStyle BackColor="#CCCCCC" CssClass="fila" ForeColor="#333333" />
                                    <AlternatingRowStyle BackColor="White" CssClass="filaAlterna" ForeColor="#284775" />
                            <Columns>
                                <asp:BoundField HeaderText="CODIGO" DataField="CODIGO_PARAMETRO">
                                <HeaderStyle Wrap="True" Height="5px" VerticalAlign="Top" />
                                    <HeaderStyle HorizontalAlign="Justify" />
                                        <ItemStyle HorizontalAlign="Left" Height="10px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="CODIGO_DET_PARAM" HeaderText="CODIGO DETALLE">
                               
                                        <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="DESCRIPCION" DataField="DESCRIPCION" >
                                        <ItemStyle HorizontalAlign="Justify" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="FECHA DE CREACION" DataField="FECHA_CREACION" >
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
                                <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" >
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
