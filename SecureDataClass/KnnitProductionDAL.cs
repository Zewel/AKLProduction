using KnittingsProduction.Models;
using KnittingsProduction.Models.ViewModel;
using SweaterDataAccessClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace KnittingsProduction.SecureDataClass
{
    public class KnnitProductionDAL: DataAccessLayer
    {
        public dynamic GetAllKnnitOperator(int companyId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));

                DataTable dt = GetDataTable("GetAllOperator_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetMachineList(int companyId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));

                DataTable dt = GetDataTable("MachineList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetSizeList()
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
               
                DataTable dt = GetDataTable("KnnitingsSize_sp",  true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        
        public dynamic GetAllKnnitStyle(int companyId, DateTime productionDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@CompanyId", companyId));
                aParameters.Add(new SqlParameter("@RequisitionDate", productionDate));

                DataTable dt = GetDataTable("StylelistForKnitPro_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        } 
        public dynamic GetAllKnnitPo(int styleId, int FactoryId )
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleCode", styleId));
                aParameters.Add(new SqlParameter("@factoryId", FactoryId));

                DataTable dt = GetDataTable("GetProPoByStyle_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        } 
        public dynamic GetAllStyleLot(int styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleCode", styleId));

                DataTable dt = GetDataTable("GetStyleLot_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        } 
        public dynamic GetAllKnnitPoFSizeSet(int styleId,int factoryId, int yearId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleCode", styleId));
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@YearId", yearId));

                DataTable dt = GetDataTable("GetProPoByStyleFSizeSet_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        
        public dynamic GetAllProductionList(int companyId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));

                DataTable dt = GetDataTable("KnittProductionList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        
        public dynamic GetAllIssueList(int companyId, int pocode=0, int knittPart=0, int sizeId=0)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));
                aParameters.Add(new SqlParameter("@poCode", pocode));
                aParameters.Add(new SqlParameter("@knittPart", knittPart));
                aParameters.Add(new SqlParameter("@sizeId", sizeId));

                DataTable dt = GetDataTable("YarnIssueList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic SearchAllProductionList(SearchKnittProduction entity)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", entity.CompanyId));
                aParameters.Add(new SqlParameter("@OperatorId", entity.OperatorId));
                aParameters.Add(new SqlParameter("@styleId", entity.StyleId));
                aParameters.Add(new SqlParameter("@poId", entity.PoId));
                aParameters.Add(new SqlParameter("@receivedFromDate", entity.IssueDate));
                aParameters.Add(new SqlParameter("@receivedToDate", entity.ReceivedDate));
                aParameters.Add(new SqlParameter("@IssueNoReceive", entity.IssueNotRec));

                DataTable dt = GetDataTable("SearchKnittProductionList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetAllSizeSetList(int companyId,int? poDetailsId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", companyId));
                aParameters.Add(new SqlParameter("@PlanningDetailsId", poDetailsId));

                DataTable dt = GetDataTable("ProductionSizeSetList", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetPoWiseSizeSetList(int poCode, int factoryId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@PoCode", poCode));
                aParameters.Add(new SqlParameter("@factoryId", factoryId));

                DataTable dt = GetDataTable("GetAllSizeList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        } 
        public dynamic GetPoWiseSizeSetQty(int planningSlotDetailsId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@planningSlotDetailsId", planningSlotDetailsId));

                DataTable dt = GetDataTable("SizeWiseTotalQty_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetPoWiseRemSizeSetQty(int slotDetailsId, int sizeId, int knittPart=0)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@slotDetailsId", slotDetailsId));
                aParameters.Add(new SqlParameter("@sizeId", sizeId));
                aParameters.Add(new SqlParameter("@OperationId", knittPart));
                DataTable dt = GetDataTable("SizeWiseRemQty_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetIssueData(string tcCode)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@TCCode", tcCode));
                DataTable dt = GetDataTable("GetIssueDataByTCCode_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetSendToLinkData(string tcCode)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@TCCode", tcCode));
                DataTable dt = GetDataTable("SendToLinkingByTCCode_sp", aParameters, true);
                
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetQumilativeKnittList(int styleId, int poId= 0)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@styleId", styleId));
                aParameters.Add(new SqlParameter("@poId", poId));
                DataTable dt = GetDataTable("StyleWiseQumilativeProduction", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic PlanWiseProductionEfficiency(int factory, DateTime productionDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factory));
                aParameters.Add(new SqlParameter("@ProductiondDate", productionDate));
                DataTable dt = GetDataTable("DayWiseProductionEffi_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic SizeWiseProduction(int factory, int planSlotDetailsId, int knttPart)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factory));
                aParameters.Add(new SqlParameter("@PlanningSlotDetailsId", planSlotDetailsId));
                aParameters.Add(new SqlParameter("@knttPartId", knttPart));
                DataTable dt = GetDataTable("SizeWiseTotalPoProduction", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic LotWiseProduction(int factory, int planSlotDetailsId, int knttPart, int lotId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factory));
                aParameters.Add(new SqlParameter("@PlanningSlotDetailsId", planSlotDetailsId));
                aParameters.Add(new SqlParameter("@knttPartId", knttPart));
                aParameters.Add(new SqlParameter("@lotId", lotId));
                DataTable dt = GetDataTable("LotWisePoProduction", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }


        public dynamic GetAllStylePo(int styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleCode", styleId));

                DataTable dt = GetDataTable("GetProPoByStyle_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }



        public dynamic GetAllProductionDateWise( int factoryId, DateTime productionDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@ProductionDate", productionDate));

                DataTable dt = GetDataTable("DailyProductionReprot_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }



        public dynamic GetAllStyleProductionDateWise(int factoryId, DateTime productionDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@ProductionDate", productionDate));

                DataTable dt = GetDataTable("DailyStyleWiseProductionReprot_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }



        public dynamic GetAWWLProductionDateWiseDummy(DateTime productionDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@ProductionDate", productionDate));

                DataTable dt = GetDataTable("ProductionAWWLDummy_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetAWWLProductionLinkingDateWiseDummy(DateTime productionDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@ProductionDate", productionDate));

                DataTable dt = GetDataTable("ProductionLinkingAWWLDummy_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic SlotList(int yearId, int factoryId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@YearId", yearId));
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                DataSet dt = GetDataSet("PlanningSlotListFProductionNew_sp", aParameters, true);
                DataTable factoryList = dt.Tables[0];
                DataTable aTable = dt.Tables[1];
                List<FactoryListView> factoryListViews = DataTableToList.ToListof<FactoryListView>(factoryList);
                PlaneSlotView aVeiw = new PlaneSlotView();
                IEnumerable<PlaneSlotView> aPlaneSlotList = DataTableToList.ToListof<PlaneSlotView>(aTable);
                var result = aPlaneSlotList.Select(i => new { i.PlaneSlotMasterId }).Distinct().ToList();
                List<PlanningSlotMasterView> distPlaneSlotMasterView = new List<PlanningSlotMasterView>();
                List<PlanningSlotDetailsView> planningSlotDetailsViews = new List<PlanningSlotDetailsView>();
                foreach (var data in aPlaneSlotList)
                {
                    PlanningSlotDetailsView planningSlotDetail = new PlanningSlotDetailsView();
                    if (data.PlanningSlotDetailsId > 0)
                    {
                        planningSlotDetail.PlanningSlotDetailsId = data.PlanningSlotDetailsId;
                        planningSlotDetail.PlaneMasterId = data.PlaneMasterId;
                        planningSlotDetail.POCod = data.POCod;
                        planningSlotDetail.PONo = data.PONo;
                        planningSlotDetail.PoQty = data.PoQty;
                        planningSlotDetail.stylecode = data.stylecode;
                        planningSlotDetail.StyleNumber = data.StyleNumber;
                        planningSlotDetail.SmvKn = data.SmvKn;
                        planningSlotDetail.RequiredMachine = data.RequiredMachine;
                        planningSlotDetail.Remarks = data.Remarks;
                        planningSlotDetail.TrialDate = data.TrialDate;
                        planningSlotDetail.DeliveryDate = data.ExftyNew;
                        planningSlotDetail.CriticalTyp = data.CriticalTyp;
                        planningSlotDetail.DaybeforeKnitt = data.DaybeforeKnitt;
                        planningSlotDetail.KnittQty = data.KnittQty;
                        planningSlotDetailsViews.Add(planningSlotDetail);
                    }
                }

                foreach (var item in result)
                {
                    PlanningSlotMasterView planningSlotMasterView = new PlanningSlotMasterView();
                    var re = aPlaneSlotList.Where(i => i.PlaneSlotMasterId == item.PlaneSlotMasterId).Select(i => i).FirstOrDefault();
                    planningSlotMasterView.PlaneSlotMasterId = re.PlaneSlotMasterId;
                    planningSlotMasterView.YearId = re.YearId;
                    planningSlotMasterView.YearName = re.YearName;
                    planningSlotMasterView.FactoryId = re.FactoryId;
                    planningSlotMasterView.ShortForm = re.ShortForm;
                    planningSlotMasterView.BrandId = re.BrandId;
                    planningSlotMasterView.McnType = re.McnType;
                    planningSlotMasterView.GaugeId = re.GaugeId;
                    planningSlotMasterView.GaugeDesc = re.GaugeDesc;
                    planningSlotMasterView.LeadTime = re.LeadTime;
                    planningSlotMasterView.NoOfMachine = re.NoOfMachine;
                    planningSlotMasterView.StartDate = re.StartDate;
                    planningSlotMasterView.EndDate = re.EndDate;
                    planningSlotMasterView.StageName = re.StageName;
                    planningSlotMasterView.SlotDetailsViews = planningSlotDetailsViews.Where(i => i.PlaneMasterId == item.PlaneSlotMasterId).ToList();
                    distPlaneSlotMasterView.Add(planningSlotMasterView);
                }

                var tuple = new Tuple<List<FactoryListView>, List<PlanningSlotMasterView>>(factoryListViews, distPlaneSlotMasterView);
                return tuple;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic GetStyleYarnLotList(int? styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@styleId", @styleId));

                DataTable dt = GetDataTable("StyleYarnLotList", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic GetLotWiseSummary(int factoryId, string styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@StyleNo", styleId));

                DataTable dt = GetDataTable("LotWiseProSummary_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        } public dynamic GetSizeWiseSummary(int factoryId, string styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@StyleNo", styleId));

                DataTable dt = GetDataTable("SizeWiseStyleProSummary_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic GetStyleOperationList(int? styleId, int? FactoryId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@styleId", styleId));
                aParameters.Add(new SqlParameter("@FacoryId", FactoryId));

                DataTable dt = GetDataTable("GetAllStyleKnittOperation_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic GetAllOFKn(int planSlotDId, int factoryId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@planningSlotDId", planSlotDId));
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));

                DataTable dt = GetDataTable("GetKnttOpPartFIssue_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
       
        public dynamic GetStyleOFKnCount(int planSlotDId, int factoryId, int knOpId )
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@planningSlotDId", planSlotDId));
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@knOpId", knOpId));

                DataTable dt = GetDataTable("GetKnttOpPartFIssueCount_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic GetAllProductionDateWiseWithOldPo(int factoryId, DateTime productionDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@ProductionDate", productionDate));

                DataTable dt = GetDataTable("DailyProductionReprotWithSummary_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        
        public dynamic MonthWiseProductionReprot(int factoryId, DateTime productionFromDate, DateTime productionEndDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@factoryId", factoryId));
                aParameters.Add(new SqlParameter("@FromDate", productionFromDate));
                aParameters.Add(new SqlParameter("@ToDate", productionEndDate));

                DataTable dt = GetDataTable("MonthWiseProductionSummary_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic PoWiseRunningMachine(int planningSlotDId,int companyId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@planningslotDId", planningSlotDId));
                aParameters.Add(new SqlParameter("@companyId", companyId));


                DataTable dt = GetDataTable("RunningMachineByPo_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        public dynamic DailyLinkingEfficiency( DateTime productionDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@ProductionDate", productionDate));
                DataTable dt = GetDataTable("DailyLinkingEff_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic AddOperator(int factoryId, string OpId, string OpName)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@FactoryId", factoryId));
                aParameters.Add(new SqlParameter("@OpId", OpId));
                aParameters.Add(new SqlParameter("@OpName", OpName));
                var dt = SaveData("SaveOperator_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic FactoryOperatorList()
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                DataTable dt = GetDataTable("GetFactoryOperatorList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }

        public dynamic SendToLinkingDayToDayReprot(int factoryId, DateTime productionFromDate, DateTime productionEndDate)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@factoryId", factoryId));
                aParameters.Add(new SqlParameter("@FromDate", productionFromDate));
                aParameters.Add(new SqlParameter("@ToDate", productionEndDate));

                DataTable dt = GetDataTable("SendToLinkDayToDayList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }


        public dynamic GetStyleSetList(int styleId)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");
                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleId", styleId));

                DataTable dt = GetDataTable("GetStyleSetList_sp", aParameters, true);
                return dt;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                SqlConnectionClose();
            }
        }
        //public dynamic AddStyleRunnSMV(RunningSMV entity)
        //{
        //    try
        //    {
        //        SqlConnectionOpen("Planning_NW");
        //        List<SqlParameter> aParameters = new List<SqlParameter>();
        //        aParameters.Add(new SqlParameter("@StyleId", entity.StyleId));
        //        aParameters.Add(new SqlParameter("@FactoryId", entity.FactoryId));
        //        aParameters.Add(new SqlParameter("@RunningKnittSMV", entity.RunningKnittSMV));
        //        aParameters.Add(new SqlParameter("@CreateBy", entity.CreateBy));
        //        var dt = SaveData("SaveStyleRunnSMV_sp", aParameters, true);
        //        return dt;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    finally
        //    {
        //        SqlConnectionClose();
        //    }
        //}

        public async Task<dynamic> AddStyleRunnSMV(RunningSMV entity)
        {
            try
            {
                SqlConnectionOpen("Planning_NW");

                List<SqlParameter> aParameters = new List<SqlParameter>();
                aParameters.Add(new SqlParameter("@StyleId", entity.StyleId));
                aParameters.Add(new SqlParameter("@FactoryId", entity.FactoryId));
                aParameters.Add(new SqlParameter("@RunningKnittSMV", entity.RunningKnittSMV));
                aParameters.Add(new SqlParameter("@ActualKnittSMV", entity.ActualKnittSMV));
                aParameters.Add(new SqlParameter("@Reason", entity.Reason));
                aParameters.Add(new SqlParameter("@CreateBy", entity.CreateBy));

                var dt = await Task.Run(() => SaveData("SaveStyleRunnSMV_sp", aParameters, true));

                return Convert.ToInt32(dt);
            }
            finally
            {
                SqlConnectionClose();
            }
        }
    }
}
