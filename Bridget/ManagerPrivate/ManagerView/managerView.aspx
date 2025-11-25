<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="managerView.aspx.cs" Inherits="Bridget.ManagerView.managerView" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container my-4">
        <h2 class="text-center text-danger mb-4">Manager Dashboard - ER24</h2>

        <!-- Key Stats Cards -->
        <div class="row text-center mb-4">
            <div class="col-md-3">
                <div class="card bg-light border-danger shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title text-danger">Pending Emergencies</h5>
                        <asp:Label ID="lblPending" runat="server" CssClass="display-6 fw-bold">0</asp:Label>
                    </div>
                </div>
            </div>

            <div class="col-md-3">
                <div class="card bg-light border-success shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title text-success">Ambulances Available</h5>
                        <asp:Label ID="lblAvailableAmb" runat="server" CssClass="display-6 fw-bold">0</asp:Label>
                    </div>
                </div>
            </div>

            <div class="col-md-3">
                <div class="card bg-light border-warning shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title text-warning">Active Missions</h5>
                        <asp:Label ID="lblActiveMissions" runat="server" CssClass="display-6 fw-bold">0</asp:Label>
                    </div>
                </div>
            </div>

            <div class="col-md-3">
                <div class="card bg-light border-info shadow-sm">
                    <div class="card-body">
                        <h5 class="card-title text-info">Today's Completed</h5>
                        <asp:Label ID="lblCompletedToday" runat="server" CssClass="display-6 fw-bold">0</asp:Label>
                    </div>
                </div>
            </div>
        </div>

        <!-- Buttons for Primary Operations -->
        <div class="text-center mb-4">
            <asp:Button ID="btnEndShift" Text="Start/End Shift" CssClass="btn btn-danger mx-2" runat="server" OnClick="btnEndShift_Click" />
            <asp:Button ID="btnAssign" Text="Assign Paramedics" CssClass="btn btn-primary mx-2" runat="server" OnClick="btnAssign_Click" />
        </div>


       

        <!-- Hidden JSON payload (server will fill this) -->
        

        <!-- Quick Navigation -->
        <div class="mt-4 text-center">
            <a href="./ManageAmbulances.aspx" class="btn btn-outline-danger mx-2">Manage Ambulances</a>
            <a href="./ManageES.aspx" class="btn btn-outline-warning mx-2">Manage Emergencies</a>
            <a href="./ManageParamedics.aspx" class="btn btn-outline-info mx-2">Manage Paramedics</a>
            <a href="./ER24Dashboard.aspx" class="btn btn-outline-success mx-2">Manage Operations</a>
            <a href="./ManagePayment.aspx" class="btn btn-outline-warning mx-2">Manage Payments</a>
        </div>

    </div>

   <!-- Leaflet Map -->
<link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
<script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
<!-- Map Section for Active Ambulances -->
<h4 class="text-center text-primary mb-3">Ambulance Locations (On Duty)</h4>
<div id="map" style="height: 500px; width: 100%; margin: auto;"></div>

<asp:HiddenField ID="hdnActiveEmergencies" runat="server" />

