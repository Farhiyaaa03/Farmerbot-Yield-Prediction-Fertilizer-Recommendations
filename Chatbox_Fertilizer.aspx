<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="Chatbox_Fertilizer.aspx.vb" Inherits="Chatbox_Fertilizer" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


     <style>
body {font-family: Arial, Helvetica, sans-serif;}
* {box-sizing: border-box;}

/* Button used to open the chat form - fixed at the bottom of the page */
.open-button {
  background-color: #555;
  color: white;
  padding: 16px 20px;
  border: none;
  cursor: pointer;
  opacity: 0.8;
  position: fixed;
  bottom: 23px;
  right: 28px;
  width: 280px;
}

/* The popup chat - hidden by default */
.chat-popup {
  display: none;
  position: fixed;
  bottom: 0;
  right: 15px;
  border: 3px solid #f1f1f1;
  z-index: 9;
}

/* Add styles to the form container */
.form-container {
  max-width: 300px;
  padding: 10px;
  background-color: white;
}

/* Full-width textarea */
.form-container textarea {
  width: 100%;
  padding: 15px;
  margin: 5px 0 22px 0;
  border: none;
  background: #f1f1f1;
  resize: none;
  min-height: 200px;
}

/* When the textarea gets focus, do something */
.form-container textarea:focus {
  background-color: #ddd;
  outline: none;
}

/* Set a style for the submit/send button */
.form-container .btn {
  background-color: #04AA6D;
  color: white;
  padding: 16px 20px;
  border: none;
  cursor: pointer;
  width: 100%;
  margin-bottom:10px;
  opacity: 0.8;
}


</style>


  <h2>.</h2>
<h2>Fertilizer Chat Window</h2>
<p>Click on the button at the bottom of this page to open the chat form.</p>
<p></p>
<h3 id="msg" runat="server"></h3>
<button class="open-button" onclick="openForm()">Chat</button>

<div class="chat-popup" id="myForm" style="background-color:white;">
  <form class="form-container">
     
    <h1 style=" margin-left:auto; margin-right:auto; text-decoration:underline; color:#3e10a3;">Fertilizer Recommented Chat</h1>
    <label id="Que" runat="server" style="font-family:'Times New Roman'; font-size:16px; color:#04AA6D; font-weight:800;"><b>Message</b></label>
      <br />
    <label for="msg"><b>Message</b></label>
      <br />
    <textarea placeholder="Type message.." id="tx_msg" runat="server" name="message" rows="13" style="width:450px;" required></textarea>
      <br />
      <br />


      <div id="combo" runat="server" visible="false">
          <asp:DropDownList id="C_Name" runat="server" style="height:40px; width:200px; background-color:#ddd;">
          </asp:DropDownList>
          <br />
          <asp:DropDownList id="DDST" runat="server" style="height:40px; width:200px; background-color:#ddd;" >
          </asp:DropDownList>
         </div>



    <asp:Button id="send" runat="server" text="Send" OnClick="send_Click"  STYLE="width:100px; height:60px;"/>
    <asp:Button type="button" class="btn cancel" id="close" runat="server" Text="Close" onclick="close_Click" STYLE="width:100px; height:60px; margin-left:250px;"/>
  </form>
</div>



    

<script>
    function openForm() {
        document.getElementById("myForm").style.display = "block";
    }

    function closeForm() {
        document.getElementById("myForm").style.display = "none";
    }
</script>
</asp:Content>


