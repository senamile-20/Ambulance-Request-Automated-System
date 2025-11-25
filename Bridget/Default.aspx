<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Bridget._Default" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <!-- Hero Section -->
        <section class="text-center py-5 bg-light border-bottom">
            <div class="container">
                <img class="d-block mx-auto mb-4" 
                     src="https://assets-eu-01.kc-usercontent.com/ad38edda-3d08-01a1-9d06-234f976ab5b7/478ff13c-f512-4833-9493-75f8f98f9c23/Er24%20Logo.png" 
                     alt="ER24 Logo" width="100" height="80">
                <h1 class="display-4 fw-bold text-danger">ER24 Emergency Medical Services</h1>
                <p class="lead text-muted mb-4">
                    Providing world-class emergency medical care across South Africa — fast, reliable, and 24/7.
                </p>
                <asp:HyperLink ID="RequestAmbulanceLink" runat="server" NavigateUrl="RequestAmbulance.aspx" CssClass="btn btn-danger btn-lg px-4" Text="Request an Ambulance"></asp:HyperLink>
               <div>
                      <asp:Label ID="NoAmbulanceMessage" runat="server" CssClass="alert alert-danger d-block" Visible="false">
    <div class="mb-2">
        <i class="fas fa-exclamation-triangle"></i> No ambulance is available. Please call Netcare for more help:
    </div>
    <div class="mb-2">
        <strong>When real life becomes a real emergency, count on Netcare 911.</strong>
    </div>
    <div class="mb-1">
        <i class="fas fa-phone"></i> Tel: +27 11 301 0000
    </div>
    <div class="mb-1">
        <i class="fas fa-map-marker-alt"></i> 76 Maude Street, Corner West Street, Sandton, 2196
    </div>
    <div class="mb-0">
        <i class="fas fa-envelope"></i> Private Bag X34, Benmore, 2010
    </div>
