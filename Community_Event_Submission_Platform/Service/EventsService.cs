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
    }

       
}