# Acumatica Shippo Customization

A customization package for **Acumatica ERP (25.200)** that integrates with the [GoShippo](https://goshippo.com) shipping API, providing rate shopping, label purchasing, tracking, and void functionality directly within the Acumatica Shipments screen.

## Features

- **Rate Shopping** — Fetch and compare real-time shipping rates from multiple carriers via Shippo
- **Label Purchasing** — Buy shipping labels directly from the Shipments screen
- **Label Printing** — Print purchased labels as PDF or other configured formats
- **Tracking** — Refresh and display tracking status on shipments
- **Void Labels** — Void/refund previously purchased labels
- **Carrier Mapping** — Map Shippo carriers to Acumatica Ship Via codes
- **API Logging** — Full request/response logging for debugging

## Screens

| Screen ID | Name | Purpose |
|-----------|------|---------|
| SP101000 | Shippo Setup | API token, units, label format, address validation settings |
| SP201000 | Carrier Mapping | Map Shippo carriers to Acumatica Ship Via codes |
| SP401000 | API Log | View Shippo API request/response history |
| SO302000 | Shipments (ext) | Adds a "Shippo" tab with rate/label/tracking actions |

## Project Structure

```
DAC/                  # Data Access Classes
  SOShipmentExt.cs      # SOShipment extension (UsrSP* fields)
  SPSetup.cs            # Setup/preferences DAC
  SPCarrierMapping.cs   # Carrier mapping DAC
  SPLog.cs              # API log DAC
  SPShipmentLabel.cs    # Shipment label DAC
  SPShipmentRate.cs     # Shipment rate DAC
  ShippoRate.cs         # Virtual DAC for rate selection grid

Graph/                # Business Logic (Graphs)
  SOShipmentEntry_ShippoExt.cs   # Main graph extension (GetRates, BuyLabel, etc.)
  ShippoSetupMaint.cs            # Setup maintenance
  ShippoCarrierMappingMaint.cs   # Carrier mapping maintenance
  ShippoLogInq.cs                # Log inquiry
  ShippoLabelMaint.cs            # Label maintenance
  ShippoRateSelectMaint.cs       # Rate selection

Helper/               # Utilities
  ShippoApiClient.cs     # REST client for Shippo API
  ShippoApiModels.cs     # JSON deserialization models
  ShippoLogHelper.cs     # Static logging helper

Pages/                # ASPX page definitions
screens/              # Screen configurations
project.xml           # Acumatica customization package definition
```

## Installation

1. Import the customization package zip into your Acumatica instance
2. Publish the customization
3. Navigate to **Shippo Setup (SP101000)** and enter your Shippo API token
4. Configure carrier mappings in **Carrier Mapping (SP201000)**

## Requirements

- Acumatica ERP 25.200+
- GoShippo account with API access

## License

MIT