</asp:Label>
               </div>
                
                <div class="modal" tabindex="-1" id="returningPatientModal">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title">Are you a returning patient?</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                                <p>Would you like to proceed as a returning patient?</p>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" id="noButton" data-bs-dismiss="modal">No, I'll request an ambulance</button>
                                <button type="button" class="btn btn-danger" id="yesButton">Yes, I'm a returning patient</button>
                            </div>
                        </div>
                    </div>
                </div>

              

                <!-- Custom Script -->
                <script type="text/javascript">
                    // Function to show the modal and prevent page navigation
                    function showReturningPatientModal(event) {
                        event.preventDefault(); // Prevent default action (i.e., navigating to the next page)

                        // Show the modal
                        var modal = new bootstrap.Modal(document.getElementById('returningPatientModal'));
                        modal.show();
                    }

                    // Handle the user's response if they are a returning patient (Yes)
                    document.getElementById('yesButton').addEventListener('click', function () {
                        // Close the modal
                        var modal = bootstrap.Modal.getInstance(document.getElementById('returningPatientModal'));
                        modal.hide();

                        // Redirect the user to the LogIn.aspx page
                        window.location.href = "/Account/Login.aspx";
                    });

                    // Handle the user's response if they are not a returning patient (No)
                    document.getElementById('noButton').addEventListener('click', function () {
                        // Close the modal
                        var modal = bootstrap.Modal.getInstance(document.getElementById('returningPatientModal'));
                        modal.hide();

                        // Redirect the user to the RequestAmbulance.aspx page
                        window.location.href = "RequestAmbulance.aspx";
                    });

                    // Attach the showReturningPatientModal function to the Request Ambulance button
                    document.querySelector('a[href="RequestAmbulance.aspx"]').addEventListener('click', showReturningPatientModal);
                </script>


            </div>
        </section>

        <!-- Statistics Section -->
        <section class="py-5 bg-white">
            <div class="container">
                <div class="row text-center">
                    <div class="col-md-3 mb-4">
                        <h2 class="text-danger fw-bold">+10</h2>
                        <p class="text-muted">Operational Ambulances</p>
                    </div>
                    <div class="col-md-3 mb-4">
                        <h2 class="text-danger fw-bold">+50</h2>
                        <p class="text-muted">Highly Trained Paramedics</p>
                    </div>
                   <!-- <div class="col-md-3 mb-4">
                        <h2 class="text-danger fw-bold">+50</h2>
                        <p class="text-muted">Base Stations</p>
                    </div> -->
                    <div class="col-md-3 mb-4">
                        <h2 class="text-danger fw-bold">24/7</h2>
                        <p class="text-muted">Rapid Response</p>
                    </div>
                </div>
            </div>
        </section>

        <!-- Services Section -->
        <section class="py-5 bg-light">
            <div class="container">
                <div class="row align-items-center">
                    <div class="col-md-6">
                        <h2 class="fw-bold text-danger">Why Choose ER24?</h2>
                        <p class="text-muted">
                            ER24 offers advanced life support, rapid ambulance dispatch, and professional paramedics 
                            ready to save lives around the clock. With our extensive network of ambulances, medical bases, 
                            and partnerships with hospitals, help is always minutes away.
                        </p>
                        <ul class="list-unstyled">
                            <li>🚑 Nationwide Ambulance Coverage</li>
                            <li>💉 Advanced Life Support Units</li>
                            <li>📍 GPS-Tracked Response</li>
                            <li>🏥 Hospital Transfers</li>
                        </ul>
                    </div>
                    <div class="col-md-6 text-center">
                        <img src="https://cdn.24.co.za/files/Cms/General/d/9260/b8a06471d2c6463db8dc149249971cde.jpg" 
                             alt="ER24 Ambulance" class="img-fluid rounded shadow">
                    </div>
                </div>
            </div>
        </section>

        <!-- Simple Chatbox -->
    <div id="chatContainer" style="position:fixed; bottom:20px; right:20px; width:300px; max-height:400px; background:white; border:1px solid #ccc; border-radius:10px; box-shadow:0 2px 10px rgba(0,0,0,0.2); display:flex; flex-direction:column;">
        <div id="chatHeader" style="background:#dc3545; color:white; padding:10px; border-top-left-radius:10px; border-top-right-radius:10px; cursor:pointer;">
            ER24 Chat Assistant
        </div>
        <div id="chatBody" style="flex:1; padding:10px; overflow-y:auto;"></div>
        <div style="display:flex; border-top:1px solid #ccc;">
            <input type="text" id="chatInput" placeholder="Type your question..." style="flex:1; padding:5px; border:none; outline:none;"/>
            <button type="button" id="chatSend" style="background:#dc3545; color:white; border:none; padding:5px 10px; cursor:pointer;">Send</button>

        </div>
   </div>

    </main>


 <script>
     const chatBody = document.getElementById('chatBody');
     const chatInput = document.getElementById('chatInput');
     const chatSend = document.getElementById('chatSend');

     // Keyword-based responses
     const responses = [
         { keywords: ["request", "press"], response: "Press the 'Request an Ambulance' button above." },
         { keywords: ["service", "er24"], response: "ER24 provides advanced life support, rapid ambulance dispatch, and professional paramedics 24/7." },
         { keywords: ["contact", "er24", "call"], response: "You can call Netcare 911 at +27 (0)860 638 2273." },
         { keywords: ["thank", "thanks"], response: "You're welcome!" }
     ];

     function addMessage(message, sender) {
         const msgDiv = document.createElement('div');
         msgDiv.style.marginBottom = '10px';
         msgDiv.style.padding = '5px';
         msgDiv.style.borderRadius = '5px';
         if (sender === 'user') {
             msgDiv.style.textAlign = 'right';
             msgDiv.style.backgroundColor = '#f1f1f1';
             msgDiv.textContent = message;
         } else {
             msgDiv.style.textAlign = 'left';
             msgDiv.style.backgroundColor = '#dc3545';
             msgDiv.style.color = 'white';
             msgDiv.textContent = message;
         }
         chatBody.appendChild(msgDiv);
         chatBody.scrollTop = chatBody.scrollHeight;
     }

     function handleInput() {
         const question = chatInput.value.trim().toLowerCase();
         if (question === '') return;
         addMessage(chatInput.value, 'user');
         chatInput.value = '';

         // Find response by keywords
         let answer = "Sorry, I didn't understand that. Try asking something else.";
         for (const item of responses) {
             if (item.keywords.some(keyword => question.includes(keyword))) {
                 answer = item.response;
                 break;
             }
         }

         setTimeout(() => addMessage(answer, 'bot'), 300);
     }

     chatSend.addEventListener('click', handleInput);
     chatInput.addEventListener('keypress', function (e) {
         if (e.key === 'Enter') handleInput();
     });
 </script>



</asp:Content>
<%--<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <section class="row" aria-labelledby="aspnetTitle">
            <h1 id="aspnetTitle" style ="color:red;"  align = "center" >Welcome To ER24 Ambulance Services</h1>
            
        </section>

        <div class="row">
           <div class="px-4 py-5 my-5 text-center"> 
               <img class="d-block mx-auto mb-4" src="https://assets-eu-01.kc-usercontent.com/ad38edda-3d08-01a1-9d06-234f976ab5b7/478ff13c-f512-4833-9493-75f8f98f9c23/Er24%20Logo.png" alt="" width="72" height="57"> 
               <h1 class="display-5 fw-bold text-body-emphasis">ER24 Emergency Services</h1> 
               <div class="col-lg-6 mx-auto"> 
                   <p class="lead mb-4">Quickly design and customize responsive mobile-first sites with Bootstrap, 
                       the world’s most popular front-end open source toolkit, featuring Sass variables and mixins, responsive grid system, 
                       extensive prebuilt components, and powerful JavaScript plugins.
                   </p> 
                   <div class="d-grid gap-2 d-sm-flex justify-content-sm-center"> 
                       <a href= "RequestAmbulance.aspx"> <button type="button" class="btn btn-primary btn-lg px-4 gap-3">Request Ambulance</button></a> 
                   </div> 
               </div> 
           </div>
            
        </div>
    </main>

</asp:Content>--%>
