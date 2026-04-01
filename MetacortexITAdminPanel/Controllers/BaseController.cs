using Microsoft.AspNetCore.Mvc;

namespace MetacortexITAdminPanel.Controllers
{
    public class BaseController : Controller
    {

        /// <summary>
        /// Sweet alert - error message
        /// </summary>
        /// <param name="message">Message</param>
        protected virtual void AddSweetAlertErrorPopup(string message)
        {
            string dataKey = string.Format("RbNews.sweet.error.alert.popup");
            TempData[dataKey] = message;
        }

        /// <summary>
        /// Sweet alert - success message
        /// </summary>
        /// <param name="message">Message</param>
        protected virtual void AddSweetAlertSuccessPopup(string message)
        {
            string dataKey = string.Format("RbNews.sweet.success.alert.popup");
            TempData[dataKey] = message;
        }

        /// <summary>
        /// Sweet alert - warning message
        /// </summary>
        /// <param name="message">Message</param>
        protected virtual void AddSweetAlertWarningPopup(string message)
        {
            string dataKey = string.Format("RbNews.sweet.warning.alert.popup");
            TempData[dataKey] = message;
        }
    }
}
