using KnittingsProduction.Models;
using KnittingsProduction.SecureDataClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace KnittingsProduction.Controllers.ViewContrrollers.PartialViewControllers
{
    public class PartialViewController : Controller
    {

        //private IUnitOfWork uow;
        private readonly CodeDbSet codeDbSet;
        public PartialViewController(CodeDbSet context)
        {
            codeDbSet = context;
        }

        private CommonDAL _commonDAL = new CommonDAL();
        private KnnitProductionDAL _KnnitProDAL = new KnnitProductionDAL();
        private LinkingDAL _linkingDAL = new LinkingDAL();

        private YarnReqDAL _yarnReqDAL = new YarnReqDAL();
        string CreateBy = SessionCollection.UserName;

        public dynamic GetAddRow(int tr)
        {
            TempData["trSl"] = tr;
            return PartialView("~/Views/PartialView/_partialAddStyleForPlanning.cshtml");
        }



        public dynamic PoListView(string stlNo)
        {

            var ds = _commonDAL.GetAllPoFStyle(stlNo);
            return PartialView("~/Views/PartialView/_partialAllPoList.cshtml", ds);
        }


        public dynamic CapacityVsOrderPartial(int yearId, int MarchatId = 0)
        {
            var ds = _commonDAL.CapacityVsOrder(yearId, MarchatId);
            //return PartialView("~/Views/PartialView/_partialPlanningSlot.cshtml", ds);
            return PartialView("~/Views/PartialView/_partialCapacityVsOrder.cshtml", ds);
        }




        public dynamic StyleListForReq(int companyId, DateTime reqDate, int buyerId)
        {
            var data = _yarnReqDAL.GetStyleListForYarnReq(companyId, reqDate, buyerId);
            return PartialView("~/Views/PartialView/_partialStyleFReq.cshtml", data);
        }


        public dynamic GetGRNStock(int styleId)
        {
            var data = _yarnReqDAL.GetGRNStock(styleId);
            return PartialView("~/Views/PartialView/_partialGRNStockList.cshtml", data);
        }
        public dynamic GetBOMList(int styleId)
        {
            var data = _yarnReqDAL.GetGRNStock(styleId);
            return PartialView("~/Views/PartialView/_partialBOMList.cshtml", data);
        }
        public dynamic GetConsumptionList(int styleId)
        {
            var data = _yarnReqDAL.GetGRNStock(styleId);
            return PartialView("~/Views/PartialView/_partialConsumptionList.cshtml", data);
        }
        public dynamic GetProductionList(int companyId)
        {
            var data = _KnnitProDAL.GetAllProductionList(companyId);
            return PartialView("~/Views/PartialView/_partialKnittProductionList.cshtml", data);
        }
        public dynamic GetAllIssueList(int companyId, int poCode = 0, int knittPart = 0, int sizeId=0)
        {
            var data = _KnnitProDAL.GetAllIssueList(companyId, poCode, knittPart, sizeId);
            return PartialView("~/Views/PartialView/_partialKnittProductionList.cshtml", data);
        }


        public dynamic AllProductionList([FromBody] SearchKnittProduction entity)
        {
            var ds = _KnnitProDAL.SearchAllProductionList(entity);
            return PartialView("~/Views/PartialView/_partialSearchKnittProductionList.cshtml", ds);
        }
        public dynamic GetSizeSetList(int companyId, int? poDetailsId)
        {
            var data = _KnnitProDAL.GetAllSizeSetList(companyId, poDetailsId);
            return PartialView("~/Views/PartialView/_partialSizeSetList.cshtml", data);
        }

        public dynamic GetProductionSizeList(int poCode, int factoryId)
        {
            var data = _KnnitProDAL.GetPoWiseSizeSetList(poCode, factoryId);
            return PartialView("~/Views/PartialView/_partialProductionSizeList.cshtml", data);
        }



        public dynamic GetLinkingLineList(int factoryId)
        {
            var data = _linkingDAL.GetinkingLineList(factoryId);
            return PartialView("~/Views/PartialView/_partialLinkingLine.cshtml", data);
        }
        public dynamic GetSendToLinkList(string tcCode)
        {
            var data = _KnnitProDAL.GetSendToLinkData(tcCode);
            return PartialView("~/Views/PartialView/_partialSendToLinking.cshtml", data);
        }
        public dynamic GetproductionEffi(int factoryId, DateTime productionDate)
        {
            var data = _KnnitProDAL.PlanWiseProductionEfficiency(factoryId, productionDate);
            if (data.Rows.Count > 0)
            {

                return PartialView("~/Views/PartialView/_partialProductionEff.cshtml", data);
            }
            else
            {
                return "No Data Found";
            }
        }
        public dynamic GetSizeSetproduction(int factoryId, int slotDetailsId, int knttPart)
        {
            var data = _KnnitProDAL.SizeWiseProduction(factoryId, slotDetailsId, knttPart);
            return PartialView("~/Views/PartialView/_partialSizeWiseProduction.cshtml", data);
        }
        public dynamic GetLotWiseProduction(int factoryId, int slotDetailsId, int knttPart, int lotNo)
        {
            var data = _KnnitProDAL.LotWiseProduction(factoryId, slotDetailsId, knttPart, lotNo);
            return PartialView("~/Views/PartialView/_partialLotProduction.cshtml", data);
        }
        public dynamic GetAllProductionDateWise(int factoryId, DateTime productionDate)
        {
            var data = _KnnitProDAL.GetAllProductionDateWise(factoryId, productionDate);
            return PartialView("~/Views/PartialView/_partialDailyKnittProduction.cshtml", data);
        }

        public dynamic GetAllStyleProductionDateWise(int factoryId, DateTime productionDate)
        {
            var data = _KnnitProDAL.GetAllStyleProductionDateWise(factoryId, productionDate);
            return PartialView("~/Views/PartialView/_partialDailyAllStyleProduction.cshtml", data);
        }


        public dynamic GetAWWLProductionDateWiseDummy(DateTime productionDate)
        {
            var data = _KnnitProDAL.GetAWWLProductionDateWiseDummy(productionDate);
            return PartialView("~/Views/PartialView/_partialDailyKnittProductionAWWL.cshtml", data);
        }
        public dynamic GetAWWLProductionLinkingDateWiseDummy(DateTime productionDate)
        {
            var data = _KnnitProDAL.GetAWWLProductionLinkingDateWiseDummy(productionDate);
            return PartialView("~/Views/PartialView/_partialDailyKnittLinkingProductionAWWL.cshtml", data);
        }

        public dynamic PlanningSlotPartial1(int yearId, int factoryId)
        {
            var ds = _KnnitProDAL.SlotList(yearId, factoryId);
            //return PartialView("~/Views/PartialView/_partialPlanningSlot.cshtml", ds);
            return PartialView("~/Views/PartialView/_partialPlanningSlot1.cshtml", ds);
        }

        public dynamic GetStyleYarnList(int? styleId)
        {
            var data = _KnnitProDAL.GetStyleYarnLotList(styleId);
            return PartialView("~/Views/PartialView/_partialStyleYarnLot.cshtml", data);
        }

        public dynamic GetStyleWiseProEff(int companyId, DateTime productionDate)
        {
            var data = _commonDAL.GetCurrentProductionStatus(companyId, productionDate);
            if (data.Rows.Count > 0)
            {

                return PartialView("~/Views/PartialView/_partialStyleIssueSumm.cshtml", data);
            }
            else
            {
                return "No Data Fount";
            }
        }

        public dynamic DailyLinkingProEff( DateTime productionDate)
        {
            var data = _KnnitProDAL.DailyLinkingEfficiency( productionDate);
            if (data.Rows.Count > 0)
            {

                return PartialView("~/Views/PartialView/_partialLinkingEff.cshtml", data);
            }
            else
            {
                return "No Data Fount";
            }
        }

        public dynamic GetStyleMachineList(int companyId, DateTime productionDate)
        {
            var data = _commonDAL.GetCurrentProductionMachineList(companyId, productionDate);
            if (data.Rows.Count > 0)
            {

                return PartialView("~/Views/PartialView/_partialStyleIMachineList.cshtml", data);
            }
            else
            {
                return "No Data Fount";
            }
        }



        public dynamic GetStyleOperationList(int? styleId, int? FactoryId)
        {
            var data = _KnnitProDAL.GetStyleOperationList(styleId, FactoryId);
            return PartialView("~/Views/PartialView/_partialKntOperation.cshtml", data);
        }
        public dynamic GetAllProductionDateWiseWithOldPo(int factoryId, DateTime productionDate)
        {
            var data = _KnnitProDAL.GetAllProductionDateWiseWithOldPo(factoryId, productionDate);
            return PartialView("~/Views/PartialView/_partialDailyKnittProductionWithOldPo.cshtml", data);
        }
        public dynamic MonthWiseProductionSummary(int factoryId, DateTime productionFromDate, DateTime productionEndDate)
        {
            var data = _KnnitProDAL.MonthWiseProductionReprot(factoryId, productionFromDate, productionEndDate);
            return PartialView("~/Views/PartialView/_partialMonthWiseProductionSummary.cshtml", data);
        }

        public dynamic GetLinkingBulletinList(int styleId = 0)
        {
            var data = _linkingDAL.GetLinkingStyleBullelinList(styleId);
            return PartialView("~/Views/PartialView/_partialStyleBulletin.cshtml", data);
        }
        public dynamic GetLinkinglist()
        {
            var companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var data = _linkingDAL.GetLinkingList(companyId);
            return PartialView("~/Views/PartialView/_partialSendToLinkList.cshtml", data);
        }

        public dynamic GetDailyLinkingLinkeAllocate(int factoryId)
        {
            var data = _linkingDAL.DailyLinkinglineAllocate(factoryId);
            return PartialView("~/Views/PartialView/_partialLinkingLineAllocate.cshtml", data);
        }


        public dynamic GetLinkingProductionSizeList(int poCode)
        {
            var data = _linkingDAL.GetDailyLinkingPoSizeList(poCode);
            return PartialView("~/Views/PartialView/_partialLinkingProductionSizeList.cshtml", data);
        }



        public dynamic GetAllLinkingList()
        {
            var companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));

            var data = _linkingDAL.GetDailyLinkingAllList(companyId);
            return PartialView("~/Views/PartialView/_partialLinkingProductionList.cshtml", data);
        }


        public dynamic GetDailyLinkingEffList(int factoryId, DateTime productionDate)
        {
            var data = _linkingDAL.GetDailyLinkingEffList(factoryId, productionDate);
            return PartialView("~/Views/PartialView/_partialDailyLinkingListEff.cshtml", data);
        }


        public dynamic GetDailyLinkingTarget(int factoryId, DateTime productionDate)
        {
            var data = _linkingDAL.GetDailyLinkingTarget(factoryId, productionDate);
            return PartialView("~/Views/PartialView/_partialDailyLinkingTarget.cshtml", data);
        }

        public dynamic GetOperatorList()
        {
            var data = _KnnitProDAL.FactoryOperatorList();
            if (data.Rows.Count > 0)
            {

                return PartialView("~/Views/PartialView/_partialKntOperator.cshtml", data);
            }
            else
            {
                return "No Data Fount";
            }
        }
        public dynamic DayToDaySendToLinking(int factoryId, DateTime productionFromDate, DateTime productionEndDate)
        {
            var data = _KnnitProDAL.MonthWiseProductionReprot(factoryId, productionFromDate, productionEndDate);
            return PartialView("~/Views/PartialView/_partialMonthWiseProductionSummary.cshtml", data);
        }

        public dynamic SendToWashStyleList()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));

            var data = _linkingDAL.SendToWashStyleList(companyId);
            return PartialView("~/Views/PartialView/_partialSendToWashStyle.cshtml", data);
        }
        public dynamic SendToWashStyleSizeList(int poId)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));

            var data = _linkingDAL.SendToWashStyleSizeList(companyId, poId);
            return PartialView("~/Views/PartialView/_partialSendSizeWiseWash.cshtml", data);
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public dynamic DailySendToLinkingReport(int FromFactory, DateTime sendDate, int ToFactory = 0)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));

                var data = _linkingDAL.DailySendToLinkingReport(FromFactory, ToFactory, sendDate);
                return PartialView("~/Views/PartialView/_partialSendToLinkReport.cshtml", data);
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        
        public dynamic DailySendToWashList(int fromFactory, DateTime? sendDate)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));

                var data = _linkingDAL.SaveSendToWashProductionList(fromFactory, sendDate);
                return PartialView("~/Views/PartialView/_partialSendToWashList.cshtml", data);
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public dynamic SendToWashListDetails(int washId)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));

                var data = _linkingDAL.SendToWashProductionListDetails(washId);
                return PartialView("~/Views/PartialView/_partialSendToWashDetaisl.cshtml", data);
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public dynamic GetStyleSetList( int styleId)
        {
            var data = _KnnitProDAL.GetStyleSetList(styleId);
            return PartialView("~/Views/PartialView/_partialStyleSetList.cshtml", data);
        }

        public dynamic DailySendToWashReport( DateTime sendDate, int Factory = 0)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));

                var data = _linkingDAL.DailySendToWashReport(sendDate, Factory);
                return PartialView("~/Views/PartialView/_partialDailySendToWashList.cshtml", data);
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        [HttpPost]
        public dynamic StyleBookingHistoryView([FromBody] StyleListParameters entity)
        {
            //StyleListParameters styleListParameters = new StyleListParameters();
            //styleListParameters.Buyer = Buyer;
            try
            {
                var ds = _commonDAL.GetAllBookingHistoryList(entity);
                return PartialView("~/Views/PartialView/_partialBookingHistory.cshtml", ds);
            }
            catch (Exception ex)
            {
                var a = ex;
                throw;
            }

        }

        public dynamic SearchAllTAndA([FromBody] TandASearchParameters entity)
        {
            var ds = _commonDAL.GetAllTAndA(entity);
            return PartialView("~/Views/PartialView/_partialAllTAndA.cshtml", ds);
        }


        public dynamic GetIssueCardAgingList(int yearId)
        {
            var data = _commonDAL.IssueCardAging(yearId);
            return PartialView("~/Views/PartialView/_partialIssueCardAging.cshtml", data);
        }

        public dynamic GetRunnStyleSMV(int factoryId)
        {
            var data = _commonDAL.GetAllRunnStyle(factoryId);
            return PartialView("~/Views/PartialView/_partialStyleRunnSMV.cshtml", data);
        }

        public dynamic GetRunnStyleSMVReport(int factoryId, DateTime fromDate, DateTime toDate)
        {
            var data = _commonDAL.GetAllRunnStyleReport(factoryId, fromDate, toDate);
            return PartialView("~/Views/PartialView/_partialRunnStyleSMVReport.cshtml", data);
        }

        public dynamic GetBOMCheckList(int styleId)
        {
            var data = _yarnReqDAL.GetBOMCheckList(styleId);
            return PartialView("~/Views/PartialView/_partialBOMCheckList .cshtml", data);
        }

        public ActionResult StyleListForBOMCheck(string styleNo = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var data = _yarnReqDAL.GetStyleListForBOMCheck(styleNo, fromDate, toDate);
            return PartialView("~/Views/PartialView/_partialStyleFBOMC.cshtml", data);
        }

        public dynamic GetBOMStyleInfo(int styleId)
        {
            var data = _yarnReqDAL.GetBOMCheckList(styleId);
            return PartialView("~/Views/PartialView/_partialStyleInfoFBOMC.cshtml", data);
        }

        public dynamic GetBOMConsamption(int styleId)
        {
            var data = _yarnReqDAL.GetBOMCheckList(styleId);
            return PartialView("~/Views/PartialView/_partialConsumptionList.cshtml", data);
        }
        public dynamic GetBOMGRN(int styleId)
        {
            var data = _yarnReqDAL.GetBOMCheckList(styleId);
            return PartialView("~/Views/PartialView/_partialBOMGRN.cshtml", data);
        }
        public dynamic GetBOMBoM(int styleId)
        {
            var data = _yarnReqDAL.GetBOMCheckList(styleId);
            return PartialView("~/Views/PartialView/_partialBOMBMList.cshtml", data);
        }
        public dynamic GetBOMCosting(int styleId)
        {
            var data = _yarnReqDAL.GetBOMCheckList(styleId);
            return PartialView("~/Views/PartialView/_partialBOMCosting.cshtml", data);
        }

        public dynamic GetBOMImage(int styleId)
        {
            var data = _yarnReqDAL.GetBOMCheckList(styleId);
            return PartialView("~/Views/PartialView/_partialBOMImage.cshtml", data);
        }
        public dynamic BOMCheckList([FromBody] TandASearchParameters entity)
        {
            var ds = _commonDAL.GetAllTAndA(entity);
            return PartialView("~/Views/PartialView/_partialBOMCheckReport.cshtml", ds);
        }




    }
}

