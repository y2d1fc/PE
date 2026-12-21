
-- ============================================================================================
-- WARNING! 
-- Please make sure to select right database before running this script
-- ============================================================================================

DECLARE @@DBName VarChar (100)
SELECT @@DBName = DB_NAME()
EXEC sp_dboption @@DBName, 'select into/bulkcopy', 'true'

GO

SET QUOTED_IDENTIFIER ON
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
SET ARITHABORT ON
SET NUMERIC_ROUNDABORT OFF
SET CONCAT_NULL_YIELDS_NULL ON
SET ANSI_NULLS ON
SET ANSI_PADDING ON
SET ANSI_WARNINGS ON
SET NOCOUNT ON

-- ============================================================================================
									BEGIN TRANSACTION
-- ============================================================================================

DECLARE @LU_ID_MAX INT
DECLARE @LU_ID_MAX2 INT
DECLARE @UNIT_ID_MAX INT

DECLARE @ERRMSG VARCHAR(60)
DECLARE @ERRSEVERITY INT
DECLARE @ERRSTATE INT
DECLARE @ERRASSERTSTATUS INT

DECLARE @PSIUNITNAME CHAR(4)
DECLARE @PSIGUNITNAME CHAR(4)
DECLARE @PSIGUNITLONGNAME VARCHAR(40)
DECLARE @KPAAUNITNAME CHAR(4)
DECLARE @KPAAUNITLONGNAME VARCHAR(40)
DECLARE @KPAGUNITNAME CHAR(4)
DECLARE @KPAGUNITLONGNAME VARCHAR(40)
DECLARE @PSIAUNITNAME CHAR(4)
DECLARE @PSIAUNITLONGNAME VARCHAR(40)

SET @ERRSEVERITY = 16
SET @ERRSTATE = 1
SET @ERRASSERTSTATUS = 0

SET @PSIUNITNAME = 'psi'
SET @PSIGUNITNAME = 'psig'
SET @PSIGUNITLONGNAME = 'pounds/square inch gauge'
SET @KPAAUNITNAME = 'kPaa'
SET @KPAAUNITLONGNAME = 'kilopascals absolute'
SET @KPAGUNITNAME = 'kPag'
SET @KPAGUNITLONGNAME = 'kilopascals gauge'
SET @PSIAUNITNAME = 'psia'
SET @PSIAUNITLONGNAME = 'pounds/square inch absolute'

-- Declare Unit Variable
DECLARE @LU_Id_698 INT
DECLARE @LU_Id_709 INT
DECLARE @LU_Id_1024 INT
DECLARE @LU_Id_1026 INT
DECLARE @LU_Id_1028 INT
DECLARE @LU_Id_1052 INT
DECLARE @LU_Id_1053 INT
DECLARE @LU_Id_1055 INT
DECLARE @LU_Id_1338 INT
DECLARE @LU_Id_1650 INT

SET @LU_Id_698 = 698
SET @LU_Id_709 = 709
SET @LU_Id_1024 = 1024
SET @LU_Id_1026 = 1026
SET @LU_Id_1028 = 1028
SET @LU_Id_1052 = 1052
SET @LU_Id_1053 = 1053
SET @LU_Id_1055 = 1055
SET @LU_Id_1338 = 1338
SET @LU_Id_1650 = 1650


-- Create temporary table
CREATE TABLE #AssertionList(AssertId INT,AssertName1 VARCHAR(20),AssertName2 VARCHAR(20))
DECLARE @c1 INT
DECLARE @c2 VARCHAR(20)
DECLARE @c3 VARCHAR(20)

