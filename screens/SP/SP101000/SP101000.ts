import { createSingle, PXScreen, graphInfo } from "client-controls";
import { SPSetup } from "./views";

@graphInfo({ graphType: "ShippoAcumatica.ShippoSetupMaint", primaryView: "Setup" })
export class SP101000 extends PXScreen {

	Setup = createSingle(SPSetup);
	BaseInfo = this.Setup;
}
