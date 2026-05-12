using Community_Event_Submission_Platform.Models;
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

        private int CurrentUserId()
        {
            return Session["id"] != null ? Convert.ToInt32(Session["id"]) : 0;
        }

        /// <summary>True when the logged-in user holds the "admin" role in a community.</summary>
        private bool IsUserAdminOf(int communityId)
        {
            int uid = CurrentUserId();
            if (uid == 0) return false;
            return EventsService.GetUserRoleInCommunity(communityId, uid) == "admin";
        }
        public ActionResult Dashboard()
        {
            if (CurrentUserId() == 0) return RedirectToAction("Login", "Account");

            var dt = EventsService.GetAllCommunities();
            var communities = new List<Community>();

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    communities.Add(new Community
                    {
                        id = Convert.ToInt32(row["community_id"]),
                        name = row["name"].ToString(),
                        privacy = row["privacy"].ToString(),
                        //status = row["status"].ToString(),
                        created_date = row["created_date"].ToString()
                    });
                }
            }

            ViewBag.Communities = communities;
            ViewBag.TotalMembers = EventsService.GetAllUsers();
            //ViewBag.TotalNotices = EventsService.GetTotalNotices();

            return View(communities.AsEnumerable());
        }

        public ActionResult Community()
        {
            ViewBag.CommunityList = Service.EventsService.GetAllCommunities();
            return View();
        }


        public ActionResult Event()
        {
            ViewBag.EventList = Service.EventsService.GetAllEvents();

            return View();
        }

        public ActionResult Users()
        {
            ViewBag.UserList = Service.EventsService.GetAllUsers();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteUser(int user_id)
        {
            try
            {
                EventsService.DeleteUser(user_id);
                TempData["Success"] = "User deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }
            return RedirectToAction("Users");
        }

        [HttpPost]
        public ActionResult DeleteCommunity(int community_id)
        {
            try
            {
                EventsService.DeleteCommunity(community_id);
                TempData["Success"] = "Community deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }
            return RedirectToAction("Users");
        }

        // EDIT USER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditUser(int user_id, string firstname, string lastname, string email, string role)
        {
            try
            {
                EventsService.EditUser(user_id, firstname, lastname, email, role);
                TempData["Success"] = "User updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }
            return RedirectToAction("Users");
        }





        public ActionResult EditEvent(int id)
        {
            try
            {
                DataTable eventData = EventsService.GetEventById(id);

                if (eventData == null || eventData.Rows.Count == 0)
                    return HttpNotFound();

                ViewBag.EventData = eventData.Rows[0];
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error loading event: " + ex.Message;
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditEvent(Events response)  
        {
            try
            {
                EventsService.UpdateEvent(response);

                TempData["Success"] = "Event updated successfully.";
                return RedirectToAction("Event");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Update failed: " + ex.Message;
                return View();
            }
        }

        [HttpPost]
        public ActionResult DeleteEvent(int event_id)
        {
            try
            {
                EventsService.DeleteEvent(event_id);

                TempData["Success"] = "Event deleted successfully.";
                return RedirectToAction("Event");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Delete failed: " + ex.Message;
                return RedirectToAction("Event");
            }
        }

        //[HttpGet]
        //public ActionResult Communities()
        //{
        //    ViewBag.PendingList = EventsService.GetPendingCommunities();
        //    return View();
        //}

        //[HttpPost]
        //public ActionResult ApproveCommunity(int community_id)
        //{
        //    try
        //    {
        //        EventsService.ApproveCommunity(community_id);
        //        TempData["Success"] = "Community approved successfully.";
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = "Error: " + ex.Message;
        //    }
        //    return RedirectToAction("Communities");
        //}

        //[HttpPost]
        //public ActionResult RejectCommunity(int community_id)
        //{
        //    try
        //    {
        //        EventsService.RejectCommunity(community_id);
        //        TempData["Success"] = "Community rejected.";
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = "Error: " + ex.Message;
        //    }
        //    return RedirectToAction("Communities");
        //}
    }
}