-- LU_Units assertion
INSERT INTO #AssertionList VALUES (@LU_Id_698,'m','')
INSERT INTO #AssertionList VALUES (@LU_Id_709,'ft','')
INSERT INTO #AssertionList VALUES (@LU_Id_1024,'Pa','')
INSERT INTO #AssertionList VALUES (@LU_Id_1026,@PSIUNITNAME,'')
INSERT INTO #AssertionList VALUES (@LU_Id_1028,'kPa','')
INSERT INTO #AssertionList VALUES (@LU_Id_1052,'Pa/m','')
INSERT INTO #AssertionList VALUES (@LU_Id_1053,'psi/ft','')
INSERT INTO #AssertionList VALUES (@LU_Id_1055,'kPa/m','')
INSERT INTO #AssertionList VALUES (@LU_Id_1338,@PSIUNITNAME,'')
INSERT INTO #AssertionList VALUES (@LU_Id_1650,'psi/m','')

DECLARE @assertion_cursor CURSOR
SET @assertion_cursor = CURSOR FOR SELECT * FROM #AssertionList
OPEN @assertion_cursor
FETCH NEXT FROM @assertion_cursor INTO @c1,@c2,@c3
	WHILE (@@FETCH_STATUS=0)
	BEGIN
		IF(@@FETCH_STATUS<>-2)
		BEGIN
			IF NOT EXISTS (SELECT LU_Id,Unit_Name FROM LU_Units WHERE LU_Id = @c1 AND Unit_Name = @c2)
			BEGIN
				SET @ERRMSG = 'Unit name ' + @c2 + ' - #' + CAST(@c1 AS VARCHAR(5)) + ' expected'
				RAISERROR (@ERRMSG,@ERRSEVERITY,@ERRSTATE) WITH SETERROR
				SET @ERRASSERTSTATUS = @@ERROR 
				BREAK
			END
		END
		FETCH NEXT FROM @assertion_cursor INTO @c1,@c2,@c3
	END
CLOSE @assertion_cursor
DEALLOCATE @assertion_cursor
DELETE FROM #AssertionList

-- Declare Unit_Id variables
DECLARE @Unit_Id_652 INT
DECLARE @Unit_Id_653 INT
DECLARE @Unit_Id_646 INT


SET @Unit_Id_652 = 652
SET @Unit_Id_653 = 653
SET @Unit_Id_646 = 646

-- Posc_Conv assertion
INSERT INTO #AssertionList VALUES (@Unit_Id_652,@PSIAUNITNAME,'Pa')
INSERT INTO #AssertionList VALUES (@Unit_Id_653,@PSIGUNITNAME,'Pa')
INSERT INTO #AssertionList VALUES (@Unit_Id_646,@PSIUNITNAME,'Pa')

SET @assertion_cursor = CURSOR FOR SELECT * FROM #AssertionList
OPEN @assertion_cursor
FETCH NEXT FROM @assertion_cursor INTO @c1,@c2,@c3
	WHILE (@@FETCH_STATUS=0)
	BEGIN
		IF(@@FETCH_STATUS<>-2)
		BEGIN
			IF NOT EXISTS (SELECT Unit_Id,ref_customary_unit_of_measure,ref_si_unit_of_measure FROM Posc_Conv WHERE Unit_Id = @c1 AND ref_customary_unit_of_measure = @c2 AND ref_si_unit_of_measure=@c3)
			BEGIN
				SET @ERRMSG = 'Unit si=' + @c2 +',custom=' + @c3 + '(#' + CAST(@c1 AS VARCHAR(5)) + ') expected'
				RAISERROR (@ERRMSG,@ERRSEVERITY,@ERRSTATE) WITH SETERROR
				SET @ERRASSERTSTATUS = @@ERROR 
				BREAK
			END
		END
		FETCH NEXT FROM @assertion_cursor INTO @c1,@c2,@c3
	END
CLOSE @assertion_cursor
DEALLOCATE @assertion_cursor
DELETE FROM #AssertionList

-- Declare Unit_Cat_Id variables
DECLARE @Unit_Cat_Id_53 INT
DECLARE @Unit_Cat_Id_105 INT
DECLARE @Unit_Cat_Id_169 INT
DECLARE @Unit_Cat_Id_171 INT
DECLARE @Unit_Cat_Id_220 INT


