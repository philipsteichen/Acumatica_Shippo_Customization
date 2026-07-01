import { PXFieldState, PXView, PXFieldOptions, gridConfig, GridPreset } from "client-controls";
import { SOShipment } from "src/screens/SO/SO302000/SO302000";

export interface ShippoAcumatica_SOShipment extends SOShipment {}

export class ShippoAcumatica_SOShipment {
    UsrSPInsuranceEnabled: PXFieldState<PXFieldOptions.CommitChanges>;
    UsrSPReturnLabelEnabled: PXFieldState<PXFieldOptions.CommitChanges>;
    UsrSPInsuranceAmount: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPInsuranceContent: PXFieldState;
    UsrSPShippoShipmentID: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPShippoTransactionID: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPCarrier: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPService: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPTrackingNumber: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPShippingCost: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPLabelURL: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPLabelCreateDate: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPTrackingStatus: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPReturnShippoShipmentID: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPReturnShippoTransactionID: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPReturnTrackingNumber: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPReturnShippingCost: PXFieldState<PXFieldOptions.Disabled>;
    UsrSPReturnLabelURL: PXFieldState<PXFieldOptions.Disabled>;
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
