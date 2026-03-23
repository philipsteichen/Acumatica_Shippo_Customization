using System;
using PX.Data;
using PX.Data.BQL.Fluent;

namespace ShippoAcumatica
{
    public class ShippoLogInq : PXGraph<ShippoLogInq>
    {
        public PXCancel<SPLog> Cancel;

        public SelectFrom<SPLog>
            .OrderBy<SPLog.logID.Desc>
            .View Logs;

        public PXFilter<SPLogFilter> LogFilter;

        public PXAction<SPLog> ClearLog;

        [PXButton(CommitChanges = true)]
        [PXUIField(DisplayName = "Clear Log")]
        protected virtual void clearLog()
        {
            SPLogFilter filter = LogFilter.Current;
            if (filter?.FromDate == null) return;

            PXDatabase.Delete<SPLog>(
                new PXDataFieldRestrict<SPLog.createdDateTime>(
                    PXDbType.DateTime, 8, filter.FromDate, PXComp.LE));

            Logs.Cache.Clear();
            Logs.View.RequestRefresh();
        }
    }
}
