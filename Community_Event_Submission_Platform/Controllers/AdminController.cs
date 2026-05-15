using Community_Event_Submission_Platform.Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Community_Event_Submission_Platform.Controllers
{
    public class AdminController : Controller
    {
        public ActionResult Dashboard()
        {
            try
            {

                ViewBag.TotalUsers = AdminDashboardService.GetTotalUsers();
                ViewBag.TotalEvents = AdminDashboardService.GetTotalEvents();
                ViewBag.UserGrowthPct = AdminDashboardService.GetUserGrowthPercent();
                ViewBag.TotalCommunities = CommunityService.GetAllCommunities()?.Rows.Count ?? 0;
                ViewBag.ChartLabels = AdminDashboardService.GetChartLabels();
                ViewBag.ChartUsersData = AdminDashboardService.GetMonthlyUserCounts();
                ViewBag.ChartEventsData = AdminDashboardService.GetMonthlyEventCounts();


                DataTable response = AdminDashboardService.GetAllEvents();

                if (response != null && response.Rows.Count > 0)
                {
                    ViewBag.RecentEvents = response;
                }
                else
                {
                    ViewBag.RecentEvents = null;
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Dashboard error: " + ex.Message;
                return View();
            }
        }
        public ActionResult Event()
        {
            ViewBag.EventList = Service.EventsService.GetAllEvents();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteEvent(int event_id)
        {
            try
            {
                EventsService.DeleteEvent(event_id);
                TempData["Success"] = "Event deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }

            return RedirectToAction("Event");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteUser(string user_id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== DeleteUser ===");
                System.Diagnostics.Debug.WriteLine("user_id: " + user_id);

                DataTable response = AccountService.DeleteUser(user_id);

                System.Diagnostics.Debug.WriteLine("response rows: " + (response?.Rows.Count.ToString() ?? "null"));

                if (response != null && response.Rows.Count > 0)
                    TempData["Success"] = "User deleted successfully.";
                else
                    TempData["Error"] = "Delete failed — response was empty.";

                return RedirectToAction("Users");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DeleteUser ERROR: " + ex.ToString());
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("Users");
            }
        }

       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditUser(string user_id, string firstname, string lastname, string email, string role)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== EditUser ===");
                System.Diagnostics.Debug.WriteLine("user_id: " + user_id);
                System.Diagnostics.Debug.WriteLine("firstname: " + firstname);
                System.Diagnostics.Debug.WriteLine("lastname: " + lastname);
                System.Diagnostics.Debug.WriteLine("email: " + email);
                System.Diagnostics.Debug.WriteLine("role: " + role);

                DataTable response = AccountService.EditUser(user_id, firstname, lastname, email, role);

                System.Diagnostics.Debug.WriteLine("response rows: " + (response?.Rows.Count.ToString() ?? "null"));

                if (response != null && response.Rows.Count > 0)
                    TempData["Success"] = "User updated successfully.";
                else
                    TempData["Error"] = "Update failed — response was empty.";

                return RedirectToAction("Users");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("EditUser ERROR: " + ex.ToString());
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("Users");
            }
        }

        public ActionResult Users()
        {
            try
            {
                DataTable response = AccountService.GetAllUsers();

                System.Diagnostics.Debug.WriteLine("=== Admin Users ===");
                System.Diagnostics.Debug.WriteLine("users rows: " + (response?.Rows.Count.ToString() ?? "null"));

                if (response != null && response.Rows.Count > 0)
                    ViewBag.UserList = response;
                else
                    ViewBag.Message = "No users found.";

                return View();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Admin Users ERROR: " + ex.ToString());
                ViewBag.Error = "Error: " + ex.Message;
                return View();
            }
        }

        // ─── COMMUNITIES ──────────────────────────────────────────────────────

        public ActionResult Communities()
        {
            try
            {
                DataTable response = CommunityService.GetAllCommunities();

                System.Diagnostics.Debug.WriteLine("=== Admin Communities ===");
                System.Diagnostics.Debug.WriteLine("communities rows: " + (response?.Rows.Count.ToString() ?? "null"));

                if (response != null && response.Rows.Count > 0)
                    ViewBag.PendingList = response;
                else
                    ViewBag.Message = "No communities found.";

                return View();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Admin Communities ERROR: " + ex.ToString());
                ViewBag.Error = "Error: " + ex.Message;
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCommunity(string community_id, string name, string description, string invite_code)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== EditCommunity ===");
                System.Diagnostics.Debug.WriteLine("community_id: " + community_id);
                System.Diagnostics.Debug.WriteLine("name: " + name);
                System.Diagnostics.Debug.WriteLine("description: " + description);
                System.Diagnostics.Debug.WriteLine("invite_code: " + invite_code);

                DataTable response = CommunityService.UpdateCommunity(community_id, name, description, invite_code);

                System.Diagnostics.Debug.WriteLine("response rows: " + (response?.Rows.Count.ToString() ?? "null"));

                if (response != null && response.Rows.Count > 0)
                    TempData["Success"] = "Community updated successfully.";
                else
                    TempData["Error"] = "Update failed — response was empty.";

                return RedirectToAction("Communities");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("EditCommunity ERROR: " + ex.ToString());
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("Communities");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCommunity(string community_id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== DeleteCommunity ===");
                System.Diagnostics.Debug.WriteLine("community_id: " + community_id);

                DataTable response = CommunityService.DeleteCommunity(community_id);

                System.Diagnostics.Debug.WriteLine("response rows: " + (response?.Rows.Count.ToString() ?? "null"));

                if (response != null)
                    TempData["Success"] = "Community deleted successfully.";
                else
                    TempData["Error"] = "Delete failed — response was empty.";

                return RedirectToAction("Communities");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DeleteCommunity ERROR: " + ex.ToString());
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("Communities");
            }
        }

       
    }
}