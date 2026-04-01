//-------------------------------- Team Member Delete Fuction ----------------------------------------

// ---------------------- Function Start -----------------------

//CREATE OR REPLACE FUNCTION public.delete_teammember(
//p_teammemberid integer,
//p_date timestamp without time zone)
//    RETURNS boolean
//    LANGUAGE 'plpgsql'
//    COST 100
//    VOLATILE PARALLEL UNSAFE
//AS $BODY$
//BEGIN
//    UPDATE public."SEC_TeamMember"
//    SET "DeletedAt" = p_date,
//	"ModifiedDate" = p_date
//    WHERE "TeamMemberID" = p_teammemberid;

//IF FOUND THEN
//        RETURN TRUE;
//ELSE
//    RETURN FALSE;
//END IF;
//END;
//$BODY$;

// ---------------------- Function End -----------------------

// ---------------------------- 2 ---------------------

//-------------------------------- Get Active Team Member Fuction ----------------------------------------

// ---------------------- Function Start -----------------------

//CREATE OR REPLACE FUNCTION public.get_active_teammember(
//    p_name character varying,
//    p_email character varying,
//    p_roleid integer,
//    p_stateid integer,
//    p_cityid integer)
//    RETURNS TABLE("TeamMemberID" integer, "FullName" character varying, "Email" character varying, "BirthDate" timestamp without time zone, "RoleId" integer, "RoleName" character varying, "StateID" integer, "StateName" character varying, "CityID" integer, "CityName" character varying, "Address" character varying, "ContactNumber" character varying, "Description" character varying, "CreatedBy" integer, "CreatedDate" timestamp without time zone, "ModifiedBy" integer, "ModifiedDate" timestamp without time zone)
//    LANGUAGE 'plpgsql'
//    COST 100
//    VOLATILE PARALLEL UNSAFE
//    ROWS 1000

//AS $BODY$
//BEGIN
//    RETURN QUERY
//    SELECT 
//        tm."TeamMemberID",
//        tm."FullName",
//        tm."Email",
//        tm."BirthDate",
//        tm."RoleId",
//        r."RoleName",
//        tm."StateID",
//        s."name" as "StateName",
//        tm."CityID",
//        cs."name" as "CityName",
//        tm."Address",
//        tm."ContactNumber",
//        tm."Description",
//        tm."CreatedBy",
//        tm."CreatedDate",
//        tm."ModifiedBy",
//        tm."ModifiedDate"
//    FROM 
//        "SEC_TeamMember" tm
//    LEFT JOIN 
//        "MST_Role" r ON tm."RoleId" = r."RoleID"
//    LEFT JOIN 
//        "LOC_States" s ON tm."StateID" = s."id"
//	LEFT JOIN 
//        "LOC_Cities" cs ON tm."CityID" = cs."id"
//    WHERE 
//        tm."DeletedAt" IS NULL
//        AND (p_name IS NULL OR TRIM(tm."FullName") ILIKE '%' || TRIM(p_name) || '%')
//        AND (p_email IS NULL OR TRIM(tm."Email") ILIKE '%' || TRIM(p_email) || '%')
//        AND (p_roleid IS NULL OR tm."RoleId" = p_roleId)
//		AND (p_stateid IS NULL OR tm."StateID" = p_stateid)
//		AND (p_cityid IS NULL OR tm."CityID" = p_cityid)
//    GROUP BY 
//        tm."TeamMemberID",
//        tm."FullName",
//        tm."Email",
//        tm."BirthDate",
//        tm."RoleId",
//        r."RoleName",
//        tm."StateID",
//        s."name",
//        tm."CityID",
//        cs."name",
//        tm."Address",
//        tm."ContactNumber",
//        tm."Description",
//        tm."CreatedBy",
//        tm."CreatedDate",
//        tm."ModifiedBy",
//        tm."ModifiedDate";
//END;
//$BODY$;

// ---------------------- Function End -----------------------


// ---------------------------- 3 ---------------------

//-------------------------------- Get All Active Team Member Fuction ----------------------------------------

// ---------------------- Function Start -----------------------

