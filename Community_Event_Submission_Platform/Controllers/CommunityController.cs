using Community_Event_Submission_Platform._Helpers;
using Community_Event_Submission_Platform.Models;
using Community_Event_Submission_Platform.Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static Community_Event_Submission_Platform.Resources.AppSession;

namespace Community_Event_Submission_Platform.Controllers
{
    public class CommunityController : Controller
    {
        [SessionTimeout]
        public ActionResult JoinOrCreateCommunityForm()
        {
            if (Session["username"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Username = Session["username"].ToString();

            return View();
        }

        // ─── CREATE COMMUNITY ─────────────────────────────────────────────────

        [SessionTimeout]
        public ActionResult Create()
        {
            if (Session["username"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Username = Session["username"].ToString();


            return View();
        }

        [HttpPost]
        public ActionResult CreateCommunity(Community model)
        {
            if (Session["username"] == null)
                return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid)
                return View("Create", model);

            try
            {
                model.created_by = int.Parse(Session["id"].ToString());
                model.created_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                if (string.IsNullOrWhiteSpace(model.invite_code))
                    model.invite_code = GenerateInviteCode();

                System.Diagnostics.Debug.WriteLine("=== CreateCommunity ===");
                System.Diagnostics.Debug.WriteLine("name: " + model.name);
                System.Diagnostics.Debug.WriteLine("description: " + model.description);
                System.Diagnostics.Debug.WriteLine("invite_code: " + model.invite_code);
                System.Diagnostics.Debug.WriteLine("created_by: " + model.created_by);

                DataTable response = CommunityService.CreateCommunity(model);

                System.Diagnostics.Debug.WriteLine("response rows: " + (response?.Rows.Count.ToString() ?? "null"));

                if (response != null && response.Rows.Count > 0)
                {
                    TempData["SuccessMessage"] = "Community \"" + model.name + "\" created successfully!";
                    TempData["InviteCode"] = model.invite_code;
                }
                else
                {
                    TempData["ErrorMessage"] = "Community creation failed — response was empty.";
                }

                return RedirectToAction("MyCommunity", "Community");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("CreateCommunity ERROR: " + ex.ToString());
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return View("Create", model);
            }
        }

        // ─── JOIN COMMUNITY ───────────────────────────────────────────────────

        [SessionTimeout]
        public ActionResult Join()
        {
            if (Session["username"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Username = Session["username"].ToString();
            ViewBag.CommunityName = null;
            ViewBag.CommunityDescription = null;

            return View();
        }

        [HttpPost]
        public ActionResult JoinCommunity(JoinCommunity model)
        {
            if (Session["username"] == null)
                return RedirectToAction("Login", "Account");

            try
            {
                System.Diagnostics.Debug.WriteLine("=== JoinCommunity ===");
                System.Diagnostics.Debug.WriteLine("invite_code: " + model.invite_code);

                if (string.IsNullOrWhiteSpace(model.invite_code))
                {
                    ModelState.AddModelError("invite_code", "Please enter an invite code.");
                    return View("Join", model);
                }

                DataTable community = CommunityService.GetCommunityByInviteCode(model.invite_code.Trim().ToUpper());

                System.Diagnostics.Debug.WriteLine("community rows: " + (community?.Rows.Count.ToString() ?? "null"));

                if (community == null || community.Rows.Count == 0)
                {
                    ModelState.AddModelError("invite_code", "Invalid or expired invite code.");
                    ViewBag.CommunityName = null;
                    ViewBag.CommunityDescription = null;
                    return View("Join", model);
                }

                var member = new CommunityMember
                {
                    community_id = int.Parse(community.Rows[0]["community_id"].ToString()),
                    user_id = int.Parse(Session["id"].ToString()),
                    role = "user",
                    joined_date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                };

                DataTable response = CommunityService.JoinCommunity(member);

                System.Diagnostics.Debug.WriteLine("response rows: " + (response?.Rows.Count.ToString() ?? "null"));

                if (response != null && response.Rows.Count > 0)
                {
                    TempData["SuccessMessage"] = "You have joined \"" + community.Rows[0]["name"] + "\"!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Join failed — response was empty.";
                }

                return RedirectToAction("MyJoinedCommunity", "Community");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("JoinCommunity ERROR: " + ex.ToString());
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return View("Join", model);
            }
        }

        [SessionTimeout]
        public ActionResult MyCommunity()
        {
            if (Session["username"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Username = Session["username"].ToString();

            int userId = int.Parse(Session["id"].ToString());

            try
            {
                // Load communities created by this admin
                DataTable communities = CommunityService.GetCommunityByUserId(userId);

                System.Diagnostics.Debug.WriteLine("=== MyCommunity ===");
                System.Diagnostics.Debug.WriteLine("communities rows: " + (communities?.Rows.Count.ToString() ?? "null"));

                if (communities != null && communities.Rows.Count > 0)
                {
                    ViewBag.CommunityList = communities;

                    // Load members of the first (or only) community
                    int communityId = int.Parse(communities.Rows[0]["community_id"].ToString());

                    DataTable members = CommunityService.GetMembersByCommunityId(communityId);
                    System.Diagnostics.Debug.WriteLine("members rows: " + (members?.Rows.Count.ToString() ?? "null"));

                    if (members != null && members.Rows.Count > 0)
                        ViewBag.MemberList = members;

                    // Load events submitted by this user
                    DataTable events = EventsService.GetEventByUserId(userId);
                    System.Diagnostics.Debug.WriteLine("events rows: " + (events?.Rows.Count.ToString() ?? "null"));

                    if (events != null && events.Rows.Count > 0)
                        ViewBag.EventList = events;
                }
                else
                {
                    ViewBag.Message = "You have not created any communities yet.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("MyCommunity ERROR: " + ex.ToString());
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            return View();
        }

        // ─── MY JOINED COMMUNITY (Member Dashboard) ──────────────────────────

        [SessionTimeout]
        public ActionResult MyJoinedCommunity()
        {
            if (Session["username"] == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Username = Session["username"].ToString();

            int userId = int.Parse(Session["id"].ToString());

            try
            {
                // Load communities this user has joined (not created)
                DataTable communities = CommunityService.GetJoinedCommunitiesByUserId(userId);

                System.Diagnostics.Debug.WriteLine("=== MyJoinedCommunity ===");
                System.Diagnostics.Debug.WriteLine("communities rows: " + (communities?.Rows.Count.ToString() ?? "null"));

                if (communities != null && communities.Rows.Count > 0)
                {
                    ViewBag.CommunityList = communities;

                    int communityId = int.Parse(communities.Rows[0]["community_id"].ToString());

                    // Load all members of that community (view only)
                    DataTable members = CommunityService.GetMembersByCommunityId(communityId);
                    System.Diagnostics.Debug.WriteLine("members rows: " + (members?.Rows.Count.ToString() ?? "null"));

                    if (members != null && members.Rows.Count > 0)
                        ViewBag.MemberList = members;

                    // Load events of that community
                    DataTable events = CommunityService.GetEventsByCommunityId(communityId);
                    System.Diagnostics.Debug.WriteLine("events rows: " + (events?.Rows.Count.ToString() ?? "null"));

                    if (events != null && events.Rows.Count > 0)
                        ViewBag.EventList = events;
                }
                else
                {
                    ViewBag.Message = "You have not joined any community yet.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("MyJoinedCommunity ERROR: " + ex.ToString());
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            return View();
        }
        [HttpGet]
        public JsonResult GetAllCommunities()
        {
            try
            {
                DataTable response = CommunityService.GetAllCommunities();

                if (response != null && response.Rows.Count > 0)
                    return Json(new { success = true, data = DataTableToList.Convert(response) }, JsonRequestBehavior.AllowGet);

                return Json(new { success = false, message = "No communities found." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //[HttpGet]
        //public JsonResult GetAllCommunities()
        //{
        //    try
        //    {

        //        DataTable response = CommunityService.GetAllCommunities();

        //        if (response != null && response.Rows.Count > 0)
        //            return Json(new { success = true, data = DataTableToList.Convert(response) }, JsonRequestBehavior.AllowGet);

        //        return Json(new { success = false, message = "No communities found." }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
        //    }
        //}



        // ─── HELPERS ─────────────────────────────────────────────────────────

        private string GenerateInviteCode()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var rng = new Random();
            var part = new Func<string>(() =>
                new string(Enumerable.Range(0, 4)
                    .Select(_ => chars[rng.Next(chars.Length)])
                    .ToArray()));
            return $"{part()}-{part()}";
        }
    }
}