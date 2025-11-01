
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KnittingsProduction.Models;
using KnittingsProduction.Substructure.Repository;

namespace KnittingsProduction.Substructure.UnitOfWork
{
    public interface IUnitOfWork
    {
        IRepository<Years> TblYearsRepository { get; }
        IRepository<Months> TblMonthsRepository { get; }
        IRepository<LogTable> TblLogTableRepository { get; }
        IRepository<Factory> TblFactoryRepository { get; }
        IRepository<UserInfo> TblUserInfoRepository { get; }
        IRepository<KnittProduction> TblKnittProductionRepository { get; }
        IRepository<ProductionSizeSet> TblProductionSizeSet { get; }
        IRepository<PlanningSlotDetails> TblPlanningSlotDetails { get; }
        IRepository<SendToLinkMaster> TblSendToLinkMasterRepository { get; }
        IRepository<SendToLinkDetails> TblSendToLinkDetailsRepository { get; }
        IRepository<YarnLot> TblYarnLotRepository { get; }
        IRepository<StyleOperationPart> TblStyleOperationPartRepository { get; }
        IRepository<LinkingOperationBulletin> TblLinkingOperationBulletinRepository { get; }
    }
}
