//------------------------------------------------------------------------------------------------------------------------------------------------------------------
//Version 1.0.0
//------------------------------------------------------------------------------------------------------------------------------------------------------------------


//------------------------------------------------------------------------------------------------------------------------------------------------------------------
//  Meet Ponkiya 21/11/2024 -- 1.create table for propertyview  
//  Meet Ponkiya 21/11/2024 -- 2.create table for newsview
//  Meet Ponkiya 21/11/2024 -- 2.Change Datatype of propertyDescripition charectervarying to text
//  RAHUL SHAH 26/11/2024 -- 3.changed the datatype of DeviceID in DEC_Device Table from integer to character varying
// Rahul shah   27/11/2024  -- 4. added latitude and longitude columns in DEC_Device Table
//------------------------------------------------------------------------------------------------------------------------------------------------------------------



//----------------------------------------------------------------------   1. create table for propertyview  --------------------------------------------------------------------------------
//                                                          

/// Descption: 

//CREATE TABLE IF NOT EXISTS public."PRO_PropertyViews"
//(
//    "ViewID" SERIAL PRIMARY KEY,
//    "PropertyId" integer NOT NULL,
//    "UserId" integer NOT NULL,
//    "CreatedDate" timestamp without time zone NOT NULL,
//    CONSTRAINT "PropertyViews_PropertyId_fkey" FOREIGN KEY("PropertyId")
//        REFERENCES public."PRO_Property"("PropertyID") MATCH SIMPLE
//        ON UPDATE NO ACTION
//        ON DELETE NO ACTION,
//    CONSTRAINT "PropertyViews_UserId_fkey" FOREIGN KEY ("UserId")
//        REFERENCES public."SEC_User"("UserID") MATCH SIMPLE
//        ON UPDATE NO ACTION
//        ON DELETE NO ACTION
//);

///end
//----------------------------------------------------------------------   2. create table for newsview  --------------------------------------------------------------------------------
//                                                          
/// Descption: 

//CREATE TABLE IF NOT EXISTS public."NEWS_NewsViews"
//(
//    "ViewID" SERIAL PRIMARY KEY, --SERIAL already implies NOT NULL
//    "NewsId" integer NOT NULL,
//    "UserId" integer NOT NULL,
//    "CreatedDate" timestamp without time zone NOT NULL,
//    CONSTRAINT "NewsViews_NewsId_fkey" FOREIGN KEY("NewsId")
//        REFERENCES public."NEWS_News"("NewsID") MATCH SIMPLE
//        ON UPDATE NO ACTION
//        ON DELETE NO ACTION,
//    CONSTRAINT "NewsViews_UserId_fkey" FOREIGN KEY ("UserId")
//        REFERENCES public."SEC_User"("UserID") MATCH SIMPLE
//        ON UPDATE NO ACTION
//        ON DELETE NO ACTION
//);


///end
//----------------------------------------------------------------------   3.changed the datatype of DeviceID in DEC_Device Table from integer to character varying --------------------------------------------------------------------------------
//                                                          
/// Descption: 

//alter table "DEC_Device" alter column "DeviceID" type character varying

//----------------------------------------------------------------------    4. added latitude and longitude columns in DEC_Device Table --------------------------------------------------------------------------------
//                                                          


/// Descption: 

//alter table "DEC_Device" add column "Latitude" character varying , add column "Longitude" character varying

///end
