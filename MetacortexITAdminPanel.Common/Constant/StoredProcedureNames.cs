using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetacortexITAdminPanel.Common
{
    public class StoredProcedureNames
    {
        public static string GetAllActiveTeams => "SELECT * FROM get_all_active_teams();";
        public static string GetActiveTeamMember => "SELECT * FROM get_active_teammember(@p_name ,@p_email,@p_roleid,@p_stateid,@p_cityid);";
        public static string TeamAddUpdate => "SELECT team_add_update(@p_teamid, @p_fullname,@p_email, @p_password_hash, @p_twofactorkey, @p_contactnumber, @p_birthdate, @p_roleid, @p_stateid, @p_cityid, @p_address, @p_date);";
        public static string DeleteTeamMember => "SELECT delete_teammember(@p_teammemberid,@p_date);";
        public static string GetTeamMemberDetailsByEmail => "SELECT * from get_teammemberdetails_by_email(@email_param);";
        public static string TeamMemberPassword => "SELECT * FROM teammember_password(@action, @useremail, @newpassword,@p_date);";
        public static string GetUpdateTeamMemberPasswordByEmail => "SELECT * FROM sp_updateteammemberpasswordbyemail(@useremail, @newpassword, @p_date, @success);";
    }
}
