<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="LCInfo_Form.aspx.cs" Inherits="Authorise_LCInfo_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
      
    .ajax__combobox_buttoncontainer button
{
    background-image: url(mvwres://AjaxControlToolkit, Version=4.1.51116.0, Culture=neutral, PublicKeyToken=28f01b0e84b6d53e/ComboBox.arrow-down.gif);
    background-position: center;
    background-repeat: no-repeat;
    border-color: ButtonFace;
    height: 15px;
    width: 15px;
}
       
        
        body
{
    margin: 0;
    padding: 0;
    
}
.modal
{
    position: fixed;
    z-index: 999;
    height: 100%;
    width: 100%;
    top: 0;
    background-color: rgba(0,0,0,0.4);

}
.center
{
    z-index: 1000;
    margin: 300px auto;
    padding: 10px;
    width: 130px;
    background-color: White;
    border-radius: 10px;
    background-color: rgba(0,0,0,0.4);
    -moz-opacity: 1;
}
.center img
{
    height: 128px;
    width: 128px;
}
    .modalPopup
    {
        background-color: #FFFFFF;
        width: 800px;
        border: 3px solid #0DA9D0;
        height:450px;
        position:inherit;
    }
    .modalPopup .header
    {
        background-color: #2FBDF1;
        height: 30px;
        color: White;
        line-height: 30px;
        text-align: center;
        font-weight: bold;
    }

    .modalPopup .footer
    {
        padding: 3px;
    }
    .modalPopup .button
    {
        height: 23px;
        color: White;
        line-height: 23px;
        text-align: center;
        font-weight: bold;
        cursor: pointer;
        background-color: Red;
        border: 1px solid #5C5C5C;
    }

        </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

     <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


    <table  style="width: 100%">
    <tr>
        <td align="center" 
            style="font-size: large; color: #FFFFFF; font-weight: bold; background-color: #663300; font-family: 'times New Roman', Times, serif;" 
              colspan="6">
            LC Information Submit Form</td>
    </tr>
    <tr>
        <td class="style7">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:Label ID="lblsl" runat="server">0</asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
   
        <tr>
            <td class="style7">&nbsp;</td>
            <td>&nbsp;</td>
            <td colspan="4"><div>

                <table style="border-color:darkgray;width:100%">
                    <tr>
                        <td>Item Type</td>
                        <td>Item Name <asp:Label ID="lblitemsl" runat="server" Text="0"></asp:Label></td>
                        <td>Quantity</td>
                        <td>Price</td>
                        <td>BCI%</td>
                        <td>CSP</td>
                        <td>TPI</td>
                        <td>IPI</td>
                        <td>&nbsp;</td>
                         <td>.......</td>
                    </tr>
                    <tr>
                        <td><asp:DropDownList ID="Dropitemtype" runat="server" Width="120px" AutoPostBack="True" OnSelectedIndexChanged="Dropitemtype_SelectedIndexChanged">
                            <asp:ListItem></asp:ListItem>
                <asp:ListItem>YARN</asp:ListItem>
                            <asp:ListItem>GREY TOWEL</asp:ListItem>
                <asp:ListItem>CHEMICALS</asp:ListItem>
                <asp:ListItem>DYES</asp:ListItem>
                <asp:ListItem>ACCESSORIES</asp:ListItem>
                <asp:ListItem>Machinery</asp:ListItem>
                <asp:ListItem>Electrical</asp:ListItem>
                <asp:ListItem>Spare Parts</asp:ListItem>
                <asp:ListItem>Sample</asp:ListItem>
                     </asp:DropDownList></td>
                        <td> <asp:TextBox ID="txtitemname" runat="server" Width="250px" AutoPostBack="True" OnTextChanged="txtitemname_TextChanged"></asp:TextBox>
                     <ajaxToolkit:AutoCompleteExtender ID="txtitemname_AutoCompleteExtender" runat="server" BehaviorID="txtitemname_AutoCompleteExtender" DelimiterCharacters="" ServicePath="" ServiceMethod="SearchItem" MinimumPrefixLength="1" TargetControlID="txtitemname">
                     </ajaxToolkit:AutoCompleteExtender>
                     </td>
                        <td><asp:TextBox ID="txtqty" runat="server" Width="80px"></asp:TextBox></td>
                        <td> <asp:TextBox ID="txtprice" runat="server" Width="80px"></asp:TextBox></td>
                        <td><asp:TextBox ID="txtbciP" runat="server" Width="60px">0</asp:TextBox></td>
                        <td><asp:TextBox ID="txtcsp" runat="server" Width="60px"></asp:TextBox></td>
                        <td><asp:TextBox ID="txttpi" runat="server" Width="60px"></asp:TextBox></td>
                        <td><asp:TextBox ID="txtipi" runat="server" Width="60px"></asp:TextBox></td>
                        <td>
                            <asp:Button ID="btnadditem" runat="server" Text="ADD" OnClick="btnadditem_Click" /></td>
                         <td>.......</td>
                    </tr>
                </table>
     <div align="left">
    <asp:Label ID="lblerrormsg" runat="server" BackColor="#FFFF66" ForeColor="Red"></asp:Label>
    <asp:GridView ID="GridLCItemView" Font-Size="Small" runat="server" Width="905px" AutoGenerateColumns="False">
            <HeaderStyle BackColor="#003399" ForeColor="White" />
                    <Columns>
                  
                        <asp:BoundField DataField="ItemName" HeaderText="ItemName" />
               <asp:BoundField DataField="Unit" HeaderText="Unit" />
                <asp:TemplateField  HeaderText="Quantity">
                   
                   <ItemTemplate>
                       <asp:TextBox ID="txtlcitemqty"  Text='<%# Bind("Quantity") %>' Width="100px" runat="server"></asp:TextBox>
                   </ItemTemplate>
                    </asp:TemplateField>
                  <asp:TemplateField HeaderText="Price">
                   <ItemTemplate>
                       <asp:TextBox ID="txtlcitemprice" Width="80px" Text='<%# Bind("Price") %>' runat="server"></asp:TextBox>
                   </ItemTemplate>
                    </asp:TemplateField>
                        <asp:BoundField DataField="Total" HeaderText="Total" />
                        <asp:TemplateField HeaderText="BCI_P">
                   <ItemTemplate>
                       <asp:TextBox ID="txtlcitembcip" Width="80px" Text='<%# Bind("BCI_P") %>' runat="server"></asp:TextBox>
                   </ItemTemplate>
                    </asp:TemplateField>
               <asp:BoundField DataField="SL" HeaderText="LCItemSL" />
                        <asp:BoundField DataField="CSP" HeaderText="CSP" />
                        <asp:BoundField DataField="TPI" HeaderText="TPI" />
                        <asp:BoundField DataField="IPI" HeaderText="IPI" />
                        <asp:BoundField DataField="ItemSL" HeaderText="ItemSL" />

                        <asp:TemplateField  HeaderText="Quantity">
                   <ItemTemplate>
                       <asp:LinkButton ID="lnkbtndelete" OnClick="lnkbtndelete_Click" runat="server">Delete</asp:LinkButton>
                       </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
        </asp:GridView>
</div>
<hr />

            </div></td>
        </tr>
   
    
        <tr>
            <td>&nbsp;</td>
            <td>Type</td>
            <td >
                <asp:RadioButtonList ID="RadioType" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Selected="True">LC</asp:ListItem>
                    <asp:ListItem>Contact</asp:ListItem>
                </asp:RadioButtonList>
            </td>
            <td></td>
            <td>LC Opening Charge</td>
            <td>
                <asp:TextBox ID="txtlcopeningcharge" runat="server" Width="300px"></asp:TextBox>
            </td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            LCNO</td>
        <td >
            <asp:TextBox ID="txtlcno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            LC Date</td>
        <td>
            <asp:TextBox ID="txtlcdate" runat="server" Width="300px"></asp:TextBox>
            
            <ajaxToolkit:CalendarExtender ID="txtlcdate_CalendarExtender" runat="server" BehaviorID="txtbillentrydate_CalendarExtender" TargetControlID="txtlcdate">
            </ajaxToolkit:CalendarExtender>
            
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            PI No</td>
        <td >
            <asp:TextBox ID="txtpino" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            PI Date</td>
        <td>
            <asp:TextBox ID="txtpidate" runat="server" Width="300px"></asp:TextBox>
            
            <ajaxToolkit:CalendarExtender ID="txtpidate_CalendarExtender" runat="server" BehaviorID="txtipdate_CalendarExtender" TargetControlID="txtpidate">
            </ajaxToolkit:CalendarExtender>
            
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Cover Node No</td>
        <td >
            <asp:TextBox ID="txtcovernodeno" runat="server" Width="300px"></asp:TextBox>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Cover Node Date</td>
        <td>
            <asp:TextBox ID="txtcovernodedate" runat="server" Width="300px"></asp:TextBox>
            
            <ajaxToolkit:CalendarExtender ID="txtcovernodedate_CalendarExtender" runat="server" BehaviorID="txtbonddate_CalendarExtender" TargetControlID="txtcovernodedate">
            </ajaxToolkit:CalendarExtender>
            
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Expiry Date</td>
        <td >
            <asp:TextBox ID="txtexpirydate" runat="server" Width="300px"></asp:TextBox>
            <ajaxToolkit:CalendarExtender ID="txtexpirydate_CalendarExtender" runat="server" BehaviorID="txtexpirydate_CalendarExtender" TargetControlID="txtexpirydate">
            </ajaxToolkit:CalendarExtender>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Last Ship Date</td>
        <td>
            <asp:TextBox ID="txtlastshipdate" runat="server" Width="300px"></asp:TextBox>
            
            <ajaxToolkit:CalendarExtender ID="txtlastshipdate_CalendarExtender" runat="server" BehaviorID="txtinvdate_CalendarExtender" TargetControlID="txtlastshipdate">
            </ajaxToolkit:CalendarExtender>
            
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Supplier Name</td>
        <td >
            <asp:TextBox ID="txtsuppliername" runat="server" Width="300px"></asp:TextBox>
            <ajaxToolkit:AutoCompleteExtender ID="txtsuppliername_AutoCompleteExtender" runat="server" BehaviorID="txtsuppliername_AutoCompleteExtender" DelimiterCharacters="" ServicePath="" ServiceMethod="Searcsupplier" MinimumPrefixLength="1" TargetControlID="txtsuppliername">
            </ajaxToolkit:AutoCompleteExtender>
        </td>
        <td>
            &nbsp;</td>
        <td>
            Bank Name</td>
        <td>
            <asp:DropDownList ID="Dropbankname" runat="server" Width="300px">
                <asp:ListItem>HSBC</asp:ListItem>
                <asp:ListItem>SCB</asp:ListItem>
                <asp:ListItem>Bank Asia</asp:ListItem>
            </asp:DropDownList></td>
    </tr>
    <tr>
        <td >
            </td>
        <td >
            Currency</td>
        <td >
            <asp:DropDownList ID="DropCurrency" runat="server" Width="300px">
                <asp:ListItem>USD</asp:ListItem>
                <asp:ListItem>BDT</asp:ListItem>
                <asp:ListItem>CAD</asp:ListItem>
                <asp:ListItem>EURO</asp:ListItem>
                <asp:ListItem>YEN</asp:ListItem>
            </asp:DropDownList> </td>
        <td >
            </td>
        <td >
            Tollerance Limit</td>
        <td ><asp:TextBox ID="txttollarencelimit" runat="server" Width="300px"></asp:TextBox>
            </td>
    </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Credit Terms</td>
            <td>
                <asp:DropDownList ID="Dropcreditterms" runat="server" Width="300px">
                <asp:ListItem>30 Days</asp:ListItem>
                <asp:ListItem>60 Days</asp:ListItem>
                    <asp:ListItem>90 Days</asp:ListItem>
                <asp:ListItem>120 Days</asp:ListItem>
            </asp:DropDownList></td>
            <td>&nbsp;</td>
            <td>LC Utilization</td>
            <td><asp:RadioButtonList ID="Radiolcutilization" RepeatDirection="Horizontal" runat="server" Width="202px">
                <asp:ListItem Selected="True">Full</asp:ListItem>
                <asp:ListItem>Partial</asp:ListItem>
            </asp:RadioButtonList></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Insurence Name</td>
            <td><asp:DropDownList ID="Dropinsurencename" runat="server" Width="300px">
                <asp:ListItem>LIC</asp:ListItem>
                <asp:ListItem>Alico</asp:ListItem>
                <asp:ListItem>Golden</asp:ListItem>
            </asp:DropDownList></td>
            <td>&nbsp;</td>
            <td>Premium</td>
            <td><asp:TextBox ID="txtpremium" runat="server" Width="300px"></asp:TextBox></td>
        </tr>
        

        <tr>
            <td>&nbsp;</td>
            <td>Remarks</td>
            <td><asp:TextBox ID="txtremarks" runat="server" Width="300px"></asp:TextBox></td>
            <td>&nbsp;</td>
            <td>Received From</td>
            <td>
                <asp:DropDownList ID="Droprcvtype" runat="server" Width="300px">
                <asp:ListItem>Import Materials</asp:ListItem>
                <asp:ListItem>Local Materials</asp:ListItem>
            </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td></td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td colspan="4" >
            <asp:Button ID="Button1" runat="server" Text="Submit LC" onclick="Button1_Click" 
                Width="107px" Font-Bold="True" />
            &nbsp;<asp:Label ID="lblsumoflc" runat="server"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnupdate" runat="server" Text="Update LC" 
                Width="107px" Font-Bold="True" OnClick="btnupdate_Click" />
        </td>
    </tr>
    <tr>
        <td  colspan="6" style="background-color: #800000">
            </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td class="style5">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
    <tr>
        <td class="style8">
            </td>
        <td class="style9">
            LC No</td>
        <td>
            <asp:TextBox ID="txtlcnosear" runat="server" Height="21px" Width="200px"></asp:TextBox>
            <asp:Button ID="Button4" runat="server" Height="27px" onclick="Button4_Click" 
                Text="Find" Width="67px" />
        </td>
        <td >
            </td>
        <td >
            </td>
        <td >
            </td>
    </tr>
    <tr>
        <td align="left"  colspan="6">
            
            <asp:GridView ID="GridLCView" runat="server" Width="918px">
             <Columns>
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption" ControlStyle-ForeColor="Aqua" ControlStyle-Font-Bold="true" HeaderText="VIEW">
                                    <ItemTemplate>
                                      <asp:CheckBox ID="chkselect" AutoPostBack="true" runat="server" OnCheckedChanged="chkselect_CheckedChanged" />
                                    </ItemTemplate>
                                    <ControlStyle BackColor="ActiveCaption" Font-Bold="True" ForeColor="Aqua" />
                                </asp:TemplateField>

                                </Columns>
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:Label ID="lblmsg" runat="server" ForeColor="Red"></asp:Label></td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
</table>
            <asp:Label ID="lblformpe" runat="server"></asp:Label>
           
   
        </ContentTemplate></asp:UpdatePanel>
</asp:Content>

