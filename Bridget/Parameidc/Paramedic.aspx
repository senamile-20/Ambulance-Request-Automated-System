<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Paramedic.aspx.cs" Inherits="Bridget.Account.WebForm1"  EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Paramedic Emergency Service</title>
    <link rel="stylesheet" href="https://unpkg.com/leaflet/dist/leaflet.css" />
    <script src="https://unpkg.com/leaflet/dist/leaflet.js"></script>

    <!-- Leaflet Routing Machine CSS / JS -->
    <link rel="stylesheet" href="https://unpkg.com/leaflet-routing-machine/dist/leaflet-routing-machine.css" />
    <script src="https://unpkg.com/leaflet-routing-machine/dist/leaflet-routing-machine.min.js"></script>
    <style>
        

        body {
            background-color: #ffe6e6; /* soft pink background */
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
        }

        /* Header styling */
        .header {
            width: 100%;
            background-color: #cc0000;
            color: white;
            text-align: center;
            padding: 20px 0;
            font-size: 32px;
            font-weight: bold;
        }

        /* Panel styling */
        .container {
            width: 400px;
            background-color: #cc0000; /* red panel */
            padding: 20px;
            border-radius: 8px;
            color: white;
            margin: 30px 0 0 20px; /* pushes it down & to the left */
        }

        h2 {
            text-align: center;
            margin-bottom: 20px;
        }

        .form-group {
            margin-bottom: 15px;
        }

        label {
            display: block;
            font-weight: bold;
        }

        input[type="text"], textarea, select {
            width: 95%;
            padding: 8px;
            border-radius: 5px;
            border: none;
            margin-top: 5px;
        }

        .btn {
            display: block;
            width: 100%;
            padding: 10px;
            background-color: darkred;
            color: white;
            border: none;
            border-radius: 5px;
            font-size: 16px;
            cursor: pointer;
        }

        .btn:hover {
            background-color: #990000;
        }

        /* Table Styling */
        .table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 30px;
        }

        .table th, .table td {
            border: 1px solid #ddd;
            padding: 12px;
            text-align: left;
        }

        .table th {
            background-color: #4CAF50;
            color: white;
            font-weight: bold;
        }

        .table tr:nth-child(even) {
            background-color: #f2f2f2;
        }

        .table tr:hover {
            background-color: #ddd;
        }

        .table td {
            font-size: 14px;
            color: #333;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>


     
    <!-- Full width header -->
    <div class="header">
        Emergency Service
    </div>
         <div class="mb-3">
    <asp:Button ID="backBtn" runat="server" CssClass="btn btn-danger ms-2" Text="Log Out" OnClick="backBtn_Click" />
</div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
        <ContentTemplate>
            <div style="display: flex; padding: 20px; gap: 20px;">
                <!-- Red panel form -->
                <div class="container">
                    <h2>Current Emergency</h2>

                    <div class="form-group">
                        <label for="txtPatientName">Patient Name</label>
                        <asp:TextBox ID="txtPatientName" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label for="txtPhoneNumber">Patient Phone Number</label>
                        <asp:TextBox ID="txtPhoneNumber" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label for="txtLocation">Patient Location</label>
                        <asp:TextBox ID="txtLocation" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label for="txtEmergencyType">Emergency Type</label>
                        <asp:TextBox ID="txtEmergencyType" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label for="txtTreatment">Treatment Given</label>
                        <asp:TextBox ID="txtTreatment" runat="server" TextMode="MultiLine"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <label for="ddlServiceType">Select Service Type</label>
                        <asp:DropDownList ID="ddlServiceType" runat="server">
                            <asp:ListItem Text="-- Select --" Value="" />
                            <asp:ListItem Text="Treated no transport" Value="Treated no transport" />
                            <asp:ListItem Text="Refused Treatment" Value="Refused Treatment" />
                            <asp:ListItem Text="Taken to Hospital" Value="Taken to Hospital" />
                            <asp:ListItem Text="Interfacility Transfer" Value="Interfacility Transfer" />
                            <asp:ListItem Text="Courtesy" Value="Courtesy" />
                        </asp:DropDownList>
                    </div>

                    <asp:Button ID="btnComplete" runat="server" CssClass="btn" 
                        Text="Complete Service" OnClick="btnComplete_Click"  />
                </div>

                <div style="flex: 1;">
                    <h2>Location Map</h2>
                    <div id="map" style="height: 500px; width: 100%; border: 2px solid #cc0000; border-radius: 8px;"></div>
                </div>
            </div>

            <div>
                <h2>Emergency Service Records</h2>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

        <div id="messageBox" runat="server" style="display:none; position:fixed; top:50%; left:50%; transform:translate(-50%, -50%);
     background-color:white; border:2px solid red; padding:20px; z-index:1000; width:400px; text-align:center; border-radius:8px; box-shadow:0 0 15px rgba(0,0,0,0.5);">
    <span id="messageText" runat="server" style="color:red; font-weight:bold;"></span>
    <br /><br />
    <button type="button" onclick="closeMessageBox();" 
            style="padding:5px 15px; border:none; border-radius:5px; background-color:red; color:white; cursor:pointer;">OK</button>
</div>

<!-- Overlay -->
<div id="overlay" runat="server" style="display:none; position:fixed; top:0; left:0; width:100%; height:100%; 
     background-color:rgba(0,0,0,0.5); z-index:999;"></div>

<script type="text/javascript">
    function closeMessageBox() {
        document.getElementById('messageBox').style.display = 'none';
        document.getElementById('overlay').style.display = 'none';
    }
</script>

 <style>

.custom-grid th {
    background-color: #dc3545;
    color: white;
    text-align: center;
    padding: 10px;
    font-weight: bold;
}

/* Grid Rows */
.custom-grid td {
    text-align: center;
    padding: 8px;
}

/* Alternating row colors */
.custom-grid tr:nth-child(even) td {
    background-color: #f9f9f9;
}

.custom-grid tr:nth-child(odd) td {
    background-color: #fff;
}

/* Hover effect */
.custom-grid tr:hover td {
    background-color: #f5b0b0;
    color: #000;
    transition: 0.3s;
}

/* Table border */
.custom-grid {
    border: 1px solid #dc3545;
    border-radius: 8px;
    overflow: hidden;
}

/* Status badges */
.status-badge {
    padding: 4px 10px;
    border-radius: 12px;
    color: white;
    font-weight: bold;
    text-transform: capitalize;
}

/* Specific colors for different statuses */
.status-pending {
    background-color: #dc3545; /* red */
}
.status-completed {
    background-color: #28a745; /* green */
}
.status-inprogress {
    background-color: #ffc107; /* yellow */
}
.custom-grid tr.selected {
    background-color: #007bff !important;
    color: white !important;
}

.custom-grid tr:hover {
    background-color: #e9ecef !important;
    cursor: pointer;
}
.btn {
    padding: 10px 20px;
    background-color: #007bff;
    color: white;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    font-size: 14px;
    transition: background-color 0.3s;
}

.btn:hover {
    background-color: #0056b3;
}

.btn:disabled {
    background-color: #6c757d;
    cursor: not-allowed;
}

.btn-completed {
    background-color: #28a745;
}

.btn-completed:hover {
    background-color: #218838;
}

/* Main GridView Styling */
.emergency-gridview {
    border: 2px solid #d32f2f !important;
    border-radius: 8px;
    overflow: hidden;
    box-shadow: 0 4px 12px rgba(211, 47, 47, 0.2);
    background-color: white;
    margin: 20px 0;
}

/* Header Styling - Red with white text */
.emergency-header {
    background: linear-gradient(135deg, #d32f2f, #b71c1c) !important;
    color: white !important;
    font-weight: bold !important;
    font-size: 13px !important;
    text-transform: uppercase;
    text-align: center;
    border: none !important;
    padding: 12px 8px !important;
    height: 50px;
    font-family: 'Segoe UI', Arial, sans-serif;
    letter-spacing: 0.5px;
}

/* Regular Row Styling */
.emergency-row {
    background-color: #fff9f9;
    color: #333;
    border-bottom: 1px solid #ffebee;
    transition: all 0.3s ease;
    height: 45px;
}

.emergency-row:hover {
    background-color: #ffebee !important;
    transform: scale(1.01);
    box-shadow: 0 2px 8px rgba(211, 47, 47, 0.1);
    cursor: pointer;
}

/* Alternating Row Styling */
.emergency-alt-row {
    background-color: #fff5f5;
    color: #333;
    border-bottom: 1px solid #ffebee;
    transition: all 0.3s ease;
    height: 45px;
}

.emergency-alt-row:hover {
    background-color: #ffebee !important;
    transform: scale(1.01);
    box-shadow: 0 2px 8px rgba(211, 47, 47, 0.1);
    cursor: pointer;
}

/* Selected Row Styling */
.emergency-selected-row {
    background-color: #ffcdd2 !important;
    font-weight: bold;
    border-left: 4px solid #d32f2f;
}

/* Cell Styling */
.emergency-gridview td {
    padding: 10px 8px !important;
    border: none !important;
    vertical-align: middle;
    text-align: left;
}

/* Status Column Special Styling */
.emergency-gridview td:nth-child(6) { /* Status column */
    font-weight: bold;
    text-transform: uppercase;
    font-size: 11px;
}

.emergency-gridview td:nth-child(6):contains('Pending') {
    color: #ff9800;
    background-color: #fff3e0;
    padding: 4px 8px;
    border-radius: 12px;
    display: inline-block;
}

.emergency-gridview td:nth-child(6):contains('Completed') {
    color: #4caf50;
    background-color: #e8f5e8;
    padding: 4px 8px;
    border-radius: 12px;
    display: inline-block;
}

.emergency-gridview td:nth-child(6):contains('Emergency') {
    color: #d32f2f;
    background-color: #ffebee;
    padding: 4px 8px;
    border-radius: 12px;
    display: inline-block;
    animation: pulse 2s infinite;
}

/* Pager Styling */
.emergency-pager {
    background: linear-gradient(135deg, #f5f5f5, #e0e0e0) !important;
    border-top: 2px solid #d32f2f !important;
    padding: 12px !important;
    text-align: center;
}

.emergency-pager a {
    color: #d32f2f !important;
    font-weight: bold;
    padding: 6px 12px;
    margin: 0 2px;
    border: 1px solid #d32f2f;
    border-radius: 4px;
    text-decoration: none;
    transition: all 0.3s ease;
}

.emergency-pager a:hover {
    background-color: #d32f2f !important;
    color: white !important;
}

.emergency-pager span {
    background-color: #d32f2f !important;
    color: white !important;
    font-weight: bold;
    padding: 6px 12px;
    margin: 0 2px;
    border: 1px solid #d32f2f;
    border-radius: 4px;
}

/* Scrollbar Styling for GridView */
.emergency-gridview::-webkit-scrollbar {
    width: 8px;
    height: 8px;
}

.emergency-gridview::-webkit-scrollbar-track {
    background: #f1f1f1;
    border-radius: 4px;
}

.emergency-gridview::-webkit-scrollbar-thumb {
    background: #d32f2f;
    border-radius: 4px;
}

.emergency-gridview::-webkit-scrollbar-thumb:hover {
    background: #b71c1c;
}

/* Animation for emergency status */
@keyframes pulse {
    0% { opacity: 1; }
    50% { opacity: 0.7; }
    100% { opacity: 1; }
}

/* Responsive Design */
@media (max-width: 1200px) {
    .emergency-gridview {
        width: 100% !important;
        font-size: 11px !important;
    }
    
    .emergency-gridview td {
        padding: 8px 4px !important;
    }
}
.status-badge {
    padding: 4px 12px;
    border-radius: 15px;
    font-size: 10px;
    font-weight: bold;
    text-transform: uppercase;
    display: inline-block;
    min-width: 80px;
    text-align: center;
}

.status-pending .status-badge {
    background-color: #fff3e0;
    color: #ff9800;
    border: 1px solid #ff9800;
}

.status-completed .status-badge {
    background-color: #e8f5e8;
    color: #4caf50;
    border: 1px solid #4caf50;
}

.status-emergency .status-badge {
    background-color: #ffebee;
    color: #d32f2f;
    border: 1px solid #d32f2f;
    animation: pulse 2s infinite;
}
</style>
   
    <script>
        // Initialize map centered at ER24 office
        var er24Lat = -29.60997;
        var er24Lng = 30.38783;

        //var patientLat = -29.6176; // UKZN PMB campus
        //var patientLng = 30.3970;


        var map = L.map('map').setView([er24Lat, er24Lng], 13);
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19
        }).addTo(map);
        // for when we have patient location as street adress

        var patientAddress = '<%= txtLocation.Text %>';

        // Ambulance icon
        var ambulanceIcon = L.icon({
            iconUrl: 'https://cdn-icons-png.flaticon.com/128/11210/11210022.png',
            iconSize: [40, 40],
            iconAnchor: [20, 20]
        });

        // Geocode patient address using Nominatim
        function geocodeAddress(patientAddress, callback) {
            patientAddress += ", Pietermaritzburg, South Africa";
            fetch("https://nominatim.openstreetmap.org/search?format=json&q=" + encodeURIComponent(patientAddress))
                .then(response => response.json())
                .then(data => {
                    if (data && data.length > 0) {
                        callback(parseFloat(data[0].lat), parseFloat(data[0].lon));
                    } else {
                        alert("Patient location not found!" + patientAddress);
                    }
                });
        }

        geocodeAddress(patientAddress, function (patientLat, patientLng) {
            // Add patient marker
            L.marker([patientLat, patientLng]).addTo(map).bindPopup("Patient Location").openPopup();

            // Show route
            var control = L.Routing.control({
                waypoints: [
                    L.latLng(er24Lat, er24Lng),
                    L.latLng(patientLat, patientLng)
                ],
                routeWhileDragging: false,
                draggableWaypoints: false,
                addWaypoints: false,
                lineOptions: {
                    styles: [
                        {
                            color: '#ff0000', // Red color
                            weight: 8,        // Thicker line (default is 5)
                            opacity: 0.8    // Slightly transparent
                            //dashArray: '10, 10' // Optional: dashed line
                        }
                    ]
                }
            }).addTo(map);

            control.on('routesfound', function (e) {
                var route = e.routes[0];
                var coords = route.coordinates;

                //var marker = L.marker([er24Lat, er24Lng], { icon: ambulanceIcon }).addTo(map);
                var index = 0;

                /*function moveMarker() {
                    marker.setLatLng(coords[index]);
                    index++;
                    if (index < coords.length) {
                        setTimeout(moveMarker, 800); // Adjust speed here
                    }
                }*/
                //moveMarker();
            });
        });

        // Routing control
        /*var control = L.Routing.control({
            waypoints: [
                L.latLng(er24Lat, er24Lng),
                L.latLng(patientLat, patientLng)
            ],
            routeWhileDragging: false,
            showAlternatives: false,
            draggableWaypoints: false
        }).addTo(map);
        */
        // Animate ambulance marker along route
        /*
        control.on('routesfound', function (e) {
            var route = e.routes[0];
            var coords = route.coordinates; // all points along the route

            // Ambulance marker
            var ambulanceIcon = L.icon({
                iconUrl: 'https://cdn-icons-png.flaticon.com/128/11210/11210022.png',
                iconSize: [40, 40],
                iconAnchor: [20, 20]
            });
            var marker = L.marker([er24Lat, er24Lng], { icon: ambulanceIcon }).addTo(map);

            var index = 0;
            function moveMarker() {
                marker.setLatLng(coords[index]);
                index++;
                if (index < coords.length) {
                    setTimeout(moveMarker, 400); // adjust speed
                }
            }
            moveMarker();
        });*/
    </script>
         
       <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" Width="1114px"
    OnRowCommand="GridView1_RowCommand" DataKeyNames="serviceID"
    CssClass="emergency-gridview"
    HeaderStyle-CssClass="emergency-header"
    RowStyle-CssClass="emergency-row"
    AlternatingRowStyle-CssClass="emergency-alt-row"
    SelectedRowStyle-CssClass="emergency-selected-row"
    PagerStyle-CssClass="emergency-pager"
    BorderStyle="None"
    CellSpacing="0"
    CellPadding="8"
    Font-Names="Arial, sans-serif"
    Font-Size="12px"
    AllowPaging="True"
    PageSize="10">
    
    <Columns>
        <asp:BoundField DataField="serviceID" HeaderText="SERVICE ID" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="serviceType" HeaderText="SERVICE TYPE" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="emergencyType" HeaderText="EMERGENCY TYPE" ItemStyle-Width="150px" />
        <asp:BoundField DataField="ambulanceID" HeaderText="AMBULANCE ID" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="date" HeaderText="DATE & TIME" ItemStyle-Width="140px" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="EmergencyStatus" HeaderText="STATUS" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="paramedicID" HeaderText="PARAMEDIC ID" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" />
        <asp:BoundField DataField="treatment" HeaderText="TREATMENT" ItemStyle-Width="200px" />
        
        <asp:ButtonField CommandName="SelectRow" ButtonType="Button" Visible="false" />
    </Columns>
   </asp:GridView>

        <script type="text/javascript">
            function attachDoubleClickHandler() {
                var gridView = document.getElementById('<%= GridView1.ClientID %>');
        if (gridView) {
            var rows = gridView.getElementsByTagName('tr');
            for (var i = 1; i < rows.length; i++) { // Start from 1 to skip header
                var row = rows[i];

                // Add visual indicator for completed emergencies
                var treatmentCell = row.cells[7]; // Assuming treatment is in 8th column (index 7)
                var serviceTypeCell = row.cells[1]; // Assuming serviceType is in 2nd column (index 1)
                var statusCell = row.cells[5]; // Assuming EmergencyStatus is in 6th column (index 5)

                if (treatmentCell && treatmentCell.innerText.trim() !== '' &&
                    serviceTypeCell && serviceTypeCell.innerText.trim() !== '' &&
                    serviceTypeCell.innerText.trim() !== 'Select Service Type' &&
                    statusCell && statusCell.innerText.trim() === 'Completed') {
                    row.style.backgroundColor = '#d4edda'; // Light green for completed
                    row.style.cursor = 'not-allowed';
                } else {
                    row.style.cursor = 'pointer';
                    // Ensure incomplete emergencies don't have completed styling
                    row.style.backgroundColor = '';
                }

                // Add double-click event
                row.ondblclick = function () {
                    // Check if this row is completed (should not be clickable)
                    var currentTreatment = this.cells[7].innerText.trim();
                    var currentServiceType = this.cells[1].innerText.trim();
                    var currentStatus = this.cells[5].innerText.trim();

                    if (currentTreatment !== '' &&
                        currentServiceType !== '' &&
                        currentServiceType !== 'Select Service Type' &&
                        currentStatus === 'Completed') {
                        // Row is completed - show message and prevent action
                        alert('This emergency has already been completed and cannot be modified.');
                        return;
                    }

                    var serviceID = this.cells[0].innerText.trim();
                    __doPostBack('<%= GridView1.UniqueID %>', 'SelectRow$' + serviceID);
                };
            }
        }
    }

    // Enhanced function to also style status cells
    function styleGridView() {
        var gridView = document.getElementById('<%= GridView1.ClientID %>');
                if (gridView) {
                    var rows = gridView.getElementsByTagName('tr');
                    for (var i = 1; i < rows.length; i++) {
                        var row = rows[i];
                        var statusCell = row.cells[5]; // Status column

                        if (statusCell) {
                            var status = statusCell.innerText.trim();
                            // Add CSS classes based on status
                            if (status === 'Completed') {
                                statusCell.className = 'status-completed';
                            } else if (status === 'Pending') {
                                statusCell.className = 'status-pending';
                            } else if (status === 'Emergency') {
                                statusCell.className = 'status-emergency';
                            }
                        }
                    }
                }
            }

            // Combined function to run both handlers
            function initializeGridView() {
                attachDoubleClickHandler();
                styleGridView();
            }

            // Attach handlers when page loads and after every postback
            window.onload = initializeGridView;
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(initializeGridView);
        </script>
    </form>
    </body>
</html>
