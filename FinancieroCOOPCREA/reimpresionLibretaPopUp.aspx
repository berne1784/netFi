<%@ Page Title="" Language="C#" MasterPageFile="~/principal.master" AutoEventWireup="true" CodeFile="reimpresionLibretaPopUp.aspx.cs" Inherits="Default3" UICulture="es" Culture="es-MX" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register src="UserControls/OKMessageBox.ascx" tagname="OKMessageBox" tagprefix="uc1" %>

<%@ Register src="UserControls/SINOMessageBox.ascx" tagname="SINOMessageBox" tagprefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">

<script language="javascript" type="text/jscript">

         //bono esto
         document.onkeypress = KeyPressed;

         function KeyPressed(e)
         { return ((window.event) ? event.keyCode : e.keyCode) != 13; }

         //fin bono   

         function ImpReporte(url) {
             window.returnValue = undefined;
             var WinSettings = "center:yes;resizable:no;dialogHeight:400px;dialogwidth:500px;modal=yes"
             var WindowObject = window.open(url, window, WinSettings);
             //WindowObject.close();
         }    
         
         </script>
    

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">



<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <uc1:OKMessageBox ID="OKMessageBox1" runat="server" />


    
<uc2:SINOMessageBox ID="SINOMessageBox1" runat="server" />
<uc2:SINOMessageBox ID="SINOMessageBox2" runat="server" />
    
    <uc1:OKMessageBox ID="OKCartolaCabecera" runat="server" />
    <uc1:OKMessageBox ID="OKCartolaCara1" runat="server" />
    <uc1:OKMessageBox ID="OKCartolaCara2" runat="server" />
    

    
<table>
<tr>
<td>
<table border="1px">
<tr>
<td>
<table>
<tr>
<td>
DATOS GENERALES
    
</td>

</tr>

<tr>

<td>
    Moneda:
</td>

<td>
    <asp:TextBox ID="txtMoneda0" runat="server" Width="25px" AutoPostBack="True" OnTextChanged="txtMoneda0_TextChanged" CssClass="configuracionControles"></asp:TextBox>        
          <asp:FilteredTextBoxExtender ID="txtMoneda0_FilteredTextBoxExtender" runat="server" TargetControlID="txtMoneda0" FilterType="Numbers">
          </asp:FilteredTextBoxExtender>
        </td>
<td>
          <asp:DropDownList ID="cmbMoneda" runat="server" Width="80px" AutoPostBack="True" OnTextChanged="cmbMoneda_TextChanged" CssClass="configuracionControles"></asp:DropDownList>	
          
        </td>

</tr>

<tr>
<td>
Producto:
</td>

<td>
    <asp:TextBox ID="txtProducto" runat="server" Width="25px"
              AutoPostBack="True" CssClass="configuracionControles" 
        ontextchanged="txtProducto_TextChanged"></asp:TextBox>        
   <asp:FilteredTextBoxExtender ID="txtProducto_FilteredTextBoxExtender" runat="server" TargetControlID="txtProducto" FilterType="Numbers">
          </asp:FilteredTextBoxExtender>
        </td>
<td>
    <asp:DropDownList ID="cmbProducto" runat="server" Width="150px" CssClass="configuracionControles"
              AutoPostBack="True" ontextchanged="cmbProducto_TextChanged"></asp:DropDownList>
	  </td>
</tr>


<tr>
<td>
Cuenta:
</td>

<td>
    <asp:TextBox ID="txtCuenta1" runat="server" Width="25px" 
              AutoPostBack="True" CssClass="configuracionControles"
        ontextchanged="txtCuenta1_TextChanged"></asp:TextBox>       
         
   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCuenta1" FilterType="Numbers">
          </asp:FilteredTextBoxExtender>
        </td>
<td>
    <asp:TextBox ID="txtCuenta2" runat="server" Width="90px" ForeColor="#0000CC"
        CssClass="configuracionControles"></asp:TextBox>
	  </td>
