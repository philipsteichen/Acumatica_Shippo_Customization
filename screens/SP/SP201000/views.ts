import { PXView, PXFieldState, gridConfig, columnConfig, PXFieldOptions, TextAlign, GridPreset } from "client-controls";

@gridConfig({
	preset: GridPreset.Details,
	mergeToolbarWith: "ScreenToolbar"
})
export class SPCarrierMapping extends PXView {

	@columnConfig({ textAlign: TextAlign.Right, width: 70 })
	LineNbr: PXFieldState;

	@columnConfig({ width: 180 })
	ShipVia: PXFieldState<PXFieldOptions.CommitChanges>;

	@columnConfig({ width: 220 })
	ShippoCarrierAccount: PXFieldState;

	@columnConfig({ width: 220 })
	ShippoServiceToken: PXFieldState;

	@columnConfig({ width: 80, textAlign: TextAlign.Center })
	Active: PXFieldState;
}
