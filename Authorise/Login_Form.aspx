<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login_Form.aspx.cs" Inherits="Login_Form" %>
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
      <link rel="shortcut icon" type="image/x-icon" href="AppImg/Icon.png" />
     <style type="text/css">
        .style1
        {
            width: 90%;
            height: 295px;
        }
        .style3
        {
            height: 56px;
        }
        .style9
        {
            height: 31px;
        }
        .style13
        {
            height: 37px;
        }
        .style16
        {
            height: 44px;
        }
        .style19
        {
            height: 15px;
        }
        .style21
        {
            height: 22px;
        }
        .rediasStyle
        {
            padding-left:7px;
            border-top-left-radius: 10px;
            border-top-right-radius: 10px;
            border-bottom-left-radius: 10px;
            border-bottom-right-radius: 10px;
        }
        .parentposition
        {
            position:absolute;
            background-color: whitesmoke;
            padding-top:10%;
           top:0; left:0; right:0; bottom:0;
        }
     .positionLogin
     {
         
         width: 292px; 
         background-image: url('../AppImg/loginimg.png'); 
         height: 325px;
     }
    @media screen and (max-width: 650px) 
    {
        .parentposition
        {
            display:block;
            position:absolute;
            background-color: whitesmoke;
            padding-top:10%;
           top:0; left:0; right:0; bottom:0;
        }
        
        .positionLogin
     {
         
         width: 292px; 
         background-image:url('../AppImg/loginimg.png'); 
         height: 325px;
          top:0; left:0; right:0; bottom:0;
     }
    }
        </style>
</head>
<body>
    <form id="form1" runat="server">
     <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


     <div align="center" class="parentposition">
      <div class="positionLogin">
          
          <table class="style1">
              <tr>
                  <td class="style16">
                      </td>
              </tr>
              <tr>
                  <td class="style19">
                     
                      <asp:Label ID="Label1" runat="server" Font-Size="XX-Small" ForeColor="White"></asp:Label>
                      </td>
              </tr>
              <tr>
                  <td class="style21">
                  <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" CssClass="rediasStyle"
                    onselectedindexchanged="DropDownList1_SelectedIndexChanged" Width="262px" Font-Size="Large" Enabled="False">
                </asp:DropDownList>
              
                  </td>
              </tr>
              <tr>
                  <td class="style9" align="left" align="center" valign="top">
                      <asp:TextBox ID="TextBox1" CssClass="rediasStyle" runat="server" BorderStyle="None" Font-Names="Browallia New" Font-Size="x-Large" 
                          Width="261px" ForeColor="#00835B" ></asp:TextBox>
                         <asp:BalloonPopupExtender ID="BalloonPopupExtender2" runat="server" 
                                 CustomCssUrl="" DynamicServicePath="" Enabled="True" ExtenderControlID="" BalloonPopupControlID="panaltxt1"
                                 TargetControlID="TextBox1"></asp:BalloonPopupExtender>
                             <asp:Panel ID="panaltxt1" runat="server">Remember that this user name & pass word is case sensitive. If you unable to login contact with developer. Thanks</asp:Panel>

                      <asp:TextBoxWatermarkExtender ID="TextBox1_TextBoxWatermarkExtender" 
                          runat="server" Enabled="True"  WatermarkText="Put User Name" TargetControlID="TextBox1">
                      </asp:TextBoxWatermarkExtender>
                      
                      </td>
              </tr>
              <tr>
                  <td class="style13" align="left" valign="top">
                      <asp:TextBox ID="TextBox4" runat="server" BackColor="White" Placeholder="********"
                          BorderStyle="None" Font-Names="Browallia New" Font-Size="x-Large" 
                          TextMode="Password" Width="261px" ForeColor="#00835B" 
                          CssClass="rediasStyle"></asp:TextBox>
                  </td>
              </tr>
             
             
              <tr>
                  <td class="style3" align="center" valign="top">
                      <asp:ImageButton ID="ImageButton1" runat="server" Height="50px" 
                          ImageUrl="~/AppImg/imagebutton.png" onclick="ImageButton1_Click" 
                          Width="261px" />
                      </td>
              </tr>
             
             
          </table>
        </div>
        <br />
         <asp:Label ID="Label2" Font-Size="Smaller" runat="server" ForeColor="#999999"></asp:Label>
        <br />
        <br />
          <br />
        <br />  <br />
        <br />
    </div>
   
   </ContentTemplate>
   </asp:UpdatePanel>
    </form>
</body>
</html>
