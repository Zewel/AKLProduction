
using System;
using KnittingsProduction.Models;
using KnittingsProduction.Substructure.Repository;

namespace KnittingsProduction.Substructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private CodeDbSet context { get; set; }
        public UnitOfWork(CodeDbSet context)
        {
            this.context = context;
        }
       
        private IRepository<Years> tblYearsRepository;
        public IRepository<Years> TblYearsRepository
        {
            get
            {
                if (this.tblYearsRepository == null)
                    this.tblYearsRepository = new GenericRepository<Years>(context);
                return tblYearsRepository;
            }
        }
        private IRepository<Months> tblMonthsRepository;
        public IRepository<Months> TblMonthsRepository
        {
            get
            {
                if (this.tblMonthsRepository == null)
                    this.tblMonthsRepository = new GenericRepository<Months>(context);
                return tblMonthsRepository;
            }
        } 
        
        private IRepository<LogTable> tblLogTableRepository;
        public IRepository<LogTable> TblLogTableRepository
        {
            get
            {
                if (this.tblLogTableRepository == null)
                    this.tblLogTableRepository = new GenericRepository<LogTable>(context);
                return tblLogTableRepository;
            }
        }
        private IRepository<Factory> tblFactoryRepository;
        public IRepository<Factory> TblFactoryRepository
        {
            get
            {
                if (this.tblFactoryRepository == null)
                    this.tblFactoryRepository = new GenericRepository<Factory>(context);
                return tblFactoryRepository;
            }
        }
        private IRepository<UserInfo> tblUserInfoRepository;
        public IRepository<UserInfo> TblUserInfoRepository
        {
            get
            {
                if (this.tblUserInfoRepository == null)
                    this.tblUserInfoRepository = new GenericRepository<UserInfo>(context);
                return tblUserInfoRepository;
            }
        }
        private IRepository<KnittProduction> tblKnittProductionRepository;
        public IRepository<KnittProduction> TblKnittProductionRepository
        {
            get
            {
                if (this.tblKnittProductionRepository == null)
                    this.tblKnittProductionRepository = new GenericRepository<KnittProduction>(context);
                return tblKnittProductionRepository;
            }
        }
        private IRepository<ProductionSizeSet> tblProductionSizeSet;
        public IRepository<ProductionSizeSet> TblProductionSizeSet
        {
            get
            {
                if (this.tblProductionSizeSet == null)
                    this.tblProductionSizeSet = new GenericRepository<ProductionSizeSet>(context);
                return tblProductionSizeSet;
            }
        }
        private IRepository<PlanningSlotDetails> tblPlanningSlotDetails;
        public IRepository<PlanningSlotDetails> TblPlanningSlotDetails
        {
            get
            {
                if (this.tblPlanningSlotDetails == null)
                    this.tblPlanningSlotDetails = new GenericRepository<PlanningSlotDetails>(context);
                return tblPlanningSlotDetails;
            }
        }
        private IRepository<SendToLinkMaster> tblSendToLinkMasterRepository;
        public IRepository<SendToLinkMaster> TblSendToLinkMasterRepository
        {
            get
            {
                if (this.tblSendToLinkMasterRepository == null)
                    this.tblSendToLinkMasterRepository = new GenericRepository<SendToLinkMaster>(context);
                return tblSendToLinkMasterRepository;
            }
        }
        private IRepository<SendToLinkDetails> tblSendToLinkDetailsRepository;
        public IRepository<SendToLinkDetails> TblSendToLinkDetailsRepository
        {
            get
            {
                if (this.tblSendToLinkDetailsRepository == null)
                    this.tblSendToLinkDetailsRepository = new GenericRepository<SendToLinkDetails>(context);
                return tblSendToLinkDetailsRepository;
            }
        }
        private IRepository<YarnLot> tblYarnLotRepository;
        public IRepository<YarnLot> TblYarnLotRepository
        {
            get
            {
                if (this.tblYarnLotRepository == null)
                    this.tblYarnLotRepository = new GenericRepository<YarnLot>(context);
                return tblYarnLotRepository;
            }
        }
        private IRepository<StyleOperationPart> tblStyleOperationPartRepository;
        public IRepository<StyleOperationPart> TblStyleOperationPartRepository
        {
            get
            {
                if (this.tblStyleOperationPartRepository == null)
                    this.tblStyleOperationPartRepository = new GenericRepository<StyleOperationPart>(context);
                return tblStyleOperationPartRepository;
            }
        }
        private IRepository<LinkingOperationBulletin> tblLinkingOperationBulletinRepository;
        public IRepository<LinkingOperationBulletin> TblLinkingOperationBulletinRepository
        {
            get
            {
                if (this.tblLinkingOperationBulletinRepository == null)
                    this.tblLinkingOperationBulletinRepository = new GenericRepository<LinkingOperationBulletin>(context);
                return tblLinkingOperationBulletinRepository;
            }
        }
        private bool disposed = false;
        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