<script type="text/javascript">
    document.addEventListener('DOMContentLoaded', function () {
        console.log('DOM loaded, initializing map...');
        initializeMap();
    });

    function initializeMap() {
        console.log('Starting map initialization...');

        // Get data from Hidden Field
        const hiddenField = document.getElementById('<%= hdnActiveEmergencies.ClientID %>');
        console.log('Hidden field found:', !!hiddenField);

        let activeEmergencies = [];

        if (hiddenField && hiddenField.value) {
            console.log('Hidden field value:', hiddenField.value);
            try {
                activeEmergencies = JSON.parse(hiddenField.value);
                console.log('Parsed emergencies:', activeEmergencies);
            } catch (e) {
                console.error('Failed to parse emergencies JSON:', e);
                initializeEmptyMap();
                return;
            }
        } else {
            console.warn('No emergency data found in hidden field');
            initializeEmptyMap();
            return;
        }

        // Initialize Leaflet map
        const map = L.map('map').setView([-29.6, 30.4], 11);
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; OpenStreetMap contributors'
        }).addTo(map);

        console.log('Map initialized, adding markers...');
        addEmergencyMarkers(activeEmergencies, map);
    }

    function initializeEmptyMap() {
        console.log('Initializing empty map...');
        const map = L.map('map').setView([-29.6, 30.4], 11);
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; OpenStreetMap contributors'
        }).addTo(map);

        L.marker([-29.6, 30.4]).addTo(map)
            .bindPopup('No active emergencies found')
            .openPopup();
    }

    async function addEmergencyMarkers(emergencies, map) {
        console.log('Adding markers for', emergencies.length, 'emergencies');

        const markers = [];
        let successfulMarkers = 0;

        for (const em of emergencies) {
            const address = em.location || '';
            const ambId = em.ambulanceID || 'Unassigned';
            const status = em.status || 'Unknown';
            const emergencyId = em.serviceID || 'N/A';
            const date = em.date || '';

            console.log('Processing emergency:', { emergencyId, address, ambId, status });

            if (!address) {
                console.warn('No address for emergency:', em);
                continue;
            }

            try {
                // Add delay to avoid rate limiting
                await new Promise(resolve => setTimeout(resolve, 300));

                console.log('Geocoding address:', address);
                const response = await fetch(
                    `https://nominatim.openstreetmap.org/search?format=json&q=${encodeURIComponent(address + ', Pietermaritzburg, South Africa')}&limit=1&countrycodes=za`
                );

                if (!response.ok) {
                    throw new Error(`HTTP ${response.status}`);
                }

                const results = await response.json();
                console.log('Geocoding results for', address, ':', results);

                if (results && results.length > 0) {
                    const lat = parseFloat(results[0].lat);
                    const lon = parseFloat(results[0].lon);

                    console.log('Coordinates found:', lat, lon);

                    // Create custom icon with ambulance indicator
                    const iconColor = getStatusColor(status);
                    const hasAmbulance = ambId && ambId !== 'Unassigned';

                    const customIcon = L.divIcon({
                        className: 'custom-marker',
                        html: `
                            <div style="position: relative;">
                                <div style="background-color: ${iconColor}; width: 25px; height: 25px; border-radius: 50%; border: 3px solid white; box-shadow: 0 2px 5px rgba(0,0,0,0.3);"></div>
                                ${hasAmbulance ?
                                `<div style="position: absolute; top: -5px; right: -5px; background: #007bff; color: white; border-radius: 50%; width: 16px; height: 16px; font-size: 10px; display: flex; align-items: center; justify-content: center; border: 2px solid white; font-weight: bold;">A</div>`
                                : ''}
                            </div>
                        `,
                        iconSize: [25, 25],
                        iconAnchor: [12, 12]
                    });

                    // Create marker
                    const marker = L.marker([lat, lon], { icon: customIcon }).addTo(map);

                    // Create detailed popup content
                    const popupContent = createPopupContent(emergencyId, ambId, status, address, date, iconColor);

                    marker.bindPopup(popupContent);
                    markers.push(marker);
                    successfulMarkers++;

                    console.log('Marker added successfully for:', address, 'Ambulance:', ambId);

                } else {
                    console.warn('No coordinates found for address:', address);
                    // Add fallback marker with approximate location
                    addFallbackMarker(emergencyId, ambId, status, address, date, map, markers);
                }
            } catch (error) {
                console.error(`Geocoding error for "${address}":`, error);
                // Add fallback marker even on error
                addFallbackMarker(emergencyId, ambId, status, address, date, map, markers);
            }
        }

        console.log('Markers added successfully:', successfulMarkers, 'out of', emergencies.length);

        // Fit map to show all markers if we have any
        if (markers.length > 0) {
            const group = new L.featureGroup(markers);
            map.fitBounds(group.getBounds().pad(0.1));
            console.log('Map fitted to markers');
        } else {
            console.log('No markers were added, showing default view');
            // Ensure we have at least one marker
            L.marker([-29.6, 30.4]).addTo(map)
                .bindPopup('No locations could be mapped')
                .openPopup();
        }
    }

    function createPopupContent(emergencyId, ambId, status, address, date, iconColor) {
        const hasAmbulance = ambId && ambId !== 'Unassigned';
        const ambulanceStatus = hasAmbulance ?
            `<span style="color: #007bff; font-weight: bold;">${ambId}</span>` :
            '<span style="color: #dc3545; font-weight: bold;">Awaiting Assignment</span>';

        const dateTime = date ? new Date(date).toLocaleString() : 'Not specified';

        return `
            <div class="emergency-popup">
                <h6>🚑 Emergency #${emergencyId}</h6>
                <div style="border-bottom: 1px solid #eee; margin-bottom: 10px; padding-bottom: 10px;">
                    <p><strong>📍 Location:</strong><br>${address}</p>
                    <p><strong>📅 Reported:</strong><br>${dateTime}</p>
                </div>
                <div style="border-bottom: 1px solid #eee; margin-bottom: 10px; padding-bottom: 10px;">
                    <p><strong>🚨 Status:</strong> <span style="color: ${iconColor}; font-weight: bold;">${status.toUpperCase()}</span></p>
                    <p><strong>🚑 Assigned Ambulance:</strong><br>${ambulanceStatus}</p>
                </div>
                ${hasAmbulance ?
                `<div style="background: #e7f3ff; padding: 8px; border-radius: 5px; border-left: 4px solid #007bff;">
                        <small><strong>✅ Ambulance ${ambId}</strong> is assigned to this emergency</small>
                    </div>` :
                `<div style="background: #ffe7e7; padding: 8px; border-radius: 5px; border-left: 4px solid #dc3545;">
                        <small><strong>⚠️ No ambulance assigned yet</strong> - dispatch required</small>
                    </div>`
            }
            </div>
        `;
    }

    function addFallbackMarker(emergencyId, ambId, status, address, date, map, markers) {
        // Use approximate Pietermaritzburg coordinates as fallback
        const fallbackCoords = [-29.6 + (Math.random() - 0.5) * 0.1, 30.4 + (Math.random() - 0.5) * 0.1];

        const iconColor = getStatusColor(status);
        const hasAmbulance = ambId && ambId !== 'Unassigned';

        const customIcon = L.divIcon({
            className: 'custom-marker',
            html: `
                <div style="position: relative;">
                    <div style="background-color: ${iconColor}; width: 25px; height: 25px; border-radius: 50%; border: 3px solid white; box-shadow: 0 2px 5px rgba(0,0,0,0.3);"></div>
                    ${hasAmbulance ?
                    `<div style="position: absolute; top: -5px; right: -5px; background: #007bff; color: white; border-radius: 50%; width: 16px; height: 16px; font-size: 10px; display: flex; align-items: center; justify-content: center; border: 2px solid white; font-weight: bold;">A</div>`
                    : ''}
                </div>
            `,
            iconSize: [25, 25],
            iconAnchor: [12, 12]
        });

        const marker = L.marker(fallbackCoords, { icon: customIcon }).addTo(map);

        const popupContent = createPopupContent(emergencyId, ambId, status, address, date, iconColor);

        marker.bindPopup(popupContent);
        markers.push(marker);
        console.log('Fallback marker added for:', address, 'Ambulance:', ambId);
    }

    function getStatusColor(status) {
        const statusColors = {
            'pending': '#dc3545',        // Red

            'Completed': '#198754'       // Green
        };
        return statusColors[status.toLowerCase()] || '#6c757d'; // Gray for unknown
    }
</script>

<style>
    .custom-marker {
        background: transparent !important;
        border: none !important;
    }
    .emergency-popup {
        min-width: 300px;
        max-width: 350px;
    }
    .emergency-popup h6 {
        color: #dc3545;
        margin-bottom: 10px;
        border-bottom: 2px solid #dc3545;
        padding-bottom: 8px;
        font-size: 16px;
    }
    .emergency-popup p {
        margin-bottom: 8px;
        line-height: 1.4;
    }
    .emergency-popup strong {
        color: #333;
    }
</style>


</asp:Content>
