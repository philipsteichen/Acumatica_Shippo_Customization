import { PXView, PXFieldState, gridConfig, columnConfig, PXFieldOptions, TextAlign, GridPreset, GridFastFilterVisibility } from "client-controls";

@gridConfig({
	allowDelete: false,
	allowInsert: false,
	showFastFilter: GridFastFilterVisibility.False,
	mergeToolbarWith: "ScreenToolbar",
	preset: GridPreset.Inquiry
})
export class SPLog extends PXView {

	@columnConfig({ textAlign: TextAlign.Right, width: 70 })
	LogID: PXFieldState;

	@columnConfig({ width: 140 })
	CreatedDateTime: PXFieldState;

	@columnConfig({ width: 140 })
	ActionName: PXFieldState;

	@columnConfig({ width: 120 })
	ShipmentNbr: PXFieldState;

	@columnConfig({ width: 280 })
	RequestURL: PXFieldState;

	@columnConfig({ textAlign: TextAlign.Right, width: 80 })
	ResponseCode: PXFieldState;

	@columnConfig({ width: 280 })
	ErrorMessage: PXFieldState;
}

export class SPLogFilter extends PXView {

	FromDate: PXFieldState<PXFieldOptions.CommitChanges>;
}
