// ---------------------------- 1 ---------------------

//-------------------------------- Update Team Member Password By Email Store Producer ----------------------------------------

// ---------------------- Store Producer Start -----------------------

//CREATE OR REPLACE PROCEDURE public.sp_updateteammemberpasswordbyemail(
//IN useremail character varying,
//    IN newpassword character varying,
//    IN p_date timestamp without time zone,
//    OUT success boolean)
//LANGUAGE 'plpgsql'
//AS $BODY$
//DECLARE
//    password_updated INT;
//BEGIN
//    success := false;

//BEGIN
//        UPDATE "SEC_TeamMember"
//        SET "Password" = newPassword,
//		"IsPasswordChange" = false,
//		"ModifiedDate" = p_date
//        WHERE "Email" = userEmail;
//GET DIAGNOSTICS password_updated = ROW_COUNT;
//IF password_updated > 0 THEN
//            success := true;
//END IF;

//COMMIT;
//EXCEPTION
//    WHEN OTHERS THEN
//            ROLLBACK;
//success:= false;
//RAISE;
//END;
//END;
//$BODY$;

// ---------------------- Store Producer End -----------------------