SET @Unit_Cat_Id_53 = 53
SET @Unit_Cat_Id_105 = 105
SET @Unit_Cat_Id_169 = 169
SET @Unit_Cat_Id_171 = 171
SET @Unit_Cat_Id_220 = 220
-- LU_Unit_Categories assertion
INSERT INTO #AssertionList VALUES (@Unit_Cat_Id_53,'draft','')
INSERT INTO #AssertionList VALUES (@Unit_Cat_Id_105,'length','')
INSERT INTO #AssertionList VALUES (@Unit_Cat_Id_169,'pressure','')
INSERT INTO #AssertionList VALUES (@Unit_Cat_Id_171,'pressure gradient','')
INSERT INTO #AssertionList VALUES (@Unit_Cat_Id_220,'stress','')

SET @assertion_cursor = CURSOR FOR SELECT * FROM #AssertionList
OPEN @assertion_cursor
FETCH NEXT FROM @assertion_cursor INTO @c1,@c2,@c3
	WHILE (@@FETCH_STATUS=0)
	BEGIN
		IF(@@FETCH_STATUS<>-2)
		BEGIN
			IF NOT EXISTS (SELECT Unit_Cat_Id,Unit_Cat_Name FROM LU_Unit_Categories WHERE Unit_Cat_Id = @c1 AND Unit_Cat_Name = @c2)
			BEGIN
				SET @ERRMSG = 'Unit Category ' + @c2 + '(#' + CAST(@c1 AS VARCHAR(5)) + ') expected'
				RAISERROR (@ERRMSG,@ERRSEVERITY,@ERRSTATE) WITH SETERROR
				SET @ERRASSERTSTATUS = @@ERROR 
				BREAK
			END
		END
		FETCH NEXT FROM @assertion_cursor INTO @c1,@c2,@c3
	END
CLOSE @assertion_cursor
DEALLOCATE @assertion_cursor

DROP TABLE #AssertionList

UPDATE LU_Units SET Unit_ID = @Unit_Id_652, Unit_Name=@PSIAUNITNAME, Unit_LongName=@PSIAUNITLONGNAME WHERE LU_Id =@LU_Id_1338
UPDATE LU_Units SET Unit_ID = @Unit_Id_652, Unit_Name=@PSIAUNITNAME, Unit_LongName=@PSIAUNITLONGNAME WHERE LU_Id =@LU_Id_1026

DELETE FROM Posc_Conv WHERE Unit_Id = @Unit_Id_646

-- +1
-- Add 2 new LU_Units with Unit_Id 653
SELECT @LU_ID_MAX = MAX(LU_ID) FROM LU_UNITS
IF NOT EXISTS(SELECT Unit_Id FROM LU_UNITS WHERE Unit_Id = @Unit_Id_653 AND Unit_Cat_Id = @Unit_Cat_Id_220 AND Unit_Name = @PSIGUNITNAME AND Unit_LongName = @PSIGUNITLONGNAME AND SI_Flag = 0) 	
	INSERT INTO LU_Units (LU_Id, Unit_Id, Unit_Cat_Id, Unit_Name, Unit_LongName, SI_Flag) VALUES (@LU_ID_MAX + 1, @Unit_Id_653, @Unit_Cat_Id_220, @PSIGUNITNAME, @PSIGUNITLONGNAME, 0)

-- +2
SELECT @LU_ID_MAX = MAX(LU_ID) FROM LU_UNITS
SET @LU_ID_MAX2 = @LU_ID_MAX + 1
IF NOT EXISTS(SELECT Unit_Id FROM LU_UNITS WHERE Unit_Id = @Unit_Id_653 AND Unit_Cat_Id = @Unit_Cat_Id_169 AND Unit_Name = @PSIGUNITNAME AND Unit_LongName = @PSIGUNITLONGNAME AND SI_Flag = 0)
	INSERT INTO LU_Units (LU_Id, Unit_Id, Unit_Cat_Id, Unit_Name, Unit_LongName, SI_Flag) VALUES (@LU_ID_MAX + 1, @Unit_Id_653, @Unit_Cat_Id_169, @PSIGUNITNAME, @PSIGUNITLONGNAME, 0)		

