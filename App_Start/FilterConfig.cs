using System.Web;
using System.Web.Mvc;

namespace IS26__S.I_Web_para_Centro_de_Atención_al_Adulto_Mayor
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
