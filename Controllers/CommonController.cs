using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using KnittingsProduction.Models;
using KnittingsProduction.Models.ViewModel;
using KnittingsProduction.SecureDataClass;
using KnittingsProduction.Substructure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Drawing;
using QRCoder;
using IronBarCode;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace KnittingsProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class CommonController : BaseController
    {
        JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
        private readonly CodeDbSet _context;
        private CommonDAL _aDal = new CommonDAL();
        public CommonController(IUnitOfWork uow, CodeDbSet context)
        {
            Uow = uow;
            _context = context;
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<Years>> GetYear()
        {
            return await  Uow.TblYearsRepository.GetAll();
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<Months>> GetMonth()
        {
            return await  Uow.TblMonthsRepository.GetAll();
        }

        [HttpGet]
        [Route("[action]")]
        public async  Task<IEnumerable<MonthWiseWorkingDayList>> GetAllMonthWiseOrkingDay()
        {
            DataTable dt = _aDal.GetAll();
            IEnumerable<MonthWiseWorkingDayList> alist = DataTableToList.ToListof<MonthWiseWorkingDayList>(dt);
            return await Task.FromResult(alist);
            
        }
        [HttpGet]
        [Route("[action]")]
        public async  Task<IEnumerable<AllMachineQty>> GetAllMachineQty()
        {
            DataTable dt = _aDal.GetAllMachineQty();
            IEnumerable<AllMachineQty> alist = DataTableToList.ToListof<AllMachineQty>(dt);
            return await Task.FromResult(alist);
            
        }
       
        [HttpGet]
        [Route("[action]")]
        public async  Task<IEnumerable<Years>> GetAllocateYear()
        {
            string yearSp = "exec AllocationYear_sp";
            var res=  Uow.TblYearsRepository.StoreProcedure(yearSp);

            return await res;
        }
        

        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<MenuStep>> GetAllMenuStep()
        {
            DataTable dt = _aDal.GetAllMenuSetp();
            IEnumerable<MenuStep> alist = DataTableToList.ToListof<MenuStep>(dt);
            return await Task.FromResult(alist);

        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<MenuType>> GetAllMenuType()
        {
            DataTable dt = _aDal.GetAllMenuType();
            IEnumerable<MenuType> alist = DataTableToList.ToListof<MenuType>(dt);
            return await Task.FromResult(alist);

        }
        [HttpGet]
        [Route("[action]/{menuStep:int}")]
        public async Task<IEnumerable<Menu>> GetAllParent( int menuStep)
        {
            DataTable dt = _aDal.GetAllParent(menuStep);
            IEnumerable<Menu> alist = DataTableToList.ToListof<Menu>(dt);
            return await Task.FromResult(alist);

        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<MenuList>> GetAllMenu()
        {
           DataTable dt = _aDal.GetAllMenu();
            IEnumerable<MenuList> alist = DataTableToList.ToListof<MenuList>(dt);
            return await Task.FromResult(alist);

        }

        /// <summary>
        /// Save Daily Task
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// api/Common/AddMenu
        //[Route("[action]")]
        //[HttpPost]
        //public async Task<dynamic> AddMenu([FromBody] Menu entity)
        //{
        //    try
        //    {
        //        entity.CreateDate = DateTime.Now;
        //        entity.CreateBy = 1;

        //        var result =/* await Uow.TblDailyActivityRepository.Add(entity);*/ await 1;
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogInformation(ex.Message);
        //        throw;
        //    }
        //}
       
        [HttpPost]
        [Route("[action]")]
        //[ValidateAntiForgeryToken]
        public dynamic AddMenu([FromBody] Menu entity)
        {
            
            entity.CreateBy= Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.UserId));
            entity.CreateDate = DateTime.Now;
            
            bool result = _aDal.SaveMenu(entity);
            return result;
        }

       

        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<Years>> GetallYear()
        {
            
            var res = Uow.TblYearsRepository.GetAll();

            return await res;
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<Years>> GetCurrentYear()
        {
            
            var res = Uow.TblYearsRepository.FindBy(x=> x.CurrentYear==true);

            return await res;
        }
        [HttpGet]
        [Route("[action]/{yearId:int}")]
        public DataTable ChartData3Gauge(int yearId)
        {
            
            var res = _aDal.ChartData3Gauge(yearId);

            return  res;
        }
        [HttpGet]
        [Route("[action]/{yearId:int}")]
        public DataTable FactoryWiseCapacity(int yearId)
        {
            
            var res = _aDal.FactoryWiseCapacity(yearId);

            return  res;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<Factory>> GetFactory()
        {
            var factories = _context.Factories.FromSqlRaw("GetFactory").ToList();
            return await Task.FromResult( factories);
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<IEnumerable<Buyer>> GetBuyer()
        {
            var buyers = _context.Buyers.FromSqlRaw("GetBuyerList_sp").ToList();
            return await Task.FromResult(buyers);
        }
        [HttpGet]
        [Route("[action]/{yearId:int}")]
        public dynamic GetAllMachineQty( int yearId=0)
        {
            return _aDal.GetAllMachineQty(yearId);
        }
        [HttpGet]
        [Route("[action]/{buyerId:int}/{KnYear:int}")]
        public dynamic GetAllStyleBuyerAndYear( int buyerId,int KnYear)
        {
            return _aDal.GetAllStyleBuyerAndYear(buyerId, KnYear);
        }

        [HttpGet]
        [Route("[action]/{yearIds:int}")]
        public DataTable BuyerWiseAvgFob(int yearIds)
        {

            var res = _aDal.BuyerWiseAvgFob(yearIds);

            return res;
        }
        [HttpGet]
        [Route("[action]/{exFtyYear:int}")]
        public DataTable TotalBuyerOrder(int exFtyYear)
        {

            var res = _aDal.TotalBuyerOrder(exFtyYear);

            return res;
        }
        [HttpGet]
        [Route("[action]")]
        public DataTable GetKnittingOperation()
        {

            var res = _aDal.GetKnittingOperation();

            return res;
        }
        [HttpGet]
        [Route("[action]/{exFtyYear:int}")]
        public dynamic MonthWiseOrderEfficiency(int exFtyYear)
        {
            var res = _aDal.MonthWiseOrderEfficiency(exFtyYear);
           

            // Shorthand:: Create and save a barcode in a single line of code
            //BarcodeWriter.CreateBarcode("12345", BarcodeWriterEncoding.EAN8).ResizeTo(400, 100).SaveAsImage("EAN8.jpeg");


            /*****  IN-DEPTH BARCODE CREATION OPTIONS *****/

            // BarcodeWriter.CreateBarcode creates a GeneratedBarcode which can be styles and exported as an Image object or File
            GeneratedBarcode MyBarCode = BarcodeWriter.CreateBarcode("Mr. Zahir is Chutia", BarcodeWriterEncoding.Code128);

            // Style the Barcode in a fluent LINQ style fashion
            MyBarCode.ResizeTo(300, 150).SetMargins(20).AddAnnotationTextAboveBarcode("Example EAN8 Barcode").AddBarcodeValueTextBelowBarcode();
            MyBarCode.ChangeBackgroundColor(Color.LightGoldenrodYellow);

            // Save MyBarCode as an image file
            MyBarCode.SaveAsImage("MyBarCode.png");
            //MyBarCode.SaveAsGif("MyBarCode.gif");
            //MyBarCode.SaveAsHtmlFile("MyBarCode.html");
            //MyBarCode.SaveAsJpeg("MyBarCode.jpg");
            //MyBarCode.SaveAsPdf("MyBarCode.Pdf");
            //MyBarCode.SaveAsPng("MyBarCode.png");
            //MyBarCode.SaveAsTiff("MyBarCode.tiff");
            //MyBarCode.SaveAsWindowsBitmap("MyBarCode.bmp");

            // Save MyBarCode as a .Net native objects
            Image MyBarCodeImage = MyBarCode.Image;

            //foreach (DataRow item in res.Rows)
            //{
            //    item.ItemArray
            //}
            return MyBarCodeImage;

        }

        [HttpGet]
        [Route("[action]/{exFtyYear:int}/{marchantId:int}")]
        public DataTable CapacityVsOrder(int exFtyYear, int marchantId=0)
        {

            var res = _aDal.CapacityVsOrder(exFtyYear,marchantId);

            return res;
        }


        [HttpGet]
        [Route("[action]")]
        public dynamic GetAllMarchantHead()
        {

            var res = _aDal.GetAllMarchantHod();

            return  res;
        }
        [HttpGet]
        [Route("[action]/{stlNo}")]
        public dynamic GetStlNo(string stlNo)
        {

            var res = _aDal.GetStyleNo(stlNo);

            return  res;
        }

        [HttpGet]
        [Route("[action]/{pass}")]
        public dynamic passwordRecor(string pass)
        {
            var text = System.Convert.FromBase64String(pass);
            var mtext = System.Text.Encoding.UTF8.GetString(text);
            return mtext;
        }


        [HttpGet]
        [Route("[action]/{styleId:int}")]
        public DataTable GetAllKnnitPo(int styleId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _aDal.GetAllKnnitPo(styleId);
            return res;
        }

        [HttpGet]
        [Route("[action]")]
        public DataTable GetAllOprationalPart()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _aDal.GetAllOperationalPart();
            return res;
        }


        [HttpGet]
        [Route("[action]/{FactoryId:int}")]
        public DataTable GetAllRunnStyleList(int FactoryId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _aDal.GetAllRunnStyle(FactoryId);
            return res;
        }

        [HttpGet]
        [Route("[action]")]
        public DataTable GetAllMCategoryList()
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _aDal.GetAllMCategoryList();
            return res;
        }
        [HttpGet]
        [Route("[action]/{mcategoryId:int}")]
        public DataTable GetAllSubCategoryList(int mcategoryId)
        {
            int companyId = Convert.ToInt32(HttpContext.Session.GetString(SessionCollection.CompanyId));
            var res = _aDal.GetAllSubCategoryList(mcategoryId);
            return res;
        }
    }
}
