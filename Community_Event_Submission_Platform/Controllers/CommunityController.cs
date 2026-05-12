using Community_Event_Submission_Platform.Models;
using Community_Event_Submission_Platform.Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Community_Event_Submission_Platform._Helpers;
using System.Web.Mvc;

namespace Community_Event_Submission_Platform.Controllers
{
    public class CommunityController : Controller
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

        // ════════════════════════════════════════════════════════════════════
        //  COMMUNITY CREATION  (regular user)
        // ════════════════════════════════════════════════════════════════════

        // GET /Community/Create
        // GET /Community/Create
        public ActionResult Create()
        {
            if (CurrentUserId() == 0) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST /Community/CreateCommunity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCommunity(Community model)
        {
            try
            {
                if (CurrentUserId() == 0)
                    return RedirectToAction("Login", "Account");

                if (string.IsNullOrWhiteSpace(model.name))
                {
                    ViewBag.Message = "Community name is required.";
                    return View("Create", model);
                }

                if (string.IsNullOrWhiteSpace(model.description))
                {
                    ViewBag.Message = "Community description is required.";
                    return View("Create", model);
                }

                if (string.IsNullOrWhiteSpace(model.privacy))
                {
                    ViewBag.Message = "Please select a privacy setting.";
                    return View("Create", model);
                }

                model.created_by = CurrentUserId();
                EventsService.CreateCommunity(model);

                TempData["Success"] = "Community created successfully!";
                return RedirectToAction("Dashboard", "Admin");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error: " + ex.Message;
            }

            return View("Create", model);
        }
        // ════════════════════════════════════════════════════════════════════
        //  JOIN COMMUNITY  (regular user)
        // ════════════════════════════════════════════════════════════════════

        // GET /Community/Join
        public ActionResult Join()
        {
            if (CurrentUserId() == 0) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST /Community/JoinCommunity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult JoinCommunity(Community model)
        {
            try
            {
                if (CurrentUserId() == 0)
                    return RedirectToAction("Login", "Account");

                TempData["Success"] = "Successfully joined the community!";
                return RedirectToAction("MyCommunities", "Community");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error: " + ex.Message;
            }

            return View("Join", model);
        }

        // ════════════════════════════════════════════════════════════════════
        //  MY COMMUNITIES  (regular user)
        // ════════════════════════════════════════════════════════════════════

        // GET /Community/MyCommunities
        public ActionResult MyCommunities()
        {
            try
            {
                if (CurrentUserId() == 0)
                    return RedirectToAction("Login", "Account");

                // DEBUG - remove after fixing
                TempData["Error"] = $"Debug: user_id={CurrentUserId()}";

                ViewBag.MyCommunities = EventsService.GetCommunitiesByUser(CurrentUserId());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                ViewBag.MyCommunities = null;
            }

            return View();
        }

        // ════════════════════════════════════════════════════════════════════
        //  EVENTS PER COMMUNITY  (regular user)
        // ════════════════════════════════════════════════════════════════════

        // GET /Community/Events/5
        [HttpGet]
        public ActionResult Events(int id)
        {
            try
            {
                if (CurrentUserId() == 0)
                    return RedirectToAction("Login", "Account");

                DataTable community = EventsService.GetCommunityById(id);
                if (community == null || community.Rows.Count == 0)
                {
                    TempData["Error"] = "Community not found.";
                    return RedirectToAction("MyCommunities", "Community");
                }

                if (!EventsService.IsUserMember(id, CurrentUserId()))
                {
                    TempData["Error"] = "You are not a member of this community.";
                    return RedirectToAction("MyCommunities", "Community");
                }

                ViewBag.CommunityName = community.Rows[0]["name"].ToString();
                ViewBag.CommunityId = id;
                ViewBag.Events = EventsService.GetEventsByCommunity(id);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("MyCommunities", "Community");
            }

            return View();
        }

        // ════════════════════════════════════════════════════════════════════
        //  MARK ATTENDED  (regular user — JSON)
        // ════════════════════════════════════════════════════════════════════

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult MarkAttended(int community_id)
        {
            try
            {
                if (CurrentUserId() == 0)
                    return Json(new { success = false, message = "Not logged in." });

                EventsService.MarkAttended(community_id, CurrentUserId());
                return Json(new { success = true, message = "You are now marked as attended!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // ════════════════════════════════════════════════════════════════════
        //  ADMIN DASHBOARD  (community creator)
        // ════════════════════════════════════════════════════════════════════

        // GET /Community/AdminDashboard
        public ActionResult AdminDashboard()
        {
            try
            {
                if (CurrentUserId() == 0)
                    return RedirectToAction("Login", "Account");

                ViewBag.MyCommunities = EventsService.GetCommunitiesCreatedBy(CurrentUserId());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                ViewBag.MyCommunities = null;
            }

            return View();
        }

        // ════════════════════════════════════════════════════════════════════
        //  APPROVE / REJECT  (community creator — JSON)
        // ════════════════════════════════════════════════════════════════════

       

        // ════════════════════════════════════════════════════════════════════
        //  MEMBER MANAGEMENT  (admin — JSON)
        // ════════════════════════════════════════════════════════════════════

        // GET /Community/GetMembers?community_id=5
        [HttpGet]
        public JsonResult GetMembers(int community_id)
        {
            try
            {
                if (CurrentUserId() == 0)
                    return Json(new { success = false, message = "Session expired." }, JsonRequestBehavior.AllowGet);

                if (!IsUserAdminOf(community_id))
                    return Json(new { success = false, message = "Access denied." }, JsonRequestBehavior.AllowGet);

                DataTable response = EventsService.GetCommunityMembers(community_id);

                if (response != null && response.Rows.Count > 0)
                    return Json(new { success = true, data = DataTableToList.Convert(response) }, JsonRequestBehavior.AllowGet);

                return Json(new { success = false, message = "No members found." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST /Community/AddMember
        public ActionResult Members(int community_id)
        {
            try
            {
                if (CurrentUserId() == 0)
                    return RedirectToAction("Login", "Account");

                DataTable community = EventsService.GetCommunityById(community_id);
                if (community == null || community.Rows.Count == 0)
                {
                    TempData["Error"] = "Community not found.";
                    return RedirectToAction("Dashboard", "Admin");
                }

                DataTable members = EventsService.GetCommunityMembers(community_id);

                ViewBag.CommunityId = community_id;
                ViewBag.CommunityName = community.Rows[0]["name"].ToString();
                ViewBag.Members = members;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("Dashboard", "Admin");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddMember(int community_id, int user_id, string role = "member")
        {
            try
            {
                EventsService.AddMember(community_id, user_id, role);
                TempData["Success"] = "Member added successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Members", "Community", new { community_id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveMember(int community_id, int user_id)
        {
            try
            {
                EventsService.RemoveMember(community_id, user_id);
                TempData["Success"] = "Member removed successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }

            return RedirectToAction("Members", "Community", new { community_id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeRole(int community_id, int user_id, string new_role)
        {
            try
            {
                EventsService.ChangeRole(community_id, user_id, new_role);
                TempData["Success"] = "Role updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }

            return RedirectToAction("Members", "Community", new { community_id });
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            if (CurrentUserId() == 0)
                return RedirectToAction("Login", "Account");

            DataTable dt = EventsService.GetCommunityById(id);

            if (dt == null || dt.Rows.Count == 0)
            {
                TempData["Error"] = "Community not found.";
                return RedirectToAction("MyCommunities");
            }

            var community = new Community
            {
                id = Convert.ToInt32(dt.Rows[0]["community_id"]),
                name = dt.Rows[0]["name"].ToString(),
                description = dt.Rows[0]["description"].ToString(),
                privacy = dt.Rows[0]["privacy"].ToString(),
                status = dt.Rows[0]["status"].ToString(),
                created_date = Convert.ToDateTime(
                dt.Rows[0]["created_date"]
                ).ToString("MMM dd, yyyy")
            };

            return View(community);
        }



        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (CurrentUserId() == 0)
                return RedirectToAction("Login", "Account");

            // TEMPORARILY SKIP ADMIN CHECK
            DataTable dt = EventsService.GetCommunityById(id);
            if (dt == null || dt.Rows.Count == 0)
            {
                TempData["Error"] = "Community not found.";
                return RedirectToAction("Dashboard", "Admin");
            }

            var community = new Community
            {
                id = Convert.ToInt32(dt.Rows[0]["community_id"]),
                name = dt.Rows[0]["name"].ToString(),
                description = dt.Rows[0]["description"].ToString(),
                privacy = dt.Rows[0]["privacy"].ToString()
            };

            return View(community);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Community model)
        {
            try
            {
                if (CurrentUserId() == 0)
                    return RedirectToAction("Login", "Account");

                // TEMPORARILY SKIP ADMIN CHECK
                if (string.IsNullOrWhiteSpace(model.name))
                {
                    ViewBag.Message = "Community name is required.";
                    return View(model);
                }

                EventsService.UpdateCommunity(model);
                TempData["Success"] = "Community updated successfully.";
                return RedirectToAction("Dashboard", "Admin");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error: " + ex.Message;
                return View(model);
            }
        }
        
        [HttpGet]
        public JsonResult GetAllCommunities()
        {
            try
            {
                if (CurrentUserId() == 0)
                    return Json(new { success = false, message = "Session expired." }, JsonRequestBehavior.AllowGet);

                DataTable response = EventsService.GetAllCommunities();

                if (response != null && response.Rows.Count > 0)
                    return Json(new { success = true, data = DataTableToList.Convert(response) }, JsonRequestBehavior.AllowGet);

                return Json(new { success = false, message = "No communities found." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET /Community/GetJoinedCommunities
        [HttpGet]
        public JsonResult GetJoinedCommunities()
        {
            try
            {
                if (CurrentUserId() == 0)
                    return Json(new { success = false, message = "Session expired." }, JsonRequestBehavior.AllowGet);

                DataTable response = EventsService.GetJoinedCommunities(CurrentUserId());

                if (response != null && response.Rows.Count > 0)
                    return Json(new { success = true, data = DataTableToList.Convert(response) }, JsonRequestBehavior.AllowGet);

                return Json(new { success = false, message = "You have not joined any communities yet." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET /Community/GetCommunitiesCreatedBy
        [HttpGet]
        public JsonResult GetCommunitiesCreatedBy()
        {
            try
            {
                if (CurrentUserId() == 0)
                    return Json(new { success = false, message = "Session expired." }, JsonRequestBehavior.AllowGet);

                DataTable response = EventsService.GetCommunitiesCreatedBy(CurrentUserId());

                if (response != null && response.Rows.Count > 0)
                    return Json(new { success = true, data = DataTableToList.Convert(response) }, JsonRequestBehavior.AllowGet);

                return Json(new { success = false, message = "You have not created any communities yet." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET /Community/GetNoticesByUserCommunities
        [HttpGet]
        public JsonResult GetNoticesByUserCommunities()
        {
            try
            {
                if (CurrentUserId() == 0)
                    return Json(new { success = false, message = "Session expired." }, JsonRequestBehavior.AllowGet);

                DataTable response = EventsService.GetNoticesByUserCommunities(CurrentUserId());

                if (response != null && response.Rows.Count > 0)
                    return Json(new { success = true, data = DataTableToList.Convert(response) }, JsonRequestBehavior.AllowGet);

                return Json(new { success = false, message = "No notices found." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET /Community/GetEventsByUserCommunities
        [HttpGet]
        public JsonResult GetEventsByUserCommunities()
        {
            try
            {
                if (CurrentUserId() == 0)
                    return Json(new { success = false, message = "Session expired." }, JsonRequestBehavior.AllowGet);

                DataTable response = EventsService.GetEventsByUserCommunities(CurrentUserId());

                if (response != null && response.Rows.Count > 0)
                    return Json(new { success = true, data = DataTableToList.Convert(response) }, JsonRequestBehavior.AllowGet);

                return Json(new { success = false, message = "No events found across your communities." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                if (CurrentUserId() == 0)
                    return RedirectToAction("Login", "Account");

                EventsService.DeleteCommunities(id);
                TempData["Success"] = "Community deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Dashboard", "Admin");
        }

        [HttpGet]
        public ActionResult ConfirmDelete(int id)
        {
            if (CurrentUserId() == 0)
                return RedirectToAction("Login", "Account");

            DataTable dt = EventsService.GetCommunityById(id);

            if (dt == null || dt.Rows.Count == 0)
            {
                TempData["Error"] = "Community not found.";
                return RedirectToAction("Dashboard", "Admin");
            }

            var community = new Community
            {
                id = Convert.ToInt32(dt.Rows[0]["community_id"]),
                name = dt.Rows[0]["name"].ToString()
            };

            return View(community);
        }



        public ActionResult JoinOrCreateCommunityForm()
        {
            return View();
        }


       
    }


}