-- Add Posc_Conv
-- Add 3 LU_Units with reference to new Posc_Conv
-- Update tbl_Unit_Conversions
SELECT @UNIT_ID_MAX = MAX(UNIT_ID) FROM POSC_CONV
IF NOT EXISTS(SELECT ref_customary_unit_of_measure FROM Posc_Conv WHERE ref_customary_unit_of_measure = @KPAAUNITNAME AND ref_si_unit_of_measure = 'Pa' 
AND factor_a = 0 AND factor_b = 1000 AND factor_c = 1 AND factor_d = 0)
	INSERT INTO Posc_Conv (ref_customary_unit_of_measure, ref_si_unit_of_measure, factor_a, factor_b, factor_c, factor_d, Unit_Id)
	VALUES (@KPAAUNITNAME, 'Pa', 0, 1000, 1, 0, @UNIT_ID_MAX + 1)
	
	-- +3
	SELECT @LU_ID_MAX = MAX(LU_ID) FROM LU_UNITS
	IF NOT EXISTS(SELECT Unit_Id FROM LU_UNITS WHERE Unit_Cat_Id = @Unit_Cat_Id_53 AND Unit_Name = @KPAAUNITNAME AND Unit_LongName = @KPAAUNITLONGNAME AND SI_Flag = 0)
		INSERT INTO LU_Units (LU_Id, Unit_Id, Unit_Cat_Id, Unit_Name, Unit_LongName, SI_Flag) VALUES (@LU_ID_MAX + 1, @UNIT_ID_MAX + 1, @Unit_Cat_Id_53, @KPAAUNITNAME, @KPAAUNITLONGNAME, 0)

		
	SELECT @LU_ID_MAX = MAX(LU_ID) FROM LU_UNITS
	IF NOT EXISTS(SELECT Unit_Id FROM LU_UNITS WHERE Unit_Cat_Id = @Unit_Cat_Id_169 AND Unit_Name = @KPAAUNITNAME AND Unit_LongName = @KPAAUNITLONGNAME AND SI_Flag = 0)
		BEGIN
			-- +4
			INSERT INTO LU_Units (LU_Id, Unit_Id, Unit_Cat_Id, Unit_Name, Unit_LongName, SI_Flag) VALUES (@LU_ID_MAX + 1, @UNIT_ID_MAX + 1, @Unit_Cat_Id_169, @KPAAUNITNAME, @KPAAUNITLONGNAME, 0)
			UPDATE tbl_Unit_Conversions SET MetricUnits_Id=@LU_ID_MAX + 1 WHERE TableName ='Wireline_Pressure_Data_Table' AND FieldName ='Hydrostatic_After_psia'
			UPDATE tbl_Unit_Conversions SET MetricUnits_Id=@LU_ID_MAX + 1 WHERE TableName ='Wireline_Pressure_Data_Table' AND FieldName ='Hydrostatic_before_psia'
		END

	SELECT @LU_ID_MAX = MAX(LU_ID) FROM LU_UNITS
	IF NOT EXISTS(SELECT Unit_Id FROM LU_UNITS WHERE Unit_Cat_Id = @Unit_Cat_Id_220 AND Unit_Name = @KPAAUNITNAME AND Unit_LongName = @KPAAUNITLONGNAME AND SI_Flag = 0)
		-- +5
		INSERT INTO LU_Units (LU_Id, Unit_Id, Unit_Cat_Id, Unit_Name, Unit_LongName, SI_Flag) VALUES (@LU_ID_MAX + 1, @UNIT_ID_MAX + 1, @Unit_Cat_Id_220, @KPAAUNITNAME, @KPAAUNITLONGNAME, 0)
	
