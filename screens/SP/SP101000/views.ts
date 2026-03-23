import { PXView, PXFieldState, fieldConfig, PXFieldOptions } from "client-controls";

export class SPSetup extends PXView {

	@fieldConfig({ controlType: "qp-text-editor", controlConfig: { type: 2 } })
	ApiToken: PXFieldState<PXFieldOptions.CommitChanges>;

	TestMode: PXFieldState<PXFieldOptions.CommitChanges>;
	DefaultCarrierAccount: PXFieldState<PXFieldOptions.CommitChanges>;
	DefaultParcelTemplate: PXFieldState<PXFieldOptions.CommitChanges>;
	WeightUnit: PXFieldState<PXFieldOptions.CommitChanges>;
	DimensionUnit: PXFieldState<PXFieldOptions.CommitChanges>;
	LabelFormat: PXFieldState<PXFieldOptions.CommitChanges>;
	AddressValidation: PXFieldState<PXFieldOptions.CommitChanges>;
	WebhookURL: PXFieldState<PXFieldOptions.CommitChanges>;
}
