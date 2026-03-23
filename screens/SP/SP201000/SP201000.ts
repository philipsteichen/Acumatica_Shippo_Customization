import { createCollection, PXScreen, graphInfo } from "client-controls";
import { SPCarrierMapping } from "./views";

@graphInfo({ graphType: "ShippoAcumatica.ShippoCarrierMappingMaint", primaryView: "Mappings" })
export class XP201000 extends PXScreen {

	Mappings = createCollection(SPCarrierMapping);
}
