import { PXFieldState, PXView, PXFieldOptions, gridConfig, GridPreset } from "client-controls";
import { SOShipment } from "src/screens/SO/SO302000/SO302000";

export interface ShippoAcumatica_SOShipment extends SOShipment {}

export class ShippoAcumatica_SOShipment {
    UsrSPShippoShipmentID: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPShippoTransactionID: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPCarrier: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPService: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPTrackingNumber: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPShippingCost: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPLabelURL: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPLabelCreateDate: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPTrackingStatus: PXFieldState<PXFieldOptions.Disabled>;
}

@gridConfig({
    preset: GridPreset.Details,
    allowInsert: false,
    allowDelete: false
})
export class Rates extends PXView {
    Selected: PXFieldState<PXFieldOptions.CommitChanges>;
    Carrier: PXFieldState;
    ServiceName: PXFieldState;
    Amount: PXFieldState;
    Currency: PXFieldState;
    TransitDays: PXFieldState;
}
