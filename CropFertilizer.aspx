<%@ Page Title="" Language="VB" MasterPageFile="~/AdminMS.master" AutoEventWireup="false" CodeFile="CropFertilizer.aspx.vb" Inherits="CropFertilizer" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" Runat="Server">

      <h2 style=" color:red;"> Welcome Admin..,</h2>

             <div style="margin-left:100px;">
					<div class="heading-title text-center" >
						<h2 style="font-family:'Times New Roman'; font-size:16px; color:red; text-decoration:underline;">Fertilizer Recommented Data Entry</h2>
                      </div>
            <asp:Label id="C_Message" style="font-size:18px; color:darkred; text-decoration:underline; font-family:'Times New Roman'; " runat="server"></asp:Label> 
			<div >
                
				
							<div class="center1" style="background-color:white;">
				  <div class="contact-block">
			                   

                      <table id="Table1" style="border:solid 2px red; " runat ="server">
                          <tr >
                              <td style="border:solid 2px black; ">
                                   <asp:Label id="Label3" style="font-size:18px; font-family:'Times New Roman'; color:black;" Text ="FETILIZER_DATA_ID" runat="server"></asp:Label>
                              </td>
                              <td style="border:solid 2px black; ">
                                  <asp:DropDownList id="C_Edit" runat="server" style="height:40px; width:200px; background-color:#ddd;" OnTextChanged="C_Edit_TextChanged" AutoPostBack="true">
                                 </asp:DropDownList>
                                <asp:button text="GET" ID="qw" Style="background-color:white; padding:5px 5px 5px 5px; font-size:18px; float:right;" runat="server" OnClick="qw_Click"/>

                              </td>
                          </tr>

                          <hr class="full" align="left" color="black" />
                         
                          <tr>
                              <td style="border:solid 2px black; ">
                                   <asp:Label id="Label6" style="font-size:18px; font-family:'Times New Roman'; color:black;" Text ="Crop Name" runat="server"></asp:Label>
                                  <asp:Label id="C_Na" style="font-size:18px; font-family:'Times New Roman'; color:black;" Text ="" runat="server"></asp:Label>

                              </td>

                              <td style="border:solid 2px black; ">

                                 <asp:DropDownList id="C_Name" runat="server" style="height:40px; width:200px; background-color:#ddd;"  >
                                 </asp:DropDownList>
                                <asp:button text="GET" ID="C_NAME_GET" Style="background-color:white; padding:5px 5px 5px 5px; font-size:18px; float:right;" runat="server" OnClick="C_NAME_GET_Click"/>

                              </td>
                          </tr>

                          <tr>
                              <td style="border:solid 2px black; ">
                                <asp:Label id="Label2" style="font-size:18px; font-family:'Times New Roman'; color:black; " Text ="Data_ID :  " runat="server"></asp:Label> 
                              </td>

                              <td style="border:solid 2px black; ">
                                 <asp:Label id="C_ID" style="font-size:18px; font-family:'Times New Roman'; color:black; "  runat="server"></asp:Label> 
                              </td>
                          </tr>

                          <tr>
                              <td style="border:solid 2px black; ">
                                  <asp:Label id="Label1" style="font-size:18px; font-family:'Times New Roman'; color:black; " Text ="Temparature :  " runat="server"></asp:Label> 
                              </td>
                              <td style="border:solid 2px black; ">
                                  <input id="C_T" runat="server" type="text" class="form-control" name="number"  style="background-color: #C0C0C0; " />
                              </td>
                          </tr>

                          <tr>
                              <td style="border:solid 2px black; ">
                                  <asp:Label id="Label4" style="font-size:18px; font-family:'Times New Roman'; color:black; " Text ="Humidity :  " runat="server"></asp:Label> 
                              </td>

                              <td style="border:solid 2px black; ">
                                   <input id="C_H" runat="server" type="text" class="form-control" name="number"  style="background-color: #C0C0C0; " />
                              </td>
                          </tr>


                          <tr>
                              <td style="border:solid 2px black; ">
                                  <asp:Label id="Label5" style="font-size:18px; font-family:'Times New Roman'; color:black; " Text ="Moisture :  " runat="server"></asp:Label>
                              </td>

                              <td style="border:solid 2px black; ">
                                <input id="C_M" runat="server" type="text" class="form-control" name="number"  style="background-color: #C0C0C0; " />
                              </td>
                          </tr>


                          <tr>
                              <td style="border:solid 2px black; ">
                                   <asp:Label id="Label10" style="font-size:18px; font-family:'Times New Roman'; color:black;" Text ="Soil Type" runat="server"></asp:Label>
                                  <asp:Label id="C_ST" style="font-size:18px; font-family:'Times New Roman'; color:black;" Text ="" runat="server"></asp:Label>

                              </td>

                              <td style="border:solid 2px black; ">

                                 <asp:DropDownList id="DDST" runat="server" style="height:40px; width:200px; background-color:#ddd;" >
                                 </asp:DropDownList>
                                <asp:button text="GET" ID="Soil" Style="background-color:white; padding:5px 5px 5px 5px; font-size:18px; float:right;" runat="server" OnClick="Soil_Click"/>

                              </td>
                          </tr>



                          <tr>
                              <td style="border:solid 2px black; ">
                                  <asp:Label id="Label7" style="font-size:18px; font-family:'Times New Roman'; color:black; " Text ="Nitrogen :  " runat="server"></asp:Label> 
                              </td>

                              <td style="border:solid 2px black; " >
                                  <input id="C_N" runat="server" type="text" class="form-control" name="number"  style="background-color: #C0C0C0; " />
                              </td>
                          </tr>




                          <tr>
                              <td style="border:solid 2px black; ">
                                  <asp:Label id="Label8" style="font-size:18px; font-family:'Times New Roman'; color:black; " Text ="Potassium :  " runat="server"></asp:Label> 
                              </td>

                              <td style="border:solid 2px black; ">
                                  <input id="C_P" runat="server" type="text" class="form-control" name="number"  style="background-color: #C0C0C0; " />
                              </td>
                          </tr>


                          <tr>
                              <td style="border:solid 2px black; ">
                                  <asp:Label id="Label9" style="font-size:18px; font-family:'Times New Roman'; color:black; " Text ="Phosphorous :  " runat="server"></asp:Label> 
                              </td>

                              <td style="border:solid 2px black; ">
                                  <input id="C_PH" runat="server" type="text" class="form-control" name="number"  style="background-color: #C0C0C0; " />
                              </td>
                          </tr>


                          <tr>
  


                          </tr>

                          <tr>
                              <td style="border:solid 2px black; ">
                                   <asp:Label id="Label11" style="font-size:18px; font-family:'Times New Roman'; color:black;" Text ="Fertilizer" runat="server"></asp:Label>
                                  <asp:Label id="C_Fer" style="font-size:18px; font-family:'Times New Roman'; color:black;" Text ="" runat="server"></asp:Label>

                              </td>

                              <td style="border:solid 2px black; ">

                                 <asp:DropDownList id="DDF" runat="server" style="height:40px; width:200px; background-color:#ddd;">
                                 </asp:DropDownList>
                                <asp:button text="GET" ID="Fer_Name" Style="background-color:white; padding:5px 5px 5px 5px; font-size:18px; float:right;" runat="server" OnClick="Fer_Name_Click"/>

                              </td>
                          </tr>


                          <tr>
                              <td style="border:solid 2px black; ">
                                  <asp:Button class="btn success" style="width:150px; margin-left:20px; background-color:#ddd;" ID="Button1" runat="server" Text="Delete" onclick="Delete" visible="true" />
                              </td>

                              <td style="border:solid 2px black; ">
                                  <asp:Button class="btn success" style="width:150px; margin-left:20px; background-color:#ddd;" ID="ButLogIn" runat="server" Text="Save" onclick="Save" visible="true" />
                              </td>
                          </tr>
                              </div>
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


