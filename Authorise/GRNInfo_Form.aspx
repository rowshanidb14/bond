<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="GRNInfo_Form.aspx.cs" Inherits="Authorise_GRNInfo_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
     <style type="text/css">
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

        .auto-style1 {
            position: inherit;
            top: 114px;
            left: 253px;
            border: 3px solid #0DA9D0;
            background-color: #FFFFFF;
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
            GRN Submit Form</td>
    </tr>
    <tr>
        <td class="style7">
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td >
            <asp:Label ID="lblsl" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
        <tr>
        <td >
            &nbsp;</td>
        <td>
            File NO</td>
        <td class="style5">
            <asp:DropDownList ID="Dropfileno" runat="server" AutoPostBack="True" Width="240px" OnSelectedIndexChanged="Dropfileno_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:Button ID="btnget" runat="server" Font-Bold="True" OnClick="btnget_Click" Text="GET" Width="57px" /></td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td>
            &nbsp;</td>
    </tr>
        <tr>
        <td >
            &nbsp;</td>
        <td >
            GRNNO</td>
        <td >
            <asp:TextBox ID="txtgrnno" runat="server" Width="300px"></asp:TextBox></td>
        <td >
            &nbsp;</td>
        <td >
            GRN Date</td>
        <td ><asp:TextBox ID="txtgrndate" runat="server" Width="300px"></asp:TextBox>
            <ajaxToolkit:CalendarExtender ID="txtgrndate_CalendarExtender" runat="server" BehaviorID="txtgrndate_CalendarExtender" TargetControlID="txtgrndate">
            </ajaxToolkit:CalendarExtender>
            </td>
    </tr>
        <tr>
            <td></td>
            <td>CEPZ G_Pass</td>
            <td>
                <asp:TextBox ID="txtcepzgatepass" runat="server" Width="300px">0</asp:TextBox>
            </td>
            <td></td>
            <td>CEPZ G_Pass Date</td>
            <td>
                <asp:TextBox ID="txtcepzgatepassdate" runat="server" Width="300px"></asp:TextBox>
                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" BehaviorID="txtcepzgatepassdate_CalendarExtender" TargetControlID="txtcepzgatepassdate">
                </ajaxToolkit:CalendarExtender>
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>Inv No</td>
            <td class="style5">
                <asp:Label ID="lblinvno" runat="server"></asp:Label>
            </td>
            <td>&nbsp;</td>
            <td>Inv Date</td>
            <td>
                <asp:Label ID="lblinvdate" runat="server"></asp:Label>
            </td>
        </tr>
        
    
   
    <tr>
        <td >
            &nbsp;</td>
        <td>
            Supplier Name</td>
        <td >
            <asp:Label ID="lblsuppname" runat="server"></asp:Label>
        </td>
        <td>
            &nbsp;</td>
        <td>
            C&amp;F Agent</td>
        <td>
            <asp:Label ID="lblcnfagent" runat="server"></asp:Label>
        </td>
    </tr>
    

        <tr>
            <td>&nbsp;</td>
            <td>Remarks</td>
            <td><asp:TextBox ID="txtremarks" runat="server" Width="300px"></asp:TextBox></td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="5" align="center">
                
                <asp:GridView ID="GridGrnItemView" AutoGenerateColumns="false" runat="server" Width="905px">
            <HeaderStyle BackColor="#003399" ForeColor="White" />
           <Columns>
               <asp:TemplateField>
                   <HeaderTemplate>
                       <asp:CheckBox ID="chkselectall" AutoPostBack="true" runat="server" OnCheckedChanged="chkselectall_CheckedChanged" />
                   </HeaderTemplate>
                   <ItemTemplate>
                       <asp:CheckBox ID="chkselect"  runat="server" />
                   </ItemTemplate>
               </asp:TemplateField>
                <asp:TemplateField  HeaderText="Item Name">
                   <ItemTemplate>
                       <asp:TextBox ID="txtitemname" Text='<%# Bind("ItemName") %>' Width="200px" runat="server"></asp:TextBox>
                   </ItemTemplate>
                    </asp:TemplateField>
               <asp:BoundField DataField="Unit" HeaderText="Unit" />
               <asp:BoundField DataField="Quantity" HeaderText="InvQty" />
               <asp:TemplateField>
               <HeaderTemplate>
                        <asp:LinkButton ID="linkbtnpregrnqty" ForeColor="YellowGreen" runat="server" OnClick="linkbtnpregrnqty_Click" >Pre_GRNQty</asp:LinkButton>
                    </HeaderTemplate>
               <ItemTemplate>
                   <asp:Label ID="lblpregrnqty" runat="server" Text='<%# Bind("GRNQty") %>'></asp:Label>
               </ItemTemplate>
               </asp:TemplateField> 
               <asp:BoundField DataField="Remaining" HeaderText="Remaining" />
                  <asp:TemplateField HeaderText="Quantity">
                          <HeaderTemplate>
                        <asp:LinkButton ID="linkbtncheckqty" ForeColor="YellowGreen" runat="server" OnClick="linkbtncheckqty_Click">Quantity</asp:LinkButton>
                    </HeaderTemplate>
                   <ItemTemplate>
                       <asp:TextBox ID="txtQty" Width="80px" runat="server"></asp:TextBox>
                   </ItemTemplate>
                    </asp:TemplateField> 
               <asp:BoundField DataField="Price" HeaderText="Price" />
               <asp:BoundField DataField="ImpItemSL" HeaderText="ImpItemSL" />
                <asp:TemplateField  HeaderText="MSG">
                   <ItemTemplate>
                       <asp:LinkButton ID="linkbtnmsg" runat="server"></asp:LinkButton>
                   </ItemTemplate>
                    </asp:TemplateField>
           </Columns>
        </asp:GridView>
            </td>
        </tr>
    <tr>
        <td >
            &nbsp;</td>
        <td>
            &nbsp;</td>
        <td colspan="4" >
            <asp:Button ID="Button1" runat="server" Text="Submit GRN" onclick="Button1_Click" 
                Width="114px" Font-Bold="True" Height="27px" />
            &nbsp; <asp:Label ID="lbltotal" runat="server"></asp:Label></td>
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
            File No</td>
        <td>
            <asp:TextBox ID="txtfilenosear" runat="server" Height="22px" Width="200px"></asp:TextBox>
            <asp:Button ID="Button4" runat="server" Height="27px" onclick="Button4_Click" 
                Text="Find" Width="47px" />
        </td>
        <td class="style9">
            </td>
        <td class="style9">
            </td>
        <td class="style9">
            </td>
    </tr>
    <tr>
        <td align="center" class="style2" colspan="6">
            <asp:GridView ID="GridGrnView" runat="server" Width="828px">
             <Columns>
                                <asp:TemplateField ControlStyle-BackColor="ActiveCaption" ControlStyle-ForeColor="Aqua" ControlStyle-Font-Bold="true" HeaderText="VIEW">
                                    <ItemTemplate>
                                      <asp:CheckBox ID="CheckBox1" AutoPostBack="true" runat="server" OnCheckedChanged="CheckBox1_CheckedChanged" />
                                    </ItemTemplate>
                                    <ControlStyle BackColor="ActiveCaption" Font-Bold="True" ForeColor="Aqua" />
                                </asp:TemplateField>

                                </Columns>
                <HeaderStyle BackColor="#003399" ForeColor="White" />
            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td class="style7">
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
</table>

            <asp:Label ID="lblformpe" runat="server"></asp:Label>

             <ajaxToolkit:ModalPopupExtender ID="mpe" PopupControlID="pnlPopup" TargetControlID="lblformpe" CancelControlID="btnClose" runat="server">
        </ajaxToolkit:ModalPopupExtender>
        <br />
   <asp:Panel ID="pnlPopup" runat="server" CssClass="auto-style1" Height="442px" 
                Width="791px" >
    <div id="Headerdiv" style="font-size:medium" class="header">
         <table style="width:100%">
             <tr style="background-color:#2FBDF1">
                 <td align="center" style="color:white" >
                     Existing GRN on this Invoice</td>
                 <td align="right">
                     <asp:Button ID="btnclose" runat="server" CssClass="button" Text="X" />
                 </td>
             </tr>
         </table>
    </div>
    <div id="divDetails" class="body"  
           style=" width:786px; height:384px; overflow:scroll" >

   
        <h3>Existing GRN</h3>
        <asp:GridView ID="GridPreviousGrnView" runat="server" Width="754px">
            <HeaderStyle BackColor="#003399" ForeColor="White" />
          
        </asp:GridView>
        <br />
        <asp:Label ID="lblmsg" runat="server" ForeColor="Red"></asp:Label>
        

    </div>
    <div class="footer" align="center" >
        
    </div>
   </asp:Panel>

        </ContentTemplate>

     </asp:UpdatePanel>
</asp:Content>