//CREATE OR REPLACE FUNCTION public.get_all_active_teams(
//    )
//    RETURNS TABLE("TeamMemberID" integer, "Email" character varying, "FullName" character varying, "CreatedBy" integer, "CreatedDate" timestamp without time zone, "ModifiedBy" integer, "ModifiedDate" timestamp without time zone, "DeletedAt" timestamp without time zone, "IsEmailVerify" boolean, "IsPasswordChange" boolean, "TwoFactorKey" character varying)
//    LANGUAGE 'plpgsql'
//    COST 100
//    VOLATILE PARALLEL UNSAFE
//    ROWS 1000

//AS $BODY$
//BEGIN
//    RETURN QUERY
//    SELECT
//        t."TeamMemberID",  -- Ensure correct casing and column name
//        t."Email",
//        t."FullName",
//        t."CreatedBy",  -- Ensure this matches the correct data type (integer)
//        t."CreatedDate",
//        t."ModifiedBy",  -- Ensure this matches the correct data type (integer)
//        t."ModifiedDate",
//        t."DeletedAt",
//        t."IsEmailVerify",
//        t."IsPasswordChange",
//        t."TwoFactorKey"
//    FROM
//        public."SEC_TeamMember" t
//    WHERE
//        t."DeletedAt" IS NULL;
//END;
//$BODY$;

// ---------------------- Function End -----------------------

// ---------------------------- 4 ---------------------

//-------------------------------- Get Team Member Details By Email Fuction ----------------------------------------

// ---------------------- Function Start -----------------------

//CREATE OR REPLACE FUNCTION public.get_teammemberdetails_by_email(
//    email_param text)
//    RETURNS TABLE("TeamMemberID" integer, "Email" character varying, "Password" character varying, "IsPasswordChange" boolean, "IsEmailVerify" boolean, "DeletedAt" timestamp without time zone, "RoleId" integer, "FullName" character varying, "TwoFactorKey" character varying)
//    LANGUAGE 'plpgsql'
//    COST 100
//    VOLATILE PARALLEL UNSAFE
//    ROWS 1000

//AS $BODY$
//BEGIN
//    RETURN QUERY
//    SELECT 
//        tm."TeamMemberID",
//        tm."Email",
//        tm."Password",
//        tm."IsPasswordChange",
//        tm."IsEmailVerify",
//        tm."DeletedAt",
//        tm."RoleId",
//        tm."FullName",
//        tm."TwoFactorKey"
//    FROM public."SEC_TeamMember" tm
//    WHERE tm."Email" = email_param AND tm."DeletedAt" IS NULL
//    ORDER BY tm."DeletedAt" DESC NULLS LAST;
//END;
//$BODY$;

// ---------------------- Function End -----------------------

// ---------------------------- 5 ---------------------

//-------------------------------- Get Team Member Menu Items Fuction ----------------------------------------

// ---------------------- Function Start -----------------------

//CREATE OR REPLACE FUNCTION public.getteammembermenuitems(
//    p_roleid integer)
//    RETURNS TABLE("MenuID" integer, "MenuName" text, "Description" text, "Url" text, "Sequence" integer, "ContollerAction" text, "IsParenr" boolean, "ParentId" integer)
//    LANGUAGE 'plpgsql'
//    COST 100
//    VOLATILE PARALLEL UNSAFE
//    ROWS 1000

//AS $BODY$
//BEGIN
//    RETURN QUERY
//    SELECT m."MenuID", m."MenuName"::text, m."Description"::text, m."Url"::text, m."Sequence", m."ContollerAction"::text, m."IsParent", m."ParentId"
//    FROM "ROL_RoleWiseMenu" rwm
//    LEFT JOIN "MST_Menu" m ON rwm."MenuId" = m."MenuID"
//    WHERE rwm."RoleId" = getteammembermenuitems.p_roleId  -- Qualify the parameter with function name
//    ORDER BY m."Sequence";
//END;
//$BODY$;

// ---------------------- Function End -----------------------

// ---------------------------- 6 ---------------------

//-------------------------------- Team Member Add Update Fuction ----------------------------------------

