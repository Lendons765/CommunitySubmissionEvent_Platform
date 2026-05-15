using Community_Event_Submission_Platform.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Community_Event_Submission_Platform.Service
{
    public class CommunityService
    {
        public static Dictionary<string, string> parameters = new Dictionary<string, string>();

        // ─── CREATE COMMUNITY ─────────────────────────────────────────────────

        public static DataTable CreateCommunity(Community response)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@name",         response.name },
                    { "@description",  response.description },
                    { "@invite_code",  response.invite_code ?? "" },
                    { "@created_by",   response.created_by.ToString() },
                    { "@created_date", response.created_date }
                };
                var query = @"INSERT INTO communities
                             (name, description, invite_code, created_by, created_date) 
                             VALUES (@name, @description, @invite_code, @created_by, @created_date)";
                SqlRequest.ExecuteQuery(query, parameters);
                return GetCommunityByUserId(response.created_by);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ─── GET ALL COMMUNITIES ──────────────────────────────────────────────

        public static DataTable GetAllCommunities()
        {
            try
            {
                parameters.Clear();
                var query = @"SELECT c.community_id, c.name, c.description, c.invite_code,
                             c.created_date, c.deleted_date,
                             u.firstname, u.lastname
                              FROM communities c
                              INNER JOIN users u ON c.created_by = u.id
                              WHERE c.deleted_date IS NULL
                              ORDER BY c.created_date DESC";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ─── GET COMMUNITY BY USER ID ─────────────────────────────────────────

        public static DataTable GetCommunityByUserId(int id)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@created_by", id.ToString() }
                };
                var query = @"SELECT * FROM communities 
                          WHERE created_by = @created_by
                          AND deleted_date IS NULL";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ─── GET COMMUNITY BY INVITE CODE ────────────────────────────────────

        public static DataTable GetCommunityByInviteCode(string invite_code)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@invite_code", invite_code }
                };
                var query = @"SELECT * FROM communities WHERE invite_code = @invite_code";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ─── JOIN COMMUNITY ───────────────────────────────────────────────────

        public static DataTable JoinCommunity(CommunityMember response)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@community_id", response.community_id.ToString() },
                    { "@user_id",      response.user_id.ToString() },
                    { "@role",         response.role ?? "member" },
                    { "@joined_date",  response.joined_date }
                };
                var query = @"INSERT INTO community_members
                             (community_id, user_id, role, joined_date) 
                             VALUES (@community_id, @user_id, @role, @joined_date)";
                SqlRequest.ExecuteQuery(query, parameters);
                return GetMembersByCommunityId(response.community_id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable GetJoinedCommunitiesByUserId(int user_id)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@user_id", user_id.ToString() }
                };
                var query = @"SELECT c.community_id, c.name, c.description, c.invite_code,
                             c.created_date, cm.joined_date, cm.role,
                             u.firstname, u.lastname
                              FROM community_members cm
                              INNER JOIN communities c ON cm.community_id = c.community_id
                              INNER JOIN users u ON c.created_by = u.id
                              WHERE cm.user_id = @user_id
                              AND c.deleted_date IS NULL";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable GetEventsByCommunityId(int community_id)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@community_id", community_id.ToString() }
                };
                var query = @"SELECT e.title, e.event_date, e.status
                              FROM event_submission e
                              INNER JOIN community_members cm ON e.submitter_id = cm.user_id
                              WHERE cm.community_id = @community_id
                              AND e.status IS NOT NULL
                              ORDER BY e.event_date ASC";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ─── GET MEMBERS BY COMMUNITY ID ─────────────────────────────────────

        public static DataTable GetMembersByCommunityId(int community_id)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@community_id", community_id.ToString() }
                };
                var query = @"SELECT cm.id, cm.community_id, cm.user_id, 
                                     cm.role, cm.joined_date, cm.attended,
                                     u.firstname, u.lastname
                              FROM community_members cm
                              INNER JOIN users u ON cm.user_id = u.id
                              WHERE cm.community_id = @community_id";
                return SqlRequest.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static DataTable UpdateCommunity(string community_id, string name, string description, string invite_code)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@community_id",  community_id },
                    { "@name",          name },
                    { "@description",   description },
                    { "@invite_code",   invite_code },
                    { "@modified_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };
                var query = @"UPDATE communities 
                              SET name          = @name,
                                  description   = @description,
                                  invite_code   = @invite_code,
                                  modified_date = @modified_date
                              WHERE community_id = @community_id";
                SqlRequest.ExecuteQuery(query, parameters);
                return GetAllCommunities();
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ─── DELETE COMMUNITY (soft delete) ──────────────────────────────────

        public static DataTable DeleteCommunity(string community_id)
        {
            try
            {
                parameters.Clear();
                parameters = new Dictionary<string, string>
                {
                    { "@community_id", community_id },
                    { "@deleted_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };
                var query = @"UPDATE communities 
                              SET deleted_date = @deleted_date
                              WHERE community_id = @community_id";
                SqlRequest.ExecuteQuery(query, parameters);
                return GetAllCommunities();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}