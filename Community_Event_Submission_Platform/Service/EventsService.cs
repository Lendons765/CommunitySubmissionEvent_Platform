using Community_Event_Submission_Platform.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Community_Event_Submission_Platform.Service
{
    public class EventsService
    {
        public static Dictionary<string, string> parameters = new Dictionary<string, string>();

        public static DataTable CreateEvent(Events response)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@title", response.title },
                    { "@description", response.description },
                    { "@category", response.category },
                    { "@event_date", response.event_date },
                    { "@event_time", response.event_time },
                    { "@location", response.location },
                    { "@user_id", response.id.ToString() },
                    { "@image_url", response.image_path ?? "" }
                };

                var query = @"INSERT INTO event_submission 
                             (title, description, category, location, image_url, event_date, event_time, status, submitter_id) 
                             VALUES (@title, @description, @category, @location, @image_url, @event_date, @event_time, 'published', @user_id)";
                SqlRequest.ExecuteQuery(query, parameters);
                return GetEventByUserId(Convert.ToInt32(response.id));
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable GetAllEvents()
        {
            try
            {
                string query = "SELECT * FROM event_submission WHERE status IS NOT NULL";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable GetAllUsers()
        {
            try
            {
                parameters.Clear();
                string query = @"SELECT * FROM users 
                         WHERE deleted_date IS NULL 
                         ORDER BY created_date DESC";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        public static void DeleteUser(int userId)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@user_id", userId.ToString() },
                    { "@deleted_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                string query = @"UPDATE users 
                         SET deleted_date = @deleted_date 
                         WHERE id = @user_id";

                SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        public static void DeleteCommunity(int communityid)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityid.ToString() },
                    { "@deleted_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                string query = @"UPDATE communities
                         SET deleted_date = @deleted_date 
                         WHERE id = @community_id";

                SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        public static void Delete(int id)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@id", id.ToString() }
                };

                string query = @"
                UPDATE communities
                SET deleted_date = GETDATE()
                WHERE community_id = @id";

                SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }



        public static void EditUser(int userId, string firstname, string lastname, string email, string role)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@user_id",       userId.ToString() },
                    { "@firstname",     firstname },
                    { "@lastname",      lastname },
                    { "@email",         email },
                    { "@role",          role },
                    { "@modified_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                string query = @"UPDATE users 
                         SET firstname     = @firstname,
                             lastname      = @lastname,
                             email         = @email,
                             role          = @role,
                             modified_date = @modified_date
                         WHERE id = @user_id";

                SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }


        public static DataTable GetEventByUserId(int id)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@user_id", id.ToString() }
                };
                var query = @"Select * from event_submission where submitter_id = @user_id";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable UpdateEvent(Events response)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@event_id",    response.id.ToString() },
                    { "@title",       response.title },
                    { "@description", response.description },
                    { "@category",    response.category },
                    { "@event_date",  response.event_date },
                    { "@event_time",  response.event_time },
                    { "@location",    response.location },
                    { "@image_url",   response.image_path ?? "" }
                };

                var query = @"UPDATE event_submission 
                      SET title = @title, 
                          description = @description, 
                          category = @category, 
                          location = @location, 
                          image_url = @image_url, 
                          event_date = @event_date, 
                          event_time = @event_time 
                      WHERE event_id = @event_id";

                SqlRequest.ExecuteQuery(query, parameters);
                return GetEventByUserId(Convert.ToInt32(response.id));
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable DeleteEvent(int event_id)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@event_id", event_id.ToString() }
                };

                var query = @"DELETE FROM event_submission 
                      WHERE event_id = @event_id";

                SqlRequest.ExecuteQuery(query, parameters);
                return GetAllEvents();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable GetEventById(int event_id)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@event_id", event_id.ToString() }
                };

                string query = "SELECT * FROM event_submission WHERE event_id = @event_id";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable CreateCommunity(Community response)
        {
            try
            {
                // Generate invite code here in the service
                string inviteCode = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

                var parameters = new Dictionary<string, string>
                {
                    { "@name",          response.name },
                    { "@description",   response.description },
                    { "@privacy",       response.privacy ?? "public" },
                    { "@created_by",    response.created_by.ToString() },
                    { "@status",        "active" },
                    { "@invite_code",   inviteCode },
                    { "@created_date",  DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "@modified_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                SqlRequest.ExecuteQuery(@"
                    INSERT INTO communities
                        (name, description, privacy, created_by, status, invite_code, created_date, modified_date)
                    VALUES
                        (@name, @description, @privacy, @created_by, @status, @invite_code, @created_date, @modified_date)",
                    parameters);

                // Fetch the community_id that was just inserted
                var idParams = new Dictionary<string, string>
                {
                    { "@created_by", response.created_by.ToString() }
                };

                DataTable idResult = SqlRequest.ExecuteQuery(
                    "SELECT TOP 1 community_id FROM communities WHERE created_by = @created_by ORDER BY created_date DESC",
                    idParams);

                if (idResult != null && idResult.Rows.Count > 0)
                {
                    int newCommunityId = Convert.ToInt32(idResult.Rows[0]["community_id"]);

                    // Store the generated invite code back on the model so the controller can read it
                    

                    var memberParams = new Dictionary<string, string>
                    {
                        { "@community_id", newCommunityId.ToString() },
                        { "@user_id",      response.created_by.ToString() },
                        { "@role",         "admin" },
                        { "@joined_date",  DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                    };

                    SqlRequest.ExecuteQuery(@"
                    INSERT INTO community_members (community_id, user_id, role, joined_date)
                    VALUES (@community_id, @user_id, @role, @joined_date)",
                        memberParams);
                }

                return GetAllCommunities();
            }
            catch (Exception) { throw; }
        }

        // ── UPDATE ────────────────────────────────────────────────────────
        public static DataTable UpdateCommunity(Community response)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id",  response.id.ToString() },
                    { "@name",          response.name },
                    { "@description",   response.description },
                    { "@privacy",       response.privacy ?? "public" },
                    { "@modified_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                SqlRequest.ExecuteQuery(@"
                    UPDATE communities
                    SET    name           = @name,
                           description   = @description,
                           privacy       = @privacy,
                           modified_date = @modified_date
                    WHERE  community_id   = @community_id
                    AND    deleted_date   IS NULL",
                    parameters);

                return GetAllCommunities();
            }
            catch (Exception) { throw; }
        }

        // ── SOFT DELETE ───────────────────────────────────────────────────
        public static DataTable DeleteCommunities(int communityId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@deleted_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };
                SqlRequest.ExecuteQuery(@"
                    UPDATE communities
                    SET    deleted_date = @deleted_date
                    WHERE  community_id = @community_id",
                    parameters);
                return GetAllCommunities();
            }
            catch (Exception) { throw; }
        }


       


        // ── ALL APPROVED COMMUNITIES  (public listing) ────────────────────
        public static DataTable GetAllCommunities()
        {
            try
            {
                var parameters = new Dictionary<string, string>();

                string query = @"
                   SELECT *
                FROM communities
                WHERE deleted_date IS NULL
                ORDER BY created_date DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── GET SINGLE COMMUNITY BY ID ────────────────────────────────────
        public static DataTable GetCommunityById(int communityId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() }
                };

                string query = @"
                    SELECT *
                    FROM   communities
                    WHERE  community_id = @community_id
                    AND    deleted_date IS NULL";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── COMMUNITIES CREATED BY A USER ─────────────────────────────────
        // Returns ALL statuses (pending / approved / rejected) so the creator
        // can manage their own communities from the Admin Dashboard.
        public static DataTable GetCommunitiesCreatedBy(int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@created_by", userId.ToString() }
                };

                string query = @"
                    SELECT   community_id,
                             name,
                             description,
                             privacy,
                             status,
                             invite_code,
                             created_date,
                             modified_date
                    FROM     communities
                    WHERE    created_by   = @created_by
                    AND      deleted_date IS NULL
                    ORDER BY created_date DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── PENDING COMMUNITIES  (system-level reporting) ─────────────────
        public static DataTable GetPendingCommunities()
        {
            try
            {
                var parameters = new Dictionary<string, string>();

                string query = @"
                    SELECT   c.*, u.firstname, u.lastname, u.email
                    FROM     communities c
                    JOIN     users       u ON c.created_by = u.id
                    WHERE    c.status       = 'pending'
                    AND      c.deleted_date IS NULL
                    ORDER BY c.created_date DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── GET COMMUNITY BY CREATOR  (TOP 1 — most recent) ───────────────
        public static DataTable GetCommunityByUserId(int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@created_by", userId.ToString() }
                };

                string query = @"
                    SELECT   TOP 1 *
                    FROM     communities
                    WHERE    created_by   = @created_by
                    AND      deleted_date IS NULL
                    ORDER BY created_date DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── USER ROLE IN COMMUNITY ────────────────────────────────────────
        // Returns "admin", "member", or null if not a member.
        public static string GetUserRoleInCommunity(int communityId, int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@user_id",      userId.ToString() }
                };

                DataTable result = SqlRequest.ExecuteQuery(@"
                    SELECT role FROM community_members
                    WHERE  community_id = @community_id
                    AND    user_id      = @user_id",
                    parameters);

                if (result != null && result.Rows.Count > 0)
                    return result.Rows[0]["role"].ToString();

                return null;
            }
            catch (Exception) { throw; }
        }


        public static bool IsUserMember(int communityId, int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@user_id",      userId.ToString() }
                };

                DataTable result = SqlRequest.ExecuteQuery(@"
                    SELECT COUNT(1) FROM community_members
                    WHERE  community_id = @community_id
                    AND    user_id      = @user_id",
                    parameters);

                if (result != null && result.Rows.Count > 0)
                    return Convert.ToInt32(result.Rows[0][0]) > 0;

                return false;
            }
            catch (Exception) { throw; }
        }

        // ════════════════════════════════════════════════════════════════════
        //  MEMBER MANAGEMENT
        // ════════════════════════════════════════════════════════════════════

        // ── GET ALL MEMBERS OF A COMMUNITY ────────────────────────────────
        public static DataTable GetCommunityMembers(int communityId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() }
                };

                string query = @"
                    SELECT   cm.id,
                             cm.community_id,
                             cm.user_id,
                             cm.role,
                             cm.attended,
                             cm.joined_date,
                             u.firstname,
                             u.lastname,
                             u.email
                    FROM     community_members cm
                    JOIN     users             u  ON cm.user_id = u.id
                    WHERE    cm.community_id = @community_id
                    ORDER BY cm.role DESC, cm.joined_date ASC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── ADD MEMBER  (admin manually adds a user) ──────────────────────
        public static DataTable AddMember(int communityId, int userId, string role = "member")
        {
            try
            {
                // Check if user exists
                var userCheck = new Dictionary<string, string>
                {
                    { "@user_id", userId.ToString() }
                };

                DataTable userResult = SqlRequest.ExecuteQuery(
                    "SELECT id FROM users WHERE id = @user_id AND deleted_date IS NULL",
                    userCheck);

                if (userResult == null || userResult.Rows.Count == 0)
                    throw new Exception($"User ID {userId} does not exist.");

                if (IsUserMember(communityId, userId))
                    throw new Exception("User is already a member of this community.");

                string safeRole = role == "admin" ? "admin" : "member";

                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@user_id",      userId.ToString() },
                    { "@role",         safeRole },
                    { "@joined_date",  DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                SqlRequest.ExecuteQuery(@"
            INSERT INTO community_members (community_id, user_id, role, joined_date)
            VALUES (@community_id, @user_id, @role, @joined_date)",
                    parameters);

                return GetCommunityMembers(communityId);
            }
            catch (Exception) { throw; }
        }

        // ── REMOVE MEMBER ─────────────────────────────────────────────────
        public static DataTable RemoveMember(int communityId, int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@user_id",      userId.ToString() }
                };

                SqlRequest.ExecuteQuery(@"
                    DELETE FROM community_members
                    WHERE  community_id = @community_id
                    AND    user_id      = @user_id",
                    parameters);

                return GetCommunityMembers(communityId);
            }
            catch (Exception) { throw; }
        }

        // ── CHANGE MEMBER ROLE ────────────────────────────────────────────
        public static DataTable ChangeRole(int communityId, int userId, string newRole)
        {
            try
            {
                string safeRole = newRole == "admin" ? "admin" : "member";

                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@user_id",      userId.ToString() },
                    { "@role",         safeRole }
                };

                SqlRequest.ExecuteQuery(@"
                    UPDATE community_members
                    SET    role         = @role
                    WHERE  community_id = @community_id
                    AND    user_id      = @user_id",
                    parameters);

                return GetCommunityMembers(communityId);
            }
            catch (Exception) { throw; }
        }

        // ── JOIN VIA INVITE CODE ──────────────────────────────────────────
        public static DataTable JoinCommunity(string invite_code, int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@invite_code", invite_code }
                };

                DataTable result = SqlRequest.ExecuteQuery(
                    "SELECT * FROM communities WHERE invite_code = @invite_code AND deleted_date IS NULL",
                    parameters);

                if (result.Rows.Count == 0)
                    throw new Exception("Invalid invite code.");

                string status = result.Rows[0]["status"].ToString();

                if (status == "pending")
                    throw new Exception("This community is awaiting approval and cannot be joined yet.");

                if (status == "rejected")
                    throw new Exception("This community has been rejected and is no longer available.");

                int communityId = Convert.ToInt32(result.Rows[0]["community_id"]);

                if (IsUserMember(communityId, userId))
                    throw new Exception("You are already a member of this community.");

                var joinParams = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@user_id",      userId.ToString() },
                    { "@role",         "member" },
                    { "@joined_date",  DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                SqlRequest.ExecuteQuery(@"
                    INSERT INTO community_members (community_id, user_id, role, joined_date)
                    VALUES (@community_id, @user_id, @role, @joined_date)",
                    joinParams);

                return result;
            }
            catch (Exception) { throw; }
        }

        // ── MARK ATTENDED ─────────────────────────────────────────────────
        public static void MarkAttended(int communityId, int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@user_id",      userId.ToString() }
                };

                SqlRequest.ExecuteQuery(@"
                    UPDATE community_members
                    SET    attended     = 1
                    WHERE  community_id = @community_id
                    AND    user_id      = @user_id",
                    parameters);
            }
            catch (Exception) { throw; }
        }

        // ── COMMUNITIES A USER HAS JOINED ─────────────────────────────────
        public static DataTable GetCommunitiesByUser(int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@user_id", userId.ToString() }
                };

                string query = @"
                    SELECT   c.community_id,
                             c.name,
                             c.description,
                             c.privacy,
                             cm.role,
                             cm.attended,
                             cm.joined_date
                    FROM     communities       c
                    JOIN     community_members cm ON c.community_id = cm.community_id
                    WHERE    cm.user_id     = @user_id
                    AND      c.deleted_date IS NULL
                    AND      c.status       = 'active'
                    ORDER BY cm.joined_date  DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── JOINED COMMUNITIES  (JSON endpoint version with is_owner flag) ─
        public static DataTable GetJoinedCommunities(int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@user_id", userId.ToString() }
                };

                string query = @"
                    SELECT   c.community_id,
                             c.name        AS community_name,
                             c.description AS community_description,
                             c.privacy     AS community_privacy,
                             c.status,
                             c.created_date,
                             cm.role,
                             CASE 
                                WHEN c.created_by = @user_id THEN 1 
                                ELSE 0 
                             END AS is_owner
                    FROM     communities c
                    JOIN     community_members cm 
                           ON c.community_id = cm.community_id
                    WHERE    cm.user_id = @user_id
                    AND      c.deleted_date IS NULL
                    ORDER BY c.created_date DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable GetNoticesByCommunity(int communityId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() }
                };

                string query = @"
                    SELECT   n.*,
                             u.firstname AS posted_by_firstname,
                             u.lastname  AS posted_by_lastname
                    FROM     community_notices n
                    JOIN     users             u ON n.posted_by = u.id
                    WHERE    n.community_id = @community_id
                    ORDER BY n.posted_at DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── GET PUBLISHED NOTICES  (member-facing — no expired) ───────────
        public static DataTable GetPublishedNotices(int communityId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() },
                    { "@now",          DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                string query = @"
                    SELECT   n.*,
                             u.firstname AS posted_by_firstname,
                             u.lastname  AS posted_by_lastname
                    FROM     community_notices n
                    JOIN     users             u ON n.posted_by = u.id
                    WHERE    n.community_id = @community_id
                    AND      n.is_published = 1
                    AND      (n.expires_at IS NULL OR n.expires_at = '' OR n.expires_at > @now)
                    ORDER BY n.priority DESC, n.posted_at DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── GET SINGLE NOTICE BY ID ───────────────────────────────────────
        public static DataTable GetNoticeById(int noticeId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@notice_id", noticeId.ToString() }
                };

                return SqlRequest.ExecuteQuery(
                    "SELECT * FROM community_notices WHERE id = @notice_id",
                    parameters);
            }
            catch (Exception) { throw; }
        }

        // ── NOTICES ACROSS ALL USER'S COMMUNITIES ─────────────────────────
        public static DataTable GetNoticesByUserCommunities(int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@user_id", userId.ToString() },
                    { "@now",     DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                string query = @"
                    SELECT   n.*,
                             c.name       AS community_name,
                             u.firstname  AS posted_by_firstname,
                             u.lastname   AS posted_by_lastname
                    FROM     community_notices  n
                    JOIN     communities        c  ON n.community_id = c.community_id
                    JOIN     community_members  cm ON c.community_id = cm.community_id
                    JOIN     users              u  ON n.posted_by    = u.id
                    WHERE    cm.user_id     = @user_id
                    AND      n.is_published = 1
                    AND      (n.expires_at IS NULL OR n.expires_at = '' OR n.expires_at > @now)
                    AND      c.deleted_date IS NULL
                    AND      c.status       = 'approved'
                    ORDER BY n.priority DESC, n.posted_at DESC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }


        public static DataTable GetEventsByCommunity(int communityId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@community_id", communityId.ToString() }
                };

                string query = @"
                    SELECT   *
                    FROM     events
                    WHERE    community_id = @community_id
                    AND      deleted_date IS NULL
                    ORDER BY event_date   ASC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }

        // ── EVENTS ACROSS ALL USER'S COMMUNITIES ──────────────────────────
        public static DataTable GetEventsByUserCommunities(int userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "@user_id", userId.ToString() }
                };

                string query = @"
                    SELECT   e.*,
                             c.name        AS community_name,
                             c.invite_code AS community_invite_code
                    FROM     events            e
                    JOIN     communities        c  ON e.community_id  = c.community_id
                    JOIN     community_members  cm ON c.community_id  = cm.community_id
                    WHERE    cm.user_id     = @user_id
                    AND      c.deleted_date IS NULL
                    AND      c.status       = 'approved'
                    ORDER BY e.event_date   ASC";

                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception) { throw; }
        }
    }

       
}