// ---------------------- Function Start -----------------------

//CREATE OR REPLACE FUNCTION public.team_add_update(
//    p_teamid integer,
//    p_fullname text,
//    p_email text,
//    p_password_hash text,
//p_twofactorkey text,
//p_contactnumber text,
//    p_birthdate timestamp without time zone,
//    p_roleid integer,
//    p_stateid integer,
//    p_cityid integer,
//    p_address text,
//    p_date timestamp without time zone)
//    RETURNS integer
//    LANGUAGE 'plpgsql'
//    COST 100
//    VOLATILE PARALLEL UNSAFE
//AS $BODY$
//DECLARE
//    new_team_member_id INT;
//BEGIN
//    -- If TeamId is 0 or NULL, insert a new record
//    IF p_teamid IS NULL OR p_teamid = 0 THEN
//        INSERT INTO public."SEC_TeamMember"(
//            "FullName",
//            "Email",
//            "Password",
//            "TwoFactorKey",
//            "ContactNumber",
//            "BirthDate",
//            "RoleId",
//            "StateID",
//            "CityID",
//            "Address",
//            "CreatedDate",
//            "ModifiedDate"
//        )
//        VALUES(
//            p_fullname,
//            p_email,
//            p_password_hash,
//            p_twofactorkey,
//            p_contactnumber,
//p_birthdate,
//p_roleid,
//p_stateid,
//p_cityid,
//p_address,
//p_date,
//            p_date-- Set CreatedDate and ModifiedDate to the same value when inserting
//        )
//        RETURNING "TeamMemberID" INTO new_team_member_id;

//--Otherwise, update the existing record
//    ELSE
//        UPDATE public."SEC_TeamMember"
//        SET
//            "FullName" = p_fullname,
//            "Email" = p_email,
//            "ContactNumber" = p_contactnumber,
//            "BirthDate" = p_birthdate,
//            "RoleId" = p_roleid,
//            "StateID" = p_stateid,
//            "CityID" = p_cityid,
//            "Address" = p_address,
//            "ModifiedDate" = p_date  -- Only update ModifiedDate on an update
//        WHERE 
//            "TeamMemberID" = p_teamid;

//--Set the returning ID to the updated team member's ID
//        new_team_member_id := p_teamid;
//END IF;

//--Return the ID of the inserted or updated team member
//    RETURN new_team_member_id;
//END;
//$BODY$;

// ---------------------- Function End -----------------------

// ---------------------------- 7 ---------------------

//-------------------------------- Team Member Password Update Fuction ----------------------------------------

// ---------------------- Function Start -----------------------

//CREATE OR REPLACE FUNCTION public.teammember_password(
//    action text,
//    teammemberemail character varying,
//    newpassword character varying,
//    p_date timestamp without time zone)
//    RETURNS boolean
//    LANGUAGE 'plpgsql'
//    COST 100
//    VOLATILE PARALLEL UNSAFE
//AS $BODY$
//DECLARE
//    rows_updated INT;
//success boolean := false;
//BEGIN

//    IF action = '1' THEN
//        UPDATE "SEC_TeamMember"
//        SET "Password" = newpassword,
//            "ModifiedDate" = p_date,
//			"IsPasswordChange" = false
//        WHERE "Email" = teammemberemail;

//GET DIAGNOSTICS rows_updated = ROW_COUNT;

//success:= (rows_updated > 0);

//ELSIF action = '2' THEN
//        UPDATE "SEC_TeamMember"
//        SET "Password" = newpassword,
//            "ModifiedDate" = p_date,
//			"IsPasswordChange" = true
//        WHERE "Email" = teammemberemail;

//GET DIAGNOSTICS rows_updated = ROW_COUNT;

//success:= (rows_updated > 0);

//ELSE
//    success := false;
//END IF;

//RETURN success;
//EXCEPTION
//    WHEN OTHERS THEN
//        -- Handle exceptions and set success to false
//        RAISE NOTICE 'Exception occurred: %', SQLERRM;
//RETURN false;
//END;
//$BODY$;

// ---------------------- Function End -----------------------