-- Add Posc_Conv
-- Add 3 LU_Units with reference to new Posc_Conv
-- Update tbl_Unit_Conversions
SELECT @UNIT_ID_MAX = MAX(UNIT_ID) FROM POSC_CONV		
IF NOT EXISTS(SELECT ref_customary_unit_of_measure FROM Posc_Conv WHERE ref_customary_unit_of_measure = @KPAGUNITNAME AND ref_si_unit_of_measure = 'Pa' 
AND factor_a = 101325 AND factor_b = 1000 AND factor_c = 1 AND factor_d = 0)
	INSERT INTO Posc_Conv (ref_customary_unit_of_measure, ref_si_unit_of_measure, factor_a, factor_b, factor_c, factor_d, Unit_Id)
	VALUES (@KPAGUNITNAME, 'Pa', 101325, 1000, 1, 0, @UNIT_ID_MAX + 1)

	SELECT @LU_ID_MAX = MAX(LU_ID) FROM LU_UNITS 
	IF NOT EXISTS(SELECT Unit_Id FROM LU_UNITS WHERE Unit_Cat_Id = @Unit_Cat_Id_53 AND Unit_Name = @KPAGUNITNAME AND Unit_LongName = @KPAGUNITLONGNAME AND SI_Flag = 0)
		-- +6
		INSERT INTO LU_Units (LU_Id, Unit_Id, Unit_Cat_Id, Unit_Name, Unit_LongName, SI_Flag) VALUES (@LU_ID_MAX + 1, @UNIT_ID_MAX + 1, @Unit_Cat_Id_53, @KPAGUNITNAME, @KPAGUNITLONGNAME, 0)

	SELECT @LU_ID_MAX = MAX(LU_ID) FROM LU_UNITS 
	IF NOT EXISTS(SELECT Unit_Id FROM LU_UNITS WHERE Unit_Cat_Id = @Unit_Cat_Id_169 AND Unit_Name = @KPAGUNITNAME AND Unit_LongName = @KPAGUNITLONGNAME AND SI_Flag = 0)
		BEGIN
			-- +7
			INSERT INTO LU_Units (LU_Id, Unit_Id, Unit_Cat_Id, Unit_Name, Unit_LongName, SI_Flag) VALUES (@LU_ID_MAX + 1, @UNIT_ID_MAX + 1, @Unit_Cat_Id_169, @KPAGUNITNAME, @KPAGUNITLONGNAME, 0)
			UPDATE tbl_Unit_Conversions SET MetricUnits_Id=@LU_ID_MAX + 1, ImperialUnits_Id=@LU_ID_MAX2, API_Units_Id=@LU_ID_MAX2, CustomUnits_Id=@LU_ID_MAX2 WHERE TableName ='Wireline_Pressure_Data_Table' AND FieldName ='Hydrostatic_After_psig'
			UPDATE tbl_Unit_Conversions SET MetricUnits_Id=@LU_ID_MAX + 1, ImperialUnits_Id=@LU_ID_MAX2, API_Units_Id=@LU_ID_MAX2, CustomUnits_Id=@LU_ID_MAX2 WHERE TableName ='Wireline_Pressure_Data_Table' AND FieldName ='Hydrostatic_Before_psig'
		END

	SELECT @LU_ID_MAX = MAX(LU_ID) FROM LU_UNITS 
	IF NOT EXISTS(SELECT Unit_Id FROM LU_UNITS WHERE Unit_Cat_Id = @Unit_Cat_Id_220 AND Unit_Name = @KPAGUNITNAME AND Unit_LongName = @KPAGUNITLONGNAME AND SI_Flag = 0)
		-- +8
		INSERT INTO LU_Units (LU_Id, Unit_Id, Unit_Cat_Id, Unit_Name, Unit_LongName, SI_Flag) VALUES (@LU_ID_MAX + 1, @UNIT_ID_MAX + 1, @Unit_Cat_Id_220, @KPAGUNITNAME, @KPAGUNITLONGNAME, 0)

