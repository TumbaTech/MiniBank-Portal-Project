using Microsoft.AspNetCore.Mvc;
using MiniBank_Portal.Data;
using MiniBank_Portal.Models;
using MiniBank_Portal.ViewModels;
using System.Diagnostics;

namespace MiniBank_Portal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Index()
        {
            //    //bool canConnect = _context.Database.CanConnect();
            //    //ViewBag.DbStatus = canConnect ? "Database connected successfully!" : "Could not connect to database.";
            //    try
            //    {
            //        bool canConnect = _context.Database.CanConnect();
            //        ViewBag.DbStatus = canConnect ? "Database connected successfully!" : "Could not connect to database.";
            //    }
            //    catch (Exception ex)
            //    {
            //        ViewBag.DbStatus = "Error: " + ex.Message;
            //    }
            return View(new BalanceCheckViewModels());
        }
        
        
        [HttpPost]
        public IActionResult Index(BalanceCheckViewModels model)
        {
            //return Content("POST action was reached! AccountNumber received: " + model.AccountNumber);
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    Console.WriteLine(error.Key);

                    foreach (var e in error.Value.Errors)
                    {
                        Console.WriteLine(e.ErrorMessage);
                    }
                }

                return View(model);
            }


            var account = _context.Accounts.FirstOrDefault(a => a.AccountNumber == model.AccountNumber);

            if(account == null)
            {
                model.ErrorMessage = "Account not found.";
                return View(model);
            }

            else if(account != _context.Accounts.FirstOrDefault(a => a.AccountNumber == model.AccountNumber)){
                model.ErrorMessage = "Account not found";
            }

            var customer = _context.Customer.FirstOrDefault(c => c.CustomerId == account.CustomerId);

            model.CustomerName = customer.FullName;
            model.AccountType = account.AccountType;
            model.Balance = account.Balance;
            model.RecentTransactions = _context.Transactions
                .Where(t => t.AccountId == account.AccountId)
                .OrderByDescending(t => t.TransactionDate)
                .Take(2)
                .ToList();

            return View("Result", model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
