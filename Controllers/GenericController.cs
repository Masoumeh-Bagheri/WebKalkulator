using Microsoft.AspNetCore.Mvc;
using WebKalkulator.AppCode;

namespace WebKalkulator.Controllers
{
    public class GenericController : Controller
    {
        public IActionResult Index()
        {
            var myGenericClass = new MyGenericClass<int, string>();
            myGenericClass.Id1 = 1254;
            myGenericClass.Id2 = "47851";
            myGenericClass.ShowValue(myGenericClass.Id2);
            return View();
        }
    }
}