</tr>

</table>

<table>
<tr>
<td>
Origen Cuenta:
</td>

<td>
    <asp:TextBox ID="txtOriCuenta1" runat="server" Width="25px" ForeColor="#0000CC"
              CssClass="configuracionControles"></asp:TextBox>        
   
        </td>
<td>
    <asp:TextBox ID="txtOriCuenta2" runat="server" Width="80px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
	  </td>

<td>
    <asp:TextBox ID="txtOriCuenta3" runat="server" Width="25px" ForeColor="#0000CC"
              CssClass="configuracionControles"></asp:TextBox>        
  
        </td>
<td>
    <asp:TextBox ID="txtOriCuenta4" runat="server" Width="80px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
	  </td>	  
</tr>

</table>


<table>
<tr>

<td>
Num. Libreta:
</td>

<td>
    <asp:TextBox ID="txtNumLibreta" runat="server" Width="120px" ForeColor="#0000CC"
              CssClass="configuracionControles"></asp:TextBox>        
         
</td>

</tr>

</table>
</td>
</tr>
</table>
</td>

<td>
<table>
<tr>
<td>
<table>
<tr>
<td>
DATOS DEL SOCIO Y DE LA CUENTA
</td>
</tr>
</table>

<table>
<tr>
<td>
Socio&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
</td>

<td>
      <asp:TextBox ID="txtNumeroCliente" runat="server" Width="70px" ForeColor="#0000CC"
          CssClass="configuracionControles" ></asp:TextBox>        
                    
 <td>
      <asp:TextBox ID="txtCliente" runat="server" Width="300px" AutoPostBack="True" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>
                      
                      <asp:TextBox ID="esconde" runat="server" Visible="false" />

                      </td>


</tr>
</table>

<table>
<tr>
<td>
Cédula/RUC:
</td>		
<td>
    <asp:TextBox ID="txtId" runat="server" Width="80px"  CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>        
          <asp:FilteredTextBoxExtender ID="txtId_FilteredTextBoxExtender" runat="server" TargetControlID="txtId" FilterType="Numbers">
          </asp:FilteredTextBoxExtender>
        </td>
</tr>

<tr>
<td>
Sinónimo Cuenta:
</td>		
<td>
    <asp:TextBox ID="txtSinomCuen" runat="server" Width="80px"  CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>        
         
        </td>
</tr>

<tr>
<td>
Benef.Cuenta:
</td>		
<td>
    <asp:TextBox ID="txtBenefCuenta" runat="server" Width="300px"  CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>        
         
        </td>
</tr>

<tr>
<td>
Cédula/RUC B.:
</td>		
<td>
    <asp:TextBox ID="txtCedulaBenef" runat="server" Width="80px"  CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>        
          
        </td>
</tr>

</table>

<table>
<tr>
<td>
Estado Cuenta:
</td>

<td>
    <asp:TextBox ID="txtEstadoCu" runat="server" Width="25px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>        
          
        </td>
<td>
          <asp:TextBox ID="txtEstadoCu2" runat="server" Width="100px" CssClass="configuracionControles" ForeColor="#0000CC"></asp:TextBox>	
          
        </td>
</tr>
</table>
</td>
</tr>
</table>
</td>

<td>
<table border="1px">
<tr>
<td>
<table>
<tr>
<td>
FIRMANTES
</td>
</tr>
<tr>
<td>
Cédula:
</td>		
<td>
    <asp:TextBox ID="txtCedulaFir" runat="server" Width="130px"  CssClass="configuracionControles"></asp:TextBox>        
          <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtCedulaFir" FilterType="Numbers">
          </asp:FilteredTextBoxExtender>
        </td>

</tr>

<tr>
<td>
Nombres:
</td>		
<td>
    <asp:TextBox ID="txtNombresFir" runat="server" Width="200px" CssClass="configuracionControles"></asp:TextBox>        
         
        </td>

