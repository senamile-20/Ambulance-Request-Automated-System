<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Map.aspx.cs" Inherits="Bridget.Account.Map" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div style="display: flex; flex-wrap: wrap; gap: 20px; padding: 20px;">
        <!-- Red panel form -->
        <div class="container" style="width: 400px; background-color: #cc0000; padding: 20px; border-radius: 8px; color: white;">
            <h2>Your Emergency Details</h2>
            <asp:Label ID="lblPatientLocationHidden" runat="server" Visible="false" />

            <div class="form-group">
                <label>Emergency ID:</label>
                <asp:Label ID="lblEmergencyID" runat="server" CssClass="form-label" />
            </div>

            <div class="form-group">
                <label>Paramedic Name:</label>
                <asp:Label ID="lblParamedicName" runat="server" CssClass="form-label" />
            </div>

            <div class="form-group">
                <label>Ambulance ID:</label>
                <asp:Label ID="lblAmbulanceID" runat="server" CssClass="form-label" />
            </div>

            <div class="form-group">
                <label>Estimated Arrival Time:</label>
                <asp:Label ID="lblETA" runat="server" CssClass="form-label" />
            </div>

        </div>

        <!-- Map Panel -->
        <div style="flex: 1; min-width: 400px;">
            <h2>Location Map</h2>
            <div id="map" style="height: 500px; width: 100%; border: 2px solid #cc0000; border-radius: 8px;"></div>
        </div>
    </div>

    <!-- Emergency Service Records -->
    <div style="margin-top: 30px;">
        <h2>Emergency Service Records</h2>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-striped">
            <Columns>
                <asp:BoundField DataField="serviceID" HeaderText="Service ID" />
                <asp:BoundField DataField="serviceType" HeaderText="Service Type" />
                <asp:BoundField DataField="emergencyType" HeaderText="Emergency Type" />
                <asp:BoundField DataField="ambulanceID" HeaderText="Ambulance ID" />
                <asp:BoundField DataField="date" HeaderText="Date" DataFormatString="{0:yyyy/MM/dd}" />
                <asp:BoundField DataField="EmergencyStatus" HeaderText="Emergency Status" />
                <asp:BoundField DataField="paramedicID" HeaderText="Paramedic ID" />
                <asp:BoundField DataField="treatment" HeaderText="Treatment" />
            </Columns>
        </asp:GridView>
    </div>

    <!-- Leaflet CSS -->
    <link rel="stylesheet" href="https://unpkg.com/leaflet/dist/leaflet.css" />
    <link rel="stylesheet" href="https://unpkg.com/leaflet-routing-machine/dist/leaflet-routing-machine.css" />

    <style>
        /* Hide Leaflet Routing Machine directions panel */
        .leaflet-routing-container {
            display: none !important;
        }
    </style>

    <!-- Leaflet JS -->
    <link rel="stylesheet" href="https://unpkg.com/leaflet/dist/leaflet.css" />
    <script src="https://unpkg.com/leaflet/dist/leaflet.js"></script>
    <script src="https://unpkg.com/leaflet-routing-machine/dist/leaflet-routing-machine.js"></script>

    <script>
        var map = L.map('map').setView([-29.6000, 30.3800], 12);

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19
        }).addTo(map);

        // Example ER24 HQ and patient marker
        var er24Lat = -29.60997, er24Lng = 30.38783;
        // Patient address from ASP.NET Label (hidden field)
       var patientAddress = '<%= lblPatientLocationHidden.Text %>'; // We'll set this from code-behind

       //var patientAddress = "426 Sinkwazi Road, iMbali";

       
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
                    if(data && data.length > 0) {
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
                
            }).addTo(map);

            control.on('routesfound', function (e) {
                var route = e.routes[0];
                var coords = route.coordinates;

                var marker = L.marker([er24Lat, er24Lng], { icon: ambulanceIcon }).addTo(map);
                var index = 0;

                function moveMarker() {
                    marker.setLatLng(coords[index]);
                    index++;
                    if (index < coords.length) {
                        setTimeout(moveMarker, 800); // Adjust speed here
                    }
                }
                moveMarker();
            });
        });
    </script>
</asp:Content>
