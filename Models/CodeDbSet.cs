using Microsoft.EntityFrameworkCore;
using KnittingsProduction.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.Models
{
    public class CodeDbSet : DbContext
    {
        public CodeDbSet(DbContextOptions<CodeDbSet> options)
           : base(options)
        {
        }
        //public Microsoft.EntityFrameworkCore.DbSet<TaskType> TaskType { get; set; }
        //   public DbSet<DailyActivity> DailyActivity { get; set; }
        public DbSet<UserInfo> UserInfo { get; set; }
        public DbSet<Years> Years { get; set; }
        public DbSet<Months> Months { get; set; }
        public DbSet<Gauge> Gauges { get; set; }
        public DbSet<GaugeGroup> gaugeGroups { get; set; }
        public DbSet<Factory> Factories { get; set; }
        public DbSet<MachineBrand> MachineBrands { get; set; }
        public DbSet<MachineQuantity> MachineQuantities { get; set; }
        public DbSet<Buyer> Buyers { get; set; }
        public DbSet<Marchant> Marchants { get; set; }
        public DbSet<LogTable> LogTables { get; set; }
        public DbSet<KnittProduction> KnittProductions { get; set; }
        public DbSet<ProductionSizeSet> ProductionSizeSets { get; set; }
        public DbSet<PlanningSlotDetails> PlanningSlotDetails { get; set; }
        public DbSet<SendToLinkMaster> SendToLinkMasters { get; set; }
        public DbSet<SendToLinkDetails> SendToLinkDetailss { get; set; }
        public DbSet<YarnLot> YarnLots { get; set; }
        public DbSet<StyleOperationPart> StyleOperationParts { get; set; }
        public DbSet<LinkingOperationBulletin> LinkingOperationBulletins { get; set; }
    }
}
