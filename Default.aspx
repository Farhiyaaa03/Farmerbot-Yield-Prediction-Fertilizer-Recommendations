<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="_Default" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="center1"> 
         
            <div class="right">
                <div class="rp_block1" style="float:left;"> 
                    <span style="float:left;"> 
                    <img src="images/rp_img1.gif" alt=" " width="35" height="35" class="rp_img1"/> 
                    <a href="#"></a>
                    </span> <span class="rp_list1"> 
            
                    <img src="images/rp_blt.gif" alt=" " width="3" height="3"/> 
                        <a href="Admin_Crop_View.aspx?id=1">List Of Crop</a> 
                        <img src="images/rp_blt.gif" alt=" " width="3" height="3"/> 
                        <a href="Admin_Crop_View.aspx?id=2">List Of Soil Type</a> 
                        <img src="images/rp_blt.gif" alt=" " width="3" height="3"/> 
                        <a href="Admin_Crop_View.aspx?id=3">List Of Soil Fertilizer</a> 
             
                        </span>
                    </div>
                <div class="rp_block2" > <span style="float:left;" > 
                    <img src="images/rp_img2.gif" alt=" " width="51" height="37" class="rp_img2"/> 
                    <img src="images/rp_login.gif" alt=" " width="151" height="23" class="rp_login"/> 
            
                    </span> <span class="cp_email">Email Id</span>
                    <input runat="server" id="mail" type="text" class="rp_tbox1" />
          
                    <span style="float:left; width:249px;"> <span class="cp_pwd1">Password</span>
                    <input runat="server" id ="pass" type="text" class="rp_tbox2" />
          
                    <asp:ImageButton runat="server" ID="im1" ImageUrl="~/images/rp_arrow.gif" width="24" height="20" OnClick="login"/>
       
                    <div class="rp_block3"> <span style="float:left;"> <img src="images/rp_img3.gif" alt=" " width="46" height="40" class="rp_img3"/> <img src="images/rp_client.gif" alt=" " width="141" height="20" class="rp_client"/> </span> <span class="rp_text1"> &quot;You may conduct your financial conduct your financial operations in one of our branches.&quot; </span> <span class="rp_author">- John Ambrose</span> </div>
              </div>
  
         
         </div>


        <h2> Abstract</h2>
        <p style="width:450px; text-align:justify; margin-left:275px;"> Agriculture and its affiliated sectors are unquestionably the most important sources of income in rural India. The agriculture industry also contributes significantly to the country's Gross Domestic Product (GDP). The vast scale of the agriculture industry is a boon to the country. However, crop production per acre is disappointing when compared to worldwide norms. 
        For farmers, this study provides a practical and user-friendly crop and yield forecast system, as well as crop sale. The suggested technology connects farmers with a Chabot that runs on an Android app. 
        Machine learning algorithms allow determining the most profitable crop list or estimating the crop yield for a user-selected crop based on inputs such as area, soil NPK, temperature, humidity, ph, and rainfall. 
        Machine Learning Algorithms will be used to anticipate the crop and yield. 
        </p>
                                                         

       </div>
    


<script type = "text/javascript">
function Sucess(b) {
       alert(b);
}
</script>


</asp:Content>


