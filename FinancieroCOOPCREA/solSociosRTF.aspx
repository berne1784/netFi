<%@ Page Language="C#" AutoEventWireup="true" CodeFile="solSociosRTF.aspx.cs" Inherits="solSociosRTF" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    	<script type="text/javascript" src="scripts/wysiwyg.js"></script>
		<script type="text/javascript" src="scripts/wysiwyg-settings.js"></script>
		<!-- 
			Attach the editor on the textareas
		-->
		<script type="text/javascript">
		    // Use it to attach the editor to all textareas with full featured setup
		    //WYSIWYG.attach('all', full);

		    // Use it to attach the editor directly to a defined textarea
		    WYSIWYG.attach('textarea1'); // default setup
		 

		    // Use it to display an iframes instead of a textareas
		    //WYSIWYG.display('all', full);  
		</script>


</head>
<body>
    <form id="form1" runat="server">
    <div>
        <textarea id="textarea1" name="test1" style="width:560px;height:200px;">
            
            </textarea>

    
    </div>
    </form>
</body>
</html>
