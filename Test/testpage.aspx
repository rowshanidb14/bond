<%@ Page Language="C#" AutoEventWireup="true" CodeFile="testpage.aspx.cs" Inherits="Test_testpage" %>

<%@ Register assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
      
             <asp:gridview ID="GridView1" runat="server" ShowFooter="true" 
                    AutoGenerateColumns="false">
            <Columns>
             <asp:TemplateField HeaderText="Select">
                <ItemTemplate>
                    <asp:CheckBox ID="CheckBox2" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item Name">
                <ItemTemplate>
                  <asp:DropDownList ID="DropDownList2" AutoPostBack="true" runat="server" 
                 
            onselectedindexchanged="DropDownList2_SelectedIndexChanged">
            </asp:DropDownList>
            
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Use %">
                <ItemTemplate>
                    <asp:TextBox ID="TextBox2" Text='<%# Bind("Use_") %>' Width="70px" 
                        runat="server"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Wastage %">
                <ItemTemplate>
                     <asp:TextBox ID="TextBox3" Text='<%# Bind("Wastage_") %>' Width="70px" 
                         runat="server"></asp:TextBox>
                </ItemTemplate>
             
            </asp:TemplateField>
                 <asp:TemplateField HeaderText="Use %">
                <ItemTemplate>
                    <asp:Label ID="lblsl" runat="server" Text='<%# Bind("RecItemSL") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
                 <asp:TemplateField HeaderText="Status">
                <ItemTemplate>
                    <asp:LinkButton ID="LinkButton1" runat="server" Text="Add" onclick="LinkButton1_Click"></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
            </Columns>
        </asp:gridview> 
        
             <asp:DropDownList ID="DropDownList3" runat="server">
             </asp:DropDownList>
            <br />
        <asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Button" />
    
             <br />
             <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
             <br />
             <asp:Button ID="Button2" runat="server" onclick="Button2_Click" Text="Load" />
             <asp:LinkButton ID="LinkButton2" runat="server" onclick="LinkButton2_Click">excel</asp:LinkButton>
             <asp:Button ID="Button3" runat="server" onclick="Button3_Click" Text="Button" />
&nbsp;<asp:GridView ID="GridView2" runat="server">
             </asp:GridView>
    
             <br />
             <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" 
                 AutoDataBind="true" />
    
    </div>
    </form>
</body>
</html>
