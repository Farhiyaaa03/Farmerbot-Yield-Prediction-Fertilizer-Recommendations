<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Admin_Crop_View.aspx.vb" Inherits="Admin_View" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>.</h2>
    <%--Crop Apply List START--%>

    <asp:Label id="C_Message" style="margin-top:100px; font-size:24px; color:darkred; text-decoration:underline; font-family:'Times New Roman'; " runat="server"></asp:Label> 

   
    
    
     <div id="CropApply" runat="server" visible="False" style=" margin-left:100px; top:100px;">


     <div id="Div1" class="col-md-12" runat="server" >
     <div class="table-responsive">
             <table class="table table-bordered">
                   
                  <div class="heading-title text-center" style="margin-top:20px;">
						<h2 id="HeadMsg" runat="server" style="font-family:'Times New Roman'; font-size:32px; color:#ffd628; text-decoration:underline;"> </h2>
                      </div>
                 
                 
                              
                    <asp:ListView ID="Crop_Apply_GV" runat="server" GroupPlaceholderID="groupPlaceHolderCropApply"
                        ItemPlaceholderID="itemPlaceholderCropApply" OnPagePropertiesChanging=" OnPageCropApply">
                    <LayoutTemplate>
                         <thead  style="background-color:#dc0b0b; color:white; font-size:20px; border:solid 2px  #000; width:100%; padding:5px 5px 5px 5px; ">
                                   <tr >
                                        <th>No</th>
                                        <th>Crop ID</th>
                                        <th>Name</th>
                                        <th>Describution</th>
                                                                         
                                    </tr>
                                </thead>
                            <asp:PlaceHolder runat="server" ID="groupPlaceHolderCropApply"></asp:PlaceHolder>
                            <tr>
                                <td colspan = "3">
                                    <asp:DataPager ID="DataCropApply" runat="server" PagedControlID="Crop_Apply_GV" PageSize="100">
                                        <Fields>
                                            <asp:NextPreviousPagerField ButtonType="Link" ShowFirstPageButton="false" ShowPreviousPageButton="true"
                                                ShowNextPageButton="false" />
                                            <asp:NumericPagerField ButtonType="Link" />
                                            <asp:NextPreviousPagerField ButtonType="Link" ShowNextPageButton="true" ShowLastPageButton="false" ShowPreviousPageButton = "false" />

                                        </Fields>
                                    </asp:DataPager>
                                </td>
                            </tr>
                        </table>
                    </LayoutTemplate>
                        <GroupTemplate>
                            <tr id="itemPlaceholderCropApply" runat="server">
                                <td id="itemPlaceholderCropApply1" runat="server"></td>
                            </tr>
                        </GroupTemplate>
                    <ItemTemplate>
                           <tbody class="align-middle">                             
                              <tr style="background-color:#fff; color:black; font-size:20px; border:solid 2px #000; width:100%; padding:5px 5px 5px 5px;">
                                  <td><%# Eval("No")%> </td>
                                  <td><%# Eval("ID")%> </td>
                                  <td><%# Eval("Name")%></td>
                                  <td><%# Eval("Describution")%></td>
                                        
                              </tr>
                           </tbody>
                            </ItemTemplate>
                        </asp:ListView>
                          </table>
         </div>

    </div>
        </div>
    
<%--Crop Apply List END--%>



    <div id="DataApply" runat="server" visible="False" style=" margin-left:50px; top:100px;">


     <div id="Div2" class="col-md-12" runat="server" >
     <div class="table-responsive">
             <table class="table table-bordered">
                   
                  <div class="heading-title text-center" style="margin-top:20px;">
						<h2 id="H1" runat="server" style="font-family:'Times New Roman'; font-size:32px; color:#ffd628; text-decoration:underline;"> </h2>
                      </div>
                 
                 
                              
                    <asp:ListView ID="Data_Apply_GV" runat="server" GroupPlaceholderID="groupPlaceHolderDataApply"
                        ItemPlaceholderID="itemPlaceholderDataApply" OnPagePropertiesChanging=" OnPageDataApply">
                    <LayoutTemplate>
                         <thead  style="background-color:#dc0b0b; color:white; font-size:20px; border:solid 2px  #000; width:100%; padding:5px 5px 5px 5px; ">
                                   <tr >
                                        <th>No</th>
                                        <th>Data ID</th>
                                        <th>Crop_id</th>
                                        <th>N</th>
                                        <th>P</th>
                                        <th>K</th>
                                        <th>Temperature</th>
                                        <th>Humidity</th>
                                        <th>pH</th>
                                        <th>Crop_Rec</th>
                                                                         
                                    </tr>
                                </thead>
                            <asp:PlaceHolder runat="server" ID="groupPlaceHolderDataApply"></asp:PlaceHolder>
                            <tr>
                                <td colspan = "3">
                                    <asp:DataPager ID="DataDataApply" runat="server" PagedControlID="Data_Apply_GV" PageSize="100">
                                        <Fields>
                                            <asp:NextPreviousPagerField ButtonType="Link" ShowFirstPageButton="false" ShowPreviousPageButton="true"
                                                ShowNextPageButton="false" />
                                            <asp:NumericPagerField ButtonType="Link" />
                                            <asp:NextPreviousPagerField ButtonType="Link" ShowNextPageButton="true" ShowLastPageButton="false" ShowPreviousPageButton = "false" />

                                        </Fields>
                                    </asp:DataPager>
                                </td>
                            </tr>
                        </table>
                    </LayoutTemplate>
                        <GroupTemplate>
                            <tr id="itemPlaceholderDataApply" runat="server">
                                <td id="itemPlaceholderDataApply1" runat="server"></td>
                            </tr>
                        </GroupTemplate>
                    <ItemTemplate>
                           <tbody class="align-middle">                             
                              <tr style="background-color:#fff; color:black; font-size:20px; border:solid 2px #000; width:100%; padding:5px 5px 5px 5px;">
                                  <td><%# Eval("No")%> </td>
                                  <td><%# Eval("ID")%> </td>
                                  <td><%# Eval("Crop_id")%></td>
                                  <td><%# Eval("N")%></td>
                                  <td><%# Eval("P")%></td>
                                  <td><%# Eval("K")%></td>
                                  <td><%# Eval("TEMPERATURE")%></td>
                                  <td><%# Eval("HUMIDITY")%></td>
                                  <td><%# Eval("PH")%></td>
                                  <td><%# Eval("Crop_Rec")%></td>
                                  
                              </tr>
                           </tbody>
                            </ItemTemplate>
                        </asp:ListView>
                          </table>
         </div>

    </div>
        </div>
    
