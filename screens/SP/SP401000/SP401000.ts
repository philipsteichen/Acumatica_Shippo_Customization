import { createCollection, createSingle, PXScreen, graphInfo, viewInfo } from "client-controls";
import { SPLog, SPLogFilter } from "./views";

@graphInfo({ graphType: "ShippoAcumatica.ShippoLogInq", primaryView: "Logs" })
export class XP401000 extends PXScreen {

	Logs = createCollection(SPLog);

	@viewInfo({ containerName: "Clear Log" })
	LogFilter = createSingle(SPLogFilter);
}
