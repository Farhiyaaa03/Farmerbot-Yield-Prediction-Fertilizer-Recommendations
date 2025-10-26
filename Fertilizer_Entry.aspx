<%@ Page Title="" Language="VB" MasterPageFile="~/AdminMS.master" AutoEventWireup="false" CodeFile="Fertilizer_Entry.aspx.vb" Inherits="Fertilizer_Entry" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" Runat="Server">

    <h2 style=" color:red;"> Welcome Admin..,</h2>

             <div style="margin-left:100px;">
					<div class="heading-title text-center" >
						<h2 style="font-family:'Times New Roman'; font-size:16px; color:red; text-decoration:underline;">Fertilizer Entry Details</h2>
                      </div>
            <asp:Label id="C_Message" style="font-size:18px; color:darkred; text-decoration:underline; font-family:'Times New Roman'; " runat="server"></asp:Label> 
			<div >
                
				
				<div class="center1" style="background-color:white;">
				  <div class="contact-block">
			                   

                      <table id="Table1" style="border:solid 2px red; font-size:26px;" runat ="server">
                          <tr >
                              <td style="border:solid 2px black; ">
                                   <asp:Label id="Label3" style="font-size:18px; font-family:'Times New Roman'; color:black;" Text ="FERTILIZER NAME" runat="server"></asp:Label>
                              </td>
                              <td style="border:solid 2px black; ">
                                    <asp:DropDownList id="C_Edit" runat="server" style="height:40px;  width:200px; background-color:#ddd;" OnTextChanged="C_Edit_TextChanged" AutoPostBack="true"></asp:DropDownList>
                                    <asp:button text="GET" ID="qw" Style="background-color:white; padding:5px 5px 5px 5px; font-size:18px; float:right;" runat="server" OnClick="qw_Click"/>
                              </td>
                          </tr>




                          <tr >
                              <td style="border:solid 2px black; ">
                                <asp:Label id="Label2" style="font-size:18px; font-family:'Times New Roman'; color:black; width:250px; " Text ="Fertilizer ID :  " runat="server"></asp:Label> 
                              </td>
                              <td style="border:solid 2px black; ">
                                   <asp:Label id="C_ID" style="font-size:18px; font-family:'Times New Roman'; color:black; "  runat="server"></asp:Label> 
                              </td>
                          </tr>


                          <tr>
                              <td style="border:solid 2px black;">
                                   <asp:Label id="Label1" style="font-size:18px; font-family:'Times New Roman'; color:black; " Text ="Fertilizer Name :  " runat="server"></asp:Label> 
                              </td>

                              <td style="border:solid 2px black;">
                                   <input id="C_Name" runat="server" type="text" class="form-control" name="number"  style="background-color: #C0C0C0; " />
                              </td>
                          </tr>


                          <tr>
                              <td style="border:solid 2px black;">
                                  <asp:Label id="Label5" style="font-size:18px;  font-family:'Times New Roman'; color:black; width:100px;" Text ="Fertilizer Des : " runat="server"></asp:Label>
                              </td>

                              <td style="border:solid 2px black;">
                                  <textarea id="C_Des" runat="server" name="address" rows="4" cols="40"  class="form-control"  style="background-color: #C0C0C0;  "></textarea>
                              </td>
                          </tr>

                           <tr>
                              <td style="border:solid 2px black;">
                                  <asp:Button class="btn success" style="width:40%; margin-left:20px; background-color:#ddd; width :150px;" ID="Button1" runat="server" Text="Delete" onclick="Delete" visible="true" />
                                  
                              </td>

                              <td style="border:solid 2px black;">
                                  <asp:Button class="btn success" style="width:40%; margin-left:20px; background-color:#ddd;" ID="ButLogIn" runat="server" Text="Save" onclick="Save" visible="true" />
                              </td>
                          </tr>

                           
                      </table>

                        <asp:Button class="btn success" style="width:40%; margin-left:20px; background-color:#ddd;" ID="View" runat="server" Text="Click To View List" onclick="View_Click" visible="true" />







                      


				  </div>
				</div>
                </div>
                </div>
        
<script type = "text/javascript">
    function Sucess(b) {
        alert(b);
    }
</script>
</asp:Content>


