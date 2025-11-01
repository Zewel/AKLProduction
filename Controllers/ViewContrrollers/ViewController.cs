using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KnittingsProduction.Models;
using System.Drawing;
using IronBarCode;
using System.IO;
using System.Reflection;
using System.Net.NetworkInformation;

namespace KnittingsProduction.Controllers.ViewContrrollers
{
    public class ViewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult DailyTask()
        {
            return View();
        }

        public IActionResult DailyActivityByTimeSlot(DateTime? date, string flag = "Add")
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                ViewBag.ActivityDate = date;
                ViewBag.Flag = flag;
                return View();
            }
            else
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

        }

        public IActionResult DailyActivityByTimeSlotList()
        {
            return View();
        }

        public IActionResult LogIn()
        {
            return View();
        }

        public IActionResult CapacityProjection()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult MenuCreation()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult UserCreate()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult WorkCalanderYearly()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult StyleApproval()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult YarnRequisition()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult KnnitProduction()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult KnnitProductionList()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult ProductionSizeSet()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult KnittIssue()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }



        public IActionResult SendToLinking()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult ProductionSummary()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult ProductionEfficiency()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult DailyTotalProduction()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult DailyTotalProductionDateWise()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult DailyTotalProductionLinkingDateWise()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult FactoryproductionPlan()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult StyleYarnLot()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult StyleOperationPart()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult DailyTotalProductionWithOldPo()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult LotWiseProductionSummary()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult SizeWiseProductionSummary()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }


        public IActionResult MonthWiseProductionSummary()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult StyleBulletin()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult DailyAllStyleTotalProduction()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult LinkingLineAllocate()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult DailyLinkingProduction()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult DailyLinkingProductionReport()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult DailyLinkingTarget()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }


        public IActionResult ProductionOperator()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }



        public IActionResult SendToLinkListReport()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult SendToWash()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult DailySendToLinkingReport()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult DailySendToWashReport()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {
                var user = HttpContext.Session.GetString(SessionCollection.UserName);
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult StyleBookingHistory()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                string projectName = System.IO.Path.GetFileName(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }

        public IActionResult SearchAllTAndA(int styleNo = 0)
        {

            //InitialPlanningController aController = new InitialPlanningController();
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                string projectName = System.IO.Path.GetFileName(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }


        public IActionResult StyleRunningSMV()
        {

            //InitialPlanningController aController = new InitialPlanningController();
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                string projectName = System.IO.Path.GetFileName(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
        public IActionResult BoomCheck()
        {

            //InitialPlanningController aController = new InitialPlanningController();
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                string projectName = System.IO.Path.GetFileName(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }


        public IActionResult BOMCheckReport()
        {

            //InitialPlanningController aController = new InitialPlanningController();
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionCollection.UserName)))
            {

                string projectName = System.IO.Path.GetFileName(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                return View();
            }
            else
            {
                return RedirectToAction(nameof(UserInfoesController.Create), "UserInfoes");
            }

        }
    }
}