</tr>
</table>
</td>
</tr>
</table>
</td>

</tr>
</table>


<table>
<tr>
<td>
<table>
<tr>
<td>

<asp:Panel ID="vegrill" runat="server" Height="250px" Width="820px" ScrollBars="Vertical">
    <asp:GridView ID="grdTransaCheq" 
        runat="server" 
        Width="800px"
        GridLines="None"
        CssClass="grids"        
        AutoGenerateColumns="False">
        <RowStyle CssClass="fila" />
        <AlternatingRowStyle CssClass="filaAlterna"/>
        <Columns>


            <asp:BoundField DataField="FECHA_TRANSA" HeaderText="Fecha Trans" />
            <asp:BoundField DataField="ABREVIADO" HeaderText="Transacción" />
            <asp:BoundField DataField="EFECTIVO_INGRESO" HeaderText="Efectivo I" />
            <asp:BoundField DataField="CHEQUE_INGRESO" HeaderText="Cheques I" />
            <asp:BoundField DataField="EFECTIVO_EGRESO" HeaderText="Efectivo E" />
            <asp:BoundField DataField="CHEQUE_EGRESO" HeaderText="Cheques E" />
            <asp:BoundField DataField="TOTAL" HeaderText="Total" />
            <asp:BoundField DataField="SALDO" HeaderText="Saldo" />
            <asp:BoundField DataField="CUEN_NUMERO_LIBRETA" HeaderText="# Libreta" />

            <asp:TemplateField HeaderText="SL">
                  <ItemTemplate>
                  <asp:TextBox ID="txtImpLinea" runat="server" Width="25px" CssClass="configuracionControles" MaxLength="1"></asp:TextBox>
                  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" 
                        runat="server" 
                        TargetControlID="txtImpLinea"
                        ValidChars="uif*"
                        FilterType="Custom">
                    </asp:FilteredTextBoxExtender>                                          
                  
                  </ItemTemplate>
            </asp:TemplateField>

            <asp:BoundField DataField="MOVI_NUM_LINEA" HeaderText="NL" />
                       
        </Columns>
        <FooterStyle CssClass="pieTabla"/>
        <HeaderStyle CssClass="cabeceraTabla"/>
        <PagerStyle CssClass="paginadorTabla" />
        <SelectedRowStyle CssClass="filaSeleccionada" />
        <SortedAscendingCellStyle CssClass="ordenAscendenteCelda" />
        <SortedAscendingHeaderStyle CssClass="ordenAscendenteCabecera" />
        <SortedDescendingCellStyle CssClass="ordenDescendenteCelda" />
        <SortedDescendingHeaderStyle CssClass="ordenDescendenteCabecera" />
    </asp:GridView>

   </asp:Panel>
</td>

</tr>

</table>
</td>

<td>
<table border="1px">
<tr>
<td>
<table>
<tr>
<td>
Opciones para ejecutar impresión (SL)
</td>
</tr>
<tr>
<td>
U-Imprimir una sola linea </br>
I-Linea donde empieza la impresión</br>
F-Linea donde termina la impresión</br>
*-Imprime desde esta linea en adelante
</td>
</tr>
</table>

</td>

</tr>

<tr>
<td>
<table>
<tr>
<td>
Pulse para Ejecutar impresión.
</td>
</tr>
<tr>
<td>

  <asp:Button ID="cmdImprimir" 
            runat="server" 
            Text="Imprimir"
            Width="200px"            
            CssClass="botonesFormularios"          
            onclick="cmdImprimir_Click"/>

</td>
</tr>

<tr>
<td>
    <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
</td>
</tr>

</table>

</td>

</tr>

</table>
</td>


</tr>
</table>   


             <div class="popup_Buttons" style="display: none">
                <input id="btnOkay" value="Done" type="button" />
                <input id="btnCancel" value="Cancel" type="button" />
                
            </div>

            <asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" style="display:none"/>
</asp:Content>