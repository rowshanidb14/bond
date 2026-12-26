<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="SetupRecipeForm.aspx.cs" Inherits="Authorise_SetupRecipeForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style4
        {
            width: 28px;
        }
        .style5
        {
            width: 98px;
        }
        .style6
        {
            width: 232px;
        }
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
     
        <ContentTemplate>
<table class="style1" style="width: 100%">
    <tr>
        <td align="center" colspan="5" 
            
            style="font-size: medium; color: #800000; font-weight: bold; background-color: #FFCCFF; font-family: 'times New Roman', Times, serif;">
            Setup Recipe</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            Item Type</td>
        <td class="style6">
            <asp:DropDownList ID="Droptype" runat="server" AutoPostBack="True" 
                onselectedindexchanged="Droptype_SelectedIndexChanged">
                <asp:ListItem>YARN</asp:ListItem>
                <asp:ListItem>GREY TOWEL</asp:ListItem>
                <asp:ListItem>CHEMICALS</asp:ListItem>
                <asp:ListItem>DYES</asp:ListItem>
                <asp:ListItem>ACCESSORIES</asp:ListItem>
            </asp:DropDownList>
            &nbsp;<asp:Button ID="Button4" runat="server" onclick="Button4_Click" Text="GO" />
        </td>
        <td>
            &nbsp;</td>
        <td colspan="2" rowspan="9" valign="top">
            <div style="width: 98%; height: 205px; overflow: scroll">
                    
             <asp:gridview ID="GridView1" runat="server" ShowFooter="true" AutoGenerateColumns="false">
             <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
            <Columns>
             <asp:TemplateField HeaderText="Select">
                <ItemTemplate>
                    <asp:CheckBox ID="CheckBox2" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item Name">
                <ItemTemplate>
                <asp:DropDownList ID="DropDownList2" AutoPostBack="true" runat="server" 
                 DataSourceID="SqlDataSource2" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged" 
                    DataTextField="ItemName" DataValueField="ItemName">
            </asp:DropDownList>
             <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
                 ConnectionString="<%$ ConnectionStrings:BondDBConnectionString %>" 
                 
                 SelectCommand="SELECT [ItemName] FROM [ItemInfo] WHERE ([ItemType] = @ItemType)">
                 <SelectParameters>
                     <asp:ControlParameter ControlID="Droptype" Name="ItemType" 
                         PropertyName="SelectedValue" Type="String" />
                 </SelectParameters>
             </asp:SqlDataSource>
                </ItemTemplate>
            </asp:TemplateField>
                <asp:TemplateField HeaderText="Material Type">
                <ItemTemplate>
                    <asp:DropDownList ID="DropMaterialType" Width="100px" runat="server">
                 <asp:ListItem>Local Materials</asp:ListItem>
                 <asp:ListItem>Import Materials</asp:ListItem>
            </asp:DropDownList>
                    </ItemTemplate>
                    </asp:TemplateField>
            <asp:TemplateField HeaderText="Use %">
                <ItemTemplate>
                    <asp:TextBox ID="TextBox2" Text='<%# Bind("Use_") %>' Width="70px" runat="server"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Wastage %">
                <ItemTemplate>
                     <asp:TextBox ID="TextBox3" Text='<%# Bind("Wastage_") %>' Width="70px" runat="server"></asp:TextBox>
                </ItemTemplate>
                <FooterStyle HorizontalAlign="Right" />
                <FooterTemplate>
                 <asp:Button ID="ButtonAdd" runat="server" Text="New Row" 
                        onclick="ButtonAdd_Click" />
                </FooterTemplate>
            </asp:TemplateField>
                 <asp:TemplateField HeaderText="SL">
                <ItemTemplate>
                    <asp:Label ID="lblsl" runat="server" Text='<%# Bind("RecItemSL") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
                 <asp:TemplateField HeaderText="ItemSL">
                <ItemTemplate>
                    <asp:Label ID="lblitemsl" runat="server" Text='<%# Bind("ItemSL") %>'></asp:Label>
                    </ItemTemplate>
                    </asp:TemplateField>
                 <asp:TemplateField HeaderText="Status">
                <ItemTemplate>
                    <asp:Label ID="lblstatus" runat="server" Text=""></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            </Columns>
        </asp:gridview>
               
            </div>
             
        </td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            Recipe Name</td>
        <td class="style6">
            <asp:DropDownList ID="Droprecipename" runat="server" AutoPostBack="True" 
                onselectedindexchanged="Droprecipename_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:Label ID="Label1" runat="server"></asp:Label>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            Color</td>
        <td class="style6">
            <asp:TextBox ID="TextBox2" runat="server" Width="178px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            Weight</td>
        <td class="style6">
            <asp:TextBox ID="TextBox3" runat="server" Width="178px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;<asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Save" 
                Width="66px" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button2" runat="server" onclick="Button2_Click" Text="Update" 
                
                onclientclick="return confirm('Are you sure to Update ? Its update only Use% and wastage %. IF you need to change Item, Delete the Item and insert again. ');" 
                ToolTip="Item Name can not be update bcz of having prob in the exportMeterialUseTab." />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button3" runat="server" onclick="Button3_Click" 
                onclientclick="return confirm('Are you sure to Delete ? ');" 
                Text="Delete Item" />
        </td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style5">
            &nbsp;</td>
        <td class="style6">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    </table></ContentTemplate></asp:UpdatePanel>
</asp:Content>