-- tbl_Unit_Conversions table

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Gradient' AND FieldName = 'CaptionOffsetX')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Gradient', 'CaptionOffsetX', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Gradient' AND FieldName = 'CaptionOffsetY')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Gradient', 'CaptionOffsetY', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Gradient' AND FieldName = 'DepthEnd')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Gradient', 'DepthEnd', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Gradient' AND FieldName = 'DepthStart')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Gradient', 'DepthStart', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Gradient' AND FieldName = 'Gradient')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Gradient', 'Gradient', @LU_Id_1052, @LU_Id_1055, @LU_Id_1053, @LU_Id_1053, @LU_Id_1650, @Unit_Cat_Id_171, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Gradient' AND FieldName = 'PressureEnd')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Gradient', 'PressureEnd', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Gradient' AND FieldName = 'PressureStart')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Gradient', 'PressureStart', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Gradient' AND FieldName = 'YSection')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Gradient', 'YSection', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_GradientPoints' AND FieldName = 'Xcor')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_GradientPoints', 'Xcor', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_GradientPoints' AND FieldName = 'Ycor')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_GradientPoints', 'Ycor', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Line' AND FieldName = 'DepthEnd')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Line', 'DepthEnd', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Line' AND FieldName = 'DepthStart')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Line', 'DepthStart', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Line' AND FieldName = 'PressureEnd')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Line', 'PressureEnd', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Line' AND FieldName = 'PressureStart')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Line', 'PressureStart', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Plot' AND FieldName = 'LabelOffsetX')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Plot', 'LabelOffsetX', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Plot' AND FieldName = 'LabelOffsetY')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Plot', 'LabelOffsetY', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Plot' AND FieldName = 'LegendOffsetX')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Plot', 'LegendOffsetX', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Plot' AND FieldName = 'LegendOffsetY')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Plot', 'LegendOffsetY', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotAxis' AND FieldName = 'AxisMaxY')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotAxis', 'AxisMaxY', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotAxis' AND FieldName = 'AxisMinX')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotAxis', 'AxisMinX', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotAxis' AND FieldName = 'AxisMinY')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotAxis', 'AxisMinY', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotAxis' AND FieldName = 'MinorUnitX')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotAxis', 'MinorUnitX', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotAxis' AND FieldName = 'MinorUnitY')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotAxis', 'MinorUnitY', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotAxis' AND FieldName = 'UnitX')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotAxis', 'UnitX', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotAxis' AND FieldName = 'UnitY')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotAxis', 'UnitY', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotSeries' AND FieldName = 'ShiftDepth')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotSeries', 'ShiftDepth', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotSeries' AND FieldName = 'ShiftPressure')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotSeries', 'ShiftPressure', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotSeries' AND FieldName = 'TrendA_X')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotSeries', 'TrendA_X', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotSeries' AND FieldName = 'TrendA_Y')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotSeries', 'TrendA_Y', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotSeries' AND FieldName = 'TrendB_X')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotSeries', 'TrendB_X', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_PlotSeries' AND FieldName = 'TrendB_Y')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_PlotSeries', 'TrendB_Y', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Text' AND FieldName = 'DepthStart')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Text', 'DepthStart', @LU_Id_698, @LU_Id_698, @LU_Id_709, @LU_Id_709, @LU_Id_698, @Unit_Cat_Id_105, 0)

IF NOT EXISTS(SELECT TableName FROM tbl_Unit_Conversions WHERE TableName = 'WLPView_Text' AND FieldName = 'PressureStart')
	INSERT INTO tbl_Unit_Conversions (TableName, FieldName, InternalUnits_Id, MetricUnits_Id, ImperialUnits_Id, API_Units_Id, CustomUnits_Id, Unit_Cat_Id, HasNoUnits)
		VALUES ('WLPView_Text', 'PressureStart', @LU_Id_1024, @LU_Id_1028, @LU_Id_1026, @LU_Id_1026, @LU_Id_1026, @Unit_Cat_Id_169, 0)


-- ============================================================================================
									IF @@Error <> 0 OR @ERRASSERTSTATUS <> 0 ROLLBACK
										   ELSE COMMIT
-- ============================================================================================

GO

DECLARE @@DBName VarChar (100)
SELECT @@DBName = DB_NAME()
EXEC sp_dboption @@DBName, 'select into/bulkcopy', 'false'

GO