<%--Data Apply List END--%>


    <div id="FertApply" runat="server" visible="False" style="  top:100px;">


     <div id="Div3" class="col-md-12" runat="server" >
     <div class="table-responsive">
             <table class="table table-bordered">
                   
                  <div class="heading-title text-center" style="margin-top:20px;">
						<h2 id="H2" runat="server" style="font-family:'Times New Roman'; font-size:32px; color:#ffd628; text-decoration:underline;"> </h2>
                      </div>
                 
                 
                              
                    <asp:ListView ID="Fert_Apply_GV" runat="server" GroupPlaceholderID="groupPlaceHolderFertApply"
                        ItemPlaceholderID="itemPlaceholderFertApply" OnPagePropertiesChanging=" OnPageFertApply">
                    <LayoutTemplate>
                         <thead  style="background-color:#dc0b0b; color:white; font-size:20px; border:solid 2px  #000; width:100%; padding:5px 5px 5px 5px; ">
                                   <tr >
                                        <th>No</th>
                                        <th>Fert ID</th>
                                        <th>Crop_id</th>
                                        <th>Temp</th>
                                        <th>Hum</th>
                                        <th>Moist</th>
                                        <th>Soil_id</th>
                                        <th>Nitro</th>
                                        <th>Potas</th>
                                        <th>Phosph</th>
                                        <th>Fertlizer</th>
                          
                                    </tr>
                                </thead>
                            <asp:PlaceHolder runat="server" ID="groupPlaceHolderFertApply"></asp:PlaceHolder>
                            <tr>
                                <td colspan = "3">
                                    <asp:DataPager ID="FertFertApply" runat="server" PagedControlID="Fert_Apply_GV" PageSize="100">
                                        <Fields>
                                            <asp:NextPreviousPagerField ButtonType="Link" ShowFirstPageButton="false" ShowPreviousPageButton="true"
                                                ShowNextPageButton="false" />
                                            <asp:NumericPagerField ButtonType="Link" />
                                            <asp:NextPreviousPagerField ButtonType="Link" ShowNextPageButton="true" ShowLastPageButton="false" ShowPreviousPageButton = "false" />

                                        </Fields>
                                    </asp:DataPager>
                                </td>
                            </tr>
                        </table>
                    </LayoutTemplate>
                        <GroupTemplate>
                            <tr id="itemPlaceholderFertApply" runat="server">
                                <td id="itemPlaceholderFertApply1" runat="server"></td>
                            </tr>
                        </GroupTemplate>
                    <ItemTemplate>
                           <tbody class="align-middle">                             
                              <tr style="background-color:#fff; color:black; font-size:20px; border:solid 2px #000; width:100%; padding:5px 5px 5px 5px;">
                                  <td><%# Eval("No")%> </td>
                                  <td><%# Eval("ID")%> </td>
                                  <td><%# Eval("Crop_id")%></td>
                                  <td><%# Eval("Temparature")%></td>
                                  <td><%# Eval("Humidity")%></td>
                                  <td><%# Eval("Moisture")%></td>
                                  <td><%# Eval("Soil_id")%></td>
                                  <td><%# Eval("Nitrogen")%></td>
                                  <td><%# Eval("Potassium")%></td>
                                  <td><%# Eval("Phosphorous")%></td>
                                  <td><%# Eval("Fertilizer")%></td>
                                  
                              </tr>
                           </tbody>
                            </ItemTemplate>
                        </asp:ListView>
                          </table>
         </div>

    </div>
        </div>
    
<%--Fert Apply List END--%>




</asp:Content>


