<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="cargaRetiroCheques.aspx.cs" Inherits="Default3" Culture="es-ES" UICulture="auto"%>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>
<%@ Register src="UserControls/OKMessageBox.ascx" tagname="OKMessageBox" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Untitled Document</title>
</head>

 <script language="javascript" type="text/javascript">

     //bono esto
     document.onkeypress = KeyPressed;

     function KeyPressed(e)
     { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

     //fin bono   

     function cancel() {
         window.parent.document.getElementById('btnCancel').click();
     }
        

    </script>


<body>

    <table class="tablaCertificadosDeposito">
      <tr>
        <td class="fondoCabecera">

            <div class="mensajes">
                <asp:Label ID="lblMensaje" runat="server" ForeColor="#FF6600"></asp:Label>
            </div>

            <h1 class="etiquetaCabeceraTabla">Carga de Cheques para Retiros</h1>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />
        </td>
      </tr>
    </table>
    <table class="tablaCertificadosDeposito">
      <tr>
        <th width="130" scope="col" class="etiquetaCabeceraDosTabla">Ofi.Origen</th>
        <th width="130" scope="col" class="etiquetaCabeceraDosTabla">Suc.Origen</th>
        <th width="130" scope="col" class="etiquetaCabeceraDosTabla">Moneda</th>
        <th colspan="2" scope="col" class="etiquetaCabeceraDosTabla">Sucursal Destino</th>
        <th colspan="2" scope="col" class="etiquetaCabeceraDosTabla">Oficina Destino</th>
        <th colspan="2" scope="col" class="etiquetaCabeceraDosTabla">Info. Banco</th> 
        <th colspan="2" scope="col" class="etiquetaCabeceraDosTabla">Cuenta Banco</th>               
        <th width="95" scope="col" class="etiquetaCabeceraDosTabla">Rango Inicial </th>
        <th width="95" scope="col" class="etiquetaCabeceraDosTabla">Rango Final</th>
      </tr>
      <tr>
        <td class="celdasTablaCertificadoDepositos">
            <asp:Label ID="lblOfiOrigen" runat="server"></asp:Label>
        </td>
        <td class="celdasTablaCertificadoDepositos">
            <asp:Label ID="lblSucOrigen" runat="server"></asp:Label>
        </td>

        <td>

            <table>
            <tr>
                <td>
                    <asp:TextBox ID="txtMoneda0" 
                    runat="server" 
                    Width="20px" 
                    AutoPostBack="True"                  
                    OnTextChanged="txtMoneda0_TextChanged"
                    CssClass="configuracionControles"> </asp:TextBox>
                
                </td>

                <td>
                    <asp:DropDownList ID="cmbMoneda" 
                        runat="server" 
                        Width="80px" 
                        AutoPostBack="True"                 
                        OnTextChanged="cmbMoneda_TextChanged"
                        CssClass="configuracionControles">
                    </asp:DropDownList>
                
                </td>
            
            
            </tr>
            
            </table>

        </td>
        
        <td width="40" class="celdasTablaCertificadoDepositos">
            <asp:TextBox ID="txtSucDestinoCod" runat="server" Width="20px" 
                AutoPostBack="True" ReadOnly="True"  CssClass="configuracionControles" 
                ontextchanged="txtSucDestinoCod_TextChanged"></asp:TextBox>
          </td>
        <td class="celdasTablaCertificadoDepositos">
            <asp:DropDownList ID="ddlSucDestino" runat="server" Width="120px" OnSelectedIndexChanged="ddlSucDestino_SelectedIndexChanged" AutoPostBack="True"  CssClass="configuracionControles">
            </asp:DropDownList>
          </td>

        <td width="40" class="celdasTablaCertificadoDepositos">
            <asp:TextBox ID="txtOfiDestinoCod" runat="server" Width="20px" 
                AutoPostBack="True" ReadOnly="True" CssClass="configuracionControles" 
                ontextchanged="txtOfiDestinoCod_TextChanged" ></asp:TextBox>
        </td>
        <td class="celdasTablaCertificadoDepositos">
            <asp:DropDownList ID="ddlOfiDestino" runat="server" Width="120px" OnSelectedIndexChanged="ddlOfiDestino_SelectedIndexChanged" AutoPostBack="True"  CssClass="configuracionControles">
            </asp:DropDownList>
        </td>



        <td width="40" class="celdasTablaCertificadoDepositos">
            <asp:TextBox ID="txtCodBanco" runat="server" Width="20px" AutoPostBack="True" 
                ReadOnly="True" CssClass="configuracionControles" 
                ontextchanged="txtCodBanco_TextChanged" ></asp:TextBox>
        </td>

        <td class="celdasTablaCertificadoDepositos">
            <asp:DropDownList ID="ddlNomBanco" 
                runat="server" 
                Width="120px" 
                AutoPostBack="True"  
                CssClass="configuracionControles" 
                onselectedindexchanged="ddlNomBanco_SelectedIndexChanged">
            </asp:DropDownList>
        </td>

        <td>
            <asp:TextBox ID="txtCuentaDelBanco" runat="server" Width="100px" 
                AutoPostBack="True" ReadOnly="True" CssClass="configuracionControles" 
                ontextchanged="txtCuentaDelBanco_TextChanged" ></asp:TextBox>
        </td>

        <td>
        
        </td>


        <td class="celdasTablaCertificadoDepositos">
            <asp:TextBox ID="txtRInicial" runat="server" Width="40px" CssClass="configuracionControles" >1</asp:TextBox>
            <asp:NumericUpDownExtender ID="txtRInicial_NumericUpDownExtender" runat="server" Maximum="199" TargetControlID="txtRInicial" Minimum="1" Width="60" />
        </td>
        <td class="celdasTablaCertificadoDepositos">
            <asp:TextBox ID="txtRFinal" runat="server" Width="40px"  CssClass="configuracionControles">2</asp:TextBox>
            <asp:NumericUpDownExtender ID="txtRFinal_NumericUpDownExtender" runat="server" Maximum="200" TargetControlID="txtRFinal" Minimum="1" Width="60"/>
        </td>
      </tr>
    </table>


    <table class="tablaCertificadosDeposito">

        <tr>
            <td width="140" height="76" rowspan="3" class="celdasTablaCertificadoDepositos">&nbsp;</td>
        </tr>

    <tr>
    <td width="634" class="celdasTablaCertificadoDepositos">

        <asp:Panel ID="vegrill" runat="server" Height="300px" Width="630px" ScrollBars="Vertical">
        

       <asp:GridView ID="grdCheques" 
                    runat="server"                    
                    GridLines="None" 
                    CssClass="grids">
                    <RowStyle CssClass="fila" />
                    <AlternatingRowStyle CssClass="filaAlterna" />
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
    
    </td>
       
     <td width="140" class="botonesCentrados">

                <asp:Button ID="cmdGenera" runat="server" Text="Generar" OnClick="cmdGenera_Click" CssClass="botonesFormularios"/>
                <br />

                <asp:Button ID="cmdBuscara" runat="server" Text="Buscar" CssClass="botonesFormularios" />

                <asp:ModalPopupExtender ID="cmdBuscara_ModalPopupExtender" runat="server" 
                    BackgroundCssClass="ModalPopupBG" CancelControlID="btnCancel"
                    PopupControlID="DivBusca"
                    TargetControlID="cmdBuscara">
                </asp:ModalPopupExtender>

                <br />
                               
                <asp:Button 
                    ID="cmdImprimir" 
                    runat="server" 
                    Text="Imprimir" 
                    OnClick="cmdImprimir_Click"
                    OnClientClick="document.getElementById('dvImprime').style.visibility = 'visible'" 
                    CssClass="botonesFormularios" />

                <br />

                <asp:Button ID="cmdLimpia" runat="server" Text="Limpiar" 
                    CssClass="botonesFormularios" onclick="cmdLimpia_Click"/>
                
            </td>
        </tr>



        <tr>
            <td class="botonesCentrados">
                <asp:Button ID="cmdGuardar" runat="server" Text="Guardar" OnClick="cmdGuardar_Click" CssClass="botonesFormularios"/>
            </td>
            <td width="140" class="celdasTablaCertificadoDepositos">
            </td>
        </tr>
    </table>


    <div id="DivBusca" class="popup_Container">
        <div class="popup_Titlebar" id="Div2">
            <div class="TitlebarLeft">
                Busqueda de Cheques
            </div>
            <div class="TitlebarRight" onclick="cancel();">
            </div>
        </div>
        <table >
            <tr>
                <td class="etiquetaFormulario">
                        Seleccione Banco:
                </td>

                 <td width="40" class="celdasTablaCertificadoDepositos">
                    <asp:TextBox ID="txtCodBancoLista" runat="server" Width="30px" AutoPostBack="True" 
                        ReadOnly="True" CssClass="configuracionControles" 
                        ontextchanged="txtCodBancoLista_TextChanged" ></asp:TextBox>
                </td>

                <td class="celdasTablaCertificadoDepositos">
                    <asp:DropDownList ID="ddlBancoLista" 
                        runat="server" 
                        Width="120px"                        
                        CssClass="configuracionControles" 
                        onselectedindexchanged="ddlBancoLista_SelectedIndexChanged" 
                        AutoPostBack="True">
                    </asp:DropDownList>
                </td>

            </tr>

            <tr>
                <td class="etiquetaFormulario">
                        Seleccione Secuencia:
                </td>
            </tr>

         
           
        </table>

        <table>
        <tr>

        <td>
        
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>

       <td class="celdasTablaCertificadoDepositos">

                 <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical">

                    <asp:GridView ID="grdSecuencias"
                        onrowcommand="grdSecuencias_RowCommand"
                        runat="server" 
                        AutoGenerateColumns="False">
                        <Columns>
                                <asp:BoundField HeaderText="Secuencia" DataField="SECUENCIA_ID" />
                                <asp:ButtonField CommandName="salir" Text="Seleccionar" /> 
                        </Columns>                    
                    </asp:GridView>

                </asp:Panel>

                </td>
        </tr>

         <tr>
         

            <td valign="top" colspan=2>                    
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;                    
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;                    
                <input id="btnCancel" value="Ok" type="button" class="botonesFormularios"/>
            </td>
        </tr>

        </table>



    </div>
   








</body>
</html>
</asp